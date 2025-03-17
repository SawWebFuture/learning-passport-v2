// ***********************************************************************
// <copyright file="QA.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models 
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Data holder for parsing the questions
    /// </summary>
    public class QA 
    {
        /// <summary>
        /// Gets or sets the question.
        /// </summary>
        /// <value>
        /// The question
        /// </value>
        [JsonProperty(PropertyName = "question", Required = Required.Always)]
        public string Question { get; set; }

        /// <summary>
        /// Gets or sets the answer.
        /// </summary>
        /// <value>
        /// The answer
        /// </value>
        [JsonProperty(PropertyName = "answer", Required = Required.Always)]
        public string Answer { get; set; }

        /// <summary>
        /// Gets or sets the distractors.
        /// </summary>
        /// <value>
        /// The distractors
        /// </value>
        [JsonProperty(PropertyName = "distractors", Required = Required.Always)]
        public List<string> Distractors { get; set; }
    }
}