// ***********************************************************************
// <copyright file="Authenticator_Android.cs" 
//    company="Microsoft Corporation">
//    (c) © 2019 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.Dependency(typeof(MEC_Mobile.Droid.Util.Authenticator_Android))]
namespace MEC_Mobile.Droid.Util
{
    using System;
    using System.Threading.Tasks;
    using Android.Support.CustomTabs;
    using MEC_Mobile.Droid.Helpers;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model.ExternalAuthentication;    

    /// <summary>
    /// Defines the <see cref="Authenticator_Android" />
    /// </summary>
    public class Authenticator_Android : IAuthenticator
    {
        /// <summary>
        /// The AuthenticateAsync
        /// </summary>
        /// <param name="initialUri">The initialUri<see cref="Uri"/></param>
        /// <param name="redirectUri">The redirectUri<see cref="Uri"/></param>
        /// <returns>The <see cref="Task{AuthResult}"/></returns>
        public async Task<AuthResult> AuthenticateAsync(Uri initialUri, Uri redirectUri)
        {
            AuthResult result = null;

            try
            {
                result = await WebAuthenticator.NavigateAsync(initialUri, redirectUri, MainActivity.Instance);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;
        }

        /// <summary>
        /// The IsChromeEnabled
        /// </summary>
        /// <returns>The <see cref="bool"/></returns>
        public bool IsChromeEnabled()
        {
            CustomTabsActivityManager customTabsActivityManager = null;
            try
            {
                customTabsActivityManager = new CustomTabsActivityManager(MainActivity.Instance);
            }
            catch (Exception ex)
            {
                AppCenterSDK_Android.Instance.TrackCustomException(ex);
            }

            return customTabsActivityManager == null ? false : customTabsActivityManager.BindService(DroidConstants.ChromePackageName);
        }
    }
}
