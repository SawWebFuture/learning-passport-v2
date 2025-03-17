//-------------------------------------------------------------------------------------
// <copyright file="ModulesDetailsAnalytics.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Information associated to Modules in Analytics.
    /// </summary>
    public class ModulesDetailsAnalytics
    {
        /// <summary>
        /// Gets or sets the Course Name.
        /// </summary>
        /// <value>The Course Name.</value>
        public string CourseName { get; set; }

        /// <summary>
        /// Gets or sets the Number Of Lessons.
        /// </summary>
        /// <value>The Number Of Lessons.</value>
        public int NumberOfLessons { get; set; }

        /// <summary>
        /// Gets or sets the Number Of Quizzes.
        /// </summary>
        /// <value>The Number Of Quizzes.</value>
        public int NumberOfQuizzes { get; set; }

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
        public double CourseCompletionPercentage { get; set; }
    }
}