// ***********************************************************************
// <copyright file="OAuthLoginPresenter.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid.Util
{
    using System;
    using Xamarin.Auth;

    /// <summary>
    /// Defines the <see cref="OAuthLoginPresenter" />
    /// </summary>
    public class OAuthLoginPresenter
    {
        /// <summary>
        /// The Login
        /// </summary>
        /// <param name="authenticator">The authenticator<see cref="Authenticator"/></param>
        public void Login(Authenticator authenticator)
        {
            MainActivity currentActivity = MainActivity.Instance;

            try
            {
                WebRedirectAuthenticatorSub webAuthenticator = (WebRedirectAuthenticatorSub)authenticator;
                currentActivity.StartActivity(webAuthenticator.AuthenticationUIPlatformSpecificEmbeddedBrowser(currentActivity));
            }
            catch (InvalidCastException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                currentActivity.StartActivity(authenticator.GetUI(currentActivity));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }
    }
}
