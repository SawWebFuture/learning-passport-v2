// ***********************************************************************
// <copyright file="SignInProvider.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.FrontEnd.Security
{
    using System;
    using System.Collections.Generic;
    using System.Collections.Specialized;

    /// <summary>
    /// Domain data URLS used to set up manual sign in via Windows Live ID and Office 365 IDP
    /// </summary>
    public static class SignInProvider
    {
        /// <summary>
        /// Signs the in provider list.
        /// </summary>
        /// <param name="realm">The realm.</param>
        /// <returns>IDictionary&lt;System.String, System.String&gt;.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Uri", Justification = "justified")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2234:PassSystemUriObjectsInsteadOfStrings", Justification = "justified")]
        public static IDictionary<string, string> SignInProviderList(string realm)
        {
            Dictionary<string, string> providers = new Dictionary<string, string>();
            Uri baseUri = new Uri(realm);

            NameValueCollection queryString = System.Web.HttpUtility.ParseQueryString(baseUri.Query);

            queryString["whr"] = "uri:MicrosoftAccount";
            Uri microsoftAccountUri = new Uri(baseUri, "?" + queryString.ToString());
            providers.Add("Microsoft", microsoftAccountUri.AbsoluteUri);

            queryString["whr"] = "uri:Facebook-340820166028834";
            Uri facebookbUri = new Uri(baseUri, "?" + queryString.ToString());
            providers.Add("Facebook", facebookbUri.AbsoluteUri);

            queryString["whr"] = "uri:Google";
            Uri googleUri = new Uri(baseUri, "?" + queryString.ToString());
            providers.Add("Google", googleUri.AbsoluteUri);

            queryString["whr"] = "uri:Yahoo!";
            Uri yahooUri = new Uri(baseUri, "?" + queryString.ToString());
            providers.Add("Yahoo!", yahooUri.AbsoluteUri);

            return providers;
        }
    }
}