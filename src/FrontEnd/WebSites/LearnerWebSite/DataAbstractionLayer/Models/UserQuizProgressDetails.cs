// ***********************************************************************
// <copyright file="UserQuizProgressDetails.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Models
{
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// User quiz progress details
    /// </summary>
    public class UserQuizProgressDetails
    {
        /// <summary>
        /// Gets or sets the name of the quiz.
        /// </summary>
        public string QuizName { get; set; }

        /// <summary>
        /// Gets or sets the quiz score.
        /// </summary>
        public double Score { get; set; }

        /// <summary>
        /// Gets or sets the quiz identifier.
        /// </summary>
        public int QuizId { get; set; }

        /// <summary>
        /// Gets or sets the course identifier.
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the result items.
        /// </summary>
        public QuizResultItem[] ResultItems { get; set; }

        /// <summary>
        /// Gets or sets the list of retakes.
        /// </summary>
        public KCRetake[] Retakes { get; set; }
    }
}