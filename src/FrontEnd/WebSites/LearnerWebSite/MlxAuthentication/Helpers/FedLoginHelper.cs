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
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// This is a helper class wraps the functionality of Federation authentication module.
    /// Provides useful methods to perform multi STS operations.
    /// </summary>    
    public class FedLoginHelper
    {
        #region private constants

        /// <summary>
        /// IFrame parameter
        /// </summary>
        private const string IFrameUrlParameter = "amp;iframe";

        /// <summary>
        /// Teams return url
        /// </summary>
        private const string TeamsReturnUrl = "https://{0}/Home/TeamsAuthCallback";

        #endregion

        #region fields declaration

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
        #endregion

        #region Overload Constructor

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

        #endregion

        #region properties declaration    

        /// <summary>
        /// Gets the current user.
        /// </summary>
        /// <value>The current user.</value>
        public FederatedUser CurrentUser
        {
            get
            {
                List<Claim> claims = this.ReadUserClaims();
                if (claims != null)
                {
                    this.federatedUser = this.PrepareFedUser(claims);
                }

                return this.federatedUser;
            }
        }

        #endregion

        #region public static methods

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

        #endregion

        #region private methods

        /// <summary>
        /// This method prepares the federated user object based on the claims
        /// mapped in the configuration file.
        /// </summary>
        /// <param name="claims">The claims.</param>
        /// <returns>Federated User.</returns>
        /// <exception cref="IdentityConfigurationException">PrivatePersonIdentifier cannot be null and it is required element - PrepareFedUser - PrivatePersonIdentifier - 10001</exception>
        public FederatedUser PrepareFedUser(List<Claim> claims)
        {
            switch (identityType)
            {
                case AuthenticationIdentity.AzureAD:
                    return PrepareFedUserForAzureAd(claims);
                case AuthenticationIdentity.Email:
                    return PrepareFedUserForAzureADB2C(claims);
                default:
                    return PrepareFedUserForPhoneAuth(claims);
            }
        }

        /// <summary>
        /// Provides the authentication status of the current thread based on
        /// the http context provided while initializing the class.
        /// </summary>
        /// <returns><c>true</c> if [is user authenticated]; otherwise, <c>false</c>.</returns>
        public bool IsUserAuthenticated()
        {
            return (this.currentHttpContext != null)
                ? this.currentHttpContext.User.Identity.IsAuthenticated
                : false;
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

        /// <summary>
        /// This method prepares the federated user object for AzureAD based on the claims
        /// mapped in the configuration file.
        /// </summary>
        /// <param name="claims">The claims.</param>
        /// <returns>Federated User.</returns>
        /// <exception cref="IdentityConfigurationException">PrivatePersonIdentifier cannot be null and it is required element - PrepareFedUser - PrivatePersonIdentifier - 10001</exception>
        private FederatedUser PrepareFedUserForAzureAd(List<Claim> claims)
        {
            this.federatedUser = new FederatedUser();
            Dictionary<string, string> claimMappings = IdpConstants.AzureADClaimMappings;

            if (claims != null && claims.Count > 0)
            {
                var selectedClaimForUserContactField = string.Empty;

                // Assigning Claim values to respective FederatedUser properties.
                this.federatedUser.UnwrappedClaims = claims;

                SetDefaultClaims();

                this.federatedUser.ObjectID = GetClaimValueIfPresent(IdpConstants.ObjectID, claims, claimMappings);

                if (IsClaimPresent(IdpConstants.PreferredUserName, claims, claimMappings))
                {
                    selectedClaimForUserContactField = IdpConstants.PreferredUserName;
                    this.federatedUser.Email = GetClaimValue(IdpConstants.PreferredUserName, claims, claimMappings);
                }
                else if (IsClaimPresent(IdpConstants.Email, claims, claimMappings))
                {
                    selectedClaimForUserContactField = IdpConstants.Email;
                    this.federatedUser.Email = SanitizeEmailValue(GetClaimValue(IdpConstants.Email, claims, claimMappings));
                }
                else if (IsClaimPresent(IdpConstants.AlternateEmail, claims, claimMappings))
                {
                    selectedClaimForUserContactField = IdpConstants.AlternateEmail;
                    this.federatedUser.Email = SanitizeEmailValue(GetClaimValue(IdpConstants.AlternateEmail, claims, claimMappings));
                }
                else if (IsClaimPresent(IdpConstants.ObjectID, claims, claimMappings))
                {
                    selectedClaimForUserContactField = IdpConstants.ObjectID;
                    this.federatedUser.Email = GetClaimValue(IdpConstants.ObjectID, claims, claimMappings);
                }
                else
                {
                    throw new IdentityConfigurationException(ErrorResource.ContactIdentifierException, IdpConstants.PrepareFedUser, IdpConstants.Email, ErrorResourceCode.ErrorInvalidContactIdentifier);
                }

                // Fetch tenantId from the claim
                if (IsClaimPresent(IdpConstants.TenantIdType, claims, claimMappings))
                {
                    this.federatedUser.TenantId = GetClaimValue(IdpConstants.TenantIdType, claims, claimMappings);
                }
                else if (IsClaimPresent(IdpConstants.TenantId, claims, claimMappings))
                {
                    this.federatedUser.TenantId = GetClaimValue(IdpConstants.TenantId, claims, claimMappings);
                }

                // add verbose logging if enabled
                if (ConfigHelper.VerboseAuthenticationLoggingEnabled)
                {
                    logger.LogInformation($"Contact property set from {selectedClaimForUserContactField} claim");
                }
            }

            return this.federatedUser;
        }

        /// <summary>
        /// This method prepares the federated user object for ADB2C based on the claims
        /// mapped in the configuration file.
        /// </summary>
        /// <param name="claims">The claims.</param>
        /// <returns>Federated User.</returns>
        /// <exception cref="IdentityConfigurationException">PrivatePersonIdentifier cannot be null and it is required element - PrepareFedUser - PrivatePersonIdentifier - 10001</exception>
        private FederatedUser PrepareFedUserForAzureADB2C(List<Claim> claims)
        {
            this.federatedUser = new FederatedUser();
            Dictionary<string, string> claimMappings = IdpConstants.AzureADB2CClaimMappings;
            if (claims != null && claims.Count > 0)
            {
                var selectedClaimForUserContactField = string.Empty;

                // Assigning Claim values to respective FederatedUser properties.
                this.federatedUser.UnwrappedClaims = claims;
                SetDefaultClaims();

                this.federatedUser.ObjectID = GetClaimValueIfPresent(IdpConstants.ObjectID, claims, claimMappings);

                if (ConfigHelper.PhoneAuthenticationIdpEndpoint.Equals(GetClaimValueIfPresent(IdpConstants.IdentityProvider, claims, claimMappings)) && IsClaimPresent(IdpConstants.Name, claims, claimMappings))
                {
                    // PhoneAuth login via ADB2C
                    selectedClaimForUserContactField = IdpConstants.Name;
                    this.federatedUser.Email = GetClaimValue(IdpConstants.Name, claims, claimMappings);
                }
                else if (IsClaimPresent(IdpConstants.UserName, claims, claimMappings))
                {
                    selectedClaimForUserContactField = IdpConstants.UserName;
                    this.federatedUser.Email = GetClaimValue(IdpConstants.UserName, claims, claimMappings);
                }
                else if (IsClaimPresent(IdpConstants.Email, claims, claimMappings))
                {
                    selectedClaimForUserContactField = IdpConstants.Email;
                    this.federatedUser.Email = SanitizeEmailValue(GetClaimValue(IdpConstants.Email, claims, claimMappings));
                }
                else if (IsClaimPresent(IdpConstants.ObjectID, claims, claimMappings))
                {
                    selectedClaimForUserContactField = IdpConstants.ObjectID;
                    this.federatedUser.Email = GetClaimValue(IdpConstants.ObjectID, claims, claimMappings);
                }
                else
                {
                    throw new IdentityConfigurationException(ErrorResource.ContactIdentifierException, IdpConstants.PrepareFedUser, IdpConstants.Email, ErrorResourceCode.ErrorInvalidContactIdentifier);
                }

                // add verbose logging if enabled
                if (ConfigHelper.VerboseAuthenticationLoggingEnabled)
                {
                    logger.LogInformation($"Contact property set from {selectedClaimForUserContactField} claim");
                }
            }

            return this.federatedUser;
        }

        /// <summary>
        /// This method prepares the federated user object for PhoneAuth based on the claims
        /// mapped in the configuration file.
        /// </summary>
        /// <param name="claims">The claims.</param>
        /// <returns>Federated User.</returns>
        /// <exception cref="IdentityConfigurationException">PrivatePersonIdentifier cannot be null and it is required element - PrepareFedUser - PrivatePersonIdentifier - 10001</exception>
        private FederatedUser PrepareFedUserForPhoneAuth(List<Claim> claims)
        {
            this.federatedUser = new FederatedUser();
            Dictionary<string, string> claimMappings = IdpConstants.PhoneAuthClaimMappings;
            if (claims != null && claims.Count > 0)
            {
                var selectedClaimForUserContactField = string.Empty;

                // Assigning Claim values to respective FederatedUser properties.
                this.federatedUser.UnwrappedClaims = claims;
                SetDefaultClaims();

                this.federatedUser.ObjectID = GetClaimValueIfPresent(IdpConstants.ObjectID, claims, claimMappings);

                if (IsClaimPresent(IdpConstants.Email, claims, claimMappings))
                {
                    selectedClaimForUserContactField = IdpConstants.Email;
                    this.federatedUser.Email = GetClaimValue(IdpConstants.Email, claims, claimMappings);
                }
                else
                {
                    throw new IdentityConfigurationException(ErrorResource.ContactIdentifierException, IdpConstants.PrepareFedUser, IdpConstants.Email, ErrorResourceCode.ErrorInvalidContactIdentifier);
                }

                // add verbose logging if enabled
                if (ConfigHelper.VerboseAuthenticationLoggingEnabled)
                {
                   logger.LogInformation($"Contact property set from {selectedClaimForUserContactField} claim");
                }
            }

            return this.federatedUser;
        }

        /// <summary>
        /// Gets the claim value if present.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="claims">The claims.</param>
        /// <param name="claimMappings">The claim mappings.</param>
        /// <returns> Gets the claim value if present else null.</returns>
        private string GetClaimValueIfPresent(string key, List<Claim> claims, Dictionary<string, string> claimMappings)
        {
            return IsClaimPresent(key, claims, claimMappings) ? GetClaimValue(key, claims, claimMappings) : null;
        }

        /// <summary>
        /// Gets the claim value.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="claims">The claims.</param>
        /// <param name="claimMappings">The claim mappings.</param>
        /// <returns>The claim value</returns>
        private string GetClaimValue(string key, List<Claim> claims, Dictionary<string, string> claimMappings) => Convert.ToString(claims.Find(c => c.Type == claimMappings[key]).Value);

        /// <summary>
        /// Determines whether [is claim present] [the specified key].
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="claims">The claims.</param>
        /// <param name="claimMappings">The claim mappings.</param>
        /// <returns>
        ///   <c>true</c> if [is claim present] [the specified key]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsClaimPresent(string key, List<Claim> claims, Dictionary<string, string> claimMappings)
        {
            if (ConfigHelper.VerboseAuthenticationLoggingEnabled)
            {
                logger.LogInformation($"Claim {key} is present in authorization credentials");
            }

            return claimMappings.ContainsKey(key) && !(claims.Find(c => c.Type == claimMappings[key]) == null);
        }

        /// <summary>
        /// Sets the default claims.
        /// </summary>
        private void SetDefaultClaims()
        {
            this.federatedUser.FirstName = string.Empty;
            this.federatedUser.LastName = string.Empty;
            this.federatedUser.ProfileImage = string.Empty;
            this.federatedUser.Country = string.Empty;
            this.federatedUser.AccessToken = string.Empty;
        }

        /// <summary>
        /// Extracts the email value from the email details present in claim value.
        /// </summary>
        /// <returns>Formatted email string.</returns>
        private string SanitizeEmailValue(string claimEmail)
        {
            string[] email = claimEmail.Split('@');
            if (email[0].IndexOf("%", StringComparison.CurrentCulture) != -1)
            {
                return email[0].Replace("%", "@");
            }
            else
            {
                return email[0] + '@' + email[1];
            }
        }
        #endregion
    }
}
