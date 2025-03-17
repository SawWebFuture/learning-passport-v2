// ***********************************************************************
// <copyright file="LearningPathGroupAssigmentRequest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Implementation of all rest API's related to user.</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models.DataHolder
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Data holder class for course ids with priority.
    /// </summary>
    public class LearningPathGroupAssigmentRequest
    {
        /// <summary>
        /// Course Priority for new courses
        /// </summary>
        [Required]
        public List<CoursePriorityDataHolder> AddedCoursePriorities { get; set; }

        /// <summary>
        /// Course Priority updates for existing courses
        /// </summary>
        [Required]
        public List<CoursePriorityDataHolder> UpdatedCoursePriorities { get; set; }

        /// <summary>
        /// Course identifiers for removal
        /// </summary>
        [Required]
        public List<int> RemovedCourseIds { get; set; }

        /// <summary>
        /// New Learning path identifiers
        /// </summary>
        [Required]
        public List<int> AddedLearningPathIds { get; set; }

        /// <summary>
        /// Learning path identifiers for removal
        /// </summary>
        [Required]
        public List<int> RemovedLearningPathIds { get; set; }
    }
}
