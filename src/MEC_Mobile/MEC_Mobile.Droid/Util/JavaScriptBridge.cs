// ***********************************************************************
// <copyright file="JavaScriptBridge.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid.Util
{
    using System;
    using Android.Webkit;
    using Java.Interop;
    using MEC_Mobile.Droid.CustomRenderers;
    using MEC_Mobile.Helpers;
    using Xamarin.Forms;

    /// <summary>
    /// Defines the <see cref="JavaScriptBridge" />
    /// </summary>
    internal class JavaScriptBridge : Java.Lang.Object
    {
        /// <summary>
        /// Defines the jsEnabledWebViewRenderer
        /// </summary>
        private WeakReference<JSEnabledWebViewRenderer> jsEnabledWebViewRenderer;

        /// <summary>
        /// Initializes a new instance of the <see cref="JavaScriptBridge"/> class.
        /// </summary>
        /// <param name="hybridRenderer">The hybridRenderer<see cref="JSEnabledWebViewRenderer"/></param>
        public JavaScriptBridge(JSEnabledWebViewRenderer hybridRenderer)
        {
        }

        /// <summary>
        /// The setJsEnabledWebViewRenderer
        /// </summary>
        /// <param name="hybridRenderer">The hybridRenderer<see cref="JSEnabledWebViewRenderer"/></param>
        public void setJsEnabledWebViewRenderer(JSEnabledWebViewRenderer hybridRenderer)
        {
            this.jsEnabledWebViewRenderer = new WeakReference<JSEnabledWebViewRenderer>(hybridRenderer);
        }

        /// <summary>
        /// The InvokeAction
        /// </summary>
        /// <param name="data">The data<see cref="string"/></param>
        /// <param name="progress">The progress<see cref="int"/></param>
        [JavascriptInterface]
        [Export("invokeAction")]
        public void InvokeAction(string data, int progress)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(data) && this.jsEnabledWebViewRenderer != null && this.jsEnabledWebViewRenderer.TryGetTarget(out JSEnabledWebViewRenderer webViewRenderer))
                {
                    webViewRenderer.Element.InvokeAction(data);
                    AppCenterAnalyticsService.GetAppCenterInstance().TrackAppEvent("AMP", data, data);
                    if (data.Equals(StringConstants.Replay, StringComparison.InvariantCultureIgnoreCase))
                    {
                        webViewRenderer.replayVideoURL(webViewRenderer.Element.playURL, webViewRenderer.Element.LessonCompleteStatus,
                            webViewRenderer.Element.typeOfVideo,
                            webViewRenderer.Element.heightOfVideo,
                            webViewRenderer.Element.posterUri,
                            webViewRenderer.Element.protectionType,
                            webViewRenderer.Element.secureToken,
                            webViewRenderer.Element.AutoPlay,
                            webViewRenderer.Element.IsVerticalVideo,
                            webViewRenderer.Element.VideoTextTracks);
                    }
                    else if (data.Equals(StringConstants.FullScreen, StringComparison.InvariantCultureIgnoreCase))
                    {
                        MessagingCenter.Send(StringConstants.FullScreen, StringConstants.AllowLandscapePortraitMsg);
                    }
                    else if (data.Equals(StringConstants.ExitFullScreen, StringComparison.InvariantCultureIgnoreCase))
                    {
                        MessagingCenter.Send(StringConstants.ExitFullScreen, StringConstants.AllowLandscapePortraitMsg);
                    }
                    else
                    {
                        webViewRenderer.SetVideoDuration(progress);
                    }
                }
            }
            catch (Exception ex)
            {
                AppCenterSDK_Android.Instance.TrackCustomException(ex);
            }
        }

        /// <summary>
        /// The InvokeActionUpdate
        /// </summary>
        /// <param name="data">The data<see cref="string"/></param>
        /// <param name="progress">The progress<see cref="int"/></param>
        [JavascriptInterface]
        [Export("invokeActionUpdate")]
        public void InvokeActionUpdate(string data, int progress)
        {
            if (this.jsEnabledWebViewRenderer != null && this.jsEnabledWebViewRenderer.TryGetTarget(out JSEnabledWebViewRenderer webViewRenderer))
            {
                webViewRenderer.updateCourseModuleStatus(progress, !data.Equals("update", StringComparison.InvariantCultureIgnoreCase));                
            }
        }
    }
}
