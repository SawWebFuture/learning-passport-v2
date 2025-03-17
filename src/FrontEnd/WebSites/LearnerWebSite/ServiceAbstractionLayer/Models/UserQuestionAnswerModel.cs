// ***********************************************************************
// <copyright file="UserQuestionAnswerModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Class user question answer - used for submitting answers to quiz or exam
    /// </summary>
    public class UserQuestionAnswerModel
    {
        /// <summary>
        /// Gets or sets Quiz Id
        /// </summary>
        [JsonProperty(PropertyName = "quizId", Required = Required.Always)]
        public int QuizId { get; set; }

        /// <summary>
        /// Gets or sets list of submitted learner answers
        /// </summary>
        public List<LearnerAnswers> SubmittedAnswers { get; set; }
    }
}