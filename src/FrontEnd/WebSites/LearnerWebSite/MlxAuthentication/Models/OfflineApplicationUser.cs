// *****************************************************************************
// <copyright file="OfflineApplicationUser.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// *****************************************************************************

namespace Microsoft.Learning.Mlx.Auth.Models
{
    using Microsoft.AspNetCore.Identity;

    /// <summary>
    /// Class that overrides the Identity User provided by Asp.Net core identity.
    /// </summary>
    public class OfflineApplicationUser : IdentityUser
    {
        /// <summary>
        /// Flag that indicates that if the user needs to reset password on the first time login.
        /// </summary>
        public bool PasswordChangeRequired { get; set; }
    }
}
