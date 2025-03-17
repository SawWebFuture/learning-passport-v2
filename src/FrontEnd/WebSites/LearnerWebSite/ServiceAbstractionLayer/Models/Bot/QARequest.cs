// ***********************************************************************
// <copyright file="QARequest.cs" company="Microsoft Corporation">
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
    /// Data holder for parsing the API request
    /// </summary>
    public class QARequest 
    {
        /// <summary>
        /// Gets or sets the course item id.
        /// </summary>
        /// <value>
        /// The course item id
        /// </value>
        [JsonProperty(PropertyName = "courseItemId", Required = Required.Always)]
        public int CourseItemId { get; set; }

        /// <summary>
        /// Gets or sets the course id.
        /// </summary>
        /// <value>
        /// The course id
        /// </value>
        [JsonProperty(PropertyName = "courseId", Required = Required.Always)]
        public int CourseId { get; set; }
    }
}