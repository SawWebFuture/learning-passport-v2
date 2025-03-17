//-------------------------------------------------------------------------------------
// <copyright file="SmartGroupUserUpdationAsyncProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Async.Operations
{
    using System;
    using System.Collections.Concurrent;
    using System.Diagnostics;
    using System.Linq;
    using System.Threading.Tasks;

    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Extensions;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Helpers;

    using Newtonsoft.Json;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Smart group User Addition Async operation processor.
    /// </summary>
    /// <seealso cref="SmartGroupUserUpdationAsyncProcessor" />
    public class SmartGroupUserUpdationAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger instance.
        /// </summary>
        private readonly ILogger<SmartGroupUserUpdationAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of SmartGroupOperationHelper to  access data accessors.
        /// </summary>
        private readonly SmartGroupOperationHelper smartGroupOperationHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="SmartGroupUserUpdationAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        /// <param name="smartGroupOperationHelper">Instance of SmartGroupOperationHelper </param>
        public SmartGroupUserUpdationAsyncProcessor(
            ILogger<SmartGroupUserUpdationAsyncProcessor> logger,
            IDataAccessFactory dataAccessFactory,
            SmartGroupOperationHelper smartGroupOperationHelper)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.smartGroupOperationHelper = smartGroupOperationHelper;
        }

        /// <summary>
        /// execute the task defined as per message.
        /// </summary>
        /// <param name="message">Queue message object</param>
        public override async Task ExecuteAsync(AsyncTaskExecutorMessage message)
        {
            try
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();

                SmartGroupUserAdditionDeletionMessage messageContent = JsonConvert.DeserializeObject<SmartGroupUserAdditionDeletionMessage>(message.Content);

                logger.LogInformation($"Processing add users to smart group for: {messageContent.UserContacts?.Count} users.");

                if (string.IsNullOrWhiteSpace(messageContent.RulesJsonString))
                {
                    // For parallelly collecting exceptions in all threads
                    ConcurrentQueue<Exception> exceptions = new ConcurrentQueue<Exception>();

                    ParallelOptions parallelOptions = new ParallelOptions()
                    {
                        MaxDegreeOfParallelism = ConfigHelper.MaxParallelismForAsync
                    };

                    await Parallel.ForEachAsync(
                    messageContent.UserContacts,
                    parallelOptions,
                    async (userContact, cancellationToken) =>
                    {
                        try
                        {
                            IUser userInstance = dataAccessFactory.GetUserInstance(DbCommandTimeOut);

                            MLXUser user = await userInstance.GetUserBasedOnContactAsync(userContact);
                            if (user != null)
                            {
                                if (!string.IsNullOrWhiteSpace(user.CustomProfileFields))
                                {
                                    smartGroupOperationHelper.UpdateUserToSmartGroups(
                                        user,
                                        messageContent.CreatorId,
                                        DbCommandTimeOut,
                                        messageContent.IsNewAddition);
                                }
                            }
                            else
                            {
                                logger.LogInformation("User not found. This should never happen.");
                            }
                        }
                        catch (Exception ex)
                        {
                            exceptions.Enqueue(ex);
                        }
                    });

                    if (exceptions.Count > 0)
                    {
                        foreach (Exception ex in exceptions)
                        {
                            logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.SmartGroupUserImport));
                        }

                        throw exceptions.First();
                    }
                }
                else
                {
                    smartGroupOperationHelper.UpdateSmartGroupToUsers(
                                        messageContent,
                                        DbCommandTimeOut);
                }

                stopwatch.Stop();
                TimeSpan ts = stopwatch.Elapsed;
                logger.LogInformation($"Processed add users to smart group for: {messageContent.UserContacts?.Count} users. " +
                    $"Time taken: {ts.Hours} hr {ts.Minutes} min {ts.Seconds} sec {ts.Milliseconds} millis.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.SmartGroupUserImport));
                throw;
            }
        }
    }
}
