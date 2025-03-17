// ***********************************************************************
// <copyright file="ExtendedWebViewRenderer.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

[assembly: Xamarin.Forms.ExportRenderer(typeof(MEC_Mobile.View.ContentViews.ExtendedWebView), typeof(MEC_Mobile.Droid.CustomRenderers.ExtendedWebViewRenderer))]

namespace MEC_Mobile.Droid.CustomRenderers
{
    using Android.Content;
    using Android.Runtime;
    using MEC_Mobile.View.ContentViews;
    using System;
    using Xamarin.Forms.Platform.Android;

    /// <summary>
    /// Custom WebViewRenderer for displaying Question Content and sizing to fit content
    /// </summary>
    public class ExtendedWebViewRenderer : WebViewRenderer
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ExtendedWebViewRenderer"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        public ExtendedWebViewRenderer(Context context) : base(context)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExtendedWebViewRenderer"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        /// <param name="javaReference">The javaReference<see cref="IntPtr"/></param>
        /// <param name="transfer">The transfer<see cref="JniHandleOwnership"/></param>
        public ExtendedWebViewRenderer(Context context, IntPtr javaReference, JniHandleOwnership transfer) : base(context)
        {
        }

        /// <summary>
        /// Override OnElementChanged to set the ExtendedWebViewClient as the custom WebViewClient for ExtendedWebView Object
        /// </summary>
        /// <param name="e">The ElementChangedEventArgs</param>
        protected override void OnElementChanged(ElementChangedEventArgs<Xamarin.Forms.WebView> e)
        {
            base.OnElementChanged(e);
            Control.SetBackgroundColor(Android.Graphics.Color.Transparent);
            if (e.OldElement == null)
            {
                Control.SetWebViewClient(new ExtendedWebViewClient(e.NewElement as ExtendedWebView, this));
            }
        }

        /// <summary>
        /// Custom Forms WebView Client for auto setting height of WebView
        /// </summary>
        private class ExtendedWebViewClient : FormsWebViewClient
        {
            /// <summary>
            /// Defines the ExtendedWebView instance for the ExtendedWebViewClient
            /// </summary>
            private readonly ExtendedWebView extendedWebView;

            /// <summary>
            /// Initializes a new instance of the <see cref="ExtendedWebViewClient"/> class
            /// </summary>
            /// <param name="webView">The ExtendedWebView instance to which the Client will be bound to</param>
            public ExtendedWebViewClient(ExtendedWebView webView, ExtendedWebViewRenderer webViewRender) : base(webViewRender)
            {
                this.extendedWebView = webView;
            }

            /// <summary>
            /// Called when the WebView finishes loading of the content. Override it to modify the native WebView instance that renders the view
            /// </summary>
            /// <param name="view">Android WebView</param>
            /// <param name="url">The Content to be rendered in the WebView</param>
            public override async void OnPageFinished(Android.Webkit.WebView view, string url)
            {
                try
                {
                    if (this.extendedWebView != null)
                    {
                        // Get height of content using javascript
                        view.Settings.JavaScriptEnabled = true;
                        await System.Threading.Tasks.Task.Delay(100);
                        string result = await this.extendedWebView.EvaluateJavaScriptAsync("(function(){return document.body.scrollHeight;})()");
                        this.extendedWebView.HeightRequest = Convert.ToDouble(result);
                    }

                    base.OnPageFinished(view, url);
                }
                catch (Exception)
                {
                    // To avoid the crash at EvaluateJavaScriptAsync we are ignoring the exception since OnPageFinished hits multipe times where in particular case 
                    // EvaluateJavaScriptAsync throws null reference exception internally when the dom is not completed loaded in the webview once the dom is loaded
                    // proper scrollHeight is returned.
                }
            }

            /// <summary>
            /// ShouldOverrideUrlLoading  is called when we click on the link in the webview.
            /// </summary>
            /// <param name="view"></param>
            /// <param name="request"></param>
            /// <returns></returns>
            public override bool ShouldOverrideUrlLoading(Android.Webkit.WebView view, Android.Webkit.IWebResourceRequest request)
            {
                try
                {
                    // the xamarin 4.6 update has caused crash in the ShouldOverrideUrlLoading in case of invalid url so needs to override ShouldOverrideUrlLoading
                    // to avoid the crash and return true in the catch while ignoring the exception.
                    var isUrlLoading = base.ShouldOverrideUrlLoading(view, request);
                    return isUrlLoading;
                }
                catch (Exception)
                {
                    return true;
                }
            }
        }
    }
}