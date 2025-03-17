// ***********************************************************************
// <copyright file="FillBlankQuestionUserAnswers.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Newtonsoft.Json;

    /// <summary>
    /// Fill blank question user answers class.
    /// </summary>
    public class FillBlankQuestionUserAnswers
    {
        /// <summary>
        /// User's answers to a fill blank type of question.
        /// </summary>
        [JsonProperty(PropertyName = "fillBlankUserAnswers")]
        public List<BlankUserAnswer> FillBlankUserAnswers { get; set; }
    }
}
