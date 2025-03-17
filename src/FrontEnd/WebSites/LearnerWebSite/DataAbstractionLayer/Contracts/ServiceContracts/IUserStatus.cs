// ***********************************************************************
// <copyright file="IUserStatus.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// Interface for user status related functions
    /// </summary>
    public interface IUserStatus
    {
        /// <summary>
        /// Gets list of users based on user status.
        /// </summary>
        /// <param name="status">The status.</param>
        /// <returns>List of Users</returns>
        Task<List<MLXUser>> GetUsersListAsync(Mlx.Models.UserStatus status);

        /// <summary>
        /// Get user's status
        /// </summary>
        /// <param name="userId">User id</param>
        /// <returns>User status</returns>
        UserStatus GetUserStatus(int userId);

        /// <summary>
        /// Insert new user to user status table
        /// </summary>
        /// <param name="userId">User id</param>
        /// <param name="status">User status</param>
        /// <param name="tenantId">The tenant identifier.</param>
        void InsertUserStatus(int userId, Mlx.Models.UserStatus status, string tenantId);

        /// <summary>
        /// Updates the user status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="status">The status.</param>
        void UpdateUserStatus(int userId, Mlx.Models.UserStatus status);

        /// <summary>
        /// Updates the user status.
        /// </summary>
        /// <param name="fromStatus">From status.</param>
        /// <param name="toStatus">To status.</param>
        void UpdateUserStatus(Mlx.Models.UserStatus fromStatus, Mlx.Models.UserStatus toStatus);

        /// <summary>
        /// Updates the tenant identifier for a user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="tenantId">The tenant identifier.</param>
        Task UpdateTenantIdAsync(int userId, string tenantId);
    }
}
