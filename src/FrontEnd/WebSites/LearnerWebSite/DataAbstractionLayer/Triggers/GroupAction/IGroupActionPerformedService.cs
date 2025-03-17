// ***********************************************************************
// <copyright file="IGroupActionPerformedService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Triggers.GroupAction
{
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Class IGroupActionPerformedService
    /// </summary>
    public interface IGroupActionPerformedService
    {
        /// <summary>
        /// Process tasks to be done when a group action is performed
        /// </summary>
        /// <param name="groupId">Group Id</param>
        /// <returns>Processing Status</returns>
        ProcessingStatus ProcessGroupActionPerformed(int groupId);
    }
}