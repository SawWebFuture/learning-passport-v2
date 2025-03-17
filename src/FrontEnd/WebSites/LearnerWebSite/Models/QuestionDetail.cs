// ***********************************************************************
// <copyright file="QuestionDetail.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Model for Question detail
    /// </summary>
    public class QuestionDetail
    {
        /// <summary>
        /// Gets or sets the question id.
        /// </summary>
        /// <value>
        /// The question id.
        /// </value>
        public int QuestionId { get; set; }

        /// <summary>
        /// Gets or sets the answer.
        /// </summary>
        /// <value>
        /// The answer.
        /// </value>
        public string Answer { get; set; }
    }
}