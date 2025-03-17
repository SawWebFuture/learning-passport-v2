//-------------------------------------------------------------------------------------
// <copyright file="LearnerSmartGroupMembershipUpdateAsyncProcessor.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Async operation processor for learner's smart group membership updation based on profile update.
    /// </summary>
    /// <seealso cref="LearnerSmartGroupMembershipUpdateAsyncProcessor" />
    public class LearnerSmartGroupMembershipUpdateAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<LearnerSmartGroupMembershipUpdateAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of SmartGroupOperationHelper to  access data accessors.
        /// </summary>
        private readonly SmartGroupOperationHelper smartGroupOperationHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="LearnerSmartGroupMembershipUpdateAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        /// <param name="smartGroupOperationHelper">Instance of SmartGroupOperationHelper </param>
        public LearnerSmartGroupMembershipUpdateAsyncProcessor(ILogger<LearnerSmartGroupMembershipUpdateAsyncProcessor> logger, IDataAccessFactory dataAccessFactory, SmartGroupOperationHelper smartGroupOperationHelper)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.smartGroupOperationHelper = smartGroupOperationHelper;
        }

        /// <inheritdoc/>
        public override Task ExecuteAsync(AsyncTaskExecutorMessage message)
        {
            try
            {
                LearnerSmartGroupMembershipUpdateMessage messageContent = JsonConvert.DeserializeObject<LearnerSmartGroupMembershipUpdateMessage>(message.Content);
                IUser userInstance = dataAccessFactory.GetUserInstance(DbCommandTimeOut);
                MLXUser user = userInstance.Get(messageContent.UserId);
                if (user != null)
                {
                    //// If there is a diff in custom ProfileFields, enroll the user in relevant rule based groups and associated courses asynchronously.
                    if (messageContent.UpdatedCPFValues.HasValues)
                    {
                        smartGroupOperationHelper.UpdateUserToSmartGroups(user, messageContent.CallerId, DbCommandTimeOut);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.LearnerSmartGroupMembershipUpdate));
                throw;
            }

            return Task.CompletedTask;
        }
    }
}
