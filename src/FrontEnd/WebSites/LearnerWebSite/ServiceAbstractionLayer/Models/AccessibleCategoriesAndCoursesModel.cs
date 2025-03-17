// ***********************************************************************
// <copyright file="AccessibleCategoriesAndCoursesModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// All Accessible Users For Reports Model
    /// </summary>
    public class AccessibleCategoriesAndCoursesModel
    {
        /// <summary>
        /// Gets or sets the admin view analytics model.
        /// </summary>
        /// <value>
        /// The analytics model.
        /// </value>
        [JsonProperty(PropertyName = "model", Required = Required.Always)]
        public AdminViewAnalyticsModel Model { get; set; }

        /// <summary>
        /// Gets or sets the count of categories.
        /// </summary>
        /// <value>
        /// The offer identifier.
        /// </value>
        [JsonProperty(PropertyName = "categoriesCount", Required = Required.Always)]
        public int CategoriesCount { get; set; }

        /// <summary>
        /// Gets or sets the courses count.
        /// </summary>
        /// <value>
        /// The course count.
        /// </value>
        [JsonProperty(PropertyName = "coursesCount", Required = Required.Always)]
        public int CoursesCount { get; set; }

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
        public int LearnersEnrolled { get; set; }

        /// <summary>
        /// Gets or sets the number of course completions.
        /// </summary>
        /// <value>
        /// The course completions.
        /// </value>
        public int? CourseCompletions { get; set; }
    }
}