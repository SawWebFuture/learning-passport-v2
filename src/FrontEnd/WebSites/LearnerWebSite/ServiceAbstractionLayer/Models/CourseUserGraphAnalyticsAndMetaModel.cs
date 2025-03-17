// ***********************************************************************
// <copyright file="CourseUserGraphAnalyticsAndMetaModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// Course user graph analytics and course meta model.
    /// </summary>
    public class CourseUserGraphAnalyticsAndMetaModel
    {
        /// <summary>
        /// Gets or sets the learners enrolled over time.
        /// </summary>
        /// <value>
        /// The learners enrolled over time.
        /// </value>
        public string LearnersEnrolledOverTime { get; set; }

        /// <summary>
        /// Gets or sets the course enrollments and completions over time.
        /// </summary>
        /// <value>
        /// The course enrollments and completions over time.
        /// </value>
        public string CourseEnrollmentsAndCompletionsOverTime { get; set; }

        /// <summary>
        /// Gets or sets the course name.
        /// </summary>
        /// <value>
        /// The course name.
        /// </value>
        [JsonProperty(PropertyName = "courseName", Required = Required.Always)]
        public string CourseName { get; set; }

        /// <summary>
        /// Gets or sets the number of learners enrolled.
        /// </summary>
        /// <value>
        /// The learners enrolled.
        /// </value>
        [JsonProperty(PropertyName = "learnersEnrolled", Required = Required.Always)]
        public int LearnersEnrolled { get; set; }

        /// <summary>
        /// Gets or sets the number of course completions.
        /// </summary>
        /// <value>
        /// The course completions.
        /// </value>
        [JsonProperty(PropertyName = "courseCompletions", Required = Required.Always)]
        public int CourseCompletions { get; set; }

        /// <summary>
        /// Gets or sets the offer name.
        /// </summary>
        /// <value>
        /// The offer name.
        /// </value>
        [JsonProperty(PropertyName = "offerName", Required = Required.Always)]
        public string OfferName { get; set; }

        /// <summary>
        /// Gets or sets the course identifier.
        /// </summary>
        /// <value>
        /// The course identifier.
        /// </value>
        [JsonProperty(PropertyName = "courseId", Required = Required.Always)]
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the offer Identifier.
        /// </summary>
        /// <value>
        /// The offer identifier.
        /// </value>
        [JsonProperty(PropertyName = "offerId", Required = Required.Always)]
        public int OfferId { get; set; }
    }
}