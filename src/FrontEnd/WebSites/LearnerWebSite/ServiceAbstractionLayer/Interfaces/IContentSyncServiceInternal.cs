// **************************************************************************
// <copyright file="IContentSyncServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// **************************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Threading.Tasks;

    /// <summary>
    /// Interface for Content Sync service
    /// </summary>
    public interface IContentSyncServiceInternal
    {
        /// <summary>
        /// Publishes message to IoT Hub to delete course on edge devices.
        /// </summary>
        /// <param name="courseId">The course identifier</param>
        /// <param name="userId">The user identifier</param>
        Task DeleteCourseOnEdgeDevicesAsync(int courseId, int userId);
    }
}