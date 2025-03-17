// ***********************************************************************
// <copyright file="CustomWebChromeClient.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid.Util
{
    using Android.App;
    using Android.Content.PM;
    using Android.Views;
    using Android.Webkit;
    using static Android.App.ActionBar;

    /// <summary>
    /// Defines the <see cref="CustomWebChromeClient" />
    /// </summary>
    internal class CustomWebChromeClient : WebChromeClient
    {
        /// <summary>
        /// Defines the activity
        /// </summary>
        internal Activity Activity;

        /// <summary>
        /// Defines the web view
        /// </summary>
        internal WebView Webview;

        /// <summary>
        /// Defines the frameLayoutView
        /// </summary>
        internal Android.Views.View frameLayoutView;

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomWebChromeClient"/> class.
        /// </summary>
        /// <param name="activityArg">The activityArg<see cref="Android.App.Activity"/></param>
        /// <param name="webviewArg">The webviewArg<see cref="WebView"/></param>
        public CustomWebChromeClient(Activity activityArg, WebView webviewArg)
        {
            this.Activity = activityArg;
            this.Webview = webviewArg;
            this.Activity.RequestedOrientation = ScreenOrientation.Unspecified;
        }

        /// <summary>
        /// The OnShowCustomView
        /// </summary>
        /// <param name="view">The view<see cref="Android.Views.View"/></param>
        /// <param name="callback">The callback<see cref="ICustomViewCallback"/></param>
        public override void OnShowCustomView(Android.Views.View view, ICustomViewCallback callback)
        {
            base.OnShowCustomView(view, callback);
            this.frameLayoutView = view;
            this.Activity.AddContentView(view, new ViewGroup.LayoutParams(LayoutParams.MatchParent, LayoutParams.MatchParent));
            this.frameLayoutView.Visibility = ViewStates.Visible;
            global::Xamarin.Forms.Forms.SetTitleBarVisibility(MainActivity.Instance, Xamarin.Forms.AndroidTitleBarVisibility.Never);
        }

        /// <summary>
        /// The OnHideCustomView
        /// </summary>
        public override void OnHideCustomView()
        {
            base.OnHideCustomView();
            this.frameLayoutView.Visibility = ViewStates.Invisible;
            global::Xamarin.Forms.Forms.SetTitleBarVisibility(MainActivity.Instance, Xamarin.Forms.AndroidTitleBarVisibility.Default);
        }
    }
}
