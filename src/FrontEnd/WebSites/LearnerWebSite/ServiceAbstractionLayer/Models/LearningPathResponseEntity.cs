//-------------------------------------------------------------------------------------
// <copyright file="LearningPathResponseEntity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System;
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Learning path course response wrapper class.
    /// </summary>
    public class LearningPathResponseEntity
    {
        /// <summary>
        /// Gets or sets the Learning path identifier.
        /// </summary>
        /// <value>
        /// The learning path identifier.
        /// </value>
        [JsonProperty(PropertyName = "id", Required = Required.Always)]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Learning path name.
        /// </summary>
        /// <value>
        /// The learning path name.
        /// </value>
        [JsonProperty(PropertyName = "name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Learning path description.
        /// </summary>
        /// <value>
        /// The learning path description.
        /// </value>
        [JsonProperty(PropertyName = "description")]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the Learning path logo.
        /// </summary>
        /// <value>
        /// The learning path logo.
        /// </value>
        [JsonProperty(PropertyName = "logo")]
        public string Logo { get; set; }

        /// <summary>
        /// Gets or sets the Learning path priority.
        /// </summary>
        /// <value>
        /// The learning path priority.
        /// </value>
        [JsonProperty(PropertyName = "priority")]
        public string Priority { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether order restriction is enabled or not.
        /// </summary>
        /// <value>
        /// The flag indicating whether order restriction is enabled or not.
        /// </value>
        [JsonProperty(PropertyName = "isOrderRestrictionEnabled")]
        public bool IsOrderRestrictionEnabled { get; set; }

        /// <summary>
        /// Gets or sets the completion percentage of the Learning path.
        /// </summary>
        /// <value>
        /// The completion percentage of the Learning path.
        /// </value>
        [JsonProperty(PropertyName = "completionPercentage")]
        public double CompletionPercentage { get; set; }

        /// <summary>
        /// Gets or sets the list of admin enrolled course identifiers inside the learning path.
        /// </summary>
        /// <value>
        /// The list of admin enrolled course identifiers inside the learning path.
        /// </value>
        [JsonProperty(PropertyName = "adminEnrolledCourseIds", NullValueHandling = NullValueHandling.Ignore)]
        public List<int> AdminEnrolledCourseIds { get; set; }

        /// <summary>
        /// Gets or sets the list of course identifiers inside the learning path.
        /// </summary>
        /// <value>
        /// The list of course identifiers inside the learning path.
        /// </value>
        [JsonProperty(PropertyName = "courses", NullValueHandling = NullValueHandling.Ignore)]
        public List<LearningPathCourseEntity> Courses { get; set; }

        /// <summary>
        /// Gets or sets the URL of the certificate for the learning path (if applicable)
        /// </summary>
        /// <value>
        /// The URL of the certificate for the learning path
        /// </value>
        [JsonProperty(PropertyName = "certificateUrl")]
        public string CertificateUrl { get; set; }

        /// <summary>
        /// Gets or sets the status of the certificate for the learning path (enabled or not)
        /// </summary>
        /// <value>
        /// The status of the certificate
        /// </value>
        [JsonProperty(PropertyName = "certificateStatus")]
        public int CertificateStatus { get; set; }

        /// <summary>
        /// Learning Path Course entity
        /// </summary>
        public class LearningPathCourseEntity : BaseCourseModel
        {
            /// <summary>
            /// Gets or sets the completion percentage.
            /// </summary>
            /// <value>
            /// The completion percentage.
            /// </value>
            public double CompletionPercentage { get; set; }

            /// <summary>
            /// Gets or sets the number of published lessons
            /// </summary>
            /// <value>
            /// Number of published lessons in the course
            /// </value>
            public int PublishedLessonCount { get; set; }

            /// <summary>
            /// Gets or sets the id of last seen lesson.
            /// </summary>
            /// <value>The id of the last seen lesson in the course</value>
            public int? LastLessonID { get; set; }

            /// <summary>
            /// Indicates whether certificate is enabled for course.
            /// </summary>
            /// <value>
            ///   <c>true</c> if certificate is enabled; otherwise, <c>false</c>.
            /// </value>
            public bool? IsCertificateEnabled { get; set; }

            /// <summary>
            /// Gets or sets the date of completion of course.
            /// </summary>
            /// <value>The date of completion of course.</value>
            public DateTime? CourseCompletionDate { get; set; }

            /// <summary>
            /// Gets or sets the priority of course.
            /// </summary>
            /// <value>The priority course.</value>
            public string Priority { get; set; }

            /// <summary>
            /// Gets or sets the parent category identifier.
            /// </summary>
            /// <value>The parent category identifier.</value>
            public int CategoryId { get; set; }

            /// <summary>
            /// Gets or sets the parent category name.
            /// </summary>
            /// <value>The parent category name.</value>
            public string CategoryName { get; set; }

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
        }
    }
}