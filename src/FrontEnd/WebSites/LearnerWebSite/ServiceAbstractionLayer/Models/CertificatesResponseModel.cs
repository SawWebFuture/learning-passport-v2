// ***********************************************************************
// <copyright file="CertificatesResponseModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Class CertificatesResponseModel
    /// </summary>
    public class CertificatesResponseModel
    {
        /// <summary>
        /// Gets or sets the course certificates
        /// </summary>
        [JsonProperty(PropertyName = "courseCertificates", Required = Required.Always)]
        public List<CourseCertificateDTO> CourseCertificates { get; set; }

        /// <summary>
        /// Gets or sets the learning path certificates
        /// </summary>
        [JsonProperty(PropertyName = "learningPathCertificates", Required = Required.Always)]
        public List<LearningPathCertificateDTO> LearningPathCertificates { get; set; }
    }
}