// <copyright file="LearnerCourseCertificate.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;

    /// <summary>
    /// Model for Learner Course Certificate
    /// </summary>
    public class LearnerCourseCertificate
    {
        /// <summary>
        /// Gets or sets the course certificate status.
        /// </summary>
        /// <value>
        /// The course certificate status.
        /// </value>
        public byte CourseCertificateStatus { get; set; }

        /// <summary>
        /// Gets or sets the course completion status.
        /// </summary>
        /// <value>
        /// The course completion status.
        /// </value>
        public byte CourseCompletionStatus { get; set; }

        /// <summary>
        /// Gets or sets the learner course certificate status.
        /// </summary>
        /// <value>
        /// The learner course certificate status.
        /// </value>
        public byte LearnerCourseCertificateStatus { get; set; }

        /// <summary>
        /// Gets or sets the certificate URL.
        /// </summary>
        /// <value>
        /// The certificate URL.
        /// </value>
        public string CertificateUrl { get; set; }

        /// <summary>
        /// Gets or sets the exam score
        /// </summary>
        /// <value>
        /// Learner's exam score
        /// </value>
        public double ExamScore { get; set; }

        /// <summary>
        /// Gets or sets the change datetime.
        /// </summary>
        /// <value>
        /// The change datetime.
        /// </value>
        public DateTime ChangeDatetime { get; set; }

        /// <summary>
        /// Gets or sets the name of the course.
        /// </summary>
        /// <value>
        /// The name of the course.
        /// </value>
        public string CourseName { get; set; }
    }
}