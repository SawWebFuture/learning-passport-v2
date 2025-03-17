//-------------------------------------------------------------------------------------
// <copyright file="GroupCourseUserAdditionMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    using System.Collections.Generic;

    /// <summary>
    /// Group Course Addition Queue Message model
    /// </summary>
    public class GroupCourseUserAdditionMessage
    {
        /// <summary>
        /// Gets or sets the group identifier.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the Admin User Identifier.
        /// </summary>
        public int AdminUserId { get; set; }

        /// <summary>
        /// Gets or sets the course identifier.
        /// </summary>
        public List<int> CourseIds { get; set; }
    }
}
