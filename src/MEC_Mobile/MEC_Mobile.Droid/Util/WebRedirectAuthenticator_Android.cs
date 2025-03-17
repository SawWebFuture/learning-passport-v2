// ***********************************************************************
// <copyright file="WebRedirectAuthenticator_Android.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.Dependency(typeof(MEC_Mobile.Droid.Util.WebRedirectAuthenticator_Android))]
namespace MEC_Mobile.Droid.Util
{
    using System;
    using MEC_Mobile.Helpers;
    using Xamarin.Auth;

    /// <summary>
    /// Dependency Implementation for Webredirect Authenticator
    /// </summary>
    public class WebRedirectAuthenticator_Android : IWebRedirectAuthenicator
    {
        /// <summary>
        /// Defines the webRedirectAuthenticator
        /// </summary>
        internal WebRedirectAuthenticator webRedirectAuthenticator;

        /// <summary>
        /// Gets the authenticator.
        /// </summary>
        /// <param name="initialUrl">The initial URL.</param>
        /// <param name="redirectUri">The redirect URI.</param>
        /// <returns></returns>
        public WebRedirectAuthenticator GetAuthenticator(Uri initialUrl, Uri redirectUri)
        {
            this.webRedirectAuthenticator = new WebRedirectAuthenticatorSub(initialUrl, redirectUri);
            return this.webRedirectAuthenticator;
        }
    }
}
