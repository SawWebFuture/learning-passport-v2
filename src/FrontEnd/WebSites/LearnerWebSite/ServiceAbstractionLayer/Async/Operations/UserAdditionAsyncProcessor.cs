//-------------------------------------------------------------------------------------
// <copyright file="UserAdditionAsyncProcessor.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;

    using Newtonsoft.Json;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// User Addition Async operation processor.
    /// </summary>
    /// <seealso cref="UserAdditionAsyncProcessor" />
    public class UserAdditionAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<UserAdditionAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserAdditionAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        public UserAdditionAsyncProcessor(ILogger<UserAdditionAsyncProcessor> logger, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// execute the task defined as per message.
        /// </summary>
        /// <param name="message">Queue message object</param>
        public override Task ExecuteAsync(AsyncTaskExecutorMessage message)
        {
            UserAdditionMessage messageContent = JsonConvert.DeserializeObject<UserAdditionMessage>(message.Content);

            if (messageContent.GroupId.HasValue)
            {
                if (!messageContent.OrganizationId.HasValue)
                {
                    messageContent.OrganizationId = Constants.DefaultOrganizationId;
                }

                try
                {
                    IGroup groupDAO = dataAccessFactory.GetGroupInstance(DbCommandTimeOut);
                    groupDAO.ImportUsersIntoGroup(
                        messageContent.AdminUserId,
                        CommonHelper.GetXMLFromObject(messageContent.UserList),
                        messageContent.GroupId.Value,
                        messageContent.OrganizationId.Value);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.BulkUploadUsersToGroup));
                    throw;
                }
            }
            else
            {
                try
                {
                    IUser userDAO = dataAccessFactory.GetUserInstance(DbCommandTimeOut);
                    userDAO.AddOrUpdateUsers(messageContent.UserList, messageContent.AdminUserId);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.BulkUploadUsers));
                    throw;
                }
            }

            return Task.CompletedTask;
        }
    }
}
