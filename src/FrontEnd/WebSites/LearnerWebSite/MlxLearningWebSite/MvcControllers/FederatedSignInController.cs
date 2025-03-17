//-------------------------------------------------------------------------------------
// <copyright file="FederatedSignInController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.FrontEnd.Controllers
{
    using System;
    using System.Collections.Generic;
    using Microsoft.AspNetCore.Authentication;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth.ExternalAuthProviders;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.FrontEnd.Security;    
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// A dedicate controller that handles SignIn and SignOut
    /// </summary>
    public class FederatedSignInController : Controller
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<FederatedSignInController> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="FederatedSignInController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="configuration">Configuration instance</param>
        public FederatedSignInController(ILogger<FederatedSignInController> logger, IConfiguration configuration)
        {
            this.logger = logger;
            this.Configuration = configuration;
        }

        /// <summary>
        /// Website configuration
        /// </summary>
        private IConfiguration Configuration { get; set; }

        /// <summary>
        /// Sign in action used by Home controller
        /// </summary>
        /// <returns>Action Result </returns>
        [HttpGet]
        public ActionResult SignIn()
        {
            return PartialView(SignInProvider.SignInProviderList(string.Concat(Request.Scheme, Uri.SchemeDelimiter, Request.Host.Value)));
        }

        /// <summary>
        /// Sign out action used by Home controller
        /// </summary>
        /// <returns> Action Result for SignOut
        /// </returns>
        [HttpGet]
        public ActionResult SignOut()
        {
            try
            {
                if (HttpContext.User.Identity.IsAuthenticated)
                {
                    string redirectUri = string.Concat(HttpContext.Request.Scheme, Uri.SchemeDelimiter, HttpContext.Request.Host.Value);
                    string queryString = HttpContext.Request.QueryString.Value;
                    if (!string.IsNullOrWhiteSpace(queryString))
                    {
                        redirectUri = string.Concat(redirectUri, "/", queryString);
                    }

                    return new SignOutResult(
                        new List<string> { IdpConstants.CookiesAuthenticationScheme, IdpConstants.OpenIdAuthenticationScheme },
                        new AuthenticationProperties() { RedirectUri = redirectUri });
                }

                return BadRequest();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.SignOut));
                return null;
            }
        }

        /// <summary>
        /// Resets the password for local auth.
        /// </summary>
        /// <returns> Action Result for ResetPassword</returns>
        [HttpGet]
        public ActionResult ResetPassword()
        {
            try
            {
                AuthenticationProperties prop = new AuthenticationProperties();
                prop.Items[IdpConstants.Policy] = Configuration[IdpConstants.AzureADB2CPasswordResetPolicyString];
                //// Identifier for password reset
                prop.Items[IdpConstants.ResetPasswordIdentifier] = IdpConstants.ResetPasswordIdentifier;
                return Challenge(prop, new string[] { IdpConstants.OpenIdAuthenticationScheme });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.ResetPassword));
                return null;
            }
        }
    }
}
