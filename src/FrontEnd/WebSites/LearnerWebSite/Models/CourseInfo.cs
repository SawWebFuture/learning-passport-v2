//-------------------------------------------------------------------------------------
// <copyright file="CourseInfo.cs" company="Microsoft Corporation">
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
    /// Information associated to Course.
    /// </summary>
    public class CourseInfo
    {
        /// <summary>
        /// Gets or sets the Course Id.
        /// </summary>
        /// <value>The Course Id.</value>
        public int CourseIdKey { get; set; }

        /// <summary>
        /// Gets or sets the Course Name.
        /// </summary>
        /// <value>The Course Name.</value>
        public string CourseName { get; set; }

        /// <summary>
        /// Gets or sets the Course Priority in group.
        /// </summary>
        /// <value>The Course Priority.</value>
        public string CoursePriority { get; set; }

        /// <summary>
        /// Gets or sets the Parent Category Id.
        /// </summary>
        /// <value>The Parent Category Id.</value>
        public int ParentId { get; set; }

        /// <summary>
        ///  Gets or sets a value indicating whether this instance is selected.
        /// </summary>
        /// <value>The Selected.</value>
        public bool IsSelected { get; set; }
    }
}