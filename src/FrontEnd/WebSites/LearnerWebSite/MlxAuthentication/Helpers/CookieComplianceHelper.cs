// ***********************************************************************
// <copyright file="CookieComplianceHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Auth.Helpers
{
    using System;
    using System.Linq;
    using Microsoft.AspNetCore.Http;
    // using Microsoft.CookieCompliance.IPAddressResolver;
    // using Microsoft.CookieCompliance.NetStd.IP2Geo;
    using Microsoft.Learning.Mlx.Commons;

    /// <summary>
    /// This helper class determines the user region from IP. Then it creates a cookie compliance model which can be consumed by UI to display the cookie banner accordingly.
    /// </summary>
    public class CookieComplianceHelper
    {
        /// <summary>
        /// Gets the country code.
        /// </summary>
        /// <param name="httpRequest">The current HTTP Request.</param>
        /// <returns>The country code.</returns>
        public static string GetCountryCode(HttpRequest httpRequest)
        {
            try
            {
                return ConfigHelper.DefaultCountry.Default;
                //// If default country is populated in app settings, read it directly from there instead of resolving te IP Address
                /* if (ConfigHelper.DefaultCountry.UseDefault)
                   {
                       return ConfigHelper.DefaultCountry.Default;
                   }

                   string requestHost = string.Concat(httpRequest.Scheme, Uri.SchemeDelimiter, httpRequest.Host.Value);
                   string internetProtocolAddress = GetClientIpAddress(httpRequest);
                   IPAddressResolver ipAddressResolver = IPAddressResolverFactory.Create(requestHost);

                   // IPv6 with port number
                   if (internetProtocolAddress.Contains("]") && (internetProtocolAddress.IndexOf("]") < internetProtocolAddress.Length - 1))
                   {
                       internetProtocolAddress = internetProtocolAddress.Substring(0, internetProtocolAddress.IndexOf("]") + 1);
                   }
                   else if (internetProtocolAddress.Contains(".") && internetProtocolAddress.Contains(":"))
                   {
                       internetProtocolAddress = internetProtocolAddress.Substring(0, internetProtocolAddress.IndexOf(":"));
                   }

                   return ipAddressResolver.GetCountryCode(internetProtocolAddress); */
            }
            catch (Exception)
            {
                return ConfigHelper.DefaultCountry.Default;
            }
        }

        /// <summary>
        /// Gets the IP address of the remote client that originated the request.
        /// </summary>
        /// <param name="httpRequest">The current HTTP Request.</param>
        /// <returns>The IP address of the remote client.</returns>
        private static string GetClientIpAddress(HttpRequest httpRequest)
        {
            // Check for backend headers added by AFD first.
            string internetProtocolAddress = httpRequest.Headers["X-Azure-SocketIP"];
            if (string.IsNullOrWhiteSpace(internetProtocolAddress))
            {
                internetProtocolAddress = httpRequest.Headers["X-Azure-ClientIP"];
                if (string.IsNullOrWhiteSpace(internetProtocolAddress))
                {
                    internetProtocolAddress = httpRequest.Headers["X-Forwarded-For"];
                    if (string.IsNullOrWhiteSpace(internetProtocolAddress))
                    {
                        // Use default Remote Ip Address value provided by .NET
                        internetProtocolAddress = httpRequest.HttpContext.Connection.RemoteIpAddress?.ToString();
                    }
                    else
                    {
                        // Gets the first IP address (that represents the originating remote client) from the XFF header.
                        internetProtocolAddress = internetProtocolAddress.Split(new char[] { ',' }).FirstOrDefault();
                    }
                }
            }

            return internetProtocolAddress ?? string.Empty;
        }
    }
}