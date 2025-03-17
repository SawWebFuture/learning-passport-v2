// ***********************************************************************
// <copyright file="LearnerReportCardModuleDetails.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Module details of learner report card.
    /// </summary>
    public class LearnerReportCardModuleDetails
    {
        /// <summary>
        /// Gets or sets the module identifier.
        /// </summary>
        public int ModuleId { get; set; }

        /// <summary>
        /// Gets or sets the module name.
        /// </summary>
        public string ModuleName { get; set; }

        /// <summary>
        /// Gets or sets the enrollment date.
        /// </summary>
        public string EnrolledOn { get; set; }

        /// <summary>
        /// Gets or sets the average quiz score percentage as string.
        /// </summary>
        public string AverageQuizScorePercentage { get; set; }

        /// <summary>
        /// Gets or sets the average quiz score percentage.
        /// </summary>
        public float AvgQuizScoreStr { get; set; }

        /// <summary>
        /// Gets or sets the module completion percentage.
        /// </summary>
        public float ModuleCompletionPercentage { get; set; }

        /// <summary>
        /// Gets or sets the number of quizzes taken.
        /// </summary>
        public int NumberOfQuizzesTaken { get; set; }

        /// <summary>
        /// Gets or sets the number of quizzes in the module.
        /// </summary>
        public int NumberOfQuizzesInModule { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether course is blocked.
        /// </summary>
        public bool IsBlocked { get; set; }

        /// <summary>
        /// Gets or sets a priority of the course.
        /// </summary>
        public string CoursePriority { get; set; }

        /// <summary>
        /// Gets or sets parent course Id of the course.
        /// </summary>
        public int ParentCourseId { get; set; }

        /// <summary>
        /// Gets or sets the completion date.
        /// </summary>
        public string CompletedOn { get; set; }
    }
}
