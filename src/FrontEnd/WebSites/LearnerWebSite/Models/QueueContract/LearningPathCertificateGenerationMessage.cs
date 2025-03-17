//-------------------------------------------------------------------------------------
// <copyright file="LearningPathCertificateGenerationMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    using System;

    /// <summary>
    /// Learning Path Certificate generation Queue Message model
    /// </summary>
    public class LearningPathCertificateGenerationMessage
    {
        /// <summary>
        /// Gets or sets the learning path identifier.
        /// </summary>
        public int LearningPathId { get; set; }

        /// <summary>
        /// Gets or sets the user contact.
        /// </summary>
        public string UserContact { get; set; }

        /// <summary>
        /// Gets or sets the current certificate URL.
        /// </summary>
        public string CurrentCertificateUrl { get; set; }

        /// <summary>
        /// Gets or sets the timestamp for the certificate.
        /// </summary>
        public DateTime CertificateDateTime { get; set; }

        /// <summary>
        /// Gets or sets the current language code.
        /// </summary>
        /// <value>
        /// The current language code.
        /// </value>
        public string CurrentLanguageCode { get; set; }
    }
}
