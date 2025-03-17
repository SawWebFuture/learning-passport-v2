// ***********************************************************************
// <copyright file="SkipAntiForgeryPolicy.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.Security
{
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;
    using Microsoft.Learning.Mlx.Auth.ExternalAuthProviders;

    /// <summary>
    /// Class Skip Anti-forgery Policy, Skip the CSRF token valiation if user is authenticated and using token based authentication.
    /// </summary>
    public class SkipAntiforgeryPolicy : IAntiforgeryPolicy, IAsyncAuthorizationFilter
    {
        /// <summary>
        /// Implements the method OnAuthorizationAsync, skip CSRF token if using token based authentication.
        /// </summary>
        /// <param name="filterContext">AuthorizationContext object</param>
        Task IAsyncAuthorizationFilter.OnAuthorizationAsync(AuthorizationFilterContext filterContext)
        {
            if (filterContext.HttpContext.User.Identity.IsAuthenticated
                && filterContext.HttpContext.User.Identity.AuthenticationType.Equals(IdpConstants.ServiceTokenAuthenticationScheme))
            {
                return Task.CompletedTask;
            }

            filterContext.Result = new ForbidResult();
            return Task.CompletedTask;
        }
    }
}