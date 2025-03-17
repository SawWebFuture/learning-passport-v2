// ***********************************************************************
// <copyright file="LearnerCourseProgress.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Learner course progress
    /// </summary>
    public class LearnerCourseProgress
    {
        /// <summary>
        /// Gets or sets the number of modules completed.
        /// </summary>
        /// <value>The number of modules completed.</value>
        public short NumberOfModulesCompleted { get; set; }

        /// <summary>
        /// Gets or sets the percent of modules completed.
        /// </summary>
        /// <value>The percent of modules completed.</value>
        public short PercentageOfModulesCompleted { get; set; }

        /// <summary>
        /// Gets or sets the number of assessments completed.
        /// </summary>
        /// <value>The number of assessments completed.</value>
        public short NumberOfAssessmentsCompleted { get; set; }

        /// <summary>
        /// Gets or sets the percent of assessments completed.
        /// </summary>
        /// <value>The percent of assessments completed.</value>
        public short PercentageOfAssessmentsCompleted { get; set; }

        /// <summary>
        /// Gets or sets the scores.
        /// </summary>
        /// <value>The assessment scores.</value>
        public string Score { get; set; }

        /// <summary>
        /// Gets or sets the time completed.
        /// </summary>
        /// <value>The time completed.</value>
        public int TimeCompleted { get; set; }
    }
}