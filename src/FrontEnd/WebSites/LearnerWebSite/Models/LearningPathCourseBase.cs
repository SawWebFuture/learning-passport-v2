// ***********************************************************************
// <copyright file="LearningPathCourseBase.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using Newtonsoft.Json;

    /// <summary>
    /// Learning path course mapping base class.
    /// </summary>
    public class LearningPathCourseBase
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
        /// Gets or sets the category identifier.
        /// </summary>
        /// <value>
        /// The category identifier.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public int CategoryId { get; set; }

        /// <summary>
        /// Gets or sets the course display order.
        /// </summary>
        /// <value>
        /// The course display order.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public int DisplayOrder { get; set; }
    }
}