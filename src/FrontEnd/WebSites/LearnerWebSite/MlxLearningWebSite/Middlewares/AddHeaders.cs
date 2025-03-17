// ***********************************************************************
// <copyright file="AddHeaders.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.Middlewares
{
    using System;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Http;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.StAL;
    using Microsoft.Net.Http.Headers;

    /// <summary>
    /// Middleware to add headers.
    /// </summary>
    public class AddHeaders
    {
        /// <summary>
        /// Common content security policy header value for all responses
        /// self is needed because of BlobContent API call for HTML referenced files from browser
        /// </summary>
        private static readonly string FrameAncestorsCSPHeader = string.Concat("frame-ancestors ", Commons.Constants.MicrosoftTeamsEndpoint, " 'self' ", Commons.ConfigHelper.AllowedFrameAncestors.TrimStart()).TrimEnd();

        /// <summary>
        /// Common XFrame Options header value for all responses
        /// </summary>
        private static readonly string XFrameOptionsHeader = string.Concat("Allow-from ", Commons.Constants.MicrosoftTeamsEndpoint);

        /// <summary>
        /// Request Delegate
        /// </summary>
        private readonly RequestDelegate next;

        /// <summary>
        /// Initializes a new instance of the <see cref="AddHeaders" /> class.
        /// </summary>
        /// <param name="requestDelegate">The request delegate.</param>
        public AddHeaders(RequestDelegate requestDelegate)
        {
            this.next = requestDelegate;
        }

        /// <summary>
        /// Invokes the specified context.
        /// </summary>
        /// <param name="context">The request context</param>
        public async Task InvokeAsync(HttpContext context)
        {
            if (!Commons.ConfigHelper.SuppressXFrameOptionsHeader)
            {
                context.Response.Headers["X-Frame-Options"] = XFrameOptionsHeader;
            }

            context.Response.Headers["Content-Security-Policy"] = FrameAncestorsCSPHeader;

            // Block pages from loading when they detect reflected XSS attacks (old browsers)
            context.Response.Headers["X-XSS-Protection"] = "1; mode = block";

            // Updating Cache-Control headers to ensure MVC pages and API requests are not cached by browsers and intermediary proxies
            context.Response.Headers["Cache-Control"] = "no-cache, no-store";

            // Adding the "X-Trace-Id" header to the response, with the value of the current request's trace identifier
            context.Response.Headers["X-Trace-Id"] = context.TraceIdentifier;

            // for content key requests, send access-control-allow-origin header with the content endpoint origin
            // [todo] kaustabh: find a better way to do this. Using CORS middleware is the right way but can cause repercussions
            // in other endpoints. hence keeping this here for aug'22 release.
            if (context.Request.Path.StartsWithSegments("/api/v1/ContentKey"))
            {
                var websiteName = CommonsHelper.GetAzureWebsiteBaseUrl();
                var currentContextOrigin = context.Request.Headers[HeaderNames.Origin].ToString();

                string allowedOrigin = !string.IsNullOrWhiteSpace(Commons.ConfigHelper.ContentEndpoint)
                    ? Commons.ConfigHelper.ContentEndpoint.Split("/storage")[0] : string.Empty;

                if (currentContextOrigin.Equals(websiteName))
                {
                    allowedOrigin = currentContextOrigin;
                }

                if (!string.IsNullOrEmpty(allowedOrigin))
                {
                    context.Response.Headers[HeaderNames.AccessControlAllowOrigin] = allowedOrigin;
                }
            }

            if (context.Request.Method == "OPTIONS")
            {
                context.Response.Headers["Access-Control-Allow-Headers"] = "Authorization, Content-Type, Accept";
                context.Response.Headers["Access-Control-Max-Age"] = "1728000";
            }
            else
            {
                await next(context);
            }

            // End of request processing.
            if (context.Response.StatusCode == 302 && this.IsAjaxRequest(context.Request) && !context.Request.Path.StartsWithSegments(Constants.HtmlLessonBlobStorageApiUrl))
            {
                context.Response.StatusCode = 403;
            }
        }

        /// <summary>
        /// Determines whether [is ajax request] [the specified request].
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        ///   <c>true</c> if [is ajax request] [the specified request]; otherwise, <c>false</c>.
        /// </returns>
        /// <exception cref="ArgumentNullException">request</exception>
        private bool IsAjaxRequest(HttpRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            if (request.Headers != null)
            {
                return request.Headers["X-Requested-With"] == "XMLHttpRequest";
            }

            return false;
        }
    }
}