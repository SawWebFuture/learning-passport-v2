//-------------------------------------------------------------------------------------
// <copyright file="LearningPathCourseUserAdditionMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    using System.Collections.Generic;

    /// <summary>
    /// Queue Message model for adding users to courses of learning path
    /// </summary>
    public class LearningPathCourseUserAdditionMessage
    {
        /// <summary>
        /// Gets or sets the learning path Id.
        /// </summary>
        public int LearningPathId { get; set; }

        /// <summary>
        /// Gets or sets the admin user object.
        /// </summary>
        public MlxUser AdminUser { get; set; }

        /// <summary>
        /// Gets or sets the list of contacts.
        /// Here as of now, only one contact will be sent. 
        /// TODO: cleanup of single vs multiple ids across multiple admin API
        /// </summary>
        public List<string> Contacts { get; set; }

        /// <summary>
        /// Gets or sets the list of course IDs
        /// </summary>
        public List<int> CourseIds { get; set; }
    }
}
