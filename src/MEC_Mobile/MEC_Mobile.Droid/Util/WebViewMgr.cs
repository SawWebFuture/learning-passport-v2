// ***********************************************************************
// <copyright file="WebViewMgr.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid.Util
{
    using Android.App;
    using Android.Content;
    using Android.Webkit;
    using MEC_Mobile.Droid.CustomRenderers;

    /// <summary>
    /// Defines the <see cref="WebViewMgr" />
    /// </summary>
    internal class WebViewMgr
    {
        /// <summary>
        /// Defines the webViewInstance
        /// </summary>
        private static WebView webViewInstance;

        /// <summary>
        /// Defines the customWebViewClient
        /// </summary>
        private static CustomWebViewClient customWebViewClient;

        /// <summary>
        /// Defines the javaScriptBridge
        /// </summary>
        private static JavaScriptBridge javaScriptBridge;

        /// <summary>
        /// The createInstance
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        /// <param name="htmlStr">The htmlStr<see cref="string"/></param>
        /// <returns>The <see cref="WebView"/></returns>
        private static WebView CreateInstance(Context context, string htmlStr)
        {
            WebView webView = new WebView(context);
            webView.Settings.JavaScriptEnabled = true;
            webView.Settings.AllowFileAccess = true;
            webView.Settings.AllowContentAccess = true;
            webView.Settings.AllowFileAccessFromFileURLs = true;
            webView.Settings.AllowUniversalAccessFromFileURLs = true;
            // webView.Settings.MediaPlaybackRequiresUserGesture = false;
            webView.SetWebChromeClient(new CustomWebChromeClient(context as Activity, webView));
            javaScriptBridge = new JavaScriptBridge(null);
            webView.AddJavascriptInterface(javaScriptBridge, "jsBridge");
            webView.LoadDataWithBaseURL("file:///android_asset/", htmlStr, "text/html", null, null);
            return webView;
        }

        /// <summary>
        /// The getInstance
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        /// <param name="htmlStr">The htmlStr<see cref="string"/></param>
        /// <returns>The <see cref="WebView"/></returns>
        public static WebView GetInstance(Context context, string htmlStr)
        {
            if (webViewInstance == null && htmlStr != null)
            {
                webViewInstance = CreateInstance(context, htmlStr);
            }
            return webViewInstance;
        }

        /// <summary>
        /// The setCustomWebViewClient
        /// </summary>
        /// <param name="webViewClient">The webViewClient<see cref="CustomWebViewClient"/></param>
        public static void SetCustomWebViewClient(CustomWebViewClient webViewClient)
        {
            if (customWebViewClient == null)
            {
                customWebViewClient = webViewClient;
                webViewInstance.SetWebViewClient(customWebViewClient);
            }
        }

        /// <summary>
        /// The getCustomWebViewClient
        /// </summary>
        /// <returns>The <see cref="CustomWebViewClient"/></returns>
        public static CustomWebViewClient GetCustomWebViewClient()
        {
            return customWebViewClient;
        }

        /// <summary>
        /// The setjavaScriptBridgeRenderer
        /// </summary>
        /// <param name="jSEnabledWebViewRenderer">The jSEnabledWebViewRenderer<see cref="JSEnabledWebViewRenderer"/></param>
        public static void SetjavaScriptBridgeRenderer(JSEnabledWebViewRenderer jSEnabledWebViewRenderer)
        {
            javaScriptBridge.setJsEnabledWebViewRenderer(jSEnabledWebViewRenderer);
        }
    }
}
