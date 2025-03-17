//-------------------------------------------------------------------------------------
// <copyright file="LearnerPerformanceCategoryAnalytics.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Information associated to  Learner Performance in Category Analytics.
    /// </summary>
    public class LearnerPerformanceCategoryAnalytics
    {
        /// <summary>
        /// Gets or sets the Learner Email.
        /// </summary>
        /// <value>The Learner Email.</value>
        public string LearnerEmail { get; set; }

        /// <summary>
        /// Gets or sets the Course Enrolment.
        /// </summary>
        /// <value>The Course Enrolment.</value>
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
        public string CourseCompletionPercentage { get; set; }

        /// <summary>
        /// Gets or sets the Average Quiz Score Percentage.
        /// </summary>
        /// <value>The Average Quiz Score Percentage.</value>
        public string AverageQuizScorePercentage { get; set; }
    }
}