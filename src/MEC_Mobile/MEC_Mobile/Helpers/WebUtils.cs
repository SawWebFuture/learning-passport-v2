// ***********************************************************************
// <copyright file="WebUtils.cs" 
//    company="Microsoft Corporation">
//    (c) © 2019 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Defines the <see cref="WebUtils" />
    /// </summary>
    public static class WebUtils
    {
        /// <summary>
        /// The ParseQueryString
        /// </summary>
        /// <param name="url">The url<see cref="string"/></param>
        /// <returns>The <see cref="IDictionary{string, string}"/></returns>
        public static IDictionary<string, string> ParseQueryString(string url)
        {
            Dictionary<string, string> d = new Dictionary<string, string>();

            if (string.IsNullOrWhiteSpace(url) || !url.Contains("#"))
                return d;

            int qsStartIndex = url.IndexOf('#');
            if (url.Length - 1 < qsStartIndex + 1)
                return d;

            string qs = url.Substring(qsStartIndex + 1);

            string[] kvps = qs.Split('&');

            if (kvps == null || !kvps.Any())
                return d;

            foreach (string kvp in kvps)
            {
                string[] pair = kvp.Split(new char[] { '=' }, 2);

                if (pair == null || pair.Length != 2)
                    continue;

                d[pair[0]] = pair[1];
            }

            return d;
        }

        /// <summary>
        /// The CanHandleCallback
        /// </summary>
        /// <param name="expectedUrl">The expectedUrl<see cref="Uri"/></param>
        /// <param name="callbackUrl">The callbackUrl<see cref="Uri"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public static bool CanHandleCallback(Uri expectedUrl, Uri callbackUrl)
        {
            if (!callbackUrl.Scheme.Equals(expectedUrl.Scheme, StringComparison.OrdinalIgnoreCase))
                return false;

            if (!string.IsNullOrEmpty(expectedUrl.Host))
            {
                if (!callbackUrl.Host.Equals(expectedUrl.Host, StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Get login endpoint
        /// </summary>
        /// <returns>Login endpoint</returns>
        public static string GetLoginEndpoint()
        {
            return string.Format(StringConstants.LoginEndpoint, DeploymentConstants.BaseUrl);
        }

        /// <summary>
        /// Get Redirect url
        /// </summary>
        /// <returns>Get the redirect url</returns>
        public static string GetRedirectUrl()
        {
            return string.Format(StringConstants.RedirectUrl, DeploymentConstants.BaseUrl);
        }
    }
}
