//-------------------------------------------------------------------------------------
// <copyright file="QuizAnalytics.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Information associated to Quiz in Analytics.
    /// </summary>
    public class QuizAnalytics
    {
        /// <summary>
        /// Gets or sets the Quiz Name.
        /// </summary>
        /// <value>The Quiz Name.</value>
        public string QuizName { get; set; }

        /// <summary>
        /// Gets or sets the Number Of Questions.
        /// </summary>
        /// <value>The Number Of Questions.</value>
        public int NumberOfQuestions { get; set; }

        /// <summary>
        /// Gets or sets the Number Of Attempts.
        /// </summary>
        /// <value>The Number Of Attempts.</value>
        public int NumberOfAttempts { get; set; }

        /// <summary>
        /// Gets or sets the Average Quiz Score Percentage.
        /// </summary>
        /// <value>The Average Quiz Score Percentage.</value>
        public string AverageQuizScorePercentage { get; set; }

        /// <summary>
        /// Gets or sets the Quiz Difficulty.
        /// </summary>
        /// <value>The Quiz Difficulty.</value>
        public string QuizDifficulty { get; set; }
    }
}