//-----------------------------------------------------------------------
// <copyright file="MultiChoiceAnswerExplanations.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// The answer explanations of a multi choice question.
    /// </summary>
    public class MultiChoiceAnswerExplanations
    {
        /// <summary>
        /// Gets or sets the answer explanations of a multi choice question.
        /// </summary>
        [JsonProperty(PropertyName = "answerExplanations")]
        public List<string> AnswerExplanations { get; set; }
    }
}
