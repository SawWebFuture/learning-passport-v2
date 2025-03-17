// ***********************************************************************
// <copyright file="Platform.cs" 
//    company="Microsoft Corporation">
//    (c) © 2019 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid.Util
{
    using System;
    using Android.App;
    using Android.Content;
    using Android.OS;
    using MEC_Mobile.Helpers;

    /// <summary>
    /// Defines the <see cref="Platform" />
    /// </summary>
    public class Platform
    {
        /// <summary>
        /// Defines the lifecycleListener
        /// </summary>
        internal static ActivityLifecycleContextListener lifecycleListener;

        /// <summary>
        /// Gets the AppContext
        /// </summary>
        internal static Context AppContext =>
            Application.Context;

        /// <summary>
        /// The GetCurrentActivity
        /// </summary>
        /// <param name="throwOnNull">The throwOnNull<see cref="bool"/></param>
        /// <returns>The <see cref="Activity"/></returns>
        internal static Activity GetCurrentActivity(bool throwOnNull)
        {
            Activity activity = lifecycleListener?.Activity;
            if (throwOnNull && activity == null)
                throw new NullReferenceException(StringConstants.ActivityNotFoundError);

            return activity;
        }

        /// <summary>
        /// The Init
        /// </summary>
        /// <param name="application">The application<see cref="Application"/></param>
        public static void Init(Application application)
        {
            lifecycleListener = new ActivityLifecycleContextListener();
            application.RegisterActivityLifecycleCallbacks(lifecycleListener);
        }

        /// <summary>
        /// The Init
        /// </summary>
        /// <param name="activity">The activity<see cref="Activity"/></param>
        /// <param name="bundle">The bundle<see cref="Bundle"/></param>
        public static void Init(Activity activity, Bundle bundle)
        {
            Init(activity.Application);
            lifecycleListener.Activity = activity;
        }

        /// <summary>
        /// The OnResume
        /// </summary>
        /// <param name="intent">The intent<see cref="Intent"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public static bool OnResume(Intent intent)
        {
            return WebAuthenticator.Callback(intent);
        }
    }
}
