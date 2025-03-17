// ***********************************************************************
// <copyright file="ContentKeyPolicyCertDetails.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Model class representing the access policy certificate details for a video lesson.
    /// </summary>
    public class ContentKeyPolicyCertDetails
    {
        /// <summary>
        /// Gets or sets the course id.
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets error detail in retrieving content key policy cert.
        /// </summary>
        public string Error { get; set; }

        /// <summary>
        /// Gets or sets the content key policy certificate thumbprint.
        /// </summary>
        public string CertificateThumbprint { get; set; }
    }
}
