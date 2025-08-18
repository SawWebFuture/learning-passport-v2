// ***********************************************************************
// <copyright file="FedLoginHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Auth.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Claims;
    using System.Web;
    using Microsoft.AspNetCore.Authentication;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth.ExternalAuthProviders;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// This is a helper class wraps the functionality of Federation authentication module.
    /// Provides useful methods to perform multi STS operations.
    /// </summary>    
    public class FedLoginHelper
    {
        /// <summary>
        /// IFrame parameter
        /// </summary>
        private const string IFrameUrlParameter = "amp;iframe";

        /// <summary>
        /// Teams return url
        /// </summary>
        private const string TeamsReturnUrl = "https://{0}/Home/TeamsAuthCallback";

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// The federated user
        /// </summary>
        private FederatedUser federatedUser = null;

        /// <summary>
        /// The current HTTP context
        /// </summary>
        private HttpContext currentHttpContext;

        /// <summary>
        /// Identity type
        /// </summary>
        private AuthenticationIdentity identityType;

        /// <summary>
        /// Initializes a new instance of the <see cref="FedLoginHelper"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="httpContext">The HTTP context.</param>
        /// <param name="identityType">Identity Type</param>
        public FedLoginHelper(ILogger logger, HttpContext httpContext, AuthenticationIdentity identityType)
        {
            this.logger = logger;
            this.currentHttpContext = httpContext;
            this.identityType = identityType;
        }

        /// <summary>
        /// Populate language code from url in redirect url.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="request">HTTP request</param>
        /// <param name="redirectUrl">redirect Url</param>
        /// <param name="queryParamNames">List of the query parameter key names</param>
        /// <returns>Redirect Url</returns>
        public static string PopulateQueryParamsFromUrlWithHash(ILogger logger, HttpRequest request, string redirectUrl, List<string> queryParamNames)
        {
            string result = redirectUrl;
            foreach (string queryParamName in queryParamNames)
            {
                string queryParamDelimeter = Constants.QueryParamDelimeter;
                if (!string.IsNullOrWhiteSpace(redirectUrl) && string.IsNullOrWhiteSpace(RequestHelper.GetQueryParamFromUrl(logger, redirectUrl, queryParamName)) && request.Query.ContainsKey(queryParamName))
                {
                    string queryParamValue = request.Query[queryParamName];
                    if (result.IndexOf("#") == -1 && result.IndexOf("?") == -1)
                    {
                        queryParamDelimeter = "#/?";
                    }
                    else if (result.IndexOf("?") == -1)
                    {
                        queryParamDelimeter = "?";
                    }

                    result = string.Join(string.Empty, new string[] { result, queryParamDelimeter, queryParamName, "=", queryParamValue });
                }
            }

            return result;
        }

        /// <summary>
        /// Populate query parameter value in redirect url.
        /// </summary>
        /// <returns>Redirect Url</returns>
        public static string PopulateQueryParameterForRedirection(HttpRequest request, string queryParamaterName)
        {
            return string.Concat("/", !string.IsNullOrEmpty(request.Query[queryParamaterName]) ? HttpUtility.UrlDecode(request.Query[queryParamaterName]) : string.Empty);
        }

        /// <summary>
        /// Process truncated url and pass language, source and navbar parameter to redirect URL 
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="redirectUrl">Redirect Url.</param>
        /// <param name="request">HTTP Request.</param>
        /// <returns>Redirect Url</returns>
        public static string ProcessQueryParamsFromTruncatedUrl(ILogger logger, string redirectUrl, HttpRequest request)
        {
            return PopulateQueryParamsFromUrlWithHash(logger, request, redirectUrl, new List<string> { Constants.Language, Constants.NavbarParam, Constants.SourceParam });
        }

        /// <summary>
        /// Authenticates the specified IDP WHR.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="httpContext">The HTTP context.</param>
        /// <exception cref="ArgumentNullException">HttpContext parameter cannot be null</exception>
        public static AuthenticationProperties GetAuthenticationProperties(ILogger logger, HttpContext httpContext)
        {
            // if httpContext is null then throw argument null exception.
            if (httpContext == null)
            {
                throw new ArgumentNullException("HttpContext parameter cannot be null");
            }

            AuthenticationProperties prop;
            if (CheckIfTeamsIframe(httpContext.Request))
            {
                prop = new AuthenticationProperties { IsPersistent = true, RedirectUri = GetReturnUrlForTeams(httpContext.Request) };
            }
            else
            {
                prop = new AuthenticationProperties { IsPersistent = true, RedirectUri = PopulateQueryParameterForRedirection(httpContext.Request, IdpConstants.TruncatedURLForRedirection) };
            }

            prop.RedirectUri = ProcessQueryParamsFromTruncatedUrl(logger, prop.RedirectUri, httpContext.Request);

            return prop;
        }

        /// <summary>
        /// This method reads the claims from federation module and returns
        /// to the calling method.
        /// </summary>
        /// <returns>List of Claims</returns>
        public List<Claim> ReadUserClaims()
        {
            List<Claim> userClaims = null;

            if (this.currentHttpContext != null)
            {
                if (this.currentHttpContext.User != null)
                {
                    // Read and assign User Principal from Context.User to ClaimsPrincipal
                    if (this.currentHttpContext.User is ClaimsPrincipal claimsPrincipal && claimsPrincipal.Identity != null)
                    {
                        // Read and assing User Identity to ClaimsIdentity
                        ClaimsIdentity identity = claimsPrincipal.Identity
                            as ClaimsIdentity;

                        userClaims = identity.Claims.ToList();
                    }
                }
            }

            return userClaims;
        }

        /// <summary>
        /// Get return url for teams deployment
        /// </summary>
        /// <param name="request">input request</param>
        /// <returns>Redirect URL for teams authentication</returns>
        private static string GetReturnUrlForTeams(HttpRequest request)
        {
            return string.Format(TeamsReturnUrl, request.Host);
        }

        /// <summary>
        /// Check if request came from iframe
        /// </summary>
        /// <param name="request">Input request</param>
        /// <returns>Boolean value about whether this request came from an iframe</returns>
        private static bool CheckIfTeamsIframe(HttpRequest request)
        {
            if (!ConfigHelper.DeploymentType.Equals(DeploymentType.MicrosoftTeams))
            {
                return false;
            }

            try
            {
                string referrer = request.Query[IFrameUrlParameter].ToString();
                if (referrer.ToLowerInvariant().Equals("true", StringComparison.InvariantCultureIgnoreCase))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
