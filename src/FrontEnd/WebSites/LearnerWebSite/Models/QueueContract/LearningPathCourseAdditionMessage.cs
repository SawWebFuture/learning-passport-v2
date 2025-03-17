//-------------------------------------------------------------------------------------
// <copyright file="LearningPathCourseAdditionMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    using System.Collections.Generic;

    /// <summary>
    /// Learning Path Course Addition Queue Message model
    /// </summary>
    public class LearningPathCourseAdditionMessage
    {
        /// <summary>
        /// Gets or sets the learning path identifier.
        /// </summary>
        public int LearningPathId { get; set; }

        /// <summary>
        /// Gets or sets the Admin User Identifier.
        /// </summary>
        public int AdminUserId { get; set; }

        /// <summary>
        /// Gets or sets the organization Identifier.
        /// </summary>
        public int OrgId { get; set; }

        /// <summary>
        /// Gets or sets the course identifiers.
        /// </summary>
        public List<int> CourseIds { get; set; }
    }
}
