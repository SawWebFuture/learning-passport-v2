// ***********************************************************************
// <copyright file="LearningPathCourseUpdateRequest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models.DataHolder
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Learning path courses update request entity class.
    /// </summary>
    public class LearningPathCourseUpdateRequest
    {
        /// <summary>
        /// Gets or sets the reordered courses.
        /// </summary>
        /// <value>
        /// The reordered courses.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public List<LearningPathCourse> ReorderedCourses { get; set; }

        /// <summary>
        /// Gets or sets the removed course identifiers.
        /// </summary>
        /// <value>
        /// The removed course identifiers.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public List<int> RemovedCourseIds { get; set; }

        /// <summary>
        /// Gets or sets the newly added courses.
        /// </summary>
        /// <value>
        /// The newly added courses.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public List<LearningPathCourseBase> AddedCourses { get; set; }
    }
}