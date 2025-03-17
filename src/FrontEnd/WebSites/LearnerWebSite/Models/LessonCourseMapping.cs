//-------------------------------------------------------------------------------------
// <copyright file="LessonCourseMapping.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;

    /// <summary>
    /// Lesson Course Mapping
    /// </summary>
    public class LessonCourseMapping
    {
        /// <summary>
        /// Gets or sets the id of lesson.
        /// </summary>
        public int LessonId { get; set; }

        /// <summary>
        /// Gets or sets the id of course
        /// </summary>
        public int CourseId { get; set; }
    }
}