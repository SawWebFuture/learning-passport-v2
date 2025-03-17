// <copyright file="AddUsersToAGroupAsyncProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Async.Operations
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Threading;
    using System.Threading.Tasks;
    using LocResources;

    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.Models.Users;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.StAL;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using ProtoBuf;

    /// <summary>
    /// User Addition Async operation processor.
    /// </summary>
    public class AddUsersToAGroupAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly ILogger<AddUsersToAGroupAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of BlobStore.
        /// </summary>
        private readonly CloudStorageHelper cloudStorage;

        /// <summary>
        /// Private instance of the injected AsyncOperationOrchestrator
        /// </summary>
        private readonly AsyncOperationOrchestrator asyncOrchestrator;

        /// <summary>
        /// Private instance of the injected SmartGroupUserUpdationAsyncProcessor
        /// </summary>
        private readonly SmartGroupUserUpdationAsyncProcessor smartGroupUserUpdationAsyncProcessor;

        /// <summary>
        /// Notification helper instance used to publish notifications.
        /// </summary>
        private readonly NotificationHelper notificationHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertUsersAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        /// <param name="cloudStorage">Cloud storage helper.</param>
        /// <param name="asyncOrchestrator">Async Operation Orchestrator</param>
        /// <param name="smartGroupUserUpdationAsyncProcessor">Instance of SmartGroupUserUpdationAsyncProcessor.</param>
        /// <param name="notificationHelper">Instance of notification helper to publish notifications.</param>
        public AddUsersToAGroupAsyncProcessor(
            ILogger<AddUsersToAGroupAsyncProcessor> logger,
            IDataAccessFactory dataAccessFactory,
            CloudStorageHelper cloudStorage,
            AsyncOperationOrchestrator asyncOrchestrator,
            SmartGroupUserUpdationAsyncProcessor smartGroupUserUpdationAsyncProcessor,
            NotificationHelper notificationHelper)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.cloudStorage = cloudStorage;
            this.asyncOrchestrator = asyncOrchestrator;
            this.smartGroupUserUpdationAsyncProcessor = smartGroupUserUpdationAsyncProcessor;
            this.notificationHelper = notificationHelper;
        }

        /// <summary>
        /// Add/Update users.
        /// </summary>
        /// <param name="message">Queue message object</param>
        public override async Task ExecuteAsync(AsyncTaskExecutorMessage message)
        {
            logger.LogInformation($"Executing {nameof(AddUsersToAGroupAsyncProcessor)} at : {DateTime.UtcNow}.");

            try
            {
                AddUsersToAGroupMessage msg = ReadMessage(message);
                logger.LogInformation($"Processing started. Message id : {msg.Id}.");

                GroupInfo group = dataAccessFactory.GetGroupInstance().Get(msg.GroupId);

                var content = await cloudStorage.DownloadFileAsync(msg.ContainerName, msg.Id);
                logger.LogInformation($"File : {msg.Id}, downloaded from container : {msg.ContainerName}. Message id : {msg.Id}.");

                List<UserDto> users = ReadUsers(content);
                logger.LogInformation($"Finished reading users form downloaded file. Message id : {msg.Id}.");

                List<List<UserDto>> batches = CreateBatches(users);
                logger.LogInformation($"Created {batches.Count} batches. Message id : {msg.Id}.");

                await ExecuteBatchesAsync(msg, group, batches);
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

        private static AddUsersToAGroupMessage ReadMessage(AsyncTaskExecutorMessage message)
        {
            byte[] content = Convert.FromBase64String(message.Content);
            var ms = new MemoryStream(content);
            return Serializer.Deserialize<AddUsersToAGroupMessage>(ms);
        }

        private static List<UserDto> ReadUsers(byte[] content)
        {
            using var ms = new MemoryStream(content);
            return Serializer.Deserialize<List<UserDto>>(ms);
        }

        private static List<List<UserDto>> CreateBatches(List<UserDto> userIds)
        {
            var count = userIds.Count;
            var start = 0;
            var batchSize = 1000;
            var pick = batchSize;

            var userIdsBatches = new List<List<UserDto>>();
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

        private async Task ExecuteBatchesAsync(AddUsersToAGroupMessage msg, GroupInfo group, List<List<UserDto>> batches)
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
                    await ExecuteBatchAsync(counter, msg, group, batch);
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

        private async Task ExecuteBatchAsync(int batchId, AddUsersToAGroupMessage msg, GroupInfo group, List<UserDto> batch)
        {
            try
            {
                logger.LogInformation($"Executing batch number {batchId}. Batch size {batch.Count}. Message id : {msg.Id}.");

                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();

                IGroup groupDAO = dataAccessFactory.GetGroupInstance(DbCommandTimeOut);
                var csvUsers = await UserDtoToCsvUserDataAsync(batch);
                groupDAO.ImportUsersIntoGroup(
                    msg.ApiCaller,
                    CommonHelper.GetXMLFromObject(csvUsers),
                    msg.GroupId,
                    group.OrganizationId);

                stopwatch.Stop();
                TimeSpan ts = stopwatch.Elapsed;
                logger.LogInformation($"Executed batch number {batchId}. Batch size {batch.Count}. Message id : {msg.Id}." +
                    $"Time taken : {ts.Hours}hr {ts.Minutes}min {ts.Seconds}sec {ts.Milliseconds}millis.");

                var userIdentities = batch.Select(u => u.Identity).ToList();
                await ComputeSmartGroupsAsync(userIdentities, msg.ApiCaller);

                await GenerateNotificationsAsync(msg, group, userIdentities);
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

        /// <summary>
        /// Converts user dto to csv user.
        /// </summary>
        private async Task<List<CsvUserData>> UserDtoToCsvUserDataAsync(List<UserDto> userDtos)
        {
            Dictionary<int, ProfileFieldTypes> cpfMappingIdTypeDictionary = await this.dataAccessFactory.GetOrganizationConfigNewInstance().GetProfileFieldsTypeMappingAsync(Constants.DefaultOrganizationId, ServiceHelper.GetUniqueIdName());
            var csvUsers = new List<CsvUserData>();
            foreach (var userDto in userDtos)
            {
                var cpfs = new JObject();
                ProfileServiceHelper.ParseCustomProfileFields(cpfs, userDto.CustomProfileFields, cpfMappingIdTypeDictionary);
                csvUsers.Add(new CsvUserData()
                {
                    FirstName = userDto.FirstName,
                    LastName = userDto.LastName,
                    Contact = userDto.Identity,
                    Password = userDto.Password,
                    CustomProfileFields = userDto.CustomProfileFields.Count == 0 ? null : JsonConvert.SerializeObject(cpfs),
                });
            }

            return csvUsers;
        }

        private async Task ComputeSmartGroupsAsync(List<string> userIdentities, int apiCaller)
        {
            // Add the user to the smart group accordingly
            SmartGroupUserAdditionDeletionMessage smartGroupUserAdditionMessage = new SmartGroupUserAdditionDeletionMessage
            {
                CreatorId = apiCaller,
                UserContacts = userIdentities,
            };

            await asyncOrchestrator.ProcessAsync(smartGroupUserUpdationAsyncProcessor, smartGroupUserAdditionMessage, AsyncTaskActionType.SmartGroupUserUpdation);
        }

        private async Task GenerateNotificationsAsync(AddUsersToAGroupMessage msg, GroupInfo group, List<string> userIdentities)
        {
            // Get the list of user Ids corresponding to user contacts
            List<MLXUser> users = await dataAccessFactory.GetUserInstance().ListUsersAsync(userIdentities);
            List<int> userIds = users.Select(x => x.UserID).ToList();

            // Get list of courses corresponding to courses associated to given group.
            // No explicit check for publish required as only published courses can be added to group in the first place.
            List<CourseInfo> courses = dataAccessFactory.GetGroupInstance(DbCommandTimeOut).GetCoursesInGroup(group.GroupId);

            // Generate notification for published courses in the group
            _ = Task.Run(() =>
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();

                notificationHelper.GenerateCourseNotification(
                    courses,
                    msg.ApiCaller,
                    userIds,
                    GlobalResource.NotificationMessage2,
                    (byte)CourseRegistrationFlow.AdminManaged);

                stopwatch.Stop();
                TimeSpan ts = stopwatch.Elapsed;
                logger.LogInformation($"Course assignment notification generated for users: {userIdentities.Count}. " +
                    $"Message id : {msg.Id}." +
                    $"Time taken : {ts.Hours}hr {ts.Minutes}min {ts.Seconds}sec {ts.Milliseconds}millis.");
            });
        }
    }
}
