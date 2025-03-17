// ***********************************************************************
// <copyright file="LearnerAnalyticsDTO.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Class Learner analyitcs DTO.
    /// </summary>
    public class LearnerAnalyticsDTO
    {
        /// <summary>
        /// Gets or sets the module Id or course Id of the course.
        /// </summary>
        /// <value>The module Id.</value>
        public int ModuleId { get; set; }

        /// <summary>
        /// Gets or sets the module name or course name.
        /// </summary>
        /// <value>The module name.</value>
        public string ModuleName { get; set; }

        /// <summary>
        /// Gets or sets the parent course Id.
        /// </summary>
        /// <value>The parent course Id.</value>
        public int ParentCourseId { get; set; }

        /// <summary>
        /// Gets or sets the user Id.
        /// </summary>
        /// <value>The user Id.</value>
        public int UserID { get; set; }

        /// <summary>
        /// Gets or sets the user email or mobile number.
        /// </summary>
        /// <value>The user email or mobile number.</value>
        public string Contact { get; set; }

        /// <summary>
        /// Gets or sets the user profile image.
        /// </summary>
        /// <value>The user profile image.</value>
        public string UserImage { get; set; }

        /// <summary>
        /// Gets or sets the course completion percentage.
        /// </summary>
        /// <value>The course completion percentage.</value>
        public string CourseCompletionPercentage { get; set; }

        /// <summary>
        /// Gets or sets the number of lesson completed.
        /// </summary>
        /// <value>The number of the lesson completed.</value>
        public int LessonsCompleted { get; set; }

        /// <summary>
        /// Gets or sets the quizzes completed.
        /// </summary>
        /// <value>The quizzes completed.</value>
        public int QuizzesCompleted { get; set; }

        /// <summary>
        /// Gets or sets the average score.
        /// </summary>
        /// <value>The average score.</value>
        public string AverageScore { get; set; }

        /// <summary>
        /// Gets or sets the courses completed.
        /// </summary>
        /// <value>The courses completed.</value>
        public int CourseCompleted { get; set; }

        /// <summary>
        /// Gets or sets the learner name (first name and last name).
        /// </summary>
        /// <value>The learner name.</value>
        public string LearnerName { get; set; }

        /// <summary>
        /// Gets or sets the language of the course content.
        /// </summary>
        /// <value>The language of the course content.</value>
        public string ContentLanguage { get; set; }
    }
}