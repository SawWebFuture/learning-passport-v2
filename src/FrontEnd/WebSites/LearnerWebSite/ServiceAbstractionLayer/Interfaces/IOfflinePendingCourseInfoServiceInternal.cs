// **************************************************************************
// <copyright file="IOfflinePendingCourseInfoServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// **************************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Models.Offline;

    /// <summary>
    /// Interface for Offline Notification Service
    /// </summary>
    public interface IOfflinePendingCourseInfoServiceInternal
    {
        /// <summary>
        /// Get pending courses to be synced on the edge device
        /// </summary>
        /// <returns>Response Message with HTTP status code and pending course sync count if retrieved successfully</returns>
        /// <response code="200">Pending Course Sync Count retrieved successfully</response>
        Task<CourseSyncInfoModel> GetPendingCourseSyncCountAsync(int deviceId);
    }
}
