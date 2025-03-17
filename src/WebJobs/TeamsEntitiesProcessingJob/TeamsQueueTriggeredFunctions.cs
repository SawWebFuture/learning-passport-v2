// ***********************************************************************
// <copyright file="TeamsQueueTriggeredFunctions.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace TeamsEntitiesProcessingJob
{
    using System.Threading.Tasks;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Triggers.GroupAction;
    using Microsoft.Learning.Mlx.DAL.Triggers.UserLogin;
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// Class Functions
    /// These functions will get triggered/executed when a new message is written 
    /// on an Azure Queue
    /// </summary>
    public class TeamsQueueTriggeredFunctions
    {
        /// <summary>
        /// Instance of TeamsHelper class.
        /// </summary>
        private readonly TeamsHelper teamsHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="TeamsQueueTriggeredFunctions"/> class.
        /// </summary>
        /// <param name="teamsHelper">Instance of TeamsHelper class.</param>
        public TeamsQueueTriggeredFunctions(TeamsHelper teamsHelper)
        {
            this.teamsHelper = teamsHelper;
        }

        /// <summary>
        /// Process messages in User Queue
        /// </summary>
        /// <param name="userLoginQueueData">The user login queue data.</param>
        public Task ProcessUserQueueMessageAsync([QueueTrigger("%" + Constants.UserLoginQueueName + "%")] UserLoginQueueData userLoginQueueData)
        {
            if (userLoginQueueData != null)
            {
                MLXUser user = new MLXUser()
                {
                    UserID = userLoginQueueData.UserId,
                    ObjectID = userLoginQueueData.ObjectId,
                    TenantId = userLoginQueueData.TenantId
                };

                return teamsHelper.SyncTeamsGroupsForAUserAsync(user, true);
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// Process messages in Group Queue
        /// </summary>
        /// <param name="groupActionQueueData">The group action queue data.</param>
        public Task ProcessGroupQueueMessageAsync([QueueTrigger("%" + Constants.GroupActionQueueName + "%")] GroupActionQueueData groupActionQueueData)
        {
            if (groupActionQueueData != null)
            {
                GroupMapping group = new GroupMapping()
                {
                    GroupId = groupActionQueueData.GroupId,
                    ObjectId = groupActionQueueData.ObjectId,
                    TenantId = groupActionQueueData.TenantId
                };

                return teamsHelper.SyncUsersForATeamsGroupAsync(group, true);
            }

            return Task.CompletedTask;
        }
    }
}
