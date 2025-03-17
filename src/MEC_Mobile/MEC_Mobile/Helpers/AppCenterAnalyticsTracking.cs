// ***********************************************************************
// <copyright file="AppCenterAnalyticsTracking.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Helpers
{
    using System;
    using System.Diagnostics;
    using MEC_Mobile.Manager;
    using Xamarin.Forms;

    /// <summary>
    /// Class for AppCenterAnalyticsTracking
    /// </summary>
    internal class AppCenterAnalyticsTracking
    {
        /// <summary>
        /// The locker
        /// </summary>
        private static readonly object Locker = new object();

        /// <summary>
        /// Tracks the application screen.
        /// </summary>
        /// <param name="pageNameToTrack">The page name to track.</param>
        public static void TrackAppScreen(string pageNameToTrack)
        {
            try
            {
                lock (Locker)
                {
                    DependencyService.Get<IAppCenterAnalyticsService>().TrackAppScreen(pageNameToTrack);
                }
            }
            catch (Exception ex)
            {
                // Ignored the exception to avoid infinet loop
                Debug.WriteLine("TrackAppScreen " + ex.Message);
            }
        }

        /// <summary>
        /// Tracks the application event.
        /// </summary>
        /// <param name="globalAccessEventCategory">The ga event category.</param>
        /// <param name="eventToTrack">The event to track.</param>
        /// <param name="eventLabel">The event label.</param>
        public static void TrackAppEvent(string globalAccessEventCategory, string eventToTrack, string eventLabel)
        {
            try
            {
                lock (Locker)
                {
                    DependencyService.Get<IAppCenterAnalyticsService>().TrackAppEvent(globalAccessEventCategory, eventToTrack, eventLabel);
                }
            }
            catch (Exception ex)
            {
                // Ignored the exception to avoid infinet loop
                Debug.WriteLine("TrackAppEvent " + ex.Message);
            }
        }

        /// <summary>
        /// Tracks the application exception.
        /// </summary>
        /// <param name="e">The e.</param>
        /// <param name="isFatalException">if set to <c>true</c> [is fatal exception].</param>
        public static void TrackAppException(Exception e, bool isFatalException)
        {
            try
            {
                lock (Locker)
                {
                    DependencyService.Get<IAppCenterAnalyticsService>().TrackAppException(e, isFatalException);
                }
            }
            catch (Exception ex)
            {
                // Ignored the exception to avoid infinet loop
                Debug.WriteLine("TrackAppException " + ex.Message);
            }
        }
    }
}
