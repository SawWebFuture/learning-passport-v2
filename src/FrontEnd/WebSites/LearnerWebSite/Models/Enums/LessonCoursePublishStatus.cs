// ***********************************************************************
// <copyright file="LessonCoursePublishStatus.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Enumeration Lesson Course Publish
    /// </summary>
    public enum LessonCoursePublishStatus
    {
        /// <summary>
        /// The no lessons
        /// </summary>
        NoLessons,

        /// <summary>
        /// The no content in lesson
        /// </summary>
        NoContentInLesson,

        /// <summary>
        /// The content
        /// </summary>
        Content,

        /// <summary>
        /// The VideoUploadInProgress
        /// </summary>
        VideoUploadInProgress,
    }
}