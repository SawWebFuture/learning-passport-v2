//-----------------------------------------------------------------------
// <copyright file="QuestionAnswerOptions.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// The answer options of a question.
    /// </summary>
    public class QuestionAnswersOptions
    {
        /// <summary>
        /// Gets or sets the answer options of a question.
        /// </summary>
        [JsonProperty(PropertyName = "answerOptions")]
        public List<string> AnswersOptions { get; set; }
    }
}
