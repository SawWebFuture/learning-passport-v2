// ***********************************************************************
// <copyright file="LearningPathCompletionStatus.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.ComponentModel;

    /// <summary>
    /// Enumeration Course Completion Status
    /// </summary>
    public enum LearningPathCompletionStatus : byte
    {
        /// <summary>
        /// Not Completed Status
        /// </summary>
        [Description("Not Completed")]
        NotCompleted = 0,

        /// <summary>
        /// Completed Status
        /// </summary>
        [Description("Completed")]
        Completed = 1
    }
}