// <copyright file="IOfflineContent.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using System.Threading.Tasks;
using Microsoft.Learning.Mlx.DataAccess.Entities;

namespace Microsoft.Learning.Mlx.DAL.Contracts.ServiceContracts
{
    /// <summary>
    /// Interface OfflineContent
    /// </summary>
    public interface IOfflineContent
    {
        /// <summary>
        /// add new entry in offlineContent table
        /// </summary>
        /// <param name="offlineContent">OfflineContent object for adding</param>
        public Task AddOfflineContentAsync(OfflineContent offlineContent);

        /// <summary>
        /// Disable the Offline sync now ownward for given courseUuid
        /// </summary>
        /// <param name="courseUuid">Course Uuid</param>
        /// <returns> Task </returns>
        public Task DisableOfflineSyncAsync(System.Guid? courseUuid);

        /// <summary>
        /// Verify whether the offline content entry exists or not
        /// </summary>
        /// <param name="contentUuid">Content Uuid</param>
        /// <returns>bool</returns>
        public Task<bool> IsOfflineContentExist(System.Guid? contentUuid);
    }
}
