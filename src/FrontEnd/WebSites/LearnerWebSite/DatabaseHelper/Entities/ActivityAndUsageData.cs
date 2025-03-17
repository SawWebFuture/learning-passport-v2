//-------------------------------------------------------------------------------------
// <copyright file="ActivityAndUsageData.cs" company="Microsoft Corporation">           
//     (c) © 2013 Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------

[module: System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "*", Justification = "Suppression is OK here.")]

namespace DatabaseHelper.Entities
{
    using System;
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Class ActivityAndUsageData
    /// </summary>
    public class ActivityAndUsageData
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ActivityAndUsageData" /> class.
        /// </summary>
        public ActivityAndUsageData()
        {
        }

        /// <summary>
        /// Gets or sets the course identifier.
        /// </summary>
        /// <value>
        /// The course identifier.
        /// </value>
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the course item identifier.
        /// </summary>
        /// <value>
        /// The course item identifier.
        /// </value>
        public int CourseItemId { get; set; }

        /// <summary>
        /// Gets or sets the course item type.
        /// </summary>
        /// <value>
        /// The course item type.
        /// </value>
        public CourseItemType CourseItemType { get; set; }

        /// <summary>
        /// Gets or sets the date.
        /// </summary>
        /// <value>
        /// The date.
        /// </value>
        public DateTime Date { get; set; }

        /// <summary>
        /// Gets or sets the page visits.
        /// </summary>
        /// <value>
        /// The page visits.
        /// </value>
        public int PageVisits { get; set; }

        /// <summary>
        /// Gets or sets the time spent.
        /// </summary>
        /// <value>
        /// The time spent.
        /// </value>
        public int TimeSpent { get; set; }
    }

    /// <summary>
    /// Class ActivityAndUsageDataList
    /// </summary>
    public class ActivityAndUsageDataList
    {
        /// <summary>
        /// Gets or sets the activity and usage data entries.
        /// </summary>
        /// <value>
        /// The activity and usage data entries.
        /// </value>
        public List<ActivityAndUsageData> ActivityAndUsageDataEntries { get; set; }
    }
}
