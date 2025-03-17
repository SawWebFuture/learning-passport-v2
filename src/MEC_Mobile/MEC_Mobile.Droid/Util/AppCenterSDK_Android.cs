// ***********************************************************************
// <copyright file="AppCenterSDK_Android.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.Dependency(typeof(MEC_Mobile.Droid.Util.AppCenterSDK_Android))]
namespace MEC_Mobile.Droid.Util
{
    using System;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Manager;
    using Microsoft.AppCenter;
    using Microsoft.AppCenter.Analytics;
    using Microsoft.AppCenter.Crashes;

    /// <summary>
    /// Initialization for App center
    /// </summary>
    public class AppCenterSDK_Android : IAppCenterAnalytics
    {
        /// <summary>
        /// The instance
        /// </summary>
        private static AppCenterSDK_Android _instance;

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static AppCenterSDK_Android Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new AppCenterSDK_Android();
                }

                return _instance;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AppCenterSDK_Android"/> class.
        /// </summary>
        public AppCenterSDK_Android()
        {
            _instance = this;
        }

        /// <summary>
        /// Initiates the application center SDK.
        /// </summary>
        /// <param name="appid">The app id.</param>
        public void InitiateAppCenterSDK(string appid)
        {
            try
            {
                AppCenter.Start(StringConstants.AppCenterAppId, typeof(Analytics), typeof(Crashes));

                // App Center integration crash reports
                Crashes.SetEnabledAsync(true);
                Analytics.SetEnabledAsync(true);
            }
            catch (System.Exception ex)
            {
                string message = ex.Message;
            }
        }

        /// <summary>
        /// Unregisters the update manager.
        /// </summary>
        public void UnregisterUpdateManager()
        {
            Crashes.SetEnabledAsync(false);
            Analytics.SetEnabledAsync(false);
        }

        /// <summary>
        /// Registers the update manager.
        /// </summary>
        /// <param name="appid">The app id.</param>
        public void RegisterUpdateManager(string appid)
        {
            Crashes.SetEnabledAsync(true);
            Analytics.SetEnabledAsync(true);
        }

        /// <summary>
        /// Tracks the custom exception.
        /// </summary>
        /// <param name="e">The e.</param>
        public void TrackCustomException(System.Exception e)
        {
            string message = string.Empty, stackTrace = string.Empty, innerException = string.Empty, source = string.Empty;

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

            if (e.Source != null)
            {
                source = e.Source;
            }

            try
            {
                string exceptionLogs = string.Format(StringConstants.LogExceptionMsg, message, stackTrace, source, innerException);
                Crashes.TrackError(new Exception(exceptionLogs));
            }
            catch (Exception)
            {
                // ignoring exception.
            }
        }
    }
}
