// ***********************************************************************
// <copyright file="DBTrackAnalyticsManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using MEC_Mobile.Model;

    /// <summary>
    /// Class for handling DB operation for Analytics View Event Key.
    /// </summary>
    public class DBTrackAnalyticsManager : IDBTrackAnalyticsManager
    {
        /// <summary>
        /// Defines the LOG_TAG
        /// </summary>
        internal const string LOG_TAG = "DBTrackAnalyticsManager ";

        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<DBTrackAnalyticsManager> DBTrackAnalytics =
            new Lazy<DBTrackAnalyticsManager>(() => new DBTrackAnalyticsManager());

        /// <summary>
        /// Gets or sets the dbAccessLayer
        /// </summary>
        public DBAccessLayer dbAccessLayer { get; set; }

        /// <summary>
        /// Prevents a default instance of the <see cref="DBTrackAnalyticsManager"/> class from being created.
        /// </summary>
        private DBTrackAnalyticsManager()
        {
            this.dbAccessLayer = DBAccessLayer.Instance;
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static DBTrackAnalyticsManager Instance => DBTrackAnalytics.Value;

        /// <summary>
        /// Saves the analytics view event key.
        /// </summary>
        /// <param name="analyticsViewEventKey">The analytics view event key.</param>
        public void SaveAnalyticsViewEventKey(string analyticsViewEventKey)
        {
            try
            {
                this.dbAccessLayer.InsertOrUpdateAnalyticsViewEventKey(analyticsViewEventKey);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error InsertOrUpdatePageViewAnalytics " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Gets all analytics view events keys.
        /// </summary>
        /// <returns></returns>
        public List<AnalyticsEventKeyTracker> GetAllAnalyticsViewEventsKeys()
        {
            return this.dbAccessLayer.GetAllAnalyticsViewEventKeyData();
        }

        /// <summary>
        /// Deletes the analytics view event keys.
        /// </summary>
        /// <param name="pageViewEventDataList">The page view event data list.</param>
        public void DeleteAnalyticsViewEventKeys(List<AnalyticsEventKeyTracker> pageViewEventDataList)
        {
            this.dbAccessLayer.DeleteAnalyticsViewEventKeyData(pageViewEventDataList);
        }
    }
}
