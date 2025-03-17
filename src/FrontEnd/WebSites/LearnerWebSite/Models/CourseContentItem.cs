//-------------------------------------------------------------------------------------
// <copyright file="CourseContentItem.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// Course content item class
    /// </summary>
    public class CourseContentItem
    {
        /// <summary>
        /// Gets or sets the course item identifier.
        /// </summary>
        /// <value>
        /// The course item identifier.
        /// </value>
        public int CourseItemId { get; set; }

        /// <summary>
        /// Gets or sets the type of the item.
        /// </summary>
        /// <value>
        /// The type of the item.
        /// </value>
        public string ItemType { get; set; }

        /// <summary>
        /// Gets or sets the display order.
        /// </summary>
        /// <value>
        /// The display order.
        /// </value>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets the data.
        /// </summary>
        /// <value>
        /// The data.
        /// </value>
        public object Data { get; set; }

        /// <summary>
        /// Gets or sets the completion percentage.
        /// </summary>
        /// <value>
        /// The completion percentage.
        /// </value>
        public double CompletionPercentage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is published.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is published; otherwise, <c>false</c>.
        /// </value>
        public bool IsPublished { get; set; }

        /// <summary>
        /// Gets or sets a value for the video progress duration.
        /// </summary>
        /// <value>
        /// video progress duration
        /// </value>
        public int VideoProgressDuration { get; set; }

        /// <summary>
        /// Gets or sets unique id for the course item.
        /// </summary>
        public string Uuid { get; set; }

        /// <summary>
        /// Gets or sets the metadata.
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Metadata { get; set; }
    }
}