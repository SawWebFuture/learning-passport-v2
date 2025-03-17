// ***********************************************************************
// <copyright file="LearningPathCertificateLocalizedDTO.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using Newtonsoft.Json;

    /// <summary>
    /// Class LearningPathCertificateDTO
    /// </summary>
    public class LearningPathCertificateLocalizedDTO
    {
        /// <summary>
        /// Gets or sets the learning path identifier
        /// </summary>
        [JsonProperty(PropertyName = "learningPathId", Required = Required.Always)]
        public int LearningPathId { get; set; }

        /// <summary>
        /// Gets or sets the learning path name
        /// </summary>
        [JsonProperty(PropertyName = "learningPathName", Required = Required.Always)]
        public string LearningPathName { get; set; }

        /// <summary>
        /// Gets or sets the learning path name
        /// </summary>
        [JsonProperty(PropertyName = "localizedLearningPathNames", Required = Required.Always)]
        public string LocalizedLearningPathNames { get; set; }

        /// <summary>
        /// Gets or sets the learning path name
        /// </summary>
        [JsonProperty(PropertyName = "learningPathDefaultLanguageCode", Required = Required.Always)]
        public string LearningPathDefaultLanguageCode { get; set; }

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