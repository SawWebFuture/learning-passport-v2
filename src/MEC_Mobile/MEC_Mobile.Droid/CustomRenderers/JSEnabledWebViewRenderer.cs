// ***********************************************************************
// <copyright file="JSEnabledWebViewRenderer.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.ExportRenderer(typeof(MEC_Mobile.View.ContentViews.JSEnabledWebView), typeof(MEC_Mobile.Droid.CustomRenderers.JSEnabledWebViewRenderer))]
namespace MEC_Mobile.Droid.CustomRenderers
{
    using System;
    using System.ComponentModel;
    using Android.Content;
    using Android.Runtime;
    using Android.Views;
    using MEC_Mobile.Droid.Util;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.View.ContentViews;
    using Xamarin.Forms;
    using Xamarin.Forms.Platform.Android;

    /// <summary>
    /// Defines the <see cref="JSEnabledWebViewRenderer" />
    /// </summary>
    public class JSEnabledWebViewRenderer : ViewRenderer<JSEnabledWebView, Android.Webkit.WebView>
    {
        /// <summary>
        /// Defines the JavaScriptFunction
        /// </summary>
        private const string JavaScriptFunction = "function invokeCSharpAction(data,progress){jsBridge.invokeAction(data,progress);}";

        /// <summary>
        /// Defines the actionScriptFunction
        /// </summary>
        private const string actionScriptFunction = "function invokeCSharpActionUpdate(data,progress){jsBridge.invokeActionUpdate(data,progress);}";

        /// <summary>
        /// Defines the web view
        /// </summary>
        private JSEnabledWebView webview;

        /// <summary>
        /// Defines the android Web view
        /// </summary>
        private Android.Webkit.WebView androidWebview;

        /// <summary>
        /// Defines the VideoProgressDuration
        /// </summary>
        private int VideoProgressDuration = 0;

        /// <summary>
        /// Initializes a new instance of the <see cref="JSEnabledWebViewRenderer"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        public JSEnabledWebViewRenderer(Context context) : base(context)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="JSEnabledWebViewRenderer"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        /// <param name="javaReference">The javaReference<see cref="IntPtr"/></param>
        /// <param name="transfer">The transfer<see cref="JniHandleOwnership"/></param>
        public JSEnabledWebViewRenderer(Context context, IntPtr javaReference, JniHandleOwnership transfer) : base(context)
        {
        }

        /// <summary>
        /// The replayVideoURL
        /// </summary>
        /// <param name="url">The url<see cref="string"/></param>
        /// <param name="lessonCompleteStatus">The lessonCompleteStatus<see cref="bool"/></param>
        /// <param name="typeOfVideo">The typeOfVideo<see cref="string"/></param>
        /// <param name="height">The height<see cref="string"/></param>
        /// <param name="poster">The poster<see cref="string"/></param>
        /// <param name="protectionType">The protectionType<see cref="string"/></param>
        /// <param name="secureToken">The secureToken<see cref="string"/></param>
        public void replayVideoURL(string url, bool lessonCompleteStatus, string typeOfVideo, string height, string poster, string protectionType, string secureToken, bool autoPlay, bool isVerticalVideo, string videoTextTracks)
        {
            Device.BeginInvokeOnMainThread(() =>
               {
                   if (this.Control != null && url != null)
                   {
                       //// update error text first
                       string updateErrorText = string.Format("javascript:updateErrorText({0},{1},{2},{3},{4},{5})", "\"" + AppResource.VideoQuizError + "\"", "\"" + AppResource.Oops + "\"", "\"" + AppResource.VideoLoadingError + "\"", "\"" + AppResource.VideoNetworkError + "\"", "\"" + AppResource.RetryBtnString + "\"", "\"" + AppResource.VideoSkipErrorMessage + "\"");
                       this.Control.LoadUrl(updateErrorText);

                       //// MOBILENOTREADY - QUIZ ENABLED VIDEO
                       if (url.Contains("getrin"))
                       {
                           string functionInvokeStr = string.Format("javascript:showRinBlock()");
                           this.Control.LoadUrl(functionInvokeStr);
                       }
                       else
                       {
                           string token = null;
                           this.getVideoSecureToken();
                           if (!string.IsNullOrEmpty(secureToken))
                           {
                               token = "Bearer=" + secureToken;
                           }

                           this.androidWebview.Settings.MediaPlaybackRequiresUserGesture = false;
                           string functionInvokeStr = string.Format("javascript:replayAMPVideo({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10})", "\"" + url + "\"", "\"" + typeOfVideo + "\"",
                                "\"" + height + "\"", "\"" + poster + "\"", "\"" + protectionType + "\"", "\"" + token + "\"", "\"" + this.VideoProgressDuration + "\"", "\"" + autoPlay + "\"", "\"" + isVerticalVideo + "\"", "\"" + videoTextTracks + "\"", "\"" + lessonCompleteStatus + "\"");

                           this.Control.LoadUrl(functionInvokeStr);
                       }
                   }
               });
        }

        /// <summary>
        /// The updateCourseModuleStatus
        /// </summary>
        /// <param name="progress">The progress<see cref="int"/></param>
        public void updateCourseModuleStatus(int progress, bool autoSelectNextLesson = true)
        {
            if (this.webview != null)
            {
                this.SetVideoDuration(progress);
                this.webview.InvokeOnVideoCompletedAction(autoSelectNextLesson);
            }
        }

        /// <summary>
        /// Sets the duration of the video.
        /// </summary>
        /// <param name="progress">The progress.</param>
        public void SetVideoDuration(int progress)
        {
            if (this.VideoProgressDuration < progress)
            {
                this.VideoProgressDuration = progress;
            }
        }

        /// <summary>
        /// The getVideoSecureToken
        /// </summary>
        public void getVideoSecureToken()
        {
            if (this.webview != null)
            {
                this.webview.InvokeVideoSecureTokenAction();
            }
        }

        protected override void OnElementChanged(ElementChangedEventArgs<JSEnabledWebView> e)
        {
            base.OnElementChanged(e);
            this.VideoProgressDuration = 0;

            if (this.Control == null)
            {
                this.androidWebview = WebViewMgr.GetInstance(this.Context, e.NewElement.Source);
                if (this.androidWebview == null)
                {
                    return;
                }

                this.androidWebview.SetBackgroundColor(Android.Graphics.Color.Black);
                WebViewMgr.SetjavaScriptBridgeRenderer(this);
                if (this.androidWebview.Parent != null)
                {
                    ViewGroup viewGroup = this.androidWebview.Parent as ViewGroup;
                    if (viewGroup != null)
                    {
                        viewGroup.RemoveAllViews();
                    }
                }

                this.SetNativeControl(this.androidWebview);
            }

            if (e != null && e.OldElement != null)
            {
                this.Control.RemoveJavascriptInterface("jsBridge");
                JSEnabledWebView hybridWebView = e.OldElement as JSEnabledWebView;
                if (hybridWebView != null)
                {
                    hybridWebView.Cleanup();
                }

                this.Control.RemoveAllViews();
            }

            if (e != null && e.NewElement != null && e.NewElement.playURL != null)
            {
                this.androidWebview = WebViewMgr.GetInstance(this.Context, e.NewElement.Source);
                if (this.androidWebview == null)
                {
                    return;
                }

                

                if (WebViewMgr.GetCustomWebViewClient() == null)
                {
                    WebViewMgr.SetCustomWebViewClient(new CustomWebViewClient(e.NewElement.playURL, e.NewElement.LessonCompleteStatus,
                        e.NewElement.typeOfVideo, e.NewElement.heightOfVideo, e.NewElement.posterUri,
                        e.NewElement.protectionType, e.NewElement.secureToken, this.VideoProgressDuration, e.NewElement.AutoPlay, e.NewElement.IsVerticalVideo, JavaScriptFunction, actionScriptFunction,e.NewElement.VideoTextTracks));
                }
                else if (e.NewElement != null)
                {
                    this.InjectJS(JavaScriptFunction);
                    this.InjectJS(actionScriptFunction);
                    this.loadURLInvoke(e.NewElement.playURL, e.NewElement.LessonCompleteStatus ,e.NewElement.typeOfVideo,
                        e.NewElement.heightOfVideo, e.NewElement.posterUri,
                        e.NewElement.protectionType, e.NewElement.secureToken, this.VideoProgressDuration,e.NewElement.AutoPlay,e.NewElement.IsVerticalVideo,e.NewElement.VideoTextTracks);
                }

                this.androidWebview.Settings.MediaPlaybackRequiresUserGesture = (e.NewElement.AutoPlay) ?  true: false;
                this.webview = e.NewElement;
                
            }
        }

        /// <summary>
        /// The Dispose
        /// </summary>
        /// <param name="disposing">The disposing<see cref="bool"/></param>
        protected override void Dispose(bool disposing)
        {
            this.disposeCurrentVideo();
            this.RemoveAllViews();
            base.Dispose(disposing);
        }

        /// <summary>
        /// The OnElementPropertyChanged
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="PropertyChangedEventArgs"/></param>
        protected override void OnElementPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName.Equals("secureToken"))
            {
                JSEnabledWebView jSEnabledWebView = (JSEnabledWebView)sender;
                CustomWebViewClient customWebViewClient = WebViewMgr.GetCustomWebViewClient();
                if (customWebViewClient != null)
                {
                    customWebViewClient.SecureToken = jSEnabledWebView.secureToken;
                    customWebViewClient.ProtectionType = jSEnabledWebView.protectionType;
                    customWebViewClient.VideoProgressDuration = this.VideoProgressDuration;
                    this.replayVideoURL(jSEnabledWebView.playURL, jSEnabledWebView.LessonCompleteStatus, jSEnabledWebView.typeOfVideo, jSEnabledWebView.heightOfVideo,
                    jSEnabledWebView.posterUri, jSEnabledWebView.protectionType, jSEnabledWebView.secureToken, jSEnabledWebView.AutoPlay, jSEnabledWebView.IsVerticalVideo, jSEnabledWebView.VideoTextTracks);
                }
                else
                {
                    Android.Webkit.WebView webView = WebViewMgr.GetInstance(this.Context, null);
                    if (webView == null)
                    {
                        return;
                    }

                    WebViewMgr.SetCustomWebViewClient(new CustomWebViewClient(jSEnabledWebView.playURL, jSEnabledWebView.LessonCompleteStatus,
                         jSEnabledWebView.typeOfVideo, jSEnabledWebView.heightOfVideo, jSEnabledWebView.posterUri,
                         jSEnabledWebView.protectionType, jSEnabledWebView.secureToken, this.VideoProgressDuration,jSEnabledWebView.AutoPlay, jSEnabledWebView.IsVerticalVideo, JavaScriptFunction, actionScriptFunction, jSEnabledWebView.VideoTextTracks));
                }
            }
        }

        /// <summary>
        /// The OnDetachedFromWindow
        /// </summary>
        protected override void OnDetachedFromWindow()
        {
            if (this.Element == null)
            {
                return;
            }

            base.OnDetachedFromWindow();
        }

        /// <summary>
        /// The InjectJS
        /// </summary>
        /// <param name="script">The script<see cref="string"/></param>
        private void InjectJS(string script)
        {
            if (this.Control != null)
            {
                this.Control.LoadUrl(string.Format("javascript: {0}", script));
            }
        }

        /// <summary>
        /// The loadURLInvoke
        /// </summary>
        /// <param name="url">The url<see cref="string"/></param>
        /// <param name="lessonCompleteStatus">The lessonCompleteStatus<see cref="bool"/></param>
        /// <param name="typeOfVideo">The typeOfVideo<see cref="string"/></param>
        /// <param name="height">The height<see cref="string"/></param>
        /// <param name="poster">The poster<see cref="string"/></param>
        /// <param name="protectionType">The protectionType<see cref="string"/></param>
        /// <param name="secureToken">The secureToken<see cref="string"/></param>
        /// <param name="videoProgressDuration">The videoProgressDuration<see cref="int"/></param>
        private void loadURLInvoke(string url, bool lessonCompleteStatus, string typeOfVideo, string height, string poster, string protectionType, string secureToken, int videoProgressDuration, bool autoPlay, bool isVerticalVideo, string videoTextTracks)
        {
            if (this.Control != null)
            {
                //// update error text first as per user selected localised language.
                //// Fix for a scenario where user changes the language, but the error text was not getting updated.
                string updateErrorText = string.Format("javascript:updateErrorText({0},{1},{2},{3},{4},{5})", "\"" + AppResource.VideoQuizError + "\"", "\"" + AppResource.Oops + "\"", "\"" + AppResource.VideoLoadingError + "\"", "\"" + AppResource.VideoNetworkError + "\"", "\"" + AppResource.RetryBtnString + "\"", "\"" + AppResource.VideoSkipErrorMessage + "\"");
                this.Control.LoadUrl(updateErrorText);
                
                //// MOBILENOTREADY - QUIZ ENABLED VIDEO
                if (url.Contains("getrin"))
                {
                    string functionInvokeStr = string.Format("javascript:showRinBlock()");
                    this.Control.LoadUrl(functionInvokeStr);
                }
                else
                {
                    //// lessonId = id;
                    string token = null;
                    if (secureToken != null)
                    {
                        token = "Bearer=" + secureToken;
                    }

                    string functionInvokeStr = string.Format("javascript:ampSetPlayerSrc({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10})", "\"" + url + "\"", "\"" + typeOfVideo + "\"",
                        "\"" + height + "\"", "\"" + poster + "\"", "\"" + protectionType + "\"", "\"" + token + "\"", "\"" + videoProgressDuration + "\"", "\"" + autoPlay + "\"", "\"" + isVerticalVideo + "\"", "\"" + videoTextTracks +  "\"", "\"" + lessonCompleteStatus + "\"");
                    this.Control.LoadUrl(functionInvokeStr);
                }
            }
        }

        /// <summary>
        /// The disposeCurrentVideo
        /// </summary>
        private void disposeCurrentVideo()
        {
            if (this.Control != null)
            {
                this.Control.LoadUrl("javascript:Dispose()");
            }
        }

        /// <summary>
        /// The OnElementChanged
        /// </summary>
        /// <param name="e">The e<see cref="ElementChangedEventArgs{JSEnabledWebView}"/></param>
    }
}
