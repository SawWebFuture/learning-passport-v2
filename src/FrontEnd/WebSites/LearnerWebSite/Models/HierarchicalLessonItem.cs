// ***********************************************************************
// <copyright file="HierarchicalLessonItem.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Hierarchical Lesson item
    /// </summary>
    public class HierarchicalLessonItem
    {
        /// <summary>
        /// Item title
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public string Title { get; set; }

        /// <summary>
        /// Item identifier
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public string Identifier { get; set; }

        /// <summary>
        /// Item Url
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public string Url { get; set; }

        /// <summary>
        /// file URLs
        /// </summary>
        public List<string> FileUrls { get; set; }

        /// <summary>
        /// Child items
        /// </summary>
        public List<HierarchicalLessonItem> ChildItems { get; set; }
    }
}
