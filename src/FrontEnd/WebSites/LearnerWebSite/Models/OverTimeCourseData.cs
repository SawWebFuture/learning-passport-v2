// ***********************************************************************
// <copyright file="OverTimeCourseData.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;

    /// <summary>
    /// Over Time Course Data
    /// </summary>
    public class OverTimeCourseData
    {
        /// <summary>
        /// Gets or sets the date value.
        /// </summary>
        /// <value>
        /// The date value.
        /// </value>
        public DateTime? DateValue { get; set; }

        /// <summary>
        /// Gets or sets the no of course enrollments.
        /// </summary>
        /// <value>
        /// The no of course enrollments.
        /// </value>
        public long? NoOfCourseEnrollments { get; set; }

        /// <summary>
        /// Gets or sets the no of learners completed.
        /// </summary>
        /// <value>
        /// The no of learners completed.
        /// </value>
        public long? NoOfLearnersCompleted { get; set; }
    }
}