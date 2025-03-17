// *****************************************************************************
// <copyright file="DeviceIdentityValidator.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// *****************************************************************************

namespace Microsoft.Learning.Mlx.SAL.Offline
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Identity;
  
    /// <summary>
    /// Custom Identity validator to verify the username starts with device id prefix on 
    /// offline device.
    /// </summary>
    /// <typeparam name="TUser">User object to validate</typeparam>
    public class DeviceIdentityValidator<TUser> : IUserValidator<TUser>
        where TUser : IdentityUser
    {
        /// <summary>
        /// Instance of OfflineDeviceDetails class.
        /// </summary>
        private readonly OfflineDeviceDetails offlineDeviceDetails;

        /// <summary>
        /// Instantiate <see cref="DeviceIdentityValidator{TUser}"/>
        /// </summary>
        public DeviceIdentityValidator(OfflineDeviceDetails offlineDeviceDetails)
        {
            this.offlineDeviceDetails = offlineDeviceDetails;
        }

        /// <inheritdoc/>
        public async Task<IdentityResult> ValidateAsync(
            UserManager<TUser> manager,
            TUser user)
        {
            string devicePrefix = await offlineDeviceDetails.GetDevicePrefixAsync();
            if (!string.IsNullOrWhiteSpace(devicePrefix))
            {
                string[] usernameParts = user.UserName.Split(Commons.Constants.OfflineUsernameSeparator, 2);

                IdentityError usernameError = new IdentityError
                {
                    Code = "InvalidUsername"
                };

                if (!user.UserName.StartsWith(devicePrefix))
                {
                    usernameError.Description = "Username needs to start with device prefix.";
                    return IdentityResult.Failed(usernameError);
                }

                if (string.IsNullOrWhiteSpace(usernameParts[1]))
                {
                    usernameError.Description = "Username cannot be empty.";
                    return IdentityResult.Failed(usernameError);
                }
            }

            return IdentityResult.Success;
        }
    }
}
