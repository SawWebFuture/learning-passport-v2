// ***********************************************************************
// <copyright file="CourseContent.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Model for course content
    /// </summary>
    public class CourseContent
    {
        /// <summary>
        /// Gets or sets the value of course items.
        /// </summary>
        /// <value>
        /// List of course items.
        /// </value>
        public IEnumerable<CourseContentItem> CourseItems { get; set; }

        /// <summary>
        /// Gets or sets the name of the requested course.
        /// </summary>
        /// <value>
        /// The course name.
        /// </value>
        [JsonProperty(PropertyName = "courseName", NullValueHandling = NullValueHandling.Ignore)]
        public string CourseName { get; set; }

        /// <summary>
        /// Gets or sets the course description.
        /// </summary>
        /// <value>
        /// The course description.
        /// </value>
        [JsonProperty(PropertyName = "courseDescription", NullValueHandling = NullValueHandling.Ignore)]
        public string CourseDescription { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the value of LearningFlowType is set.
        /// </summary>
        /// <value>
        /// Learning Flow Type status.
        /// </value>
        public bool LearningFlowType { get; set; }

        /// <summary>
        /// Gets or sets the URL of the feedback form
        /// </summary>
        /// <value>
        /// Feedback form URL
        /// </value>
        [JsonProperty(PropertyName = "FeedbackFormUrl", NullValueHandling = NullValueHandling.Ignore)]
        public string FeedbackFormUrl { get; set; }

        /// <summary>
        /// Gets or sets the language of the course
        /// </summary>
        [JsonProperty(PropertyName = "ContentLanguage", NullValueHandling = NullValueHandling.Ignore)]
        public string ContentLanguage { get; set; }

        /// <summary>
        /// Gets or sets the thumbnail url of the course
        /// </summary>
        [JsonProperty(PropertyName = "CourseImage", NullValueHandling = NullValueHandling.Ignore)]
        public string CourseImage { get; set; }

        /// <summary>
        /// Gets or sets the flag value for whether certificate is enabled for the course or not
        /// </summary>
        [JsonProperty(PropertyName = "IsCertificateEnabled", NullValueHandling = NullValueHandling.Ignore)]
        public bool IsCertificateEnabled { get; set; }
    }
}