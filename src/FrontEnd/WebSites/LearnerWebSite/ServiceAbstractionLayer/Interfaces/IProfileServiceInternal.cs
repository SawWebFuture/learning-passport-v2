// ***********************************************************************
// <copyright file="IProfileServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Http;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Models;

    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Interface IProfileServiceInternal
    /// </summary>
    public interface IProfileServiceInternal
    {
        /// <summary>
        /// Updates Profile Picture.
        /// </summary>
        /// <param name="user">The calling user object.</param>
        /// <param name="profileImage">The profile image.</param>
        /// <returns>Response Message</returns>
        string UpdateProfilePicture(MlxUser user, IFormFile profileImage);

        /// <summary>
        /// Get information about the profile fields and corresponding values for user.
        /// </summary>
        /// <param name="callingUser">The calling user.</param>
        /// <param name="profileServiceV2">New profile field service.</param>
        /// <param name="isSuperAdminOrGroupAdmin">A flag for whether the calling user is super admin or group admin</param>
        /// <returns>Profile data</returns>
        Task<ProfileData> GetProfileFieldsValuesUserAsync(MlxUser callingUser, IProfileService profileServiceV2, bool isSuperAdminOrGroupAdmin);

        /// <summary>
        /// Update profile details
        /// </summary>
        /// <param name="callingUser">The calling user.</param>
        /// <param name="updatedProfileFields">Updated profile fields</param>
        /// <param name="profileServiceV2">New profile field service.</param>
        /// <param name="isSuperAdminOrGroupAdmin">A flag for whether the calling user is super admin or group admin</param>
        Task UpdateProfileUserAsync(MlxUser callingUser, JObject updatedProfileFields, IProfileService profileServiceV2, bool isSuperAdminOrGroupAdmin);

        /// <summary>
        /// Get user role
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="userRole">User Roles</param>
        /// <returns>User role</returns>
        UserRole GetUserRole(int userId, string userRole);
    }
}
