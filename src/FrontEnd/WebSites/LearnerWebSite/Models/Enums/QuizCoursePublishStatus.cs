// ***********************************************************************
// <copyright file="QuizCoursePublishStatus.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Enumeration Quiz Course Publish
    /// </summary>
    public enum QuizCoursePublishStatus
    {
        /// <summary>
        /// The no quizzes
        /// </summary>
        NoQuizzes,

        /// <summary>
        /// The no questions in quiz
        /// </summary>
        NoQuestionInQuiz,

        /// <summary>
        /// The questions
        /// </summary>
        Questions,

        /// <summary>
        /// The content
        /// </summary>
        Content
    }
}