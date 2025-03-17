// ***********************************************************************
// <copyright file="IDBTrackAnalyticsManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    using System.Collections.Generic;
    using MEC_Mobile.Model;

    /// <summary>
    /// Defines the <see cref="IDBTrackAnalyticsManager" />
    /// </summary>
    internal interface IDBTrackAnalyticsManager
    {
        /// <summary>
        /// The SaveAnalyticsViewEventKey
        /// </summary>
        /// <param name="analyticsViewEventKey">The analyticsViewEventKey<see cref="string"/></param>
        void SaveAnalyticsViewEventKey(string analyticsViewEventKey);

        /// <summary>
        /// The GetAllAnalyticsViewEventsKeys
        /// </summary>
        /// <returns>The <see cref="List{AnalyticsEventKeyTracker}"/></returns>
        List<AnalyticsEventKeyTracker> GetAllAnalyticsViewEventsKeys();

        /// <summary>
        /// The DeleteAnalyticsViewEventKeys
        /// </summary>
        /// <param name="analyticsViewEventKeysList">The analyticsViewEventKeysList<see cref="List{AnalyticsEventKeyTracker}"/></param>
        void DeleteAnalyticsViewEventKeys(List<AnalyticsEventKeyTracker> analyticsViewEventKeysList);
    }
}
