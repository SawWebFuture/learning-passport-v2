// ***********************************************************************
// <copyright file="LearnerKCAnswerDetails.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Model for Learner's quiz answer details
    /// </summary>
    public class LearnerKCAnswerDetails
    {
        /// <summary>
        /// Gets or sets the name of the course.
        /// </summary>
        /// <value>
        /// The name of the course.
        /// </value>
        public string CourseName { get; set; }

        /// <summary>
        /// Gets or sets the quiz title.
        /// </summary>
        /// <value>
        /// The quiz title.
        /// </value>
        public string QuizTitle { get; set; }

        /// <summary>
        /// Gets or sets the question.
        /// </summary>
        /// <value>
        /// The question.
        /// </value>
        public string Question { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether learner's answer is correct answer.
        /// </summary>
        /// <value>
        ///   <c>true</c> if learner's answer is correct answer; otherwise, <c>false</c>.
        /// </value>
        public bool IsCorrectAnswer { get; set; }

        /// <summary>
        /// Gets or sets the question answer json.
        /// </summary>
        /// <value>
        /// The question answer json.
        /// </value>
        public string QuestionAnswerJson { get; set; }

        /// <summary>
        /// Gets or sets the question identifier.
        /// </summary>
        /// <value>
        /// The question identifier.
        /// </value>
        public int QuestionId { get; set; }
    }
}