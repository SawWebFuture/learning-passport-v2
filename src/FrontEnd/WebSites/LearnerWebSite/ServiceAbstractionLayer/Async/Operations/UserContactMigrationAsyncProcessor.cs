// <copyright file="UserContactMigrationAsyncProcessor.cs" company="Microsoft Corporation">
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

    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.Models.Users;
    using Microsoft.Learning.Mlx.StAL;
    using ProtoBuf;

    /// <summary>
    /// User contact migration async processor.
    /// </summary>
    public class UserContactMigrationAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger instance.
        /// </summary>
        private readonly ILogger<UserContactMigrationAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of BlobStore.
        /// </summary>
        private readonly CloudStorageHelper cloudStorage;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserContactMigrationAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        /// <param name="cloudStorage">Cloud storage helper.</param>
        public UserContactMigrationAsyncProcessor(
            ILogger<UserContactMigrationAsyncProcessor> logger,
            IDataAccessFactory dataAccessFactory,
            CloudStorageHelper cloudStorage)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.cloudStorage = cloudStorage;
        }

        /// <summary>
        /// Migrate users.
        /// </summary>
        /// <param name="message">Queue message object</param>
        public override async Task ExecuteAsync(AsyncTaskExecutorMessage message)
        {
            ConcurrentQueue<Exception> exceptions = new ConcurrentQueue<Exception>();
            logger.LogInformation($"Executing {nameof(UserContactMigrationAsyncProcessor)} at : {DateTime.UtcNow}.");
            try
            {
                UserContactMigrationMessage msg = ReadMessage(message);
                logger.LogInformation($"Processing started. Message id : {msg.Id}.");

                var content = await cloudStorage.DownloadFileAsync(msg.ContainerName, msg.Id);
                logger.LogInformation($"File : {msg.Id}, downloaded from container : {msg.ContainerName}. Message id : {msg.Id}.");

                List<UserContactMigrationDto> contactMappings = ReadContactMappings(content);
                logger.LogInformation($"Finished reading users form downloaded file. Message id : {msg.Id}.");

                IUser userDao = dataAccessFactory.GetUserInstance();
                IAsyncJobProgress asyncJobProgress = this.dataAccessFactory.GetAsyncJobProgressInstance();

                // Validate the user list from DB
                await Parallel.ForEachAsync(
                        contactMappings,
                        new ParallelOptions { MaxDegreeOfParallelism = ConfigHelper.MaxParallelismForAsync },
                        async (contactMigrationMapping, cancellationToken) =>
                        {
                            try
                            {
                                var oldContactUser = await userDao.GetUserBasedOnContactAsync(contactMigrationMapping.OldContact);
                                var newContactUser = await userDao.GetUserBasedOnContactAsync(contactMigrationMapping.NewContact);
                                if (oldContactUser == null || newContactUser != null)
                                {
                                    exceptions.Enqueue(new HttpException(
                                        httpStatus: HttpStatusCode.InternalServerError,
                                        code: "UserContactMigrationFailed",
                                        message: $"User Contact Migration Request can't be . for : {contactMigrationMapping.RowId}."));
                                }
                            }
                            catch (Exception ex)
                            {
                                exceptions.Enqueue(ex);
                            }

                            if (exceptions.Count > 0)
                            {
                                List<Exception> exceptionSubList = new List<Exception>();
                                int exceptionIndex = 0;
                                while (exceptions.TryDequeue(out var exception) && exceptionIndex <= msg.ErrorLimit)
                                {
                                    exceptionSubList.Add(exception);
                                    exceptionIndex++;
                                }

                                throw new HttpAggregateException(
                                    string.Format(ErrorResource.AggregateException, msg.ErrorLimit),
                                    exceptionSubList);
                            }
                        });

                if (exceptions.Count == 0)
                {
                    List<List<UserContactMigrationDto>> batches = CreateBatches(contactMappings);
                    logger.LogInformation($"Created {batches.Count} batches. Message id : {msg.Id}.");
                    int count = 0;
                    double progress = 0.0;
                    foreach (List<UserContactMigrationDto> batch in batches)
                    {
                        await userDao.SubmitContactMigrationAsync(batch);
                        count++;
                        progress = count / batches.Count;
                        await asyncJobProgress.UpdateJobStatusAsync(msg.Id, progress, AsyncJobStatus.InProgress, null);
                    }

                    await ExecuteBatchesAsync(msg, batches);
                    logger.LogInformation($"Batches execution completed. Message id : {msg.Id}");
                }
            }
            catch (HttpAggregateException)
            {
                throw;
            }
            catch (Exception exp)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: "UserContactMigrationFailed",
                    message: "Failed to migrate user contacts.",
                    innerException: exp);
            }
        }

        private UserContactMigrationMessage ReadMessage(AsyncTaskExecutorMessage message)
        {
            byte[] content = Convert.FromBase64String(message.Content);
            var ms = new MemoryStream(content);
            return Serializer.Deserialize<UserContactMigrationMessage>(ms);
        }

        private List<UserContactMigrationDto> ReadContactMappings(byte[] content)
        {
            using var ms = new MemoryStream(content);
            return Serializer.Deserialize<List<UserContactMigrationDto>>(ms);
        }

        private List<List<UserContactMigrationDto>> CreateBatches(List<UserContactMigrationDto> contactMappings)
        {
            int count = contactMappings.Count(), start = 0, batchSize = 500, pick = batchSize;
            var batches = new List<List<UserContactMigrationDto>>();
            while (start < count)
            {
                if (start + batchSize >= count)
                {
                    pick = count - start;
                }

                batches.Add(contactMappings.GetRange(start, pick));
                start += batchSize;
            }

            return batches;
        }

        private async Task ExecuteBatchesAsync(UserContactMigrationMessage msg, List<List<UserContactMigrationDto>> batches)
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
                    await ExecuteBatchAsync(counter, msg, batch);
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

        private async Task ExecuteBatchAsync(int batchId, UserContactMigrationMessage msg, List<UserContactMigrationDto> contactsToMigrate)
        {
            try
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                IUser userDao = dataAccessFactory.GetUserInstance();

                logger.LogInformation($"Executing batch number {batchId}. Batch size {contactsToMigrate.Count}. Message id : {msg.Id}.");

                await Parallel.ForEachAsync(
                        contactsToMigrate,
                        new ParallelOptions { MaxDegreeOfParallelism = ConfigHelper.MaxParallelismForAsync },
                        async (contactMigrationMapping, cancellationToken) =>
                        {
                            try
                            {
                                await dataAccessFactory.GetUserInstance().MigrateUserContactAsync(contactMigrationMapping.OldContact, contactMigrationMapping.NewContact);
                            }
                            catch (Exception ex)
                            {
                                logger.LogError(ex, "Unknown exception while migrating the user contact");
                                ContactMigrationMapping dbContactMapping = new ContactMigrationMapping()
                                {
                                    NewContact = contactMigrationMapping.NewContact,
                                    OldContact = contactMigrationMapping.OldContact,
                                    ErrorMessage = ex.Message,
                                    MigrationStatus = 2
                                };

                                await this.dataAccessFactory.GetUserInstance().UpdateContactMigrationStatusAsync(dbContactMapping);
                            }
                        });

                stopwatch.Stop();
                TimeSpan ts = stopwatch.Elapsed;
                logger.LogInformation($"Executed batch number {batchId}. Batch size {contactsToMigrate.Count}. Message id : {msg.Id}." +
                    $"Time taken : {ts.Hours}hr {ts.Minutes}min {ts.Seconds}sec {ts.Milliseconds}millis.");
            }
            catch (Exception exp)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: "UserContactMigrationFailed",
                    message: $"Batch number {batchId} failed. Message id : {msg.Id}.",
                    innerException: exp);
            }
        }
    }
}