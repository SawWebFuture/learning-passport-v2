// ***********************************************************************
// <copyright file="FillBlankAnswerExplanations.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Class Fill Blank Answer Explanations.
    /// </summary>
    public class FillBlankAnswerExplanations
    {
        /// <summary>
        /// Gets or sets the list of answer explanations for all blanks in a fill blank type question.
        /// </summary>
        /// <value>The list of answer explanations for all blanks in a fill blank type question.</value>
        [JsonProperty(PropertyName = "answerExplanations")]
        public List<BlankAnswerExplanation> AnswerExplanations { get; set; }
    }
}