// ***********************************************************************
// <copyright file="QuizResultItem.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.Text.RegularExpressions;

    /// <summary>
    /// Quiz result item
    /// </summary>
    public class QuizResultItem
    {
        /// <summary>
        /// Gets or sets the question identifier.
        /// </summary>
        public int QuestionId { get; set; }

        /// <summary>
        /// Gets or sets the question text.
        /// </summary>
        public string QuestionText { get; set; }

        /// <summary>
        /// Gets or sets the answer for the question.
        /// </summary>
        public string Answer { get; set; }

        /// <summary>
        /// Gets or sets the user's answer for the question.
        /// </summary>
        public string UserAnswer { get; set; }

        /// <summary>
        /// Gets or sets the indicator whether the answer is correct.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is correct; otherwise, <c>false</c>.
        /// </value>
        public string IsCorrect { get; set; }

        /// <summary>
        /// Gets or sets the question weightage.
        /// </summary>
        public double QuestionWeightage { get; set; }

        /// <summary>
        /// Gets the questions the text short form.
        /// </summary>
        /// <returns>returns string</returns>
        public string QuestionTextShortForm()
        {
            return this.QuestionText.Length > 200 ? this.QuestionText.Substring(0, 200) + " ..." : this.QuestionText;
        }

        /// <summary>
        /// Gets the correct answer.
        /// </summary>
        /// <returns>Returns string</returns>
        public string GetCorrectAnswer()
        {
            var match = Regex.Match(this.Answer, "\\{\"correctAnswers\":\\[(.*?)\\]\\}");
            return match.Success ? match.Groups[1].Value : this.Answer;
        }
    }
}