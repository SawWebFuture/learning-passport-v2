// ***********************************************************************
// <copyright file="LearningPathLocalizedMetadata.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// Learning Path Metadata class.
    /// </summary>
    public class LearningPathLocalizedMetadata
    {
        /// <summary>
        /// Gets or sets the Learning path name.
        /// </summary>
        /// <value>
        /// The learning path name.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Learning path description.
        /// </summary>
        /// <value>
        /// The learning path description.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the localized Learning path name.
        /// </summary>
        /// <value>
        /// The localized learning path name.
        /// </value>
        public string LocalizedNames { get; set; }

        /// <summary>
        /// Gets or sets the localized Learning path description.
        /// </summary>
        /// <value>
        /// The localized learning path description.
        /// </value>
        public string LocalizedDescriptions { get; set; }

        /// <summary>
        /// Gets or sets the default language code.
        /// </summary>
        /// <value>
        /// The default language code.
        /// </value>
        public string DefaultLanguageCode { get; set; }

        /// <summary>
        /// Gets or sets the Learning path icon file URL.
        /// </summary>
        /// <value>
        /// The learning path icon File URL.
        /// </value>
        [JsonProperty(PropertyName = "Logo")]
        public string IconFileUrl { get; set; }

        /// <summary>
        /// Gets or sets the learning path certificate status. (If certificate is enabled or not for the learning path)
        /// </summary>
        /// <value>
        /// The learning path certificate status.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public byte CertificateStatus { get; set; }

        /// <summary>
        /// Gets or sets the Certificate template identifier.
        /// </summary>
        /// <value>
        /// The  Certificate template identifier.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public int CertificateTemplateId { get; set; }

        /// <summary>
        /// Gets or sets the Certificate template identifier.
        /// </summary>
        /// <value>
        /// The  Certificate template identifier.
        /// </value>
        public string LocalizedCertificateTemplateIds { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether order restriction is enabled or not.
        /// </summary>
        /// <value>
        /// The flag depicting whether certificate is enabled or not.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public bool OrderRestrictionEnabled { get; set; }

        /// <summary>
        /// Gets or sets the Organization identifier.
        /// </summary>
        /// <value>
        /// The organization identifier.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public int OrganizationId { get; set; }
    }
}