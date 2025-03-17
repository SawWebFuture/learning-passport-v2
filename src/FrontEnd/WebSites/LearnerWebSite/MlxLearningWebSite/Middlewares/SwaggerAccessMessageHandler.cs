// ***********************************************************************
// <copyright file="SwaggerAccessMessageHandler.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.FrontEnd.Middlewares
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Claims;
    using System.Threading.Tasks;
    using Microsoft.ApplicationInsights.AspNetCore.Extensions;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Net.Http.Headers;

    /// <summary>
    /// Enable authentication for swagger endpoint
    /// </summary>
    public class SwaggerAccessMessageHandler
    {
        private const string RequestVerificationToken = "RequestVerificationToken";

        /// <summary>
        /// Request delegate
        /// </summary>
        private readonly RequestDelegate next;

        /// <summary>
        /// Initializes a new instance of the <see cref="SwaggerAccessMessageHandler"/> class.
        /// </summary>
        /// <param name="next">The request delegate.</param>
        public SwaggerAccessMessageHandler(RequestDelegate next)
        {
            this.next = next;
        }

        /// <summary>
        /// Check if the user is authenticated when calling the swagger endpoint.
        /// If the user is not authenticated, return an Unauthorized result.
        /// else if the user is authenticated, allow the request to proceed further as expected.
        /// </summary>
        /// <param name="httpContext">The HTTP context</param>
        /// <returns>The task object representing the asynchronous operation.</returns>
        public Task InvokeAsync(HttpContext httpContext)
        {
            if (!this.IsSwagger(httpContext.Request))
            {
                try
                {
                    return this.next(httpContext);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                }
            }

            // user not logged in
            if (httpContext.User == null || httpContext.User.Identity == null || !httpContext.User.Identity.IsAuthenticated)
            {
                // Return a 401 response
                httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            }

            if (!this.IsAuthorizedUser(httpContext))
            {
                // Return a 403 response
                httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            }
            
            return next(httpContext);
        }

        /// <summary>
        /// Check if the url is swagger endpoint or not.
        /// </summary>
        /// <param name="request">The HTTP request message to send to the server</param>
        /// <returns>Is swagger endpoint</returns>
        private bool IsSwagger(HttpRequest request)
        {  
            if (request.Headers.ContainsKey(HeaderNames.Referer) && 
                !string.IsNullOrWhiteSpace(request.Headers[HeaderNames.Referer]))
            {
                string referer = request.Headers[HeaderNames.Referer].ToString();
                return referer.Contains("/swagger", StringComparison.OrdinalIgnoreCase);
            }

            return request.GetUri().PathAndQuery.Contains("/swagger", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Check if the user is Authorized to access the swagger endpoint
        /// If the user is logged in and his role belongs to one authorized role, 
        /// then he will be allowed to access the swagger else not.
        /// </summary>
        /// <param name="context">The HTTP context</param>
        /// <returns>Is user authorized to access swagger endpoint</returns>
        private bool IsAuthorizedUser(HttpContext context)
        {
            List<string> authorizedRoles = this.AuthorizedRoles();

            foreach (string role in authorizedRoles)
            {
                if (context.User.IsInRole(role))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Authorized Roles to access the swagger endpoint
        /// </summary>
        /// <returns>List of authorized roles to access the swagger endpoint</returns>
        private List<string> AuthorizedRoles()
        {
            return Roles.AllRoles.Where(r => !r.Equals(Roles.AnonymousAuthenticatedUser) && !r.Equals(Roles.Learner)).ToList();
        }
    }
}