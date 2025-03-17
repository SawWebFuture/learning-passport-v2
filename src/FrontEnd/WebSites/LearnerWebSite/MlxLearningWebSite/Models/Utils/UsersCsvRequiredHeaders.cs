// <copyright file="UsersCsvRequiredHeaders.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Net;

    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Returns list of required headers based on idp type.
    /// </summary>
    public static class UsersCsvRequiredHeaders
    {
        // Current identity provider.
        private static readonly AuthenticationIdentity IdpType = (AuthenticationIdentity)Enum.ToObject(typeof(AuthenticationIdentity), ConfigHelper.IdpSelection);

        // List of required headers in user csv dependent on the identity provider.
        private static readonly List<string> RequiredHeaders = IdpType switch
        {
            AuthenticationIdentity.Email => new List<string> { Constants.Contact },
            AuthenticationIdentity.Phone => new List<string> { Constants.Phone, Constants.Country },
            AuthenticationIdentity.AzureAD => new List<string> { Constants.Email },

            // Offline uses phone number for authentication
            AuthenticationIdentity.Offline => new List<string> { Constants.Username, Constants.Password },

            // TODO Qasim: if IDP is missing we should flag the error at application start up time.
            _ => throw new SangamException(ErrorResource.ErrorIdentityNotConfigured, ErrorResourceCode.ErrorIdentityNotConfigured, HttpStatusCode.PreconditionFailed, Severity.Critical),
        };

        /// <summary>
        /// Returns list of required headers based on idp type.
        /// </summary>
        public static List<string> Get()
        {
            return RequiredHeaders;
        }
    }
}
