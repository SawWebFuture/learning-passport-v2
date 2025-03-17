//-------------------------------------------------------------------------------------
// <copyright file="LearningPathCourseWrapper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Newtonsoft.Json;

    /// <summary>
    /// Learning path course wrapper class.
    /// </summary>
    public class LearningPathCourseWrapper
    {
        /// <summary>
        /// Gets or sets the course identifier.
        /// </summary>
        /// <value>
        /// The course identifier.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the Learning path identifier.
        /// </summary>
        /// <value>
        /// The learning path identifier.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public int LearningPathId { get; set; }

        /// <summary>
        /// Gets or sets the course display order.
        /// </summary>
        /// <value>
        /// The course display order.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets the Learning path name.
        /// </summary>
        /// <value>
        /// The learning path name.
        /// </value>
        public string LearningPathName { get; set; }

        /// <summary>
        /// Gets or sets the Learning path name.
        /// </summary>
        /// <value>
        /// The learning path name.
        /// </value>
        public string LearningPathLocalizedNames { get; set; }

        /// <summary>
        /// Gets or sets the Learning path description.
        /// </summary>
        /// <value>
        /// The learning path description.
        /// </value>
        public string LearningPathDescription { get; set; }

        /// <summary>
        /// Gets or sets the Learning path description.
        /// </summary>
        /// <value>
        /// The learning path description.
        /// </value>
        public string LearningPathLocalizedDescriptions { get; set; }

        /// <summary>
        /// Gets or sets the Learning path defult language code.
        /// </summary>
        /// <value>
        /// The learning path default language code.
        /// </value>
        public string LearningPathDefaultLanguageCode { get; set; }

        /// <summary>
        /// Gets or sets the Learning path logo.
        /// </summary>
        /// <value>
        /// The learning path logo.
        /// </value>
        public string LearningPathLogo { get; set; }

        /// <summary>
        /// Gets or sets the value indicating whether order restriction is enabled or not.
        /// </summary>
        /// <value>
        /// The flag indicating whether order restriction is enabled or not.
        /// </value>
        public bool IsOrderRestrictionEnabled { get; set; }

        /// <summary>
        /// Gets or sets the URL of the certificate for the learning path (if applicable)
        /// </summary>
        /// <value>
        /// The URL of the certificate for the learning path
        /// </value>
        [JsonProperty(PropertyName = "certificateUrl")]
        public string CertificateUrl { get; set; }

        /// <summary>
        /// Gets or sets the status of the certificate for the learning path (enabled or not)
        /// </summary>
        /// <value>
        /// The status of the certificate
        /// </value>
        [JsonProperty(PropertyName = "certificateStatus")]
        public int CertificateStatus { get; set; }
    }
}