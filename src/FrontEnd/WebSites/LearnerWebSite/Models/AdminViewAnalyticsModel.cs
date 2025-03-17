// ***********************************************************************
// <copyright file="AdminViewAnalyticsModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Course Analytics Model
    /// </summary>
    public class AdminViewAnalyticsModel
    {
        /// <summary>
        /// Gets or sets the Categories
        /// </summary>
        /// <value>
        /// The Categories in admin view analytics.
        /// </value>
        public string Categories { get; set; }

        /// <summary>
        /// Gets or sets the Courses
        /// </summary>
        /// <value>
        /// The Courses in admin view analytics.
        /// </value>
        public string Courses { get; set; }

        /// <summary>
        /// Gets or sets the top modules by enrollments in admin view analytics.
        /// </summary>
        /// <value>
        /// The top modules by enrollments in admin view analytics.
        /// </value>
        public string TopModulesByEnrollment { get; set; }

        /// <summary>
        /// Gets or sets the top modules by completion in admin view analytics.
        /// </summary>
        /// <value>
        /// The top modules by completion in admin view analytics.
        /// </value>
        public string TopModulesByCompletion { get; set; }

        /// <summary>
        /// Gets or sets the modules with no enrollments in admin view analytics.
        /// </summary>
        /// <value>
        /// The modules with no enrollments in admin view analytics.
        /// </value>
        public string ModulesWithNoEnrollment { get; set; }

        /// <summary>
        /// Gets or sets the modules with zero completion in admin view analytics.
        /// </summary>
        /// <value>
        /// The modules with with zero completion in admin view analytics.
        /// </value>
        public string ModulesWithZeroCompletion { get; set; }

        /// <summary>
        /// Gets or sets the learners enrolled over time.
        /// </summary>
        /// <value>
        /// The learners enrolled over time.
        /// </value>
        public string LearnersEnrolledOverTime { get; set; }

        /// <summary>
        /// Gets or sets the course enrollments and completions over time.
        /// </summary>
        /// <value>
        /// The course enrollments and completions over time.
        /// </value>
        public string CourseEnrollmentsAndCompletionsOverTime { get; set; }

        /// <summary>
        /// Gets or sets the course enrollments and completions over time.
        /// </summary>
        /// <value>
        /// The course enrollments and completions over time.
        /// </value>
        public string ModulesNotCompletedList { get; set; }

        /// <summary>
        /// Gets or sets the course enrollments and completions over time.
        /// </summary>
        /// <value>
        /// The course enrollments and completions over time.
        /// </value>
        public string ModulesWithNoEnrollmentsList { get; set; }
    }
}