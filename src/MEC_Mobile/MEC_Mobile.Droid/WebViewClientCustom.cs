// ***********************************************************************
// <copyright file="WebViewClientCustom.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid
{
    using System;
    using Android.Webkit;
    using Xamarin.Auth;

    /// <summary>
    /// Defines the <see cref="WebRedirectAuthenticatorSubActivity" />
    /// </summary>
    public partial class WebRedirectAuthenticatorSubActivity : global::Android.Accounts.AccountAuthenticatorActivity
    {
        /// <summary>
        /// Defines the <see cref="Client" />
        /// </summary>
        internal class Client : WebViewClient
        {
            /// <summary>
            /// Defines the activity
            /// </summary>
            internal WebRedirectAuthenticatorSubActivity activity;

            /// <summary>
            /// Initializes a new instance of the <see cref="Client"/> class.
            /// </summary>
            /// <param name="activity">Activity.</param>
            public Client(WebRedirectAuthenticatorSubActivity activity)
            {
                this.activity = activity;
            }

            /// <summary>
            /// On the page started.
            /// </summary>
            /// <param name="view">View.</param>
            /// <param name="url">URL.</param>
            /// <param name="favicon">Favicon.</param>
            public override void OnPageStarted(WebView view, string url, global::Android.Graphics.Bitmap favicon)
            {
                view.Settings.UserAgentString = WebViewConfiguration.Android.UserAgent;

                Uri uri = new Uri(url);
                this.activity.state.Authenticator.OnPageLoading(uri);
                this.activity.BeginProgress(uri.Authority);

                return;
            }

            /// <summary>
            /// On the page finished.
            /// </summary>
            /// <param name="view">View.</param>
            /// <param name="url">URL.</param>
            public override void OnPageFinished(WebView view, string url)
            {
                view.Settings.UserAgentString = WebViewConfiguration.Android.UserAgent;

                Uri uri = new Uri(url);
                this.activity.state.Authenticator.OnPageLoaded(uri);
                this.activity.EndProgress();

                return;
            }
        }
    }
}
