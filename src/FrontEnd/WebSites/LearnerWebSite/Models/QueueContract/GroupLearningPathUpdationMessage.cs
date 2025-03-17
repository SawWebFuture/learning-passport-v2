//-------------------------------------------------------------------------------------
// <copyright file="GroupLearningPathUpdationMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    using System.Collections.Generic;

    /// <summary>
    /// Group Learning Path Addition Queue Message model
    /// </summary>
    public class GroupLearningPathUpdationMessage
    {
        /// <summary>
        /// Gets or sets the group identifier.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the organization identifier.
        /// </summary>
        public int OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the Admin User Identifier.
        /// </summary>
        public int AdminUserId { get; set; }

        /// <summary>
        /// Gets or sets the Learning path identifiers added.
        /// </summary>
        public List<int> LearningPathIdsAdded { get; set; }

        /// <summary>
        /// Gets or sets the Learning path identifiers removed.
        /// </summary>
        public List<int> LearningPathIdsRemoved { get; set; }

        /// <summary>
        /// Gets or sets the list of course identifiers to remove.
        /// </summary>
        public List<int> CourseIdsToRemove { get; set; }
    }
}
