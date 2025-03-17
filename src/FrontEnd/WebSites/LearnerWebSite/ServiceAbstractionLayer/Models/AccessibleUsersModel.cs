// ***********************************************************************
// <copyright file="AccessibleUsersModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// All Accessible Users For Reports Model
    /// </summary>
    public class AccessibleUsersModel
    {
        /// <summary>
        /// Gets or sets the course analytics model.
        /// </summary>
        /// <value>
        /// The course analytics model.
        /// </value>
        [JsonProperty(PropertyName = "model", Required = Required.Always)]
        public CourseAnalyticsModel Model { get; set; }

        /// <summary>
        /// Gets or sets the course name.
        /// </summary>
        /// <value>
        /// The course name.
        /// </value>
        [JsonProperty(PropertyName = "courseName", Required = Required.Always)]
        public string CourseName { get; set; }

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

        /// <summary>
        /// Gets or sets the offer name.
        /// </summary>
        /// <value>
        /// The offer name.
        /// </value>
        [JsonProperty(PropertyName = "offerName", Required = Required.Always)]
        public string OfferName { get; set; }

        /// <summary>
        /// Gets or sets the number of lessons.
        /// </summary>
        /// <value>
        /// The lessons count.
        /// </value>
        [JsonProperty(PropertyName = "lessonsCount", Required = Required.Always)]
        public int LessonsCount { get; set; }

        /// <summary>
        /// Gets or sets the number of quizzes.
        /// </summary>
        /// <value>
        /// The quizzes count.
        /// </value>
        [JsonProperty(PropertyName = "quizzesCount", Required = Required.Always)]
        public int QuizzesCount { get; set; }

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
    }
}