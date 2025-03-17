// ***********************************************************************
// <copyright file="CommonsHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>For all string helper functions</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Commons.Helpers
{
    using System;
    using System.Net;
    using System.Net.NetworkInformation;
    using Microsoft.Learning.Mlx.Commons.Exception;

    /// <summary>
    /// Common utility methods
    /// </summary>
    public class CommonsHelper
    {
        /// <summary>
        /// Host name for Bing website
        /// </summary>
        private const string BingHostName = "bing.com";

        /// <summary>
        /// Check if it is a valid http or https url
        /// </summary>
        /// <param name="url">Url string</param>
        /// <returns>True if it is a valid http or https url</returns>
        public static bool IsValidUrl(string url)
        {
            try
            {
                return Uri.TryCreate(url, UriKind.Absolute, out Uri uriResult) && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: Enums.ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Checks if there is internet connectivity by pinging a highly available host.
        /// </summary>
        /// <returns>Whether the device has internet connectivity</returns>
        public static bool CheckInternetConnectivity()
        {
            try
            {
                Ping myPing = new Ping();
                byte[] buffer = new byte[32];
                int timeout = 3000;
                PingOptions pingOptions = new PingOptions();
                PingReply reply = myPing.Send(BingHostName, timeout, buffer, pingOptions);
                return reply.Status == IPStatus.Success;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Converts a given Integer (base-10) to a string of any base.
        /// </summary>
        /// <param name="value">Value of the integer</param>
        /// <param name="baseChars">Array containing the base charaters in order. Eg: Base-8 = ['0','1','2','3','4','5','6','7']</param>
        public static string IntegerToCustomBaseString(int value, char[] baseChars)
        {
            // 32 is the worst cast buffer size for base 2 and int.MaxValue
            char[] buffer = new char[32];
            int targetBase = baseChars.Length;
            int lengthPointer = 32;

            do
            {
                buffer[--lengthPointer] = baseChars[value % targetBase];
                value = value / targetBase;
            }
            while (value > 0);

            char[] result = new char[32 - lengthPointer];
            Array.Copy(buffer, lengthPointer, result, 0, 32 - lengthPointer);

            return new string(result);
        }

        /// <summary>
        /// Get Azure Website Base Url.
        /// </summary>
        /// <returns>Azure Website Base Url</returns>
        public static string GetAzureWebsiteBaseUrl()
        {
            return string.Format(
                    "https://{0}.azurewebsites.net",
                    Environment.GetEnvironmentVariable("APPSETTING_WEBSITE_SITE_NAME", EnvironmentVariableTarget.Process));
        }
    }
}
