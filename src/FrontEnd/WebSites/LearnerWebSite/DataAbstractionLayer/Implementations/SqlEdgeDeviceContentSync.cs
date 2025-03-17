// <copyright file="SqlEdgeDeviceContentSync.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Learning.Mlx.DAL.Contracts.ServiceContracts;
using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
using Microsoft.Learning.Mlx.DataAccess.Entities;
using Microsoft.Learning.Mlx.Models.Offline;
using Newtonsoft.Json;

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    /// <summary>
    /// Implementation of IEdgeDeviceContentSync
    /// </summary>
    public class SqlEdgeDeviceContentSync : SqlCommonTask, IEdgeDeviceContentSync
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlEdgeDeviceContentSync"/> class.
        /// </summary>
        public SqlEdgeDeviceContentSync()
             : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlEdgeDeviceContentSync"/> class.
        /// </summary>
        /// <param name="context">Container context</param>
        public SqlEdgeDeviceContentSync(MlxContainer context)
        {
            this.Init(context);
        }

        /// <summary>
        /// Get new Offline content for syncing
        /// from EdgeDevice content sync state table and OfflineCloud table
        /// This will fetch only the non-synced content
        /// </summary>
        /// <param name="deviceName">Edge device name</param>
        /// <param name="size">Total number of records</param>
        public async Task<List<SQLContentSyncRequestModel>> GetContentForSyncingAsync(string deviceName, int size)
        {
            // first get the count of non-acknowledge content for given device
            int nonAcknowledgedCount = GetNonAcknowldgedContentCount(deviceName);

            if (size > nonAcknowledgedCount)
            {
                PopulateEdgeDeviceContentSyncStateFromOfflineContent(deviceName, size - nonAcknowledgedCount);
            }

            Task<List<SQLContentSyncRequestModel>> contentSyncRequests = DbContext.Database.SqlQuery<SQLContentSyncRequestModel>(
                "select TOP (@p1) EDCS.Id as Id, OC.ActionType as ActionType, OC.ContentId as ContentId, OC.ContentUuid as ContentUuid, OC.CourseUuid as CourseUuid, " +
                "OC.CategoryUuid as CategoryUuid, OC.CategoryName as CategoryName " +
                "from MSLCatalog.EdgeDeviceContentSyncState EDCS " +
                "join MSLCatalog.OfflineContent OC on (EDCS.ContentId = OC.ContentId and EDCS.DeviceName = @p0) " +
                "where OC.IsLatest = 1 and EDCS.IsContentSynced = 0 order by EDCS.RetryCount, EDCS.Id",
                deviceName, 
                size).ToListAsync();

            return await contentSyncRequests;
        }

        /// <summary>
        /// For updating the acknowledgement of synced contents using ids
        /// </summary>
        /// <param name="ids">Primary ids</param>
        public void UpdateAcknowledgement(List<int> ids)
        {
            if (ids.Any())
            {
                List<EdgeDeviceContentSyncState> results = (from EDCS in this.DbContext.EdgeDeviceContentSyncState
                                                            where EDCS.IsContentSynced == false && ids.Contains(EDCS.Id)
                                                            select EDCS).ToList();

                foreach (EdgeDeviceContentSyncState state in results)
                {
                    state.IsContentSynced = true;
                    state.UpdatedAt = DateTime.Now;
                }

                this.DbContext.SaveChanges();
            }
        }

        /// <summary>
        /// For updating the retry count of unsynced contents using ids
        /// </summary>
        /// <param name="ids">Primary ids</param>
        public void IncrementRetryCount(List<int> ids)
        {
            if (ids.Any())
            {
                List<EdgeDeviceContentSyncState> results = (from EDCS in this.DbContext.EdgeDeviceContentSyncState
                                                            where EDCS.IsContentSynced == false && ids.Contains(EDCS.Id)
                                                            select EDCS).ToList();

                foreach (EdgeDeviceContentSyncState state in results)
                {
                    if (state.RetryCount < byte.MaxValue)
                    {
                        ++state.RetryCount;
                        state.UpdatedAt = DateTime.Now;
                    }
                }

                this.DbContext.SaveChanges();
            }
        }

        /// <summary>
        /// Get pending course sync information
        /// from EdgeDevice content sync state table ,OfflineCloud and Course table
        /// This will fetch only the pending non-synced content
        /// </summary>
        /// <param name="deviceName">Edge device name</param>
        public async Task<List<PendingCourseSyncModel>> GetPendingCourseSyncInfoAsync(string deviceName)
        {
            Task<List<PendingCourseSyncModel>> pendingCourses = DbContext.Database.SqlQuery<PendingCourseSyncModel>(
                "select OC.CourseUuid as CourseUuid, C.CourseName as CourseName, EDCS.RetryCount as RetryCount, EDCS.IsContentSynced as IsContentSynced " +
                "from MSLCatalog.OfflineContent OC " +
                "left join MSLCatalog.EdgeDeviceContentSyncState EDCS on (OC.ContentId = EDCS.ContentId and EDCS.DeviceName = @p0) " +
                "left join MSLCatalog.Course C ON OC.CourseUuid = C.Uuid " +
                "where oc.IsLatest = 1 and oc.CourseUuid IS NOT NULL",
                deviceName).ToListAsync();

            return await pendingCourses;
        }

        /// <summary>
        /// Populate EdgeDevice content sync state from Offline content table
        /// </summary>
        /// <param name="deviceName">Device Name</param>
        /// <param name="size">Size</param>
        private void PopulateEdgeDeviceContentSyncStateFromOfflineContent(string deviceName, int size)
        {
            if (size < 1 || string.IsNullOrWhiteSpace(deviceName))
            {
                return;
            }

            DbContext.Database.ExecuteSqlCommand(
                "INSERT INTO MSLCatalog.EdgeDeviceContentSyncState(DeviceName, ContentId) " +
                "select TOP (@p1) @p0 as DeviceName, OC.ContentId from " +
                "[MSLCatalog].[OfflineContent] OC LEFT JOIN [MSLCatalog].[EdgeDeviceContentSyncState] " +
                "EDCS on (OC.ContentId = EDCS.ContentId AND EDCS.DeviceName = @p0) " +
                "where EDCS.Id IS NULL and OC.IsLatest = 1 order by OC.ContentId asc ",
                deviceName,
                size);

            return;
        }

        /// <summary>
        /// return the non-acknowledged content
        /// </summary>
        /// <param name="deviceName">Device Name</param>
        /// <returns>Count of non-acknowldged content</returns>
        private int GetNonAcknowldgedContentCount(string deviceName)
        {
            int count = (from EDCS in this.DbContext.EdgeDeviceContentSyncState
                         join OC in this.DbContext.OfflineContent
                         on EDCS.ContentId equals OC.ContentId
                         where EDCS.DeviceName == deviceName && OC.IsLatest == true && EDCS.IsContentSynced == false
                         select EDCS.Id).Count();
            return count;
        }
    }
}
