//-------------------------------------------------------------------------------------
// <copyright file="UpdateCourseCompletionMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    /// <summary>
    /// Course Completion Update Queue Message model
    /// </summary>
    public class UpdateCourseCompletionMessage
    {
        /// <summary>
        /// Gets or sets the course Id.
        /// </summary>
        public int CourseId { get; set; }
    }
}
