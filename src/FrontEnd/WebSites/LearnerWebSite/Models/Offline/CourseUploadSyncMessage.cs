//-------------------------------------------------------------------------------------
// <copyright file="CourseUploadSyncMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.Offline
{
    /// <summary>
    /// Model class representing the Course upload message to be consumed by IOT edge device.
    /// </summary>
    public class CourseUploadSyncMessage
    {
        /// <summary>
        /// Unique identifier for the course.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Category uuid representing the category the course is part of.
        /// </summary>
        public string CategoryId { get; set; }

        /// <summary>
        /// Cateogry name for the category the course is part of.
        /// </summary>
        public string CategoryName { get; set; }
    }
}
