// ***********************************************************************
// <copyright file="Question.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary>Question class</summary>
// ***********************************************************************

namespace MigrateSangamDeployment
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Question class
    /// </summary>
    public class Question
    {
        /// <summary>
        /// Gets or sets QuestionId
        /// </summary>
        public int QuestionId { get; set; }

        /// <summary>
        /// Gets or sets QuestionContent
        /// </summary>
        public string QuestionContent { get; set; }

        /// <summary>
        /// Gets or sets Answer
        /// </summary>
        public string Answer { get; set; }

        /// <summary>
        /// Gets or sets AnswerOptions
        /// </summary>
        public string AnswerOptions { get; set; }

        /// <summary>
        /// Gets or sets AnswerComments
        /// </summary>
        public string AnswerComments { get; set; }

        /// <summary>
        /// Gets or sets UsageCount
        /// </summary>
        public int UsageCount { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the answers should be shuffled
        /// </summary>
        /// <value>
        ///     <c>true</c> If the answers should be shuffled, otherwise <c>false</c>
        /// </value>
        public bool IsShuffleAnswers { get; set; }

        /// <summary>
        /// Gets or sets Weightage
        /// </summary>
        public double Weightage { get; set; }
    }
}
