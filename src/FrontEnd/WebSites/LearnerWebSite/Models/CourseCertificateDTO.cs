// ***********************************************************************
// <copyright file="CourseCertificateDTO.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using Newtonsoft.Json;

    /// <summary>
    /// Class CourseCertificateDTO
    /// </summary>
    public class CourseCertificateDTO
    {
        /// <summary>
        /// Gets or sets the course identifier
        /// </summary>
        [JsonProperty(PropertyName = "courseId", Required = Required.Always)]
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the course name
        /// </summary>
        [JsonProperty(PropertyName = "courseName", Required = Required.Always)]
        public string CourseName { get; set; }

        /// <summary>
        /// Gets or sets the certificate URL
        /// </summary>
        [JsonProperty(PropertyName = "url", Required = Required.Always)]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the certificate generation timestamp in UTC
        /// </summary>
        [JsonProperty(PropertyName = "generatedAt", Required = Required.Always)]
        public DateTime GeneratedAt { get; set; }

        /// <summary>
        /// Gets or sets the certificate status
        /// </summary>
        [JsonProperty(PropertyName = "certificateStatus", Required = Required.Always)]
        public int CertificateStatus { get; set; }
    }
}