// ***********************************************************************
// <copyright file="OfflineJobScheduler.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid.Util
{
    using System;
    using System.Threading.Tasks;
    using Android.App;
    using Android.App.Job;
    using Android.Content;
    using MEC_Mobile.Droid.Helpers;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="OfflineJobScheduler" />
    /// </summary>
    [Service(Name = "com.MEC_Mobile.OfflineJobScheduler",
         Permission = "android.permission.BIND_JOB_SERVICE")]
    public class OfflineJobScheduler : JobService
    {
        /// <summary>
        /// Defines the TAG
        /// </summary>
        public static readonly string TAG = typeof(OfflineJobScheduler).FullName;

        /// <summary>
        /// The context
        /// </summary>
        private readonly Context context;

        /// <summary>
        /// Initializes a new instance of the <see cref="OfflineJobScheduler"/> class.
        /// </summary>
        public OfflineJobScheduler()
        {
            this.context = this;
        }

        /// <summary>
        /// Synchronizes the offline.
        /// </summary>
        /// <returns>RetryCounter</returns>
        private async Task SyncOffline()
        {
            try
            {
                IClientConfigurationManager clientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
                Status status = await clientConfigurationManager.SyncOfflineData();
                if (status == Status.Failure && StringConstants.RetryCounter > 0)
                {
                    MainActivity activity = (MainActivity)this.context;
                    activity.OfflineJobRetryScheduler();
                    StringConstants.RetryCounter--;
                }
                else if (StringConstants.RetryCounter == 0)
                {
                    StringConstants.RetryCounter++;
                }
            }
            catch (Exception e)
            {
                AppCenterSDK_Android.Instance.TrackCustomException(e);
            }
        }

        /// <summary>
        /// Override this method with the callback logic for your job.
        /// </summary>
        /// <param name="@params">The params<see cref="JobParameters"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public override bool OnStartJob(JobParameters @params)
        {
            try
            {
                DeploymentConstants.CheckDeploymentStrings();
                // Called by the operating system when starting the service.
                // Start up a thread, do work on the thread.
                if (DroidConstants.IsNetworkAvailable(this.context))
                {
                    Task.Run(async () => await this.SyncOffline());
                }
            }
            catch
            {
                //ignoring this exception as it will excecute after the deployment constansts are initialized.
            }
            return true;
        }

        /// <summary>
        /// This method is called if the system has determined that you must stop execution of your job
        /// even before you've had a chance to call <c><see cref="M:Android.App.Job.JobService.JobFinished(Android.App.Job.JobParameters, System.Boolean)" /></c>.
        /// </summary>
        /// <param name="@params">Parameters specifying info about this job.</param>
        /// <returns>The <see cref="bool"/></returns>
        public override bool OnStopJob(JobParameters @params)
        {
            // Called by Android when it has to terminate a running service.
            return false;
        }
    }
}
