//-------------------------------------------------------------------------------------
// <copyright file="CourseCertificateGenerationMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    using System;

    /// <summary>
    /// Course certificate generation Queue Message model
    /// </summary>
    public class CourseCertificateGenerationMessage
    {
        /// <summary>
        /// Gets or sets the average score.
        /// </summary>
        public double AverageExamScore { get; set; }

        /// <summary>
        /// Gets or sets the maximum score.
        /// </summary>
        public double MaximumExamScore { get; set; }

        /// <summary>
        /// Gets or sets the course identifier.
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the user contact.
        /// </summary>
        public string UserContact { get; set; }

        /// <summary>
        /// Gets or sets the current certificate URL.
        /// </summary>
        public string CurrentCertificateUrl { get; set; }

        /// <summary>
        /// Gets or sets the criteria for elligibility of the certificate.
        /// </summary>
        public CertificateStatus CertificateEligibilityCriteria { get; set; }

        /// <summary>
        /// Gets or sets the timestamp for the certificate.
        /// </summary>
        public DateTime CertificateDateTime { get; set; }
    }
}
