// ***********************************************************************
// <copyright file="LearningPathLocalizedUIMetadataResponseEntity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// Learning Path Metadata response entity class.
    /// </summary>
    public class LearningPathLocalizedUIMetadataResponseEntity : LearningPathLocalizedUIMetadata
    {
        /// <summary>
        /// Gets or sets the Learning path identifier.
        /// </summary>
        /// <value>
        /// The learning path identifier.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the learning path organization name.
        /// </summary>
        /// <value>
        /// The learning path organization name.
        /// </value>
        public string OrganizationName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has edit access.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance has edit access; otherwise, <c>false</c>.
        /// </value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool HasEditAccess { get; set; } = true;
    }
}