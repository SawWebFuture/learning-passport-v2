//-------------------------------------------------------------------------------------
// <copyright file="HomeModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// Home model class
    /// </summary>
    public class HomeModel
    {
        /// <summary>
        /// Gets or sets the offers.
        /// </summary>
        /// <value>
        /// The offers.
        /// </value>
        public List<CategoryListInfo> Offers { get; set; }

        /// <summary>
        /// Gets or sets the course items.
        /// </summary>
        /// <value>
        /// The course items.
        /// </value>
        public List<CourseCategoryInfo> CourseItems { get; set; }

        /// <summary>
        /// Gets or sets the restricted course items.
        /// </summary>
        /// <value>
        /// The course items.
        /// </value>
        public List<CourseCategoryInfo> RestrictedCourseItems { get; set; }
    }
}