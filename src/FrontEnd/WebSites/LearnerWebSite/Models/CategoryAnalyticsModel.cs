// ***********************************************************************
// <copyright file="CategoryAnalyticsModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Category Analytics Model
    /// </summary>
    public class CategoryAnalyticsModel
    {
        /// <summary>
        /// Gets or sets the learners in category analytics.
        /// </summary>
        /// <value>
        /// The learners in category analytics.
        /// </value>
        public string LearnersInCategoryAnalytics { get; set; }

        /// <summary>
        /// Gets or sets the modules in category analytics.
        /// </summary>
        /// <value>
        /// The modules in category analytics.
        /// </value>
        public string ModulesInCategoryAnalytics { get; set; }

        /// <summary>
        /// Gets or sets the top modules by enrollments in category analytics.
        /// </summary>
        /// <value>
        /// The top modules by enrollments in category analytics.
        /// </value>
        public string TopModulesByEnrollment { get; set; }

        /// <summary>
        /// Gets or sets the top modules by completion in category analytics.
        /// </summary>
        /// <value>
        /// The top modules by completion in category analytics.
        /// </value>
        public string TopModulesByCompletion { get; set; }

        /// <summary>
        /// Gets or sets the modules with no enrollment in category analytics.
        /// </summary>
        /// <value>
        /// The modules with no enrollment in category analytics.
        /// </value>
        public string ModulesWithNoEnrollment { get; set; }

        /// <summary>
        /// Gets or sets the modules with zero completion in category analytics.
        /// </summary>
        /// <value>
        /// The modules with zero completion in category analytics.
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