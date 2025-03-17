// ***********************************************************************
// <copyright file="JSEnabledWebView.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View.ContentViews
{
    using System;
    using Plugin.Connectivity;
    using Xamarin.Forms;

    /// <summary>
    /// Defines the <see cref="JSEnabledWebView" />
    /// </summary>
    public class JSEnabledWebView : ContentView
    {
        /// <summary>
        /// Defines the action
        /// </summary>
        internal Action<string> action;

        /// <summary>
        /// Defines the videoCompletedAction
        /// </summary>
        internal Action<bool> videoCompletedAction;

        /// <summary>
        /// Defines the videoSecureToken
        /// </summary>
        internal Action videoSecureToken;

        /// <summary>
        /// Defines the playurl
        /// </summary>
        private string playurl;

        /// <summary>
        /// Defines the type
        /// </summary>
        private string type;

        /// <summary>
        /// Defines the height
        /// </summary>
        private string height;

        /// <summary>
        /// Defines the width
        /// </summary>
        private string width;

        /// <summary>
        /// Defines the poster
        /// </summary>
        private string poster;

        /// <summary>
        /// Defines the lessonId
        /// </summary>
        private int lessonId;

        /// <summary>
        /// Defines the lessonCompleteStatus
        /// </summary>
        private bool lessonCompleteStatus;

        /// <summary>
        /// Defines the protectiontype
        /// </summary>
        private string protectiontype;

        /// <summary>
        /// Defines the autoPlay
        /// </summary>
        private bool autoPlay;

        /// <summary>
        /// Defines the isVerticalVideo
        /// </summary>
        private bool isVerticalVideo;

        /// <summary>
        /// Defines the videoTextTracks
        /// </summary>
        private string videoTextTracks;

        /// <summary>
        /// Defines the UriProperty
        /// </summary>
        public static readonly BindableProperty UriProperty = BindableProperty.Create(
            propertyName: "Source",
            returnType: typeof(string),
            declaringType: typeof(JSEnabledWebView),
            defaultValue: default(string));

        /// <summary>
        /// Defines the TokenProperty
        /// </summary>
        public static readonly BindableProperty TokenProperty = BindableProperty.Create(
            propertyName: "secureToken",
            returnType: typeof(string),
            declaringType: typeof(JSEnabledWebView),
            defaultValue: default(string));

        /// <summary>
        /// Gets or sets the Source
        /// </summary>
        public string Source { get => (string)this.GetValue(UriProperty); set => this.SetValue(UriProperty, value); }

        /// <summary>
        /// Gets or sets the playURL
        /// </summary>
        public string playURL { get => this.playurl; set => this.playurl = value; }

        /// <summary>
        /// Gets or sets the typeOfVideo
        /// </summary>
        public string typeOfVideo { get => this.type; set => this.type = value; }

        /// <summary>
        /// Gets or sets the heightOfVideo
        /// </summary>
        public string heightOfVideo { get => this.height; set => this.height = value; }

        /// <summary>
        /// Gets or sets the widthOfVideo
        /// </summary>
        public string widthOfVideo { get => this.width; set => this.width = value; }

        /// <summary>
        /// Gets or sets the posterUri
        /// </summary>
        public string posterUri { get => this.GetValidPoster(); set => this.poster = value; }

        /// <summary>
        /// Gets or sets the lessonID
        /// </summary>
        public int lessonID { get => this.lessonId; set => this.lessonId = value; }

        /// <summary>
        /// Gets or sets the lessonCompleteStatus
        /// </summary>
        public bool LessonCompleteStatus { get => this.lessonCompleteStatus; set => this.lessonCompleteStatus = value; }

        /// <summary>
        /// Gets or sets a value indicating whether AutoPlay
        /// Gets or sets the AutoPlay
        /// </summary>
        public bool AutoPlay { get => this.autoPlay; set => this.autoPlay = value; }

        /// <summary>
        /// Gets or sets the IsVerticalVideo
        /// </summary>
        public bool IsVerticalVideo { get => this.isVerticalVideo; set => this.isVerticalVideo = value; }

        /// <summary>
        /// Gets or sets the secureToken
        /// </summary>
        public string secureToken { get => (string)this.GetValue(TokenProperty); set => this.SetValue(TokenProperty, value); }

        /// <summary>
        /// Gets or sets the protectionType
        /// </summary>
        public string protectionType { get => this.protectiontype; set => this.protectiontype = value; }

        /// <summary>
        /// Gets or sets the protectionType
        /// </summary>
        public string VideoTextTracks { get => this.videoTextTracks; set => this.videoTextTracks = value; }

        /// <summary>
        /// The RegisterAction
        /// </summary>
        /// <param name="callback">The callback<see cref="Action{string}"/></param>
        public void RegisterAction(Action<string> callback)
        {
            this.action = callback;
        }

        /// <summary>
        /// The Cleanup
        /// </summary>
        public void Cleanup()
        {
            this.action = null;
        }

        /// <summary>
        /// The InvokeAction
        /// </summary>
        /// <param name="data">The data<see cref="string"/></param>
        public void InvokeAction(string data)
        {
            if (this.action == null || data == null)
            {
                return;
            }
            this.action.Invoke(data);
        }

        /// <summary>
        /// The RegisterVideoAction
        /// </summary>
        /// <param name="callback">The callback<see cref="Action"/></param>
        public void RegisterVideoAction(Action<bool> callback)
        {
            this.videoCompletedAction = callback;
        }

        /// <summary>
        /// The RegisterVideoSecureTokenAction
        /// </summary>
        /// <param name="callback">The callback<see cref="Action"/></param>
        public void RegisterVideoSecureTokenAction(Action callback)
        {
            this.videoSecureToken = callback;
        }

        /// <summary>
        /// The InvokeVideoSecureTokenAction
        /// </summary>
        public void InvokeVideoSecureTokenAction()
        {
            if (this.videoSecureToken == null)
            {
                return;
            }
            this.videoSecureToken.Invoke();
        }

        /// <summary>
        /// The InvokeOnVideoCompletedAction
        /// </summary>
        public void InvokeOnVideoCompletedAction(bool autoSelectNextLesson)
        {
            if (this.videoCompletedAction == null)
            {
                return;
            }
            this.videoCompletedAction.Invoke(autoSelectNextLesson);
        }

        /// <summary>
        /// The GetValidPoster
        /// </summary>
        /// <returns>The <see cref="string"/></returns>
        private string GetValidPoster()
        {
            if (CrossConnectivity.Current.IsConnected)
            {
                return this.poster;
            }
            else
            {
                return string.Empty;
            }
        }
    }
}
