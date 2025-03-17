//-------------------------------------------------------------------------------------
// <copyright file="CourseDeleteSyncMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.Offline
{
    /// <summary>
    /// Model class representing the Course upload message to be consumed by IOT edge device.
    /// </summary>
    public class CourseDeleteSyncMessage
    {
        /// <summary>
        /// Unique identifier for the course.
        /// </summary>
        public string Id { get; set; }
    }
}
