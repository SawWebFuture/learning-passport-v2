// ***********************************************************************
// <copyright file="IWebRedirectAuthenicator.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Helpers
{
    using System;
    using Xamarin.Auth;

    /// <summary>
    /// Interface used for Authentication
    /// </summary>
    public interface IWebRedirectAuthenicator
    {
        /// <summary>
        /// Gets the authenticator.
        /// </summary>
        /// <param name="initialUri">The initial URI.</param>
        /// <param name="redirectUri">The redirect URI.</param>
        /// <returns>WebRedirect Authenticator</returns>
        WebRedirectAuthenticator GetAuthenticator(Uri initialUri, Uri redirectUri);
    }
}
