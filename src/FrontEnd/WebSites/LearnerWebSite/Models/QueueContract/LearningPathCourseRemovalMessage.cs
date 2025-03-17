//-------------------------------------------------------------------------------------
// <copyright file="LearningPathCourseRemovalMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    using System.Collections.Generic;

    /// <summary>
    /// Learning Path Course Removal Queue Message model
    /// </summary>
    public class LearningPathCourseRemovalMessage
    {
        /// <summary>
        /// Gets or sets the learning path identifier.
        /// </summary>
        public int LearningPathId { get; set; }

        /// <summary>
        /// Gets or sets the current user identifier.
        /// </summary>
        public int CurrentUserId { get; set; }

        /// <summary>
        /// Gets or sets the list of course identifiers removed from the learning path.
        /// </summary>
        public List<int> CourseIdsRemoved { get; set; }
    }
}
