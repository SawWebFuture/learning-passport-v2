// ***********************************************************************
// <copyright file="CourseAnalyticsModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    /// <summary>
    /// Course Analytics Model
    /// </summary>
    public class CourseAnalyticsModel
    {
        /// <summary>
        /// Gets or sets the learners in course analytics.
        /// </summary>
        /// <value>
        /// The learners in course analytics.
        /// </value>
        public string LearnersInCourseAnalytics { get; set; }

        /// <summary>
        /// Gets or sets the lessons in course analytics.
        /// </summary>
        /// <value>
        /// The lessons in course analytics.
        /// </value>
        public string LessonsInCourseAnalytics { get; set; }

        /// <summary>
        /// Gets or sets the quiz in course analytics.
        /// </summary>
        /// <value>
        /// The quiz in course analytics.
        /// </value>
        public string QuizInCourseAnalytics { get; set; }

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
    }
}