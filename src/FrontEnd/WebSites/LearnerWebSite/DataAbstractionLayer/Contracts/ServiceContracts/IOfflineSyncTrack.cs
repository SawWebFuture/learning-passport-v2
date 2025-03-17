// <copyright file="IOfflineSyncTrack.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using System;
using System.Threading.Tasks;
using Microsoft.Learning.Mlx.DataAccess.Entities;

namespace Microsoft.Learning.Mlx.DAL.Contracts.ServiceContracts
{
    /// <summary>
    /// Interface OfflineSyncTrack
    /// </summary>
    public interface IOfflineSyncTrack
    {
        /// <summary>
        /// add new entry in OfflineSyncTrack table
        /// </summary>
        /// <param name="offlineSyncTrack">OfflineContent object for adding</param>
        public Task AddOfflineContentAsync(OfflineSyncTrack offlineSyncTrack);

        /// <summary>
        /// Checks if a Content is already synced with the given request Id
        /// </summary>
        /// <param name="requestId">Request Id of the Content</param>
        /// <param name="uniqueId">Content unique ID</param>
        /// <returns>Returns true if content exists</returns>
        public bool CheckIfContentSynced(int requestId, Guid uniqueId);
    }
}