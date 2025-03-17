// ***********************************************************************
// <copyright file="UserAPIDefault.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.API.Implementations
{
    using System;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.SAL.API.Contracts;
    using Microsoft.Learning.Mlx.SAL.Models;

    /// <summary>
    /// Class UserAPIDefault
    /// </summary>
    public class UserAPIDefault : IUserAPI
    {
        /// <summary>
        /// Class instance
        /// </summary>
        private static Lazy<UserAPIDefault> instance =
            new Lazy<UserAPIDefault>(() => { return new UserAPIDefault(); });

        /// <summary>
        /// Prevents a default instance of the <see cref="UserAPIDefault" /> class from being created.
        /// </summary>
        private UserAPIDefault()
        {
        }

        /// <summary>
        /// Get class instance
        /// </summary>
        /// <returns>Instance of UserAPIDefault</returns>
        public static UserAPIDefault GetInstance()
        {
            return instance.Value;
        }

        /// <summary>
        /// Get user role
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="userRole">User roles</param>
        /// <returns>User role</returns>
        public UserRole GetUserRole(int userId, string userRole)
        {
            return new UserRole()
            {
                Processed = Mlx.Models.UserStatus.Processed.ToString(),
                Role = userRole
            };
        }
    }
}