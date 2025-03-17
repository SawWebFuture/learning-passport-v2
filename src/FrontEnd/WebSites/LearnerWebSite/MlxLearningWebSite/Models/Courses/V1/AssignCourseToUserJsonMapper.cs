// <copyright file="AssignCourseToUserJsonMapper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.Courses.V1
{
    using Microsoft.Learning.Mlx.Models.Users;

    /// <summary>
    /// Contains function to convert user view model to user dto.
    /// </summary>
    public class AssignCourseToUserJsonMapper
    {
        /// <summary>
        /// Reads user identity.
        /// Reads Azure AD B2C identity. It can be a email address or user created identifier.
        /// </summary>
        /// <param name="user">User dto.</param>
        /// <param name="userVm">User view model.</param>
        public void ReadAdb2cId(UserDto user, UserVm userVm)
        {
            user.Adb2cIdentity = new Adb2cIdentity(userVm.Contact);
        }

        /// <summary>
        /// Reads user identity.
        /// Reads email address.
        /// </summary>
        /// <param name="user">User dto.</param>
        /// <param name="userVm">User view model.</param>
        public void ReadAzureAdId(UserDto user, UserVm userVm)
        {
            user.AzureAdIdentity = new AzureAdIdentity(userVm.Contact);
        }

        /// <summary>
        /// Reads user identity.
        /// Reads country code and phone number from user view model and populates user dto.
        /// </summary>
        /// <param name="user">User dto.</param>
        /// <param name="userVm">User view model.</param>
        public void ReadPhoneNumber(UserDto user, UserVm userVm)
        {
            user.PhoneIdentity = new PhoneIdentity(userVm.CountryCode, userVm.Contact);
        }

        /// <summary>
        /// Reads user identity.
        /// Reads user name and password from user view model and populates user dto.
        /// </summary>
        /// <param name="user">User dto.</param>
        /// <param name="userVm">User view model.</param>
        public void ReadUserName(UserDto user, UserVm userVm)
        {
            user.OfflineIdentity = new OfflineIdentity(userVm.UserName);
        }
    }
}
