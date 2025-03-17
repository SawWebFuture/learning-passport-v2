// ***********************************************************************
// <copyright file="FillBlankQuestionCorrectAnswers.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Class Fill Blank Correct Answers.
    /// </summary>
    public class FillBlankQuestionCorrectAnswers
    {
        /// <summary>
        /// Gets or sets the list of correct answers.
        /// </summary>
        /// <value>The list of correct answers.</value>
        [JsonProperty(PropertyName = "correctAnswers")]
        public List<BlankAnswers> CorrectAnswers { get; set; }
    }
}