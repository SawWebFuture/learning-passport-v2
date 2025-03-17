// ***********************************************************************
// <copyright file="RemoveCourseItem.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// Class Remove Course Item
    /// </summary>
    public class RemoveCourseItem
    {
        /// <summary>
        /// Gets or sets Course Item Id
        /// </summary>
        [JsonProperty(PropertyName = "courseItemId", Required = Required.Always)]
        public int CourseItemId { get; set; }

        /// <summary>
        /// Gets or sets Title
        /// </summary>
        [JsonProperty(PropertyName = "title", Required = Required.Always)]
        public string Title { get; set; }
    }
}