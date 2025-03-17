//-------------------------------------------------------------------------------------
// <copyright file="CategoryDetailsAnalytics.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Information associated to Categories in Analytics.
    /// </summary>
    public class CategoryDetailsAnalytics
    {
        /// <summary>
        /// Gets or sets the Offer Name.
        /// </summary>
        /// <value>The Offer Name.</value>
        public string CategoryName { get; set; }

        /// <summary>
        /// Gets or sets the Number Of Courses.
        /// </summary>
        /// <value>The Number Of Courses.</value>
        public int NumberOfCourses { get; set; }

        /// <summary>
        /// Gets or sets the Enrolment In Courses.
        /// </summary>
        /// <value>The Enrolment In Courses.</value>
        public int CourseEnrolment { get; set; }

        /// <summary>
        /// Gets or sets the Course Completion.
        /// </summary>
        /// <value>The Course Completion.</value>
        public int CourseCompletion { get; set; }

        /// <summary>
        /// Gets or sets the Course Completion Percentage.
        /// </summary>
        /// <value>The Course Completion Percentage.</value>
        public double CourseCompletionPercentage { get; set; }
    }
}