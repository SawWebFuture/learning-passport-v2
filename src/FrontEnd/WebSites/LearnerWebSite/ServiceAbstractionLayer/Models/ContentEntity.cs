// ***********************************************************************
// <copyright file="ContentEntity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Class ContentEntity
    /// </summary>
    public class ContentEntity
    {
        /// <summary>
        /// Gets or sets the offer courses
        /// </summary>
        [JsonProperty(PropertyName = "Categories", Required = Required.Always)]
        public List<CategoryEntity> CategoryEntityList { get; set; }

        /// <summary>
        /// Gets or sets the Learning paths
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<LearningPathResponseEntity> LearningPaths { get; set; }

        /// <summary>
        /// Gets or sets the user certificates count
        /// </summary>
        public int certificatesCount { get; set; }
    }
}