//-------------------------------------------------------------------------------------
// <copyright file="LessonAnalytics.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Information associated to Lessons in Analytics.
    /// </summary>
    public class LessonAnalytics
    {
        /// <summary>
        /// Gets or sets the Lesson Name.
        /// </summary>
        /// <value>The Lesson Name.</value>
        public string LessonName { get; set; }

        /// <summary>
        /// Gets or sets the Lessons completed.
        /// </summary>
        /// <value>The Lessons completed.</value>
        public int LessonCompletions { get; set; }
    }
}