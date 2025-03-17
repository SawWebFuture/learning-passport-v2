// ***********************************************************************
// <copyright file="AlarmManager_Android_BroadCastReceiver.cs" company="Microsoft Corporation">
//     (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid.Util
{
    using Android.App;
    using Android.Content;
    using MEC_Mobile.Droid.Helpers;

    /// <summary>
    /// Android Broadcast Handler
    /// </summary>
    [BroadcastReceiver(Enabled = true, Exported = false)]
    [IntentFilter(new[] { Android.Content.Intent.ActionBootCompleted })]
    public class AlarmManager_Android_BroadCastReceiver : BroadcastReceiver
    {
        /// <summary>
        /// Defines the TAG
        /// </summary>
        internal const string TAG = "OfflineSyncScheduler";

        /// <summary>
        /// Defines the Activity
        /// </summary>
        internal Activity Activity;

        /// <summary>
        /// Initializes a new instance of the <see cref="AlarmManager_Android_BroadCastReceiver"/> class.
        /// </summary>
        public AlarmManager_Android_BroadCastReceiver()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AlarmManager_Android_BroadCastReceiver"/> class.
        /// </summary>
        /// <param name="activity">The activity.</param>
        public AlarmManager_Android_BroadCastReceiver(MainActivity activity)
        {
            this.Activity = activity;
        }

        /// <summary>
        /// This method is called when the BroadcastReceiver is receiving an Intent
        /// broadcast.
        /// </summary>
        /// <param name="context">The Context in which the receiver is running.</param>
        /// <param name="intent">The Intent being received.</param>
        public override void OnReceive(Context context, Intent intent)
        {
            if (this.Activity != null)
            {
                long result = intent.Extras.GetLong(DroidConstants.JobSchedulerResultKey, -1);
            }
        }
    }
}
