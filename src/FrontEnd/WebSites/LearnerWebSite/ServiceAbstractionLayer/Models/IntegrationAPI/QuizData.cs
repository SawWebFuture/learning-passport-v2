// ***********************************************************************
// <copyright file="QuizData.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Quiz progress for an individual quiz
    /// </summary>
    public class QuizData
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>The identifier.</value>
        [Required]
        [JsonProperty(PropertyName = "quizId", Required = Required.Always)]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the question progress 
        /// </summary>
        /// <value>The question progress</value>
        [Required]
        [JsonProperty(PropertyName = "questionProgress", Required = Required.Always)]
        public List<QuestionData> QuestionProgress { get; set; }
    }
}