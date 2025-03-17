// <copyright file="CertificatesFixQueueMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace TaskAutomationFunction.Models
{
    /// <summary>
    /// Model for CertificateMessagesFix Queue Message
    /// </summary>
    public class CertificatesFixQueueMessage
    {
        /// <summary>
        /// Course Certificates to process limit
        /// </summary>
        public int CourseCertificatesLimit { get; private set; }

        /// <summary>
        /// Learningpath Certificates to process limit
        /// </summary>
        public int LearningPathCertificatesLimit { get; private set; }

        /// <summary>
        /// Boolean Flag. If true, clears Azure Queue containing Certificate Generation requests
        /// </summary>
        public bool ClearQueue { get; private set; }
    }
}
