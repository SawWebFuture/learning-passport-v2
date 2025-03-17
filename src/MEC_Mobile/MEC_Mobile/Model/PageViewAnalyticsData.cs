// ***********************************************************************
// <copyright file="PageViewAnalyticsData.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    /// <summary>
    /// Defines the <see cref="PageViewAnalyticsData" />
    /// </summary>
    public class PageViewAnalyticsData
    {
        /// <summary>
        /// Gets or sets the course identifier.
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the course item identifier.
        /// </summary>
        public int CourseItemId { get; set; }

        /// <summary>
        /// Gets or sets the name of the page.
        /// </summary>
        public string CourseItemType { get; set; }

        /// <summary>
        /// Gets or sets the CurrentDate
        /// </summary>
        public string CurrentDate { get; set; }

        /// <summary>
        /// Gets or sets the page visits.
        /// </summary>
        public int PageVisits { get; set; }

        /// <summary>
        /// Gets or sets the time spent.
        /// </summary>
        public int TimeSpent { get; set; }
    }
}
