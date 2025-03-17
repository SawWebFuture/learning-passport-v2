// ***********************************************************************
// <copyright file="AppCenterAnalyticsService.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.Dependency(typeof(MEC_Mobile.Droid.Util.AppCenterAnalyticsService))]
namespace MEC_Mobile.Droid.Util
{
    using System;
    using System.Collections.Generic;
    using Android.Content;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Manager;
    using Microsoft.AppCenter;
    using Microsoft.AppCenter.Analytics;
    using Microsoft.AppCenter.Crashes;

    /// <summary>
    /// Class for Analytics for App Center
    /// </summary>
    public class AppCenterAnalyticsService : IAppCenterAnalyticsService
    {
        /// <summary>
        /// Defines the thisRef
        /// </summary>
        private static AppCenterAnalyticsService thisRef;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppCenterAnalyticsService"/> class.
        /// </summary>
        public AppCenterAnalyticsService()
        {
        }

        /// <summary>
        /// The GetAppCenterInstance
        /// </summary>
        /// <returns>The <see cref="AppCenterAnalyticsService"/></returns>
        public static AppCenterAnalyticsService GetAppCenterInstance()
        {
            if (thisRef == null)
            {
                thisRef = new AppCenterAnalyticsService();
            }
            return thisRef;
        }

        /// <summary>
        /// The InitializeAnalytics
        /// </summary>
        /// <param name="AppContext">The AppContext<see cref="Context"/></param>
        public void InitializeAnalytics(Context AppContext = null)
        {
            AppCenter.Start(StringConstants.AppCenterAppId, typeof(Analytics), typeof(Crashes));
        }

        /// <summary>
        /// The TrackAppScreen
        /// </summary>
        /// <param name="PageNameToTrack">The PageNameToTrack<see cref="string"/></param>
        public void TrackAppScreen(string PageNameToTrack)
        {
        }

        /// <summary>
        /// The TrackAppEvent
        /// </summary>
        /// <param name="GAEventCategory">The GAEventCategory<see cref="string"/></param>
        /// <param name="EventToTrack">The EventToTrack<see cref="string"/></param>
        /// <param name="EventLabel">The EventLabel<see cref="string"/></param>
        public void TrackAppEvent(string GAEventCategory, string EventToTrack, string EventLabel)
        {
            Analytics.TrackEvent(GAEventCategory, new Dictionary<string, string> { { "Category", EventToTrack }, { "Description", EventLabel } });
        }

        /// <summary>
        /// The TrackAppException
        /// </summary>
        /// <param name="e">The e<see cref="System.Exception"/></param>
        /// <param name="isFatalException">The isFatalException<see cref="bool"/></param>
        public void TrackAppException(System.Exception e, bool isFatalException)
        {
            Crashes.TrackError(this.GetExceptionMessageToTrack(e));
        }

        /// <summary>
        /// The GetExceptionMessageToTrack
        /// </summary>
        /// <param name="e">The e<see cref="System.Exception"/></param>
        /// <returns>The <see cref="Exception"/></returns>
        private Exception GetExceptionMessageToTrack(System.Exception e)
        {
            string message = string.Empty, stackTrace = string.Empty, innerException = string.Empty;

            if (e.Message != null)
            {
                message = e.Message;
            }
            if (e.StackTrace != null)
            {
                stackTrace = e.StackTrace;
            }
            if (e.InnerException != null)
            {
                innerException = e.InnerException.ToString();
            }

            string exceptinMessageToTrack = "Message: " + message + "\n" + "StackTrace: " + stackTrace + "\n" + "InnerException: " + innerException;
            Exception exceptionMessage = new Exception(exceptinMessageToTrack);
            return exceptionMessage;
        }
    }
}
