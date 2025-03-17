// ***********************************************************************
// <copyright file="QuizAnalyticsModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// Quiz analytcis model for course
    /// </summary>
    public class QuizAnalyticsModel
    {
        /// <summary>
        /// Gets or sets the quizzes in course analytics.
        /// </summary>
        /// <value>
        /// The quizzes in course analytics.
        /// </value>
        public string QuizzesInCourseAnalytics { get; set; }

        /// <summary>
        /// Gets or sets the number of quizzes.
        /// </summary>
        /// <value>
        /// The quizzes count.
        /// </value>
        [JsonProperty(PropertyName = "quizzesCount", Required = Required.Always)]
        public int QuizzesCount { get; set; }
    }
}