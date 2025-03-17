// ***********************************************************************
// <copyright file="PhoneLoginHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Auth.Helpers
{
    using System.Collections.Generic;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Learning.Mlx.Auth.ExternalAuthProviders;
    using Microsoft.Learning.Mlx.Auth.Models;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Class Phone Login Helper
    /// </summary>
    public class PhoneLoginHelper
    {
        /// <summary>
        /// Instance of HTTPRequestHelper
        /// </summary>
        private readonly HTTPRequestHelper httpRequestHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="PhoneLoginHelper" /> class.
        /// </summary>
        /// <param name="httpRequestHelper">HTTP request helper</param>
        public PhoneLoginHelper(HTTPRequestHelper httpRequestHelper)
        {
            this.httpRequestHelper = httpRequestHelper;
        }

        /// <summary>
        /// Create new phone client
        /// </summary>
        /// <param name="configuration">Configuration instance</param>
        /// <returns>Client-Id and Client-Secret pair</returns>
        public async Task<(string, string)> CreateClientAsync(IConfiguration configuration)
        {
            if (string.IsNullOrWhiteSpace(configuration["idp:PhoneBaseEndpoint"])
                || string.IsNullOrWhiteSpace(configuration["WebsiteAddress"]))
            {
                throw new SangamException(ErrorResource.ErrorPhoneClientCreationInvalidParameters, ErrorResourceCode.ErrorPhoneClientCreationInvalidParameters, HttpStatusCode.PreconditionFailed, LoggingConstants.Severity.Significant);
            }

            string url = string.Format(IdpConstants.PhoneClientCreationEndpoint, configuration["idp:PhoneBaseEndpoint"]);

            PhoneClient postBody = new PhoneClient
            {
                ClientName = "MCT",
                ClientRedirectUris = new List<string>() { string.Concat(configuration["WebsiteAddress"], IdpConstants.PhoneCallbackPath) },
                ClientPostLogoutRedirectUris = new List<string>() { string.Concat(configuration["WebsiteAddress"], IdpConstants.PhoneSignoutCallbackPath) }
            };

            string response = await httpRequestHelper.PostRequestAsync(url, "application/json", postBody);

            var jsonObject = JObject.Parse(response);
            return (jsonObject["clientId"].ToString(), jsonObject["clientSecret"].ToString());
        }
    }
}
