// ***********************************************************************
// <copyright file="GroupCourseUserAnalytics.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// Analytics data related to Group Course Users.
    /// </summary>
    public class GroupCourseUserAnalytics
    {
        /// <summary>
        /// Gets or sets the users List.
        /// </summary>
        /// <value>The List of users.</value>
        public List<UserInfo> UserList { get; set; }

        /// <summary>
        /// Gets or sets the Average Group Completion Percentage.
        /// </summary>
        /// <value>Average Group Completion Percentage.</value>
        public double AverageGroupCompletionPercentage { get; set; }
    }
}
