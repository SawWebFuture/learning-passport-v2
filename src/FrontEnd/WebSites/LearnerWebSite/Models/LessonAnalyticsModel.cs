// ***********************************************************************
// <copyright file="LessonAnalyticsModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// Lesson analytcis model for course
    /// </summary>
    public class LessonAnalyticsModel
    {
        /// <summary>
        /// Gets or sets the lessons in course analytics.
        /// </summary>
        /// <value>
        /// The lessons in course analytics.
        /// </value>
        public string LessonsInCourseAnalytics { get; set; }

        /// <summary>
        /// Gets or sets the number of lessons.
        /// </summary>
        /// <value>
        /// The lessons count.
        /// </value>
        [JsonProperty(PropertyName = "lessonsCount", Required = Required.Always)]
        public int LessonsCount { get; set; }
    }
}