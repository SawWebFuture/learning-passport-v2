//-------------------------------------------------------------------------------------
// <copyright file="UserContentProgressDeletionAsyncProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Async.Operations
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// User Content Progress Deletion Async operation processor.
    /// </summary>
    /// <seealso cref="UserContentProgressDeletionAsyncProcessor" />
    public class UserContentProgressDeletionAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<UserContentProgressDeletionAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserContentProgressDeletionAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        public UserContentProgressDeletionAsyncProcessor(ILogger<UserContentProgressDeletionAsyncProcessor> logger, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// execute the task defined as per message.
        /// </summary>
        /// <param name="message">Queue message object</param>
        public override async Task ExecuteAsync(AsyncTaskExecutorMessage message)
        {
            try
            {
                UserContentProgressDeletionMessage messageContent = JsonConvert.DeserializeObject<UserContentProgressDeletionMessage>(message.Content);
                IUserProgress userProgress = dataAccessFactory.GetUserContentProgressInstance(DbCommandTimeOut);
                await userProgress.DeleteProgressUserAsync(messageContent.ContentId, messageContent.UserContact, messageContent.IsLearningPath, messageContent.CurrentUserId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.DeleteProgress));
                throw;
            }
        }
    }
}
