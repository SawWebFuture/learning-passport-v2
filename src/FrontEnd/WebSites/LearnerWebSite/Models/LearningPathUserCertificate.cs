// <copyright file="LearningPathUserCertificate.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;

    /// <summary>
    /// Model for Learning Path User Certificate
    /// </summary>
    public class LearningPathUserCertificate
    {
        /// <summary>
        /// Gets or sets the learning path certificate status. (If certificate is enabled or not for the learning path)
        /// </summary>
        /// <value>
        /// The learning path certificate status.
        /// </value>
        public byte LearningPathCertificateStatus { get; set; }

        /// <summary>
        /// Gets or sets the learning path completion status.
        /// </summary>
        /// <value>
        /// The learning path completion status.
        /// </value>
        public byte LearningPathCompletionStatus { get; set; }

        /// <summary>
        /// Gets or sets the learning path user certificate status.
        /// </summary>
        /// <value>
        /// The learning user path certificate status.
        /// </value>
        public byte LearningPathUserCertificateStatus { get; set; }

        /// <summary>
        /// Gets or sets the certificate URL.
        /// </summary>
        /// <value>
        /// The certificate URL.
        /// </value>
        public string CertificateUrl { get; set; }

        /// <summary>
        /// Gets or sets the change datetime.
        /// </summary>
        /// <value>
        /// The change datetime.
        /// </value>
        public DateTime ChangeDatetime { get; set; }

        /// <summary>
        /// Gets or sets the name of the learning path.
        /// </summary>
        /// <value>
        /// The name of the learning path.
        /// </value>
        public string LearningPathName { get; set; }
    }
}