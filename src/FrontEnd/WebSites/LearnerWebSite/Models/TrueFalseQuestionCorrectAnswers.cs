// ***********************************************************************
// <copyright file="TrueFalseQuestionCorrectAnswers.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// Class True False correct answers.
    /// </summary>
    public class TrueFalseQuestionCorrectAnswers
    {
        /// <summary>
        /// Gets or sets the correct answer.
        /// </summary>
        /// <value>The correct answer.</value>
        [JsonProperty(PropertyName = "correctAnswers")]
        public string CorrectAnswers { get; set; }
    }
}