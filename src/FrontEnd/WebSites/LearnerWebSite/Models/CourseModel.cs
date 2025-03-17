//-------------------------------------------------------------------------------------
// <copyright file="CourseModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    using System;

    /// <summary>
    /// Course Model class
    /// </summary>
    public class CourseModel : BaseCourseModel
    {
        /// <summary>
        /// Gets or sets the KC progress.
        /// </summary>
        /// <value>
        /// The KC progress.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Kc", Justification = "Case is correct")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Kc", Justification = "Spelled correctly")]
        public int KcProgress { get; set; }

        /// <summary>
        /// Gets or sets the lesson progress.
        /// </summary>
        /// <value>
        /// The lesson progress.
        /// </value>
        public int LessonProgress { get; set; }

        /// <summary>
        /// Gets or sets the score.
        /// </summary>
        /// <value>
        /// The score.
        /// </value>
        public string Score { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has edit access.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance has edit access; otherwise, <c>false</c>.
        /// </value>
        public bool HasEditAccess { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is published.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is published; otherwise, <c>false</c>.
        /// </value>
        public bool IsPublished { get; set; }

        /// <summary>
        /// Gets or sets the organization identifier.
        /// </summary>
        /// <value>
        /// The organization identifier.
        /// </value>
        public int OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the course start date.
        /// </summary>
        /// <value>
        /// The course start date.
        /// </value>
        public DateTime CourseStartDate { get; set; }

        /// <summary>
        /// Gets or sets the course end date.
        /// </summary>
        /// <value>
        /// The course end date.
        /// </value>
        public DateTime CourseEndDate { get; set; }

        /// <summary>
        /// Gets or sets the certificate URL.
        /// </summary>
        /// <value>
        /// The certificate URL.
        /// </value>
        public string CertificateUrl { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has quiz.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance has quiz; otherwise, <c>false</c>.
        /// </value>
        public bool HasQuiz { get; set; }

        /// <summary>
        /// Gets or sets the course completion percentage.
        /// </summary>
        /// <value>
        /// The Course Completion Percentage
        /// </value>
        public double CourseCompletionPercentage { get; set; }
    }
}