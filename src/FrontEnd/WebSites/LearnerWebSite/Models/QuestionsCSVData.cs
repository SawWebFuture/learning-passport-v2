// ***********************************************************************
// <copyright file="QuestionsCSVData.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.Models
{
    /// <summary>
    /// Questions CSV Data
    /// </summary>
    public class QuestionsCSVData
    {
        /// <summary>
        /// Gets or sets the serial number.
        /// </summary>
        /// <value>
        /// The serial number.
        /// </value>
        public string SerialNumber { get; set; }

        /// <summary>
        /// Gets or sets the question type.
        /// </summary>
        /// <value>
        /// The question type.
        /// </value>
        public string QuestionType { get; set; }

        /// <summary>
        /// Gets or sets the question text.
        /// </summary>
        /// <value>
        /// The question text.
        /// </value>
        public string QuestionText { get; set; }

        /// <summary>
        /// Gets or sets the first choice.
        /// </summary>
        /// <value>
        /// The first choice.
        /// </value>
        public string Choice1 { get; set; }

        /// <summary>
        /// Gets or sets the second choice.
        /// </summary>
        /// <value>
        /// The second choice.
        /// </value>
        public string Choice2 { get; set; }

        /// <summary>
        /// Gets or sets the third choice.
        /// </summary>
        /// <value>
        /// The third choice.
        /// </value>
        public string Choice3 { get; set; }

        /// <summary>
        /// Gets or sets the fourth choice.
        /// </summary>
        /// <value>
        /// The fourth choice.
        /// </value>
        public string Choice4 { get; set; }

        /// <summary>
        /// Gets or sets the fifth choice.
        /// </summary>
        /// <value>
        /// The fifth choice.
        /// </value>
        public string Choice5 { get; set; }

        /// <summary>
        /// Gets or sets the sixth choice.
        /// </summary>
        /// <value>
        /// The sixth choice.
        /// </value>
        public string Choice6 { get; set; }

        /// <summary>
        /// Gets or sets the correct answer.
        /// </summary>
        /// <value>
        /// The correct answer.
        /// </value>
        public string CorrectAnswer { get; set; }

        /// <summary>
        /// Gets or sets the additional information.
        /// </summary>
        /// <value>
        /// The additional information.
        /// </value>
        public string AdditionalInfo { get; set; }

        /// <summary>
        /// Gets or sets the answer explanation.
        /// </summary>
        /// <value>
        /// The answer explanation.
        /// </value>
        public string AnswerExplanation { get; set; }

        /// <summary>
        /// Gets or sets the status of partial marking.
        /// </summary>
        /// <value>
        /// The status of partial marking.
        /// </value>
        public string PartialMarkingEnabled { get; set; }

        /// <summary>
        /// Gets or sets the total marks.
        /// </summary>
        /// <value>
        /// The total marks.
        /// </value>
        public string TotalMarks { get; set; }
    }
}