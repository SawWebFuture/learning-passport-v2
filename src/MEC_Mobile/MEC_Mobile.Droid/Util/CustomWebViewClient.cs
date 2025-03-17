// ***********************************************************************
// <copyright file="CustomWebViewClient.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid.Util
{
    using Android.Webkit;
    using MEC_Mobile.LocResources;

    /// <summary>
    /// Defines the <see cref="CustomWebViewClient" />
    /// </summary>
    internal class CustomWebViewClient : WebViewClient
    {
        /// <summary>
        /// Defines the playUrl
        /// </summary>
        internal string playUrl;

        /// <summary>
        /// Defines the lesson completion status
        /// </summary>
        internal bool lessonCompleteStatus;

        /// <summary>
        /// Defines the type
        /// </summary>
        internal string type;

        /// <summary>
        /// Defines the height
        /// </summary>
        internal string height;

        /// <summary>
        /// Defines the poster
        /// </summary>
        internal string poster;

        /// <summary>
        /// Defines the protectionType
        /// </summary>
        internal string protectionType;

        /// <summary>
        /// Defines the token
        /// </summary>
        internal string token;

        /// <summary>
        /// Defines the injectJS
        /// </summary>
        internal string injectJS;

        /// <summary>
        /// Defines the actionJS
        /// </summary>
        internal string actionJS;

        /// <summary>
        /// Defines the progress
        /// </summary>
        internal int progress;

        /// <summary>
        /// The automatic play
        /// </summary>
        internal bool autoPlay;

        /// <summary>
        /// The automatic isVerticalVideo
        /// </summary>
        internal bool isVerticalVideo;

        /// <summary>
        /// Defines the videoTextTracks
        /// </summary>
        internal string videoTextTracks;

        /// <summary>
        /// Gets or sets the ProtectionType
        /// </summary>
        public string ProtectionType
        {
            get => this.protectionType;
            set => this.protectionType = value;
        }

        /// <summary>
        /// Gets or sets the SecureToken
        /// </summary>
        public string SecureToken
        {
            get => this.token;
            set => this.token = value;
        }

        /// <summary>
        /// Gets or sets the VideoProgressDuration
        /// </summary>
        public int VideoProgressDuration
        {
            get => this.progress;
            set => this.progress = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomWebViewClient"/> class.
        /// </summary>
        /// <param name="url">The url<see cref="string"/></param>
        /// <param name="lessonCompleteStatus">The lessonCompleteStatus<see cref="bool"/></param>
        /// <param name="type">The type<see cref="string"/></param>
        /// <param name="height">The height<see cref="string"/></param>
        /// <param name="poster">The poster<see cref="string"/></param>
        /// <param name="permissionType">The permissionType<see cref="string"/></param>
        /// <param name="token">The token<see cref="string"/></param>
        /// <param name="VideoProgressDuration">The VideoProgressDuration<see cref="int"/></param>
        /// <param name="injectJS">The injectJS<see cref="string"/></param>
        /// <param name="actionJS">The actionJS<see cref="string"/></param>
        public CustomWebViewClient(string url, bool lessonCompleteStatus, string type, string height, string poster, string permissionType, string token, int VideoProgressDuration,
           bool autoPlay, bool isVerticalVideo, string injectJS, string actionJS, string videoTextTracks)
        {
            this.playUrl = url;
            this.type = type;
            this.height = height;
            this.poster = poster;
            this.protectionType = permissionType;
            this.token = token;
            this.autoPlay = autoPlay;
            this.isVerticalVideo = isVerticalVideo;
            this.progress = VideoProgressDuration;
            this.injectJS = injectJS;
            this.actionJS = actionJS;
            this.videoTextTracks = videoTextTracks;
            this.lessonCompleteStatus = lessonCompleteStatus;
        }

        /// <summary>
        /// The OnPageStarted
        /// </summary>
        /// <param name="view">The view<see cref="Android.Webkit.WebView"/></param>
        /// <param name="url">The url<see cref="string"/></param>
        /// <param name="icon">The icon<see cref="Android.Graphics.Bitmap"/></param>
        public override void OnPageStarted(Android.Webkit.WebView view,
            string url, Android.Graphics.Bitmap icon)
        {
            base.OnPageStarted(view, url, icon);
        }

        /// <summary>
        /// The OnPageFinished
        /// </summary>
        /// <param name="view">The view<see cref="Android.Webkit.WebView"/></param>
        /// <param name="url">The url<see cref="string"/></param>
        public override void OnPageFinished(Android.Webkit.WebView view, string url)
        {
            base.OnPageFinished(view, url);
            if (view != null)
            {

                view.LoadUrl(string.Format("javascript: {0}", this.injectJS));
                view.LoadUrl(string.Format("javascript: {0}", this.actionJS));

                // MOBILENOTREADY - QUIZ ENABLED VIDEO
                if (this.playUrl != null)
                {
                    // update error text first
                    string updateErrorText = string.Format("javascript:updateErrorText({0},{1},{2},{3},{4},{5})", "\"" + AppResource.VideoQuizError + "\"", "\"" + AppResource.Oops + "\"", "\"" + AppResource.VideoLoadingError + "\"", "\"" + AppResource.VideoNetworkError + "\"", "\"" + AppResource.RetryBtnString + "\"", "\"" + AppResource.VideoSkipErrorMessage + "\"");
                    view.LoadUrl(updateErrorText);

                    if (this.playUrl.Contains("getrin"))
                    {
                        string functionInvokeStr = string.Format("javascript:showRinBlock()");
                        view.LoadUrl(functionInvokeStr);
                    }
                    else
                    {
                        string secureToken = null;
                        if (this.token != null)
                        {
                            secureToken = "Bearer=" + this.token;
                        }

                        string functionInvokeStr = string.Format("javascript:ampSetPlayerSrc({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10})", "\"" +
                        this.playUrl + "\"", "\"" + this.type + "\"", "\"" + this.height + "\"", "\"" + this.poster + "\"",
                        "\"" + this.protectionType + "\"", "\"" + secureToken + "\"", "\"" + this.progress + "\"", "\"" + this.autoPlay + "\"", "\"" + this.isVerticalVideo + "\"", "\"" + this.videoTextTracks + "\"", "\"" + this.lessonCompleteStatus + "\"");
                        view.LoadUrl(functionInvokeStr);
                    }
                }
            }
        }
    }
}
