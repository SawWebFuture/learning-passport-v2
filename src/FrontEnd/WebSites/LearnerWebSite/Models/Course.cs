// ***********************************************************************
// <copyright file="Course.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Class Course.
    /// </summary>
    public class Course
    {
        /// <summary>
        /// Gets or sets the course identifier.
        /// </summary>
        /// <value>The course identifier.</value>
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the master course identifier.
        /// </summary>
        /// <value>The master course identifier.</value>
        public int MasterCourseId { get; set; }
    }
}