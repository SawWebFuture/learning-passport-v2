//-----------------------------------------------------------------------
// <copyright file="KCDTO.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;
    using ProtoBuf;

    /// <summary>
    /// The KC Data Transfer class
    /// </summary>
    [ProtoContract]
    public class KCDTO
    {
        /// <summary>
        /// Gets or sets the KC id
        /// </summary>
        public int KCId { get; set; }

        /// <summary>
        /// Gets or sets the user id of the author of the KC
        /// </summary>
        public int AuthorId { get; set; }

        /// <summary>
        /// Gets or sets the total score
        /// </summary>
        public int TotalScore { get; set; }

        /// <summary>
        /// Gets or sets the total questions
        /// </summary>
        public int TotalQuestions { get; set; }

        /// <summary>
        /// Gets or sets the create date time
        /// </summary>
        public System.DateTime CreateDatetime { get; set; }

        /// <summary>
        /// Gets or sets the start date time
        /// </summary>
        public System.DateTime StartDatetime { get; set; }

        /// <summary>
        /// Gets or sets the end date time
        /// </summary>
        public System.DateTime EndDatetime { get; set; }

        /// <summary>
        /// Gets or sets the title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the flag indicating whether kc is an exam
        /// </summary>
        public bool? IsExamMode { get; set; }

        /// <summary>
        /// Gets or sets the the flag indicating whether questions should be shuffled
        /// </summary>
        public bool IsShuffleQuestions { get; set; }

        /// <summary>
        /// Gets or sets the number of max questions on shuffle
        /// </summary>
        public int? MaxQuestionsOnShuffle { get; set; }

        /// <summary>
        /// Gets or sets the flag indicating whether kc is a certification kc
        /// </summary>
        public bool IsCertificationKc { get; set; }

        /// <summary>
        /// Gets or sets the flag indicating whether answers are hidden
        /// </summary>
        public bool IsAnswerCorrectnessHidden { get; set; }

        /// <summary>
        /// Gets or sets the message on quiz end
        /// </summary>
        public string MessageOnQuizEnd { get; set; }

        /// <summary>
        /// Gets or sets the reminder before days
        /// </summary>
        public int? ReminderBeforeDays { get; set; }

        /// <summary>
        /// Gets or sets the flag indicating whether kc is a survey
        /// </summary>
        public bool IsSurvey { get; set; }

        /// <summary>
        /// Gets or sets the course item id
        /// </summary>
        public int CourseItemId { get; set; }

        /// <summary>
        /// Gets or sets the quiz type
        /// </summary>
        public byte QuizType { get; set; }

        /// <summary>
        /// Gets or sets the passing percent
        /// </summary>
        public byte PassingPercent { get; set; }

        /// <summary>
        /// Gets or sets the number of attempts
        /// </summary>
        public int NumOfAttempts { get; set; }

        /// <summary>
        /// Gets or sets the uuid
        /// </summary>
        public Guid? Uuid { get; set; }

        /// <summary>
        /// Gets or sets the KCQuestions
        /// </summary>
        public ICollection<KCQuestionDTO> KCQuestion { get; set; }
    }
}
