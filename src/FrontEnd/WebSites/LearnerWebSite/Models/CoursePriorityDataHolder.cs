// ***********************************************************************
// <copyright file="CoursePriorityDataHolder.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Implementation of all rest API's related to user.</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.ComponentModel.DataAnnotations;
    using Microsoft.Learning.Mlx.Models.Enums;

    /// <summary>
    /// Data holder class for course ids with priority.
    /// </summary>
    public class CoursePriorityDataHolder
    {
        /// <summary>
        /// Gets or sets course Id
        /// </summary>
        [Required]
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets course Priority
        /// </summary>
        [Required]
        public CoursePriority Priority { get; set; }
    }
}
