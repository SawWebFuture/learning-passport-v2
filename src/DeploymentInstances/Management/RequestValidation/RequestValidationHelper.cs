// ***********************************************************************
// <copyright file="RequestValidationHelper.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.RequestValidation
{
    using System;
    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// Class RequestValidationHelper
    /// </summary>
    public static class RequestValidationHelper
    {
        /// <summary>
        /// Get token from the headers
        /// </summary>
        /// <param name="headers">Request headers</param>
        /// <returns>Retrieved token</returns>
        public static string GetToken(IHeaderDictionary headers)
        {
            if (headers == null || !headers.Keys.Contains(RequestValidationConstants.AuthorizationHeaderName) || string.IsNullOrWhiteSpace(headers[RequestValidationConstants.AuthorizationHeaderName]))
            {
                return string.Empty;
            }

            string authorizationHeader = headers[RequestValidationConstants.AuthorizationHeaderName];
            string[] authorizationHeaderFragments = authorizationHeader.Trim().Split(' ');
            if (authorizationHeaderFragments.Length != 2 || !authorizationHeaderFragments[0].Equals(RequestValidationConstants.BearerTokenPrefix, StringComparison.InvariantCultureIgnoreCase))
            {
                return string.Empty;
            }

            return authorizationHeaderFragments[1];
        }

        /// <summary>
        /// Get query parameter's value
        /// </summary>
        /// <param name="queryParameters">Query parameters</param>
        /// <param name="parameterName">Parameter name</param>
        /// <returns>Parameter value</returns>
        public static string GetQueryParameter(IQueryCollection queryParameters, string parameterName)
        {
            if (queryParameters == null || queryParameters.Count == 0 || !queryParameters.ContainsKey(parameterName) || string.IsNullOrWhiteSpace(queryParameters[parameterName]))
            {
                return string.Empty;
            }

            return queryParameters[parameterName];
        }
    }
}
