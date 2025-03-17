// ***********************************************************************
// <copyright file="CategoryEntity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// Class CategoryEntity
    /// </summary>
    public class CategoryEntity
    {
        /// <summary>
        /// Gets or sets the Category Id
        /// </summary>
        public int CategoryId { get; set; }

        /// <summary>
        /// Gets or sets the Category Name
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// Gets or sets the Category Description
        /// </summary>
        public string CategoryDescription { get; set; }

        /// <summary>
        /// Gets or sets the Category Image
        /// </summary>
        public string CategoryImage { get; set; }

        /// <summary>
        /// Gets or sets the courses
        /// </summary>
        public List<CourseEntity> Courses { get; set; }
    }
}