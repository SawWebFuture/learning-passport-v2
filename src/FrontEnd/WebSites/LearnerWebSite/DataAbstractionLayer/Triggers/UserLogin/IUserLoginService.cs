// ***********************************************************************
// <copyright file="IUserLoginService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Triggers.UserLogin
{
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface IUserLoginService
    /// </summary>
    public interface IUserLoginService
    {
        /// <summary>
        /// Process tasks to be done when user logs in
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="objectId">Object Id</param>
        /// <param name="tenantId">The tenant identifier.</param>
        /// <returns>Processing Status</returns>
        Task<ProcessingStatus> ProcessUserLoginAsync(int userId, string objectId, string tenantId);

        /// <summary>
        /// Processes the user's groups synchronize action.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Processing Status</returns>
        ProcessingStatus ProcessUserGroupsSyncAction(int userId);
    }
}