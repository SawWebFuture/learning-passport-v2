//-------------------------------------------------------------------------------------
// <copyright file="LessonQuizPublishInfo.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Helpers.Entities
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;

    /// <summary>
    /// Lesson Quiz Publish Info
    /// </summary>
    public class LessonQuizPublishInfo
    {
        /// <summary>
        /// Gets or sets error message lesson.
        /// </summary>
        /// <value>
        /// Lesson Quiz Publish Info.
        /// </value>
        public string ErrorMessageLesson { get; set; }

        /// <summary>
        /// Gets or sets the error message quiz.
        /// </summary>
        /// <value>
        /// Lesson Quiz Publish Info.
        /// </value>
        public string ErrorMessageQuiz { get; set; }

        /// <summary>
        /// Gets or sets the index of lesson.
        /// </summary>
        /// <value>
        /// TLesson Quiz Publish Info.
        /// </value>
        public int? IndexOfLesson { get; set; }

        /// <summary>
        /// Gets or sets the index of quiz.
        /// </summary>
        /// <value>
        /// Lesson Quiz Publish Info.
        /// </value>
        public int? IndexOfQuiz { get; set; }
    }
}