//-----------------------------------------------------------------------
// <copyright file="CourseAnalyticsDTO.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// The Course analytics Data Transfer class
    /// </summary>
    public class CourseAnalyticsDTO
    {            
        /// <summary>
        /// Gets or sets the count of courses
        /// </summary>
        public int CoursesCount { get; set; }

        /// <summary>
        /// Gets or sets the count of lessons
        /// </summary>
        public int LessonsCount { get; set; }

        /// <summary>
        /// Gets or sets the count of quizzes
        /// </summary>
        public int QuizzesCount { get; set; }

        /// <summary>
        /// Gets or sets the serialized object for containing top modules by completion
        /// </summary>
        public string TopModulesByCompletion { get; set; }

        /// <summary>
        /// Gets or sets the serialized object for containing top modules by enrollment
        /// </summary>
        public string TopModulesByEnrollment { get; set; }

        /// <summary>
        /// Gets or sets the serialized object for containing incomplete modules
        /// </summary>
        public string ModulesNotCompletedList { get; set; }

        /// <summary>
        /// Gets or sets the serialized object for containing modules without any enrollment
        /// </summary>
        public string ModulesWithNoEnrollmentsList { get; set; }
    }
}
