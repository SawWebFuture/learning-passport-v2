//-------------------------------------------------------------------------------------
// <copyright file="CourseEntity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Newtonsoft.Json;

    /// <summary>
    /// Course entity
    /// </summary>
    public class CourseEntity : BaseCourseModel
    {
        /// <summary>
        /// Gets or sets the completion percentage.
        /// </summary>
        /// <value>
        /// The completion percentage.
        /// </value>
        public double CompletionPercentage { get; set; }

        /// <summary>
        /// Gets or sets the number of course items
        /// </summary>
        /// <value>
        /// Number of course items in the course
        /// </value>
        public int CourseItemCount { get; set; }

        /// <summary>
        /// Gets or sets the number of published lessons
        /// </summary>
        /// <value>
        /// Number of published lessons in the course
        /// </value>
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public int PublishedLessonCount { get; set; }

        /// <summary>
        /// Gets or sets the id of last seen lesson.
        /// </summary>
        /// <value>The id of the last seen lesson in the course</value>
        public int? LastLessonID { get; set; }

        /// <summary>
        /// Gets or sets indicates whether certificate is enabled for course.
        /// </summary>
        /// <value>
        ///   <c>true</c> if certificate is enabled; otherwise, <c>false</c>.
        /// </value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsCertificateEnabled { get; set; }

        /// <summary>
        /// Gets or sets the date of completion of course.
        /// </summary>
        /// <value>The date of completion of course.</value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DateTime? CourseCompletionDate { get; set; }

        /// <summary>
        /// Gets or sets the priority of course.
        /// </summary>
        /// <value>The priority course.</value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Priority { get; set; }

        /// <summary>
        /// Gets or sets The Import content type, this indicates if course is imported from the external content provider or not, if yes 
        /// then which content provider.
        /// </summary>
        /// <value>
        /// Import content type
        /// </value>
        public ImportContentType ImportContentType { get; set; }

        /// <summary>
        /// Gets or sets The Import content URL, if course is imported from the external content provider and content provider 
        /// supports course URL then this field will be populated for the course.
        /// </summary>
        /// <value>
        /// Import content URL.
        /// </value>
        public string ImportContentURL { get; set; }

        /// <summary>
        /// Gets or sets the parent course Id of course.
        /// </summary>
        /// <value>The parent course Id of course</value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int ParentCourseId { get; set; }

        /// <summary>
        /// Gets or sets the content language of course.
        /// </summary>
        /// <value>The content language of course</value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ContentLanguage { get; set; }
    }
}