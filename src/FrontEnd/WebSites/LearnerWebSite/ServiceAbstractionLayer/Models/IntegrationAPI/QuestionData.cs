// ***********************************************************************
// <copyright file="QuestionData.cs" company="Microsoft Corporation">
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
    /// Question progress for an individual quiz
    /// </summary>
    public class QuestionData
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>The identifier.</value>
        [Required]
        [JsonProperty(PropertyName = "questionId", Required = Required.Always)]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets whether the question is correct
        /// </summary>
        /// <value>Question correctness flag</value>
        [Required]
        [JsonProperty(PropertyName = "isCorrect", Required = Required.Always)]
        public bool IsCorrect { get; set; }

        /// <summary>
        /// Gets or sets the answer string
        /// </summary>
        /// <value>Answer string</value>
        [DefaultValue(null)]
        [JsonProperty(PropertyName = "answer", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public string Answer { get; set; }
    }
}