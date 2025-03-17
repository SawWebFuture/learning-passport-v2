// ***********************************************************************
// <copyright file="UserAPIMicrosoftTeams.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.API.Implementations
{
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.SAL.API.Contracts;
    using Microsoft.Learning.Mlx.SAL.Models;

    /// <summary>
    /// Class UserAPIMicrosoftTeams
    /// </summary>
    public class UserAPIMicrosoftTeams : IUserAPI
    {
        /// <summary>
        /// Instance of IDataAccessFactory.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserAPIMicrosoftTeams"/> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        public UserAPIMicrosoftTeams(IDataAccessFactory dataAccessFactory)
        {
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// Get user role
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="userRole">User roles</param>
        /// <returns>User role</returns>
        public UserRole GetUserRole(int userId, string userRole)
        {
            IUserStatus userStatusInstance = dataAccessFactory.GetUserStatusInstance();
            UserStatus userStatus = userStatusInstance.GetUserStatus(userId);

            if (userStatus == null || 
                userStatus.Status != (byte)Mlx.Models.UserStatus.Processed)
            {
                return new UserRole()
                {
                    Processed = Mlx.Models.UserStatus.NotProcessed.ToString(),
                    Role = userRole
                };
            }
            else
            {
                return new UserRole()
                {
                    Processed = Mlx.Models.UserStatus.Processed.ToString(),
                    Role = userRole
                };
            }
        }
    }
}