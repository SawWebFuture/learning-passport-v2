// ***********************************************************************
// <copyright file="RequestHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Auth.Helpers
{
    using System;
    using System.Security.Cryptography;
    using System.Text;
    using System.Web;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Http.Extensions;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Net.Http.Headers;

    /// <summary>
    /// Class RequestHelper
    /// </summary>
    public class RequestHelper
    {
        /// <summary>
        /// Parses url for language.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="url">Url to be parsed.</param>
        /// <param name="parameter"> Name of the query parameter.</param>
        /// <returns>language query parameter value.</returns>
        public static string GetQueryParamFromUrl(ILogger logger, string url, string parameter)
        {
            try
            {
                int index = url.IndexOf('?');
                string query = index >= 0 ? url.Substring(index) : string.Empty;
                string paramValue = !string.IsNullOrWhiteSpace(query) ? HttpUtility.ParseQueryString(query).Get(parameter) : string.Empty;
                if (string.IsNullOrWhiteSpace(paramValue))
                {
                    paramValue = string.Empty;
                }

                return paramValue;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, null);
                return string.Empty;
            }
        }

        /// <summary>
        /// Get request data from request context
        /// </summary>
        /// <param name="request">Request object</param>
        /// <returns>Request data</returns>
        public static RequestData GetRequestData(HttpRequest request)
        {
            byte[] userIdBytes = Encoding.ASCII.GetBytes(request.HttpContext.GetCurrentUser()?.Id.ToString());

            return new RequestData
            {
                Url = request.GetDisplayUrl()?.ToString(),
                HttpMethod = request.Method,
                UrlReferrer = request.Cookies[HeaderNames.Referer],
                UserAgent = request.Cookies[HeaderNames.UserAgent],
                UserIdHash = Encoding.ASCII.GetString(SHA256Managed.Create().ComputeHash(userIdBytes))
            };
        }
    }
}