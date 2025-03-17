//-----------------------------------------------------------------------
// <copyright file="QuestionDTO.cs" company="Microsoft Corporation">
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
    /// The Question Data Transfer class
    /// </summary>
    [ProtoContract]
    public class QuestionDTO
    {
        /// <summary>
        /// Gets or sets the question id
        /// </summary>
        public int QuestionId { get; set; }

        /// <summary>
        /// Gets or sets the user id of the question creator
        /// </summary>
        public int AuthorId { get; set; }

        /// <summary>
        /// Gets or sets the question id type
        /// </summary>
        public int QuestionTypeId { get; set; }

        /// <summary>
        /// Gets or sets the flag indicating whether the question is active
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the flag indicating whether the question is private
        /// </summary>
        public bool IsPrivate { get; set; }

        /// <summary>
        /// Gets or sets the category id
        /// </summary>
        [ProtoMember(6)]
        public int? CategoryId { get; set; }

        /// <summary>
        /// Gets or sets the create date time
        /// </summary>
        public System.DateTime CreateDatetime { get; set; }

        /// <summary>
        /// Gets or sets the question content
        /// </summary>
        public string QuestionContent { get; set; }

        /// <summary>
        /// Gets or sets the answer
        /// </summary>
        public string Answer { get; set; }

        /// <summary>
        /// Gets or sets the answer options
        /// </summary>
        public string AnswerOptions { get; set; }

        /// <summary>
        /// Gets or sets the answer comments
        /// </summary>
        public string AnswerComments { get; set; }

        /// <summary>
        /// Gets or sets the error reported
        /// </summary>
        public bool? ErrorReported { get; set; }

        /// <summary>
        /// Gets or sets the explanation for the error reported
        /// </summary>
        public string ErrorReportExplanation { get; set; }

        /// <summary>
        /// Gets or sets the usage count
        /// </summary>
        public int UsageCount { get; set; }

        /// <summary>
        /// Gets or sets the flag indicating whether answers should be shuffled
        /// </summary>
        public bool IsShuffleAnswers { get; set; }

        /// <summary>
        /// Gets or sets the weightage
        /// </summary>
        public double Weightage { get; set; }

        /// <summary>
        /// Gets or sets the uuid
        /// </summary>
        public Guid? Uuid { get; set; }

        /// <summary>
        /// Gets or sets the AdditionalInfo
        /// </summary>
        public string AdditionalInfo { get; set; }
    }
}
