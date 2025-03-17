// ***********************************************************************
// <copyright file="SyncAdapter.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid
{
    using System;
    using Android.Accounts;
    using Android.Content;
    using Android.OS;
    using Android.Widget;
    using MEC_Mobile.Manager;

    /// <summary>
    /// Defines the <see cref="SyncAdapter" />
    /// </summary>
    public class SyncAdapter : AbstractThreadedSyncAdapter
    {
        /// <summary>
        /// Defines the _contentResolver
        /// </summary>
        internal ContentResolver _contentResolver;
        private readonly Context _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="SyncAdapter"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        /// <param name="autoInitialize">The autoInitialize<see cref="bool"/></param>
        public SyncAdapter(Context context, bool autoInitialize) : base(context, autoInitialize)
        {
            this._context = context;
            this._contentResolver = context.ContentResolver;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SyncAdapter"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        /// <param name="autoInitialize">The autoInitialize<see cref="bool"/></param>
        /// <param name="allowParallelSyncs">The allowParallelSyncs<see cref="bool"/></param>
        public SyncAdapter(Context context, bool autoInitialize, bool allowParallelSyncs) : base(context, autoInitialize, allowParallelSyncs)
        {
            this._context = context;
            this._contentResolver = context.ContentResolver;
        }

        /// <summary>
        /// The OnPerformSync
        /// </summary>
        /// <param name="account">The account<see cref="Account"/></param>
        /// <param name="extras">The extras<see cref="Bundle"/></param>
        /// <param name="authority">The authority<see cref="string"/></param>
        /// <param name="provider">The provider<see cref="ContentProviderClient"/></param>
        /// <param name="syncResult">The syncResult<see cref="SyncResult"/></param>
        public override void OnPerformSync(Account account, Bundle extras, string authority, ContentProviderClient provider, SyncResult syncResult)
        {
            if (MainActivity.SyncAccount != null)
            {
                SyncManager.StartBackgroundTask();
            }
        }
    }
}
