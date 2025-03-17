// ***********************************************************************
// <copyright file="ContentSyncActionType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Content Synchronization action type enum
    /// </summary>
    public enum ContentSyncActionType
    {
        /// <summary>
        /// Upload a course
        /// </summary>
        CourseUpload = 0,

        /// <summary>
        /// Delete a course
        /// </summary>
        CourseDelete = 1,

        /// <summary>
        /// Sync brand setting
        /// </summary>
        SyncBranding = 2
    }
}