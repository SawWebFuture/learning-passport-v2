// ***********************************************************************
// <copyright file="MediaCourseItem.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>For blob Tasks</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;

    /// <summary>
    /// Model object for holding media related metadata for AMSv3 migration
    /// </summary>
    public class MediaCourseItem
    {
        /// <summary>
        /// Gets or sets the LessonId.
        /// </summary>
        /// <value>
        /// The LessonId.
        /// </value>
        public int LessonId { get; set; }

        /// <summary>
        /// Gets or sets the CourseId.
        /// </summary>
        /// <value>
        /// The CourseId.
        /// </value>
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the serialized MediaAsset.
        /// </summary>
        /// <value>
        /// The serialized MediaAsset.
        /// </value>
        public string MediaAsset { get; set; }

        /// <summary>
        /// Gets or sets the streaming Url.
        /// </summary>
        /// <value>
        /// The streaming Url.
        /// </value>
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the ThumbnailUrl.
        /// </summary>
        /// <value>
        /// The ThumbnailUrl.
        /// </value>
        public string ThumbnailUrl { get; set; }

        /// <summary>
        /// Gets or sets the alternative media Id of the lesson (used for identifying the streaming locator)
        /// </summary>
        public Guid? AlternativeMediaId { get; set; }
    }
}