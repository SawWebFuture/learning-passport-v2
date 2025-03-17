// ***********************************************************************
// <copyright file="OrganizationMismatchInfo.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Organization Mismatch Information.
    /// </summary>
    public class OrganizationMismatchInfo
    {
        /// <summary>
        /// Gets or sets the number of instances, where group and learning path's organization do not match.
        /// </summary>
        public int GroupLearningPathOrgMismatchCount { get; set; }

        /// <summary>
        /// Gets or sets the number of instances, where group and course's organization do not match.
        /// </summary>
        public int GroupCourseOrgMismatchCount { get; set; }

        /// <summary>
        /// Gets or sets the number of instances, where group and user's organization do not match.
        /// </summary>
        public int GroupUserOrgMismatchCount { get; set; }

        /// <summary>
        /// Gets or sets the number of instances, where learning path and course's organization do not match.
        /// </summary>
        public int LearningPathCourseOrgMismatchCount { get; set; }

        /// <summary>
        /// Gets or sets the number of instances, where learning path and user's organization do not match.
        /// </summary>
        public int LearningPathUserOrgMismatchCount { get; set; }

        /// <summary>
        /// Gets or sets the number of instances, where course and user's organization do not match.
        /// </summary>
        public int CourseUserOrgMismatchCount { get; set; }
    }
}