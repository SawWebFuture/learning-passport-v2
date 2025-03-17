//-------------------------------------------------------------------------------------
// <copyright file="GroupCourseRemovalMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    using System.Collections.Generic;

    /// <summary>
    /// Group Course Removal Queue Message model
    /// </summary>
    public class GroupCourseRemovalMessage
    {
        /// <summary>
        /// Gets or sets the group identifier.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the current user identifier.
        /// </summary>
        public int CurrentUserId { get; set; }

        /// <summary>
        /// Gets or sets the list of course identifiers to be removed form the group.
        /// </summary>
        public List<int> CourseIdsToRemove { get; set; }
    }
}
