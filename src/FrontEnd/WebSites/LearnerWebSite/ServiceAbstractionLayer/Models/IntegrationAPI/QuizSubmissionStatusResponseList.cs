// ***********************************************************************
// <copyright file="QuizSubmissionStatusResponseList.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Newtonsoft.Json;

    /// <summary>
    /// List of quiz submission responses
    /// </summary>
    public class QuizSubmissionStatusResponseList
    {
        /// <summary>
        /// Gets or sets the quiz status response list.
        /// </summary>
        /// <value>The quiz status response list.</value>
        [Required]
        [JsonProperty(PropertyName = "updateQuizStatus", Required = Required.Always)]
        public List<QuizSubmissionStatusResponse> QuizSubmissionResponseItemList { get; set; }
    }
}