//-------------------------------------------------------------------------------------
// <copyright file="LessonStatus.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Lesson status
    /// </summary>
    public class LessonStatus
    {
        /// <summary>
        /// Gets or sets the lesson identifier.
        /// </summary>
        /// <value>
        /// The lesson identifier.
        /// </value>
        public int LessonId { get; set; }

        /// <summary>
        /// Gets or sets the thumbnail status.
        /// </summary>
        /// <value>
        /// The thumbnail status.
        /// </value>
        public string ThumbnailStatus { get; set; }

        /// <summary>
        /// Gets or sets the thumbnail progress.
        /// </summary>
        /// <value>
        /// The thumbnail progress.
        /// </value>
        public double ThumbnailProgress { get; set; }

        /// <summary>
        /// Gets or sets the encoding status.
        /// </summary>
        /// <value>
        /// The encoding status.
        /// </value>
        public string EncodingStatus { get; set; }

        /// <summary>
        /// Gets or sets the encoding progress.
        /// </summary>
        /// <value>
        /// The encoding progress.
        /// </value>
        public double EncodingProgress { get; set; }
    }
}