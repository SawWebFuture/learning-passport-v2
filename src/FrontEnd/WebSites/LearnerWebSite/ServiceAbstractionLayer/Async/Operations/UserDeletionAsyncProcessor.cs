//-------------------------------------------------------------------------------------
// <copyright file="UserDeletionAsyncProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Async.Operations
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// User Deletion Async operation processor.
    /// </summary>
    /// <seealso cref="UserDeletionAsyncProcessor" />
    public class UserDeletionAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<UserDeletionAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserDeletionAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        public UserDeletionAsyncProcessor(ILogger<UserDeletionAsyncProcessor> logger, IDataAccessFactory dataAccessFactory)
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
                UserDeletionMessage messageContent = JsonConvert.DeserializeObject<UserDeletionMessage>(message.Content);
                IUser userDAO = dataAccessFactory.GetUserInstance(DbCommandTimeOut);
                string userIdsStr = string.Join(",", messageContent.UserIds);
                await userDAO.DeleteUsersAsync(messageContent.AdminUserId, userIdsStr, false);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.DeleteUsers));
                throw;
            }
        }
    }
}
