// ***********************************************************************
// <copyright file="LearnerAnswers.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Learner question answers
    /// </summary>
    public class LearnerAnswers
    {
        /// <summary>
        /// Gets or sets the answer.
        /// </summary>
        /// <value>The answer.</value>
        [DataType(DataType.Text)]
        public string Answer { get; set; }

        /// <summary>
        /// Gets or sets the answer for fill blank question
        /// </summary>
        /// <value>The answer.</value>
        public FillBlankQuestionUserAnswers FillBlankAnswers { get; set; }

        /// <summary>
        /// Gets or sets the correct answer.
        /// </summary>
        /// <value>The answer.</value>
        [DataType(DataType.Text)]
        public string CorrectAnswer { get; set; }

        /// <summary>
        /// Gets or sets the question id.
        /// </summary>
        /// <value>Question Id.</value>
        [JsonProperty(PropertyName = "QuestionId", Required = Required.Always)]
        public int QuestionId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether an answer is correct or not.
        /// </summary>
        /// <value>Is Correct.</value>
        public bool IsCorrect { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether an answer is imported or not.
        /// </summary>
        /// <value>Is Imported.</value>
        [DefaultValue(false)]
        [JsonProperty(DefaultValueHandling=DefaultValueHandling.Ignore, NullValueHandling=NullValueHandling.Ignore)]
        public bool AnswerImported { get; set; }
    }
}
