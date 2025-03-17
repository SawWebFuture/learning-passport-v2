// ***********************************************************************
// <copyright file="QuizSubmissionResponse.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.SAL.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// Quiz Submission Response Entity.
    /// </summary>
    public class QuizSubmissionResponse
    {
        /// <summary>
        /// Gets or sets the Quiz Id.
        /// </summary>
        public int QuizId { get; set; }

        /// <summary>
        /// Gets or sets the total number of questions answered correctly by learner.
        /// </summary>
        public int TotalCorrectAnswers { get; set; }

        /// <summary>
        /// Gets or sets the number of attempts remaining.
        /// </summary>
        public int RemainingAttempts { get; set; }

        /// <summary>
        /// Gets or sets the best score.
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BestScore { get; set; }

        /// <summary>
        /// Gets or sets the quiz type.
        /// </summary>
        public string QuizType { get; set; }
    }
}