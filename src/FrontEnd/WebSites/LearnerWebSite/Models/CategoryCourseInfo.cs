//-------------------------------------------------------------------------------------
// <copyright file="CategoryCourseInfo.cs" company="Microsoft Corporation">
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
    /// Information associated to Categories and Courses.
    /// </summary>
    public class CategoryCourseInfo
    {
        /// <summary>
        /// Gets or sets the Category List.
        /// </summary>
        /// <value>The Category List.</value>
        public List<CategoryInfo> CategoryList { get; set; }

        /// <summary>
        /// Gets or sets the Course List.
        /// </summary>
        /// <value>The Course List.</value>
        public List<CourseInfo> CourseList { get; set; }

        /// <summary>
        /// Gets or sets the restricted course list.
        /// </summary>
        /// <value>The restricted course list.</value>
        public List<CourseInfo> RestrictedCourseList { get; set; }
    }
}