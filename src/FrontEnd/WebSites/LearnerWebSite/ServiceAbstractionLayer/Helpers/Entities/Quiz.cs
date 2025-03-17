//-------------------------------------------------------------------------------------
// <copyright file="Quiz.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Helpers.Entities
{
    using System.Collections.Generic;

    /// <summary>
    /// Quiz class
    /// </summary>
    public class Quiz
    {
        /// <summary>
        /// Gets or sets the quiz data.
        /// </summary>
        /// <value>
        /// The quiz data.
        /// </value>
        public QuizResult QuizData { get; set; }

        /// <summary>
        /// Gets or sets the questions.
        /// </summary>
        /// <value>
        /// The questions.
        /// </value>
        public List<QuestionResult> Questions { get; set; }
    }
}