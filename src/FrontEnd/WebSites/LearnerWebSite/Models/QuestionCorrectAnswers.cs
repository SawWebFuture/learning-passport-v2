//-----------------------------------------------------------------------
// <copyright file="QuestionCorrectAnswers.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// The correct answers to a question.
    /// </summary>
    public class QuestionCorrectAnswers
    {
        /// <summary>
        /// Gets or sets the correct answers of a question.
        /// </summary>
        [JsonProperty(PropertyName = "correctAnswers")]
        public List<int> CorrectAnswers { get; set; }
    }
}
