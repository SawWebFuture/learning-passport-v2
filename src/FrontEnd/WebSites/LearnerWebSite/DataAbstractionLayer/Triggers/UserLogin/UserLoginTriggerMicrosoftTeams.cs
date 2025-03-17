// ***********************************************************************
// <copyright file="UserLoginTriggerMicrosoftTeams.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Triggers.UserLogin
{
    using System;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class UserLoginTriggerMicrosoftTeams
    /// </summary>
    public class UserLoginTriggerMicrosoftTeams : IUserLoginService
    {
        /// <summary>
        /// Instance of IDataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of QueueServiceProvider.
        /// </summary>
        private readonly QueueServiceProvider queueServiceProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserLoginTriggerMicrosoftTeams"/> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory.</param>
        /// <param name="queueServiceProvider">Instance of QueueServiceProvider.</param>
        public UserLoginTriggerMicrosoftTeams(IDataAccessFactory dataAccessFactory, QueueServiceProvider queueServiceProvider)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.queueServiceProvider = queueServiceProvider;
        }

        /// <summary>
        /// Process tasks to be done when user logs in
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="objectId">Object Id</param>
        /// <param name="tenantId">The tenant Id</param>
        /// <returns>Processing Status</returns>
        public async Task<ProcessingStatus> ProcessUserLoginAsync(int userId, string objectId, string tenantId)
        {
            if (userId <= 0 || string.IsNullOrWhiteSpace(objectId))
            {
                throw new SangamException(ErrorResource.ErrorInvalidUser, ErrorResourceCode.ErrorInvalidUser, HttpStatusCode.NotFound, Severity.Ordinary);
            }

            /*
             * [Possible optimization] Link this function call with the session cookie/token hash/time state/request path etc.
             * to decide if this should be called.
             */

            /*
            * [ToDo] Make insertIfNotExists an atomic operation or exception might occur (rare case)
            */

            IUserStatus userStatus = dataAccessFactory.GetUserStatusInstance();
            DataAccess.Entities.UserStatus user = userStatus.GetUserStatus(userId);

            // Populate tenantId if not present
            if (user != null && !string.IsNullOrWhiteSpace(tenantId) && !tenantId.Equals(user.TenantId))
            {
                await userStatus.UpdateTenantIdAsync(userId, tenantId);
            }

            if (user == null)
            {
                userStatus.InsertUserStatus(userId, Mlx.Models.UserStatus.NotProcessed, tenantId);
                this.InsertUserDataToQueue(userId, objectId, tenantId);
                return ProcessingStatus.Started;
            }
            else
            {
                if (user.Status == (byte)Mlx.Models.UserStatus.Processing)
                {
                    return ProcessingStatus.InProgress;
                }

                /* 
                * Currently, this will be called everytime a person visits /users page.
                */

                if (user.Status == (byte)Mlx.Models.UserStatus.NotProcessed)
                {
                    this.InsertUserDataToQueue(userId, objectId, tenantId);
                    userStatus.UpdateUserStatus(userId, Mlx.Models.UserStatus.Processing);
                    return ProcessingStatus.Started;
                }
            }

            return ProcessingStatus.Done;
        }

        /// <summary>
        /// Processes the user's groups synchronize action.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Processing Status</returns>
        public ProcessingStatus ProcessUserGroupsSyncAction(int userId)
        {
            if (userId <= 0)
            {
                throw new SangamException(ErrorResource.ErrorInvalidUser, ErrorResourceCode.ErrorInvalidUser, HttpStatusCode.NotFound, Severity.Ordinary);
            }

            IUserStatus userStatus = dataAccessFactory.GetUserStatusInstance();
            DataAccess.Entities.UserStatus user = userStatus.GetUserStatus(userId);

            if (user != null)
            {
                if (user.Status == (byte)GroupStatus.Processing)
                {
                    return ProcessingStatus.InProgress;
                }

                IUser userInstance = dataAccessFactory.GetUserInstance();
                this.InsertUserDataToQueue(userId, userInstance.Get(userId).ObjectID, user.TenantId);
                userStatus.UpdateUserStatus(userId, Mlx.Models.UserStatus.Processing);
                return ProcessingStatus.Started;
            }

            return ProcessingStatus.Done;
        }

        /// <summary>
        /// Insert user data to queue
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="objectId">Object Id</param>
        /// <param name="tenantId">The tenant identifier.</param>
        private void InsertUserDataToQueue(int userId, string objectId, string tenantId)
        {
            UserLoginQueueData userLoginQueueData = new UserLoginQueueData()
            {
                UserId = userId,
                ObjectId = objectId,
                TenantId = tenantId
            };

            string data = JsonConvert.SerializeObject(userLoginQueueData);
            IQueue queueService = queueServiceProvider.GetQueueService();

            queueService.InsertIntoQueue(TeamsHelper.GetQueueName(Constants.UserLoginQueueName), data);
        }
    }
}