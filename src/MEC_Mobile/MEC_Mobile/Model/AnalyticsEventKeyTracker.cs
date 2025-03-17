// ***********************************************************************
// <copyright file="AnalyticsEventKeyTracker.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using SQLite;

    /// <summary>
    /// Defines the <see cref="AnalyticsEventKeyTracker" />
    /// </summary>
    public class AnalyticsEventKeyTracker
    {
        /// <summary>
        /// Gets or sets the _id
        /// </summary>
        [PrimaryKey, AutoIncrement, Column("_id")]
        public int _id { get; set; }

        /// <summary>
        /// Gets or sets the AnalyticsEventKey
        /// </summary>
        [Unique]
        public string AnalyticsEventKey { get; set; }
    }
}
