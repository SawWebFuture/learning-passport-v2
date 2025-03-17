// ***********************************************************************
// <copyright file="SearchResults.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// Class SearchResults.
    /// </summary>
    public class SearchResults
    {
        /// <summary>
        /// Gets or sets the courses.
        /// </summary>
        /// <value>The courses.</value>
        public List<CourseEntity> Courses { get; set; }

        /// <summary>
        /// Gets or sets the lessons.
        /// </summary>
        /// <value>The lessons.</value>
        public List<LessonSearchModel> Lessons { get; set; }
    }
}