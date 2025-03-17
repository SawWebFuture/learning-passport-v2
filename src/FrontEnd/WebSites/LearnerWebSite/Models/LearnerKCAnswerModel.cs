// ***********************************************************************
// <copyright file="LearnerKCAnswerModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.Models
{
    using System.ComponentModel;
    using Newtonsoft.Json;

    /// <summary>
    /// Learner's answers for a question.
    /// </summary>
    public class LearnerKCAnswerModel
    {
        /// <summary>
        /// Gets or sets the vaue indicating if the answer is correct.
        /// </summary>
        [JsonProperty(PropertyName = "isCorrect", Required = Required.Always)]
        public bool IsCorrect { get; set; }

        /// <summary>
        /// Gets or sets the question identifier.
        /// </summary>
        [JsonProperty(PropertyName = "questionId", Required = Required.Always)]
        public int QuestionId { get; set; }

        /// <summary>
        /// Gets or sets the answer for non fill blank type of question, null otherwise.
        /// </summary>
        [DefaultValue(null)]
        [JsonProperty(PropertyName = "answer", DefaultValueHandling = DefaultValueHandling.Populate)]
        public string Answer { get; set; }

        /// <summary>
        /// Gets or sets the answer for fill blank type of question, null otherwise.
        /// </summary>
        [DefaultValue(null)]
        [JsonProperty(PropertyName = "fillBlankAnswers", DefaultValueHandling = DefaultValueHandling.Populate)]
        public FillBlankQuestionUserAnswers FillBlankAnswers { get; set; }

        /// <summary>
        /// Gets or sets the correct answer.
        /// </summary>
        [JsonProperty(PropertyName = "correctAnswer", Required = Required.Always)]
        public string CorrectAnswer { get; set; }
    }
}
