// ***********************************************************************
// <copyright file="GroupActionTriggerDefault.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Triggers.GroupAction
{
    using System;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Class GroupActionTriggerDefault
    /// </summary>
    public class GroupActionTriggerDefault : IGroupActionPerformedService
    {
        /// <summary>
        /// Trigger instance
        /// </summary>
        private static Lazy<GroupActionTriggerDefault> instance = 
            new Lazy<GroupActionTriggerDefault>(() => new GroupActionTriggerDefault());

        /// <summary>
        /// Prevents a default instance of the <see cref="GroupActionTriggerDefault" /> class from being created.
        /// </summary>
        private GroupActionTriggerDefault()
        {
        }

        /// <summary>
        /// Get instance
        /// </summary>
        /// <returns>Instance of GroupActionTriggerWithoutTeams</returns>
        public static GroupActionTriggerDefault GetInstance()
        {
            return instance.Value;
        }

        /// <summary>
        /// Process tasks to be done when a group action is performed
        /// </summary>
        /// <param name="groupId">Group Id</param>
        /// <returns>Processing Status</returns>
        public ProcessingStatus ProcessGroupActionPerformed(int groupId)
        {
            // No-op
            return ProcessingStatus.Done;
        }
    }
}