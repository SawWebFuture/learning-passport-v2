// ***********************************************************************
// <copyright file="WebAuthenticator.cs" 
//    company="Microsoft Corporation">
//    (c) © 2019 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid
{
    using System;
    using System.Threading.Tasks;
    using Android.Content;
    using Android.Support.CustomTabs;
    using MEC_Mobile.Droid.Helpers;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model.ExternalAuthentication;

    /// <summary>
    /// Defines the <see cref="WebAuthenticator" />
    /// </summary>
    internal class WebAuthenticator
    {
        /// <summary>
        /// Defines the isWaiting
        /// </summary>
        internal static bool isWaiting = false;

        /// <summary>
        /// Defines the tcsResponse
        /// </summary>
        internal static TaskCompletionSource<AuthResult> tcsResponse = null;

        /// <summary>
        /// Defines the uri
        /// </summary>
        internal static Uri uri = null;

        /// <summary>
        /// Gets the CustomTabsActivityManager
        /// </summary>
        public static CustomTabsActivityManager CustomTabsActivityManager { get; private set; }

        /// <summary>
        /// Gets or sets the ParentActivity
        /// </summary>
        public static global::Android.App.Activity ParentActivity { get; set; }

        /// <summary>
        /// Gets the RedirectUri
        /// </summary>
        public static Uri RedirectUri { get; private set; }

        /// <summary>
        /// The Cancelled
        /// </summary>
        public static void Cancelled()
        {
            tcsResponse?.TrySetCanceled();
        }

        /// <summary>
        /// The Failed
        /// </summary>
        /// <param name="ex">The ex<see cref="Exception"/></param>
        public static void Failed(Exception ex)
        {
            tcsResponse.TrySetException(ex);
        }

        /// <summary>
        /// The Succeeded
        /// </summary>
        /// <param name="response">The response<see cref="AuthResult"/></param>
        public static void Succeeded(AuthResult response)
        {
            tcsResponse?.TrySetResult(response);
        }

        /// <summary>
        /// Gets the ResponseTask
        /// </summary>
        public static Task<AuthResult> ResponseTask => tcsResponse?.Task;

        /// <summary>
        /// The Callback
        /// </summary>
        /// <param name="intent">The intent<see cref="Intent"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public static bool Callback(Intent intent)
        {
            if (!isWaiting)
                return false;

            isWaiting = false;

            try
            {
                string absoluteRedirectUrl = intent.Data.ToString().Replace(DeploymentConstants.AndroidScheme, DeploymentConstants.BaseUrl + "/");
                Uri intentUri = new Uri(absoluteRedirectUrl);

                // Only handle schemes we expect
                if (!WebUtils.CanHandleCallback(RedirectUri, intentUri))
                {
                    Failed(new NullReferenceException(StringConstants.InvalidRedirectUriError));
                    return false;
                }

                Succeeded(AuthResult.FromUri(intentUri));
                return true;
            }
            catch (Exception ex)
            {
                Failed(ex);
                return false;
            }
        }

        /// <summary>
        /// The NavigateAsync
        /// </summary>
        /// <param name="navigateUri">The navigateUri<see cref="Uri"/></param>
        /// <param name="redirectUri">The redirectUri<see cref="Uri"/></param>
        /// <param name="parentActivity">The parentActivity<see cref="global::Android.App.Activity"/></param>
        /// <returns>The <see cref="Task{AuthResult}"/></returns>
        internal static Task<AuthResult> NavigateAsync(Uri navigateUri, Uri redirectUri, global::Android.App.Activity parentActivity)
        {
            isWaiting = true;

            tcsResponse = new TaskCompletionSource<AuthResult>();
            uri = navigateUri;
            ParentActivity = parentActivity;
            RedirectUri = redirectUri;
            CustomTabsActivityManager = new CustomTabsActivityManager(ParentActivity);
            CustomTabsActivityManager.NavigationEvent += CustomTabsActivityManager_NavigationEvent;
            CustomTabsActivityManager.CustomTabsServiceConnected += CustomTabsActivityManager_CustomTabsServiceConnected;

            if (!CustomTabsActivityManager.BindService(DroidConstants.ChromePackageName))
            {
                // Fall back to opening the system browser if necessary
                Intent browserIntent = new Intent(Intent.ActionView, global::Android.Net.Uri.Parse(navigateUri.AbsoluteUri));
                parentActivity.StartActivity(browserIntent);
            }

            return ResponseTask;
        }

        /// <summary>
        /// The CustomTabsActivityManager_CustomTabsServiceConnected
        /// </summary>
        /// <param name="name">The name<see cref="ComponentName"/></param>
        /// <param name="client">The client<see cref="CustomTabsClient"/></param>
        internal static void CustomTabsActivityManager_CustomTabsServiceConnected(ComponentName name, CustomTabsClient client)
        {
            CustomTabsIntent.Builder builder = new CustomTabsIntent.Builder(CustomTabsActivityManager.Session)
                                                  .SetShowTitle(true);

            CustomTabsIntent customTabsIntent = builder.Build();
            customTabsIntent.Intent.AddFlags(ActivityFlags.SingleTop | ActivityFlags.NoHistory | ActivityFlags.NewTask);

            CustomTabsHelper.AddKeepAliveExtra(ParentActivity, customTabsIntent.Intent);

            customTabsIntent.LaunchUrl(ParentActivity, global::Android.Net.Uri.Parse(uri.OriginalString));
        }

        /// <summary>
        /// The CustomTabsActivityManager_NavigationEvent
        /// </summary>
        /// <param name="navigationEvent">The navigationEvent<see cref="int"/></param>
        /// <param name="extras">The extras<see cref="global::Android.OS.Bundle"/></param>
        internal static void CustomTabsActivityManager_NavigationEvent(int navigationEvent, global::Android.OS.Bundle extras)
        {
        }
    }
}
