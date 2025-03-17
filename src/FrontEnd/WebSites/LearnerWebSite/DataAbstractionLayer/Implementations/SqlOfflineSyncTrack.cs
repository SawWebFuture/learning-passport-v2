// <copyright file="SqlOfflineSyncTrack.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Learning.Mlx.DAL.Contracts.ServiceContracts;
using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
using Microsoft.Learning.Mlx.DataAccess.Entities;

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    /// <summary>
    /// Implementation of 
    /// </summary>
    public class SqlOfflineSyncTrack : SqlCommonTask, IOfflineSyncTrack
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlOfflineSyncTrack"/> class.
        /// </summary>
        public SqlOfflineSyncTrack()
             : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlOfflineSyncTrack"/> class.
        /// </summary>
        /// <param name="context">Container context</param>
        public SqlOfflineSyncTrack(MlxContainer context)
        {
            this.Init(context);
        }

        /// <summary>
        /// Checks if a Content is already synced with the given request Id
        /// </summary>
        /// <param name="requestId">Request Id</param>
        /// <param name="uniqueid">Content Unique Id</param>
        /// <returns>Returns true if content exists</returns>
        public bool CheckIfContentSynced(int requestId, Guid uniqueid)
        {
            return this.DbContext.OfflineSyncTrack.Any(cu => cu.RequestId == requestId && cu.UniqueId == uniqueid);
        }

        /// <summary>
        /// Add Synced Content item into the OfflineSyncTrack table 
        /// </summary>
        /// <param name="offlineSyncTrack">Offline content</param>
        public async Task AddOfflineContentAsync(OfflineSyncTrack offlineSyncTrack)
        {
            this.DbContext.OfflineSyncTrack.Add(offlineSyncTrack);
            await this.DbContext.SaveChangesAsync();
        }
    }
}