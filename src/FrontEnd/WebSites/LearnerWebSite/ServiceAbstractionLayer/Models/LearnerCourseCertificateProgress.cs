//-------------------------------------------------------------------------------------
// <copyright file="LearnerCourseCertificateProgress.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System;

    /// <summary>
    /// Contact Model
    /// </summary>
    public class LearnerCourseCertificateProgress
    {
        /// <summary>
        /// Gets or sets the change date time.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public DateTime ChangeDatetime { get; set; }

        /// <summary>
        /// Gets or sets the current certificate URL.
        /// </summary>
        public string CurrentCertificateUrl { get; set; }

        /// <summary>
        /// Gets or sets the maximum among all exam scores.
        /// </summary>
        public double MaximumExamScore { get; set; }

        /// <summary>
        /// Gets or sets the average of all exam scores.
        /// </summary>
        public double AverageExamScore { get; set; }

        /// <summary>
        /// Gets or sets the count of exams.
        /// </summary>
        public int ExamCount { get; set; }
    }
}