// ***********************************************************************
// <copyright file="SingleSignInAuthenticationProvider.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.Security
{
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Federated authentication library that enables Single Sign-In
    /// </summary>
    /// <seealso cref="ISingleSignInAuthentication" />
    public class SingleSignInAuthenticationProvider : ISingleSignInAuthentication
    {
        /// <summary>
        /// A private field of FedLoginHelper in Microsoft Learning MLX Security
        /// </summary>
        private readonly FedLoginHelper loginTask;

        /// <summary>
        /// Initializes a new instance of the <see cref="SingleSignInAuthenticationProvider"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="context">HTTP context.</param>
        /// <param name="identityType">identity type.</param>
        public SingleSignInAuthenticationProvider(ILogger logger, HttpContext context, AuthenticationIdentity identityType)
        {
            this.loginTask = new FedLoginHelper(logger, context, identityType);
        }

        /// <summary>
        /// Gets FederatedUser and Sets Learner entity
        /// </summary>
        /// <returns>Learner details</returns>
        public SAL.Models.User SignedUserClaim()
        {
            SAL.Models.User user = null;

            if (this.loginTask.IsUserAuthenticated())
            {
                user = new SAL.Models.User();
                FederatedUser currentUser = this.loginTask.CurrentUser;
                user.FirstName = currentUser.FirstName;
                user.LastName = currentUser.LastName;
                user.Email = currentUser.Email;
                user.ProfileImage = currentUser.ProfileImage;
                user.AccessToken = currentUser.AccessToken;
                user.IdProviderWhr = currentUser.FedWhrIdp;
                user.ObjectID = currentUser.ObjectID;
                user.TenantId = currentUser.TenantId;
            }

            return user;
        }
    }
}