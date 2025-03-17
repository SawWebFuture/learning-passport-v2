// ***********************************************************************
// <copyright file="QuizSubmissionEntity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Quiz Submission Entity.
    /// </summary>
    public class QuizSubmissionEntity
    {
        /// <summary>
        /// Gets or sets the error code.
        /// </summary>
        public int ErrorCode { get; set; }

        /// <summary>
        /// Gets or sets the Quiz Id.
        /// </summary>
        public int QuizId { get; set; }

        /// <summary>
        /// Gets or sets number of attempts remaining.
        /// </summary>
        public int RemainingAttempts { get; set; }

        /// <summary>
        /// Gets or sets the best score.
        /// </summary>
        public string BestScore { get; set; }

        /// <summary>
        /// Gets or sets the previous best score.
        /// </summary>
        public string PreviousBestScore { get; set; }

        /// <summary>
        /// Gets or sets the quiz type.
        /// </summary>
        public string QuizType { get; set; }

        /// <summary>
        /// Gets or sets the flag to denote whether the quiz has been completed or not.
        /// </summary>
        public bool IsCompleted { get; set; }
    }
}