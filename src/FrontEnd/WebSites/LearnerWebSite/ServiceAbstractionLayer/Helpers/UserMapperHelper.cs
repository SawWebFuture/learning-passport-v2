// ***********************************************************************
// <copyright file="UserMapperHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// All user mapping common functions
    /// </summary>
    public class UserMapperHelper
    { 
        /// <summary>
        /// Gets user view model from the entity.
        /// </summary>
        /// <param name="user">User data entity</param>
        /// <returns>User view model.</returns>
        public static MlxUser GetUserVmFromEntity(MLXUser user)
        {
            return new MlxUser()
            {
                RoleBitmask = user.RoleTypeBitMaskList,
                OrganizationId = user.OrganizationID,
                SignInName = user.SignInName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Id = user.UserID,
                EmailAddress = user.EmailAddress,
                IsActive = user.IsActive,
                AccessToken = user.AccessToken,
                Phone = user.Phone,
                ProfilePicUrl = user.ProfilePicUrl,
                IsComplete = user.IsComplete
            };
        }
    }
}
