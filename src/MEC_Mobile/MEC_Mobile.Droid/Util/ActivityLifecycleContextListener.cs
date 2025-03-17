// ***********************************************************************
// <copyright file="ActivityLifecycleContextListener.cs" 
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

    /// <summary>
    /// Defines the <see cref="ActivityLifecycleContextListener" />
    /// </summary>
    public class ActivityLifecycleContextListener : Java.Lang.Object, Application.IActivityLifecycleCallbacks
    {
        /// <summary>
        /// Defines the currentActivity
        /// </summary>
        internal readonly WeakReference<Activity> currentActivity = new WeakReference<Activity>(null);

        /// <summary>
        /// Gets the Context
        /// </summary>
        internal Context Context =>
            this.Activity ?? Application.Context;

        /// <summary>
        /// Gets or sets the Activity
        /// </summary>
        internal Activity Activity { get => this.currentActivity.TryGetTarget(out Activity a) ? a : null; set => this.currentActivity.SetTarget(value); }

        /// <summary>
        /// The OnActivityCreated
        /// </summary>
        /// <param name="activity">The activity<see cref="Activity"/></param>
        /// <param name="savedInstanceState">The savedInstanceState<see cref="Bundle"/></param>
        void Application.IActivityLifecycleCallbacks.OnActivityCreated(Activity activity, Bundle savedInstanceState)
        {
            this.Activity = activity;
        }

        /// <summary>
        /// The OnActivityDestroyed
        /// </summary>
        /// <param name="activity">The activity<see cref="Activity"/></param>
        void Application.IActivityLifecycleCallbacks.OnActivityDestroyed(Activity activity)
        {
        }

        /// <summary>
        /// The OnActivityPaused
        /// </summary>
        /// <param name="activity">The activity<see cref="Activity"/></param>
        void Application.IActivityLifecycleCallbacks.OnActivityPaused(Activity activity)
        {
            this.Activity = activity;
        }

        /// <summary>
        /// The OnActivityResumed
        /// </summary>
        /// <param name="activity">The activity<see cref="Activity"/></param>
        void Application.IActivityLifecycleCallbacks.OnActivityResumed(Activity activity)
        {
            this.Activity = activity;
        }

        /// <summary>
        /// The OnActivitySaveInstanceState
        /// </summary>
        /// <param name="activity">The activity<see cref="Activity"/></param>
        /// <param name="outState">The outState<see cref="Bundle"/></param>
        void Application.IActivityLifecycleCallbacks.OnActivitySaveInstanceState(Activity activity, Bundle outState)
        {
        }

        /// <summary>
        /// The OnActivityStarted
        /// </summary>
        /// <param name="activity">The activity<see cref="Activity"/></param>
        void Application.IActivityLifecycleCallbacks.OnActivityStarted(Activity activity)
        {
        }

        /// <summary>
        /// The OnActivityStopped
        /// </summary>
        /// <param name="activity">The activity<see cref="Activity"/></param>
        void Application.IActivityLifecycleCallbacks.OnActivityStopped(Activity activity)
        {
        }
    }
}
