// ***********************************************************************
// <copyright file="JobSchedulerHelpers.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid.Util
{
    using System;
    using Android.App.Job;
    using Android.Content;
    using Android.OS;
    using Java.Lang;
    using MEC_Mobile.Droid.Helpers;

    /// <summary>
    /// Defines the <see cref="JobSchedulerHelpers" />
    /// </summary>
    public static class JobSchedulerHelpers
    {
        /// <summary>
        /// Helper to initialize the JobInfo.Builder for the JobService, 
        /// initializing the value
        /// </summary>
        /// <param name="context">Context.</param>
        /// <param name="value">Value.</param>
        /// <returns>The job info builder for offline sync.</returns>
        public static JobInfo.Builder CreateJobInfoBuilderForOfflineScheduler(this Context context, int value)
        {
            ComponentName component = context.GetComponentNameForJob<OfflineJobScheduler>();
            JobInfo.Builder builder = new JobInfo.Builder(DroidConstants.JobSchedulerJobId, component)
                                                 .SetJobInfoBuilderValue(value);
            return builder;
        }

        /// <summary>
        /// Gets the component name for job.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="context">The context.</param>
        /// <returns>ComponentName</returns>
        public static ComponentName GetComponentNameForJob<T>(this Context context) where T : JobService
        {
            Type t = typeof(T);
            Class javaClass = Class.FromType(t);
            return new ComponentName(context, javaClass);
        }

        /// <summary>
        /// Sets the job information builder value.
        /// </summary>
        /// <param name="builder">The builder.</param>
        /// <param name="value">The value.</param>
        /// <returns>builder</returns>
        public static JobInfo.Builder SetJobInfoBuilderValue(this JobInfo.Builder builder, int value)
        {
            PersistableBundle extras = new PersistableBundle();
            extras.PutLong(DroidConstants.JobSchedulerValueKey, value);
            builder.SetExtras(extras);
            return builder;
        }
    }
}
