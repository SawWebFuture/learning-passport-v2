// ***********************************************************************
// <copyright file="SyncManagerAndroid.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.Dependency(typeof(MEC_Mobile.Droid.Util.SyncManagerAndroid))]
namespace MEC_Mobile.Droid.Util
{
    using Android.Content;
    using Android.OS;
    using MEC_Mobile.Manager;

    /// <summary>
    /// Defines the <see cref="SyncManagerAndroid" />
    /// </summary>
    public class SyncManagerAndroid : ISyncManager
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SyncManagerAndroid"/> class.
        /// </summary>
        public SyncManagerAndroid()
        {
        }

        /// <summary>
        /// The PerformSync
        /// </summary>
        public void PerformSync()
        {
            if (MainActivity.SyncAccount != null)
            {
                ContentResolver.RequestSync(MainActivity.SyncAccount, MainActivity.AUTHORITY, Bundle.Empty);
            }
        }
    }
}
