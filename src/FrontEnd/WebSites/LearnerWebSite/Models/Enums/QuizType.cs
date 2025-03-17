// ***********************************************************************
// <copyright file="QuizType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.ComponentModel;

    /// <summary>
    /// Enumeration Quiz Type
    /// </summary>
    public enum QuizType : byte
    {
        /// <summary>
        /// The practice
        /// </summary>
        [Description("Practice")]
        Practice = 0,

        /// <summary>
        /// The exam
        /// </summary>
        [Description("Exam")]
        Exam = 1
    }
}