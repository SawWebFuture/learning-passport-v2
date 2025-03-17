// ***********************************************************************
// <copyright file="KC.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary>Quiz class</summary>
// ***********************************************************************

namespace MigrateSangamDeployment
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// KC class
    /// </summary>
    public class KC
    {
        /// <summary>
        /// Gets or sets Id
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets CourseId
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets DisplayOrder
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the KC is published
        /// </summary>
        /// <value>
        ///     <c>true</c> indicating that the Quiz is published, otherwise <c>false</c>
        /// </value>
        public bool IsPublished { get; set; }

        /// <summary>
        /// Gets or sets CourseItemId
        /// </summary>
        public int CourseItemId { get; set; }

        /// <summary>
        /// Gets or sets TotalScore
        /// </summary>
        public int TotalScore { get; set; }

        /// <summary>
        /// Gets or sets TotalQuestions
        /// </summary>
        public int TotalQuestions { get; set; }

        /// <summary>
        /// Gets or sets Title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether questions should be shuffled
        /// </summary>
        /// <value>
        ///     <c>true</c> If questions should be shuffled, otherwise <c>false</c>
        /// </value>
        public bool IsShuffleQuestions { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the quiz is a certificate quiz
        /// </summary>
        /// <value>
        ///     <c>true</c> If completing the quiz generates a certificate, otherwise <c>false</c>
        /// </value>
        public bool IsCertificationKC { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the correct answer should be displayed after each attempt
        /// </summary>
        /// <value>
        ///     <c>true</c> If answer correctness is displayed, otherwise <c>false</c>
        /// </value>
        public bool IsAnswerCorrectnessHidden { get; set; }

        /// <summary>
        /// Gets or sets ReminderBeforeDays
        /// </summary>
        public int ReminderBeforeDays { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the Quiz is a survey
        /// </summary>
        /// <value>
        ///     <c>true</c> If the Quiz is a survey, otherwise <c>false</c>
        /// </value>
        public bool IsSurvey { get; set; }

        /// <summary>
        /// Gets or sets QuizType
        /// </summary>
        public int QuizType { get; set; }

        /// <summary>
        /// Gets or sets PassingPercent
        /// </summary>
        public int PassingPercent { get; set; }

        /// <summary>
        /// Gets or sets NumOfAttempts
        /// </summary>
        public int NumOfAttempts { get; set; }
    }
}
