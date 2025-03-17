// ***********************************************************************
// <copyright file="RequestValidationConstants.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.RequestValidation
{
    /// <summary>
    /// Class RequestValidationConstants
    /// </summary>
    public static class RequestValidationConstants
    {
        /// <summary>
        /// Authorization header name
        /// </summary>
        public const string AuthorizationHeaderName = "Authorization";

        /// <summary>
        /// Bearer token prefix
        /// </summary>
        public const string BearerTokenPrefix = "Bearer";

        /// <summary>
        /// Bearer token prefix
        /// </summary>
        public const string AuthorizationTokenHeaderValue = "Bearer {0}";

        /// <summary>
        /// Token authority
        /// </summary>
        public const string Authority = "https://login.microsoftonline.com/{0}/v2.0/.well-known/openid-configuration";

        /// <summary>
        /// Token issuer
        /// </summary>
        public const string Issuer = "https://sts.windows.net/{0}/";
    }
}
