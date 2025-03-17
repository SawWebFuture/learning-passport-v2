// ***********************************************************************
// <copyright file="SyncService.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid
{
    using Android.App;
    using Android.Content;
    using Android.OS;

    [Service(Name = "mec_mobile.droid.SyncService", Exported = true, Enabled = true)]
    [IntentFilter(new[] { "android.content.SyncAdapter" })]
    [MetaData("android.content.SyncAdapter", Resource = "@xml/syncadapter")]
    /// <summary>
    /// Defines the <see cref="SyncService" />
    /// </summary>
    public class SyncService : Service
    {
        private string SyncServiceName= "";
        /// <summary>
        /// Defines the _syncAdapter
        /// </summary>
        internal static SyncAdapter _syncAdapter = null;

        /// <summary>
        /// Defines the _syncAdapterLock
        /// </summary>
        internal static object _syncAdapterLock = new object();

        /// <summary>
        /// The OnCreate
        /// </summary>
        public override void OnCreate()
        {
            base.OnCreate();
            lock (_syncAdapterLock)
            {
                if (_syncAdapter == null)
                {
                    _syncAdapter = new SyncAdapter(this.ApplicationContext, true);
                }
            }
        }

        /// <summary>
        /// The OnBind
        /// </summary>
        /// <param name="intent">The intent<see cref="Intent"/></param>
        /// <returns>The <see cref="IBinder"/></returns>
        public override IBinder OnBind(Intent intent)
        {
            return _syncAdapter.SyncAdapterBinder;
        }
    }
}
