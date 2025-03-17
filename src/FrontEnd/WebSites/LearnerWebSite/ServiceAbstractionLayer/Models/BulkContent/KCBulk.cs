//-----------// ***********************************************************************
// <copyright file="KCBulk.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models.BulkContent
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers.Entities;
    using Newtonsoft.Json;

    /// <summary>
    /// Inheriting the KC model used for adding new quizzes, and adding a list of AddUpdateQuestion models used for adding new questions
    /// </summary>
    public class KCBulk : KC
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="KCBulk"/> class.
        /// $Parameterless$ Constructor for default instance creation
        /// </summary>
        public KCBulk()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KCBulk"/> class from a course content item object
        /// </summary>
        /// <param name="courseContentItem">Course content item instance</param>
        /// <param name="includeUuid">If uuid field should be included in the KCBulk object.</param>
        public KCBulk(CourseContentItem courseContentItem, bool includeUuid = false)
        {
            Quiz quiz = courseContentItem.Data as Quiz;
            this.Title = quiz.QuizData.Title;
            this.TotalScore = quiz.QuizData.TotalScore;
            this.DisplayOrder = courseContentItem.DisplayOrder;
            this.IsCertificationKc = quiz.QuizData.IsCertificationKc;
            this.IsShuffleQuestions = quiz.QuizData.IsShuffleQuestions;
            this.NumOfAttempts = quiz.QuizData.NumOfAttempts;
            this.PassingPercent = quiz.QuizData.PassingPercent;
            this.QuizType = (byte)Enum.Parse(typeof(QuizType), quiz.QuizData.QuizType);
            this.Questions = quiz.Questions.Select(q => new AddUpdateQuestion
            {
                Answer = q.Answer,
                AnswerOptions = q.AnswerOptions,
                Type = q.QuestionTypeId,
                Content = q.QuestionContent,
                IsShuffleAnswers = q.IsShuffleAnswers,
                Uuid = includeUuid ? q.Uuid : null,
                AdditionalInfo = string.IsNullOrWhiteSpace(q.AdditionalInfo) ? null : JsonConvert.DeserializeObject<AdditionalInfo>(q.AdditionalInfo)
            }).ToList();

            if (Commons.ConfigHelper.OfflineCloud || Commons.ConfigHelper.HubDevice)
            {
                this.CourseItemId = courseContentItem.CourseItemId;
            }

            // this is only included for content sync flow where we need uuid to be present on the edge devices as well.
            if (includeUuid)
            {
                this.CourseItemUuid = courseContentItem.Uuid;
                this.Uuid = quiz.QuizData.Uuid;
            }
        }

        /// <summary>
        /// Gets or sets the course item identifier.
        /// </summary>
        /// <value>
        /// The course item identifier.
        /// </value>
        public int CourseItemId { get; set; }

        /// <summary>
        /// Gets or sets the GUID for the course item.
        /// </summary>
        public string CourseItemUuid { get; set; }

        /// <summary>
        /// Gets or sets a List of questions that belong to this KC item
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<AddUpdateQuestion> Questions { get; set; }
    }
}