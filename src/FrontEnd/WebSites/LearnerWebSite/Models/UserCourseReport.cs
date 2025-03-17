// ***********************************************************************
// <copyright file="UserCourseReport.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Class UserCourseReport.
    /// </summary>
    public class UserCourseReport
    {
        /// <summary>
        /// Gets or sets the report entries.
        /// </summary>
        /// <value>The report entries.</value>
        public LearnerModulesProgressDetail[] ReportEntries { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has quizzes.
        /// </summary>
        /// <value><c>true</c> if this instance has quizzes; otherwise, <c>false</c>.</value>
        public bool HasQuizzes { get; set; }
    }
}