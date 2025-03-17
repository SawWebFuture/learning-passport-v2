// ***********************************************************************
// <copyright file="QuizSubmissionStatusResponse.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.ComponentModel.DataAnnotations;
    using Newtonsoft.Json;

    /// <summary>
    /// Dataholder for quiz submission status response 
    /// </summary>
    public class QuizSubmissionStatusResponse
    {
        /// <summary>
        /// Gets or sets the quiz id.
        /// </summary>
        /// <value>The quiz id.</value>
        [Required]
        [JsonProperty(PropertyName = "quizId", Required = Required.Always)]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>The status.</value>
        [Required]
        [JsonProperty(PropertyName = "quizImportStatus", Required = Required.Always)]
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the quiz submission response
        /// </summary>
        /// <value>quiz submission response.</value>
        [JsonProperty(PropertyName = "quizSubmissionResponse", NullValueHandling = NullValueHandling.Ignore)]
        public QuizSubmissionResponse SubmissionResponse { get; set; }

        /// <summary>
        /// Gets or sets the error code.
        /// </summary>
        /// <value>The error code.</value>
        [JsonProperty(PropertyName = "errorCode", NullValueHandling = NullValueHandling.Ignore)] 
        public int ErrorCode { get; set; }

        /// <summary>
        /// Gets or sets the error message.
        /// </summary>
        /// <value>The error message.</value>
        [JsonProperty(PropertyName = "errorMessage", NullValueHandling = NullValueHandling.Ignore)] 
        public string ErrorMessage { get; set; }
    }
}