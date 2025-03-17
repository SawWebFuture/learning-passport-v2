// ***********************************************************************
// <copyright file="CourseIdDataHolder.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Implementation of all rest API's related to user.</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models.DataHolder
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Data holder class for course ids.
    /// </summary>
    public class CourseIdDataHolder
    {
        /// <summary>
        /// Gets or sets ids of the courses
        /// </summary>
        [Required]
        public List<int> CourseIds { get; set; }
    }
}