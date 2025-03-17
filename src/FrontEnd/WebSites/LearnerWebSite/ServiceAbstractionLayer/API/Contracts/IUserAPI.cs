// ***********************************************************************
// <copyright file="IUserAPI.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.API.Contracts
{
    using Microsoft.Learning.Mlx.SAL.Models;

    /// <summary>
    /// Interface IUserAPI
    /// </summary>
    public interface IUserAPI
    {
        /// <summary>
        /// Get user role
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="userRole">User roles</param>
        /// <returns>User role</returns>
        UserRole GetUserRole(int userId, string userRole);
    }
}