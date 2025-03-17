// ***********************************************************************
// <copyright file="LearningPathCourse.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using Newtonsoft.Json;

    /// <summary>
    /// Learning path course mapping class.
    /// </summary>
    public class LearningPathCourse : LearningPathCourseBase
    {
        /// <summary>
        /// Gets or sets the Learning path course mapping identifier.
        /// </summary>
        /// <value>
        /// The learning path course mapping identifier.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public int MappingId { get; set; }

        /// <summary>
        /// Gets or sets the course name.
        /// </summary>
        /// <value>
        /// The course name.
        /// </value>
        public string CourseName { get; set; }

        /// <summary>
        /// Gets or sets the category name.
        /// </summary>
        /// <value>
        /// The category name.
        /// </value>
        public string CategoryName { get; set; }

        /// <summary>
        /// Gets or sets the localized category names.
        /// </summary>
        /// <value>
        /// The localized category names.
        /// </value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LocalizedCategoryNames { get; set; }

        /// <summary>
        /// Gets or sets the number of published lessons of the course.
        /// </summary>
        /// <value>
        /// The number of published lessons of the course.
        /// </value>
        public int NumPublishedLessons { get; set; }

        /// <summary>
        /// Gets or sets the number of published quizes of the course.
        /// </summary>
        /// <value>
        /// The number of published quizes of the course.
        /// </value>
        public int NumPublishedQuizes { get; set; }

        /// <summary>
        /// Gets or sets the category thumbnail URL.
        /// </summary>
        /// <value>
        /// The category thumbnail URL.
        /// </value>
        public string CategoryThumbnailUrl { get; set; }

        /// <summary>
        /// Gets or sets the course thumbnail URL.
        /// </summary>
        /// <value>
        /// The course thumbnail URL.
        /// </value>
        public string CourseThumbnailUrl { get; set; }

        /// <summary>
        /// Gets or sets the course priority.
        /// </summary>
        /// <value>
        /// The course priority.
        /// </value>
        public string Priority { get; set; }
    }
}