//-------------------------------------------------------------------------------------
// <copyright file="QuizResult.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Helpers.Entities
{
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Quiz result
    /// </summary>
    public class QuizResult : BaseCourseContentResult
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the total score.
        /// </summary>
        /// <value>
        /// The total score.
        /// </value>
        public string TotalScore { get; set; }

        /// <summary>
        /// Gets or sets the start time.
        /// </summary>
        /// <value>
        /// The start time.
        /// </value>
        public string StartTime { get; set; }

        /// <summary>
        /// Gets or sets the end time.
        /// </summary>
        /// <value>
        /// The end time.
        /// </value>
        public string EndTime { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is certification KC.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is certification KC; otherwise, <c>false</c>.
        /// </value>
        public bool IsCertificationKc { get; set; }

        /// <summary>
        /// Gets or sets the question ids.
        /// </summary>
        /// <value>
        /// The question ids.
        /// </value>
        public string QuestionIds { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is shuffle questions.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is shuffle questions; otherwise, <c>false</c>.
        /// </value>
        public bool IsShuffleQuestions { get; set; }

        /// <summary>
        /// Gets or sets the maximum questions on shuffle.
        /// </summary>
        /// <value>
        /// The maximum questions on shuffle.
        /// </value>
        public int MaxQuestionsOnShuffle { get; set; }
     
        /// <summary>
        /// Gets or sets a value indicating whether this instance is answer correctness hidden.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is answer correctness hidden; otherwise, <c>false</c>.
        /// </value>
        public bool IsAnswerCorrectnessHidden { get; set; }

        /// <summary>
        /// Gets or sets the message on quiz end.
        /// </summary>
        /// <value>
        /// The message on quiz end.
        /// </value>
        public string MessageOnQuizEnd { get; set; }

        /// <summary>
        /// Gets or sets the reminder before days.
        /// </summary>
        /// <value>
        /// The reminder before days.
        /// </value>
        public int ReminderBeforeDays { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is survey.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is survey; otherwise, <c>false</c>.
        /// </value>
        public bool IsSurvey { get; set; }

        /// <summary>
        /// Gets or sets the type of the quiz.
        /// </summary>
        /// <value>
        /// The type of the quiz.
        /// </value>
        public string QuizType { get; set; }

        /// <summary>
        /// Gets or sets the passing percent.
        /// </summary>
        /// <value>
        /// The passing percent.
        /// </value>
        public byte PassingPercent { get; set; }

        /// <summary>
        /// Gets or sets the Score.
        /// </summary>
        /// <value>
        /// The Score.
        /// </value>
        public double Score { get; set; }

        /// <summary>
        /// Gets or sets a value indicating how many attempts this instance can take.
        /// </summary>
        /// <value>
        ///  How many attempts this instance can take.
        /// </value>
        public int NumOfAttempts { get; set; }

        /// <summary>
        /// Gets or sets a value indicating how many attempts this instance has taken.
        /// </summary>
        /// <value>
        ///  How many attempts this instance has taken.
        /// </value>
        public int NumOfUserAttempts { get; set; }

        /// <summary>
        /// Gets or sets GUID for the Quiz.
        /// </summary>
        public string Uuid { get; set; }
    }
}