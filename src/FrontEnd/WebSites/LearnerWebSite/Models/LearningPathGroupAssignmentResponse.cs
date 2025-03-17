// ***********************************************************************
// <copyright file="LearningPathGroupAssignmentResponse.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Implementation of all rest API's related to user.</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;

    using Microsoft.Learning.Mlx.Models.Enums;

    /// <summary>
    /// Data holder class for Learning path group assignment response.
    /// </summary>
    public class LearningPathGroupAssignmentResponse
    {
        /// <summary>
        /// Courses with parent information
        /// </summary>
        public List<LearningPathCourseWrapper> Courses { get; set; }

        /// <summary>
        /// Identifier for learning paths assigned to the group
        /// </summary>
        public List<int> AssignedLearningPathIds { get; set; }

        /// <summary>
        /// Data holder class for Learning path course with learning path identifier.
        /// </summary>
        public class LearningPathCourseWrapper : LearningPathCourse
        {
            /// <summary>
            /// Learning Path Identifier
            /// </summary>
            public int LearningPathId { get; set; }

            /// <summary>
            /// Learning Path Name
            /// </summary>
            public string LearningPathName { get; set; }

            /// <summary>
            /// Gets or sets the localized learning path names.
            /// </summary>
            /// <value>
            /// The localized learning path names.
            /// </value>
            public string LocalizedLearningPathNames { get; set; }

            /// <summary>
            /// Learning Path Name
            /// </summary>
            public int OrganizationId { get; set; }
        }
    }
}
