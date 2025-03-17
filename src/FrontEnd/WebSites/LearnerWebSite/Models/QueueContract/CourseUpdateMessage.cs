//-------------------------------------------------------------------------------------
// <copyright file="CourseUpdateMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    using System.Collections.Generic;

    /// <summary>
    /// Course Update Queue Message model
    /// </summary>
    public class CourseUpdateMessage
    {
        /// <summary>
        /// Gets or sets the course Id.
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the CourseAction type
        /// </summary>
        public CourseAction Action { get; set; }
    }

    /// <summary>
    /// Enum representing the type of Course update action.
    /// </summary>
    public enum CourseAction
    {
        /// <summary>
        /// Represents that the Course is newly added.
        /// </summary>
        Created = 0,

        /// <summary>
        /// Represents modification to an existing course.
        /// </summary>
        Modified = 1,

        /// <summary>
        /// Represents that the course has been deleted.
        /// </summary>
        Deleted = 2,

        /// <summary>
        /// Represents that the course has been unmarked for OfflineSync
        /// </summary>
        DisableOfflineSync = 3,
    }
}
