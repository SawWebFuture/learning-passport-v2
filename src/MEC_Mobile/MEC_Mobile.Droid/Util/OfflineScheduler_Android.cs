// ***********************************************************************
// <copyright file="OfflineScheduler_Android.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.Dependency(typeof(MEC_Mobile.Droid.Util.OfflineScheduler_Android))]
namespace MEC_Mobile.Droid.Util
{
    using MEC_Mobile.Manager;

    /// <summary>
    /// Dependency Service for Offline Scheduler
    /// </summary>
    public class OfflineScheduler_Android : IOfflineScheduler
    {
        /// <summary>
        /// Job scheduler for offline.
        /// </summary>
        void IOfflineScheduler.OfflineJobScheduler()
        {
            MainActivity.Instance.OfflineJobScheduler();
        }
    }
}
