//-------------------------------------------------------------------------------------
// <copyright file="CoursesEntity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// Courses entity
    /// </summary>
    public class CoursesEntity
    {
        /// <summary>
        /// Gets or sets the Courses.
        /// </summary>
        /// <value>
        /// The Courses.
        /// </value>
        public List<CourseEntity> Courses { get; set; }
    }
}