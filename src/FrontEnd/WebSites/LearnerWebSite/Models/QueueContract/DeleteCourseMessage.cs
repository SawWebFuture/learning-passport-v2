//-------------------------------------------------------------------------------------
// <copyright file="DeleteCourseMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    using System.Collections.Generic;

    /// <summary>
    /// Delete course Queue Message model
    /// </summary>
    public class DeleteCourseMessage
    {
        /// <summary>
        /// Gets or sets the course Id.
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the Admin User Identifier.
        /// </summary>
        public int AdminUserId { get; set; }
    }
}
