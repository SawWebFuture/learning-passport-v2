// ***********************************************************************
// <copyright file="GroupActionTriggerServiceProvider.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Triggers.GroupAction
{
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Class GroupActionTriggerServiceProvider
    /// </summary>
    public class GroupActionTriggerServiceProvider
    {
        /// <summary>
        /// Instance of GroupActionTriggerMicrosoftTeams.
        /// </summary>
        private readonly GroupActionTriggerMicrosoftTeams teamsActionTrigger;

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupActionTriggerServiceProvider"/> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory.</param>
        /// <param name="queueServiceProvider">Instance of QueueServiceProvider.</param>
        public GroupActionTriggerServiceProvider(IDataAccessFactory dataAccessFactory, QueueServiceProvider queueServiceProvider)
        {
            teamsActionTrigger = new GroupActionTriggerMicrosoftTeams(dataAccessFactory, queueServiceProvider);
        }

        /// <summary>
        /// Get group action trigger
        /// </summary>
        /// <param name="deploymentType">Deployment type</param>
        /// <returns>Group action trigger instance</returns>
        public IGroupActionPerformedService GetGroupActionTriggerService(DeploymentType deploymentType = DeploymentType.Default)
        {
            if (deploymentType == DeploymentType.MicrosoftTeams)
            {
                return teamsActionTrigger;
            }

            return GroupActionTriggerDefault.GetInstance();
        }
    }
}