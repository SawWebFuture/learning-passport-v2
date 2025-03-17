// <copyright file="IEdgeDeviceContentSync.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Learning.Mlx.Commons;
using Microsoft.Learning.Mlx.DataAccess.Entities;
using Microsoft.Learning.Mlx.Models.Offline;

namespace Microsoft.Learning.Mlx.DAL.Contracts.ServiceContracts
{
    /// <summary>
    /// Edge Device content Sync state
    /// </summary>
    public interface IEdgeDeviceContentSync
    {
        /// <summary>
        /// For updating the acknowledgement of synced contents using ids
        /// </summary>
        /// <param name="ids">Primary ids</param>
        void UpdateAcknowledgement(List<int> ids);

        /// <summary>
        /// For updating the retry count of unsynced contents using ids
        /// </summary>
        /// <param name="ids">Primary ids</param>
        void IncrementRetryCount(List<int> ids);

        /// <summary>
        /// Get pending course sync information
        /// from EdgeDevice content sync state table and OfflineCloud table
        /// This will fetch only the pending non-synced content
        /// </summary>
        /// <param name="deviceName">Edge device name</param>
        Task<List<PendingCourseSyncModel>> GetPendingCourseSyncInfoAsync(string deviceName);

        /// <summary>
        /// Get new Offline content for syncing
        /// from EdgeDevice content sync state table and OfflineCloud table
        /// This will fetch only the non-synced content
        /// </summary>
        /// <param name="deviceName">Edge device name</param>
        /// <param name="size">Size</param>
        Task<List<SQLContentSyncRequestModel>> GetContentForSyncingAsync(string deviceName, int size);
    }
}
