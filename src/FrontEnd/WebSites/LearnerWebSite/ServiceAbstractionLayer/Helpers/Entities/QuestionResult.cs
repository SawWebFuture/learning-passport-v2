//-------------------------------------------------------------------------------------
// <copyright file="QuestionResult.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Helpers.Entities
{
    using Newtonsoft.Json;

    /// <summary>
    /// Question result
    /// </summary>
    public class QuestionResult
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the question type.
        /// </summary>
        /// <value>
        /// The question type identifier.
        /// </value>
        public int QuestionTypeId { get; set; }

        /// <summary>
        /// Gets or sets the content of the question.
        /// </summary>
        /// <value>
        /// The content of the question.
        /// </value>
        public string QuestionContent { get; set; }

        /// <summary>
        /// Gets or sets the answer options.
        /// </summary>
        /// <value>
        /// The answer options.
        /// </value>
        public string AnswerOptions { get; set; }

        /// <summary>
        /// Gets or sets the answer.
        /// </summary>
        /// <value>
        /// The answer.
        /// </value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Answer { get; set; }

        /// <summary>
        /// Gets or sets the user answer.
        /// </summary>
        /// <value>
        /// The user answer.
        /// </value>
        public string UserAnswer { get; set; }

        /// <summary>
        /// Gets or sets the user answer explanation.
        /// </summary>
        /// <value>
        /// The user answer explanation.
        /// </value>
        public string UserAnswerExplanation { get; set; }

        /// <summary>
        /// Gets or sets the additional information.
        /// </summary>
        /// <value>
        /// The additional information.
        /// </value>
        public string AdditionalInfo { get; set; }

        /// <summary>
        /// Gets or sets the is correct.
        /// </summary>
        /// <value>
        /// The is correct.
        /// </value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsCorrect { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is shuffle answers.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is shuffle answers; otherwise, <c>false</c>.
        /// </value>
        public bool IsShuffleAnswers { get; set; }

        /// <summary>
        /// Gets or sets guid value for the question.
        /// </summary>
        public string Uuid { get; set; }
    }
}