// <copyright file="AssignCourseToUsersAsyncProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Async.Operations
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Net;
    using System.Threading;
    using System.Threading.Tasks;

    using LocResources;

    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Commons.Extensions;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.StAL;

    using ProtoBuf;

    /// <summary>
    /// User Addition Async operation processor.
    /// </summary>
    public class AssignCourseToUsersAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Instance of logger configured for application insights / serilog
        /// </summary>
        private readonly ILogger<AssignCourseToUsersAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of cloud storage operations helper class
        /// </summary>
        private readonly CloudStorageHelper cloudStorage;

        /// <summary>
        /// Notification helper instance used to publish notifications.
        /// </summary>
        private readonly NotificationHelper notificationHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="AssignCourseToUsersAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        /// <param name="cloudStorage">Cloud storage helper.</param>
        /// <param name="notificationHelper">Instance of notification helper to publish notifications.</param>
        public AssignCourseToUsersAsyncProcessor(
            ILogger<AssignCourseToUsersAsyncProcessor> logger,
            IDataAccessFactory dataAccessFactory,
            CloudStorageHelper cloudStorage,
            NotificationHelper notificationHelper)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.cloudStorage = cloudStorage;
            this.notificationHelper = notificationHelper;
        }

        /// <summary>
        /// Add/Update users.
        /// </summary>
        /// <param name="message">Queue message object</param>
        public override async Task ExecuteAsync(AsyncTaskExecutorMessage message)
        {
            logger.LogInformation($"Executing {nameof(AsyncTaskExecutorMessage)} at : {DateTime.UtcNow}.");

            try
            {
                AssignCourseToUsersMessage msg = ReadMessage(message);
                logger.LogInformation($"Processing started. Message id : {msg.Id}.");

                CourseDTO course = await dataAccessFactory.GetCourseInstance(DbCommandTimeOut).GetAsync(msg.CourseId);

                var content = await cloudStorage.DownloadFileAsync(msg.ContainerName, msg.Id);
                logger.LogInformation($"File : {msg.Id}, downloaded from container : {msg.ContainerName}. Message id : {msg.Id}.");

                List<int> userIds = ReadUsers(content);
                logger.LogInformation($"Finished reading users form downloaded file. Message id : {msg.Id}.");

                List<List<int>> batches = CreateBatches(userIds);
                logger.LogInformation($"Created {batches.Count} batches. Message id : {msg.Id}.");

                await ExecuteBatchesAsync(msg, course, batches);
                logger.LogInformation($"Batches execution completed. Message id : {msg.Id}.");
            }
            catch (Exception exp)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: "AssignCourseToUsersFailed",
                    message: "Failed to assign course to users.",
                    innerException: exp);
            }
        }

        private static AssignCourseToUsersMessage ReadMessage(AsyncTaskExecutorMessage message)
        {
            byte[] content = Convert.FromBase64String(message.Content);
            var ms = new MemoryStream(content);
            return Serializer.Deserialize<AssignCourseToUsersMessage>(ms);
        }

        private static List<int> ReadUsers(byte[] content)
        {
            using var ms = new MemoryStream(content);
            return Serializer.Deserialize<List<int>>(ms);
        }

        private static List<List<int>> CreateBatches(List<int> userIds)
        {
            var count = userIds.Count;
            var start = 0;
            var batchSize = 1000;
            var pick = batchSize;

            var userIdsBatches = new List<List<int>>();
            while (start < count)
            {
                if (start + batchSize >= count)
                {
                    pick = count - start;
                }

                userIdsBatches.Add(userIds.GetRange(start, pick));
                start += batchSize;
            }

            return userIdsBatches;
        }

        private async Task ExecuteBatchesAsync(AssignCourseToUsersMessage msg, CourseDTO course, List<List<int>> batches)
        {
            int counter = 0;
            ConcurrentQueue<Exception> exceptions = new ConcurrentQueue<Exception>();

            ParallelOptions parallelOptions = new ParallelOptions()
            {
                MaxDegreeOfParallelism = ConfigHelper.MaxParallelismForAsync
            };

            await Parallel.ForEachAsync(batches, parallelOptions, async (batch, cancellationToken) =>
            {
                try
                {
                    Interlocked.Add(ref counter, 1);
                    await ExecuteBatchAsync(counter, msg, course, batch);
                }
                catch (Exception exp)
                {
                    exceptions.Enqueue(exp);
                }
            });

            if (exceptions.Count > 0)
            {
                throw new HttpAggregateException(exceptions);
            }
        }

        private async Task ExecuteBatchAsync(int batchId, AssignCourseToUsersMessage msg, CourseDTO course, List<int> batch)
        {
            try
            {
                logger.LogInformation($"Executing batch number {batchId}. Batch size {batch.Count}. Message id : {msg.Id}.");

                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();

                await dataAccessFactory.GetCourseUserInstance(DbCommandTimeOut).AssignCourseToUsersAsync(msg.CourseId, batch);

                stopwatch.Stop();
                TimeSpan ts = stopwatch.Elapsed;
                logger.LogInformation($"{batch.Count} users added to course : {msg.CourseId}.  Message id : {msg.Id}." +
                    $"Time taken : {ts.Hours}hr {ts.Minutes}min {ts.Seconds}sec {ts.Milliseconds}millis.");

                // Generate course assignment notification.
                // Only if the course is published.
                if (course.IsPublished && batch.Count > 0)
                {
                    List<CourseInfo> courseList = new List<CourseInfo>
                    {
                        new CourseInfo { CourseIdKey = course.CourseID, CourseName = course.CourseName }
                    };

                    _ = Task.Run(() =>
                    {
                        Stopwatch stopwatch = new Stopwatch();
                        stopwatch.Start();

                        notificationHelper.GenerateCourseNotification(
                          courseList,
                          msg.ApiCaller,
                          batch,
                          GlobalResource.NotificationMessage2,
                          (byte)CourseRegistrationFlow.AdminManaged);

                        stopwatch.Stop();
                        TimeSpan ts = stopwatch.Elapsed;
                        logger.LogInformation($"Course assignment notification generated for users: {batch.Count}. " +
                            $"Message id : {msg.Id}." +
                            $"Time taken : {ts.Hours}hr {ts.Minutes}min {ts.Seconds}sec {ts.Milliseconds}millis.");
                    });
                }
            }
            catch (Exception exp)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: "UpserUsersFailed",
                    message: $"Batch number {batchId} failed. Message id : {msg.Id}.",
                    innerException: exp);
            }
        }
    }
}
