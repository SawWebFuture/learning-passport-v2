// ***********************************************************************
// <copyright file="WebRedirectAuthenticatorSub.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid.Util
{
    using System;
    using MEC_Mobile.Helpers;
    using Xamarin.Auth;
    using AuthenticateUIType = Android.Content.Intent;
    using UIContext = Android.Content.Context;

    /// <summary>
    /// An authenticator that displays a web page.
    /// </summary>
    public class WebRedirectAuthenticatorSub : WebRedirectAuthenticator
    {
        /// <summary>
        /// Defines the webRedirectAuthenticator
        /// </summary>
        internal WebRedirectAuthenticator webRedirectAuthenticator;

        /// <summary>
        /// Initializes a new instance of the <see cref="WebRedirectAuthenticatorSub"/> class.
        /// </summary>
        /// <param name="initialUrl">The initialUrl<see cref="Uri"/></param>
        /// <param name="redirectUrl">The redirectUrl<see cref="Uri"/></param>
        public WebRedirectAuthenticatorSub(Uri initialUrl, Uri redirectUrl) : base(initialUrl, redirectUrl)
        {
            this.webRedirectAuthenticator = this;
        }

        /// <summary>
        /// Gets the platform  UI (Android - WebView).
        /// </summary>
        /// <param name="context">The context<see cref="UIContext"/></param>
        /// <returns>The <see cref="AuthenticateUIType"/></returns>
        public new AuthenticateUIType AuthenticationUIPlatformSpecificEmbeddedBrowser(UIContext context)
        {
            // Embedded Browser - Deprecated
            AuthenticateUIType ui = new AuthenticateUIType(context, typeof(WebRedirectAuthenticatorSubActivity));
            try
            {
                ui.PutExtra(StringConstants.ClearCookies, this.ClearCookiesBeforeLogin);
                WebRedirectAuthenticatorSubActivity.State state = new WebRedirectAuthenticatorSubActivity.State
                {
                    Authenticator = this,
                };
                ui.PutExtra(StringConstants.StateKey, WebRedirectAuthenticatorSubActivity.StateRepo.Add(state));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }

            return ui;
        }
    }
}
