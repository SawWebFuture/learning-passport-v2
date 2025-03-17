// ***********************************************************************
// <copyright file="Question.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Class Question.
    /// </summary>
    public class Question
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Question"/> class.
        /// </summary>
        public Question()
        {
        }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>The identifier.</value>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the is private.
        /// </summary>
        /// <value>The is private.</value>
        public int IsPrivate { get; set; }

        /// <summary>
        /// Gets or sets the is active.
        /// </summary>
        /// <value>The is active.</value>
        public int IsActive { get; set; }

        /// <summary>
        /// Gets or sets the question type identifier.
        /// </summary>
        /// <value>The question type identifier.</value>
        public int QuestionTypeId { get; set; }

        /// <summary>
        /// Gets or sets the content of the question.
        /// </summary>
        /// <value>The content of the question.</value>
        public string QuestionContent { get; set; }

        /// <summary>
        /// Gets or sets the answer options.
        /// </summary>
        /// <value>The answer options.</value>
        public string AnswerOptions { get; set; }

        /// <summary>
        /// Gets or sets the answer.
        /// </summary>
        /// <value>The answer.</value>
        public string Answer { get; set; }

        /// <summary>
        /// Gets or sets the user answer.
        /// </summary>
        /// <value>The user answer.</value>
        public string UserAnswer { get; set; }

        /// <summary>
        /// Gets or sets the user answer explanation.
        /// </summary>
        /// <value>The user answer explanation.</value>
        public string UserAnswerExplanation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is correct.
        /// </summary>
        /// <value><c>null</c> if [is correct] contains no value, <c>true</c> if [is correct]; otherwise, <c>false</c>.</value>
        public bool? IsCorrect { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is shuffle answers.
        /// </summary>
        /// <value><c>true</c> if this instance is shuffle answers; otherwise, <c>false</c>.</value>
        public bool IsShuffleAnswers { get; set; }
    }
}
