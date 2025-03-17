// ***********************************************************************
// <copyright file="CourseAssessmentsProgress.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

[module: System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.DocumentationRules", "*", Justification = "Suppression is OK here.")]

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Represents the assessments progress of a learner
    /// </summary>
    public class CourseAssessmentsProgress
    {
        /// <summary>
        /// Gets or sets the learner id.
        /// </summary>
        /// <value>The learner id.</value>
        public int LearnerId { get; set; }

        /// <summary>
        /// Gets or sets the name of the learner.
        /// </summary>
        /// <value>The name of the learner.</value>
        public string LearnerName { get; set; }

        /// <summary>
        /// Gets or sets the percentage of assessments completed.
        /// </summary>
        /// <value>The percentage of assessments completed.</value>
        public decimal PercentageOfAssessmentsCompleted { get; set; }

        /// <summary>
        /// Gets or sets the total number of assessments.
        /// </summary>
        /// <value>The total number of assessments.</value>
        public int TotalNumberOfAssessments { get; set; }

        /// <summary>
        /// Gets or sets the total score.
        /// </summary>
        /// <value>The total score.</value>
        public decimal TotalScore { get; set; }
    }
}