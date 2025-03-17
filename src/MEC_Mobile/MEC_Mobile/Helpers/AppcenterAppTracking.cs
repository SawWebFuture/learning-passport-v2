// ***********************************************************************
// <copyright file="AppCenterAppTracking.cs" 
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
    /// Class for AppCenterAppTracking
    /// </summary>
    public class AppCenterAppTracking
    {
        /// <summary>
        /// The locker
        /// </summary>
        private static readonly object Locker = new object();

        /// <summary>
        /// Initiates the application center SDK.
        /// </summary>
        /// <param name="appid">The application identifier.</param>
        public static void InitiateAppCenterSDK(string appid)
        {
            try
            {
                lock (Locker)
                {
                    DependencyService.Get<IAppCenterAnalytics>().InitiateAppCenterSDK(StringConstants.AppCenterAppId);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("InitiateAppCenterSDK " + ex.Message); // Ignored the exception to avoid infinet loop
            }
        }

        /// <summary>
        /// Registers the update manager.
        /// </summary>
        /// <param name="appid">The application identifier.</param>
        public static void RegisterUpdateManager(string appid)
        {
            try
            {
                lock (Locker)
                {
                    DependencyService.Get<IAppCenterAnalytics>().RegisterUpdateManager(appid);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("RegisterUpdateManager " + ex.Message); // Ignored the exception to avoid infinet loop
            }
        }

        /// <summary>
        /// Tracks the custom exception.
        /// </summary>
        /// <param name="e">The e.</param>
        public static void TrackCustomException(Exception e)
        {
            try
            {
                lock (Locker)
                {
                    DependencyService.Get<IAppCenterAnalytics>().TrackCustomException(e);
                }
            }
            catch (Exception ex)
            {
                // Ignored the exception to avoid infinet loop
                Debug.WriteLine("TrackCustomException " + ex.Message);
            }
        }

        /// <summary>
        /// Unregisters the update manager.
        /// </summary>
        public static void UnregisterUpdateManager()
        {
            try
            {
                lock (Locker)
                {
                    DependencyService.Get<IAppCenterAnalytics>().UnregisterUpdateManager();
                }
            }
            catch (Exception ex)
            {
                // Ignored the exception to avoid infinet loop
                Debug.WriteLine("UnregisterUpdateManager " + ex.Message);
            }
        }
    }
}
