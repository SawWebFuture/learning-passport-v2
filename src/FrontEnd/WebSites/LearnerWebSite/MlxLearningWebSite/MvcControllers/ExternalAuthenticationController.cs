// ***********************************************************************
// <copyright file="ExternalAuthenticationController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Security.Claims;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authentication;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Auth.ExternalAuthProviders;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class External Authentication Controller
    /// </summary>
    public class ExternalAuthenticationController : Controller
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<ExternalAuthenticationController> logger;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExternalAuthenticationController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">IDataAccessFactory instance</param>
        public ExternalAuthenticationController(ILogger<ExternalAuthenticationController> logger, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// Login endpoint
        /// </summary>
        /// <param name="language">Language selected by user.</param>
        public IActionResult Login(string language = null)
        {
            AuthenticationProperties prop = new AuthenticationProperties { RedirectUri = "/ExternalAuthentication/Callback" };
            return Challenge(prop, new string[] { IdpConstants.OpenIdAuthenticationScheme });
        }

        /// <summary>
        /// Callback after authentication
        /// </summary>
        public async Task Callback()
        {
            FedLoginHelper loginhelper = new FedLoginHelper(
                logger,
                HttpContext,
                (AuthenticationIdentity)Enum.ToObject(typeof(AuthenticationIdentity), ConfigHelper.IdpSelection));
            List<Claim> userClaims = loginhelper.ReadUserClaims();
            FederatedUser federatedUser = loginhelper.PrepareFedUser(userClaims);

            var claimsIdentity = HttpContext.User.Identity;

            if (claimsIdentity.IsAuthenticated)
            {
                // Find corresponding claim containing the user identifier
                if (!string.IsNullOrWhiteSpace(federatedUser.Email))
                {
                    try
                    {
                        // Check if user exists in the db
                        IUser userDAO = dataAccessFactory.GetUserInstance();

                        // [ToDo] Also check if the user belongs to the same organization as the request
                        MLXUser user = await userDAO.GetAsync(federatedUser.Email);
                        if (user == null)
                        {
                            // Currently a user would already have been created in the MlxAuthorizationModule before reaching here
                            Response.Redirect(Constants.ErrorRedirectUrl);
                            return;
                        }

                        AuthenticationIdentity authenticationIdentity = (AuthenticationIdentity)Enum.ToObject(typeof(AuthenticationIdentity), ConfigHelper.IdpSelection);

                        switch (authenticationIdentity)
                        {
                            case AuthenticationIdentity.Phone:
                            case AuthenticationIdentity.Offline:
                                Response.Redirect(string.Format(
                                    Constants.RedirectUrl,
                                    await HttpContext.GetTokenAsync(IdpConstants.IdTokenKey), 
                                    await HttpContext.GetTokenAsync(IdpConstants.RefreshTokenKey)));
                                break;

                            case AuthenticationIdentity.Email:
                                string redirectUri = Constants.RedirectUrl;
                                if (!string.IsNullOrEmpty(ConfigHelper.AndroidDataScheme))
                                {
                                    redirectUri = string.Concat(ConfigHelper.AndroidDataScheme, ":/", Constants.RedirectUrl);
                                }

                                Response.Redirect(string.Format(
                                    redirectUri,
                                    await HttpContext.GetTokenAsync(IdpConstants.AccessTokenKey),
                                    await HttpContext.GetTokenAsync(IdpConstants.RefreshTokenKey)));
                                break;

                            default:
                                Response.Redirect(string.Format(
                                    Constants.RedirectUrl,
                                    await HttpContext.GetTokenAsync(IdpConstants.AccessTokenKey),
                                    await HttpContext.GetTokenAsync(IdpConstants.RefreshTokenKey)));
                                break;
                        }

                        return;
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, LoggerHelper.PrepareLogMessage(null, null, ScenarioTags.Authentication));
                        Response.Redirect(Constants.ErrorRedirectUrl);
                        return;
                    }
                }
            }

            Response.Redirect(Constants.ErrorRedirectUrl);
            return;
        }

        /// <summary>
        /// Redirect endpoint
        /// </summary>
        public void Redirect()
        {
            return;
        }
    }
}