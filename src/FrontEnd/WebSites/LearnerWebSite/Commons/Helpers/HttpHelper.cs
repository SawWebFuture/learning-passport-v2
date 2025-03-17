// <copyright file="HttpHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using System.Net;

namespace Microsoft.Learning.Mlx.Commons.Helpers
{
    /// <summary>
    /// Contains http helper methods.
    /// </summary>
    public static class HttpHelper
    {
        /// <summary>
        /// Check if passed http status code is a success status code.
        /// </summary>
        /// <param name="statusCode">Http status code.</param>
        /// <returns>Return true, if passed http status code is success status code.</returns>
        public static bool IsSuccessfulRequest(HttpStatusCode statusCode)
        {
            var sc = (int)statusCode;

            // Defining success codes to be between 200 - 299
            if (sc >= 200 && sc < 299)
            {
                return true;
            }

            return false;
        }
    }
}
