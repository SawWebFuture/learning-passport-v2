// ***********************************************************************
// <copyright file="GroupActionTriggerMicrosoftTeams.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Triggers.GroupAction
{
    using System;
    using System.Net;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class GroupActionTriggerMicrosoftTeams
    /// </summary>
    public class GroupActionTriggerMicrosoftTeams : IGroupActionPerformedService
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
        /// Initializes a new instance of the <see cref="GroupActionTriggerMicrosoftTeams"/> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAcessFactory</param>
        /// <param name = "queueServiceProvider"> Instance of QueueServiceProvider.</param>
        public GroupActionTriggerMicrosoftTeams(IDataAccessFactory dataAccessFactory, QueueServiceProvider queueServiceProvider)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.queueServiceProvider = queueServiceProvider;
        }

        /// <summary>
        /// Process tasks to be done when a group action is performed
        /// </summary>
        /// <param name="groupId">Group Id</param>
        /// <returns>Processing Status</returns>
        public Mlx.Models.ProcessingStatus ProcessGroupActionPerformed(int groupId)
        {
            if (groupId <= 0)
            {
                throw new SangamException(ErrorResource.ErrorInvalidGroup, ErrorResourceCode.ErrorInvalidGroup, HttpStatusCode.NotFound, Severity.Ordinary);
            }

            IGroupMapping groupMappingInstance = dataAccessFactory.GetGroupMappingInstance();
            GroupMapping groupMapping = groupMappingInstance.GetGroupMapping(groupId);

            if (groupMapping != null)
            {
                if (groupMapping.Status == (byte)Mlx.Models.GroupStatus.Processing)
                {
                    return Mlx.Models.ProcessingStatus.InProgress;
                }

                GroupActionQueueData groupActionQueueData = new GroupActionQueueData()
                {
                    GroupId = groupMapping.GroupId,
                    ObjectId = groupMapping.ObjectId,
                    TenantId = groupMapping.TenantId
                };

                string data = JsonConvert.SerializeObject(groupActionQueueData);

                IQueue queueService = queueServiceProvider.GetQueueService();

                queueService.InsertIntoQueue(TeamsHelper.GetQueueName(Constants.GroupActionQueueName), data);

                groupMappingInstance.UpdateGroupMappingStatus(groupId, Mlx.Models.GroupStatus.Processing);

                return Mlx.Models.ProcessingStatus.Started;
            }

            return Mlx.Models.ProcessingStatus.Done;
        }
    }
}