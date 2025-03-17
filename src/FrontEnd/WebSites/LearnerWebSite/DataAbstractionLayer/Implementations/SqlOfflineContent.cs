// <copyright file="SqlOfflineContent.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Learning.Mlx.DAL.Contracts.ServiceContracts;
using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
using Microsoft.Learning.Mlx.DataAccess.Entities;

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    /// <summary>
    /// Implementation of IOfflineContent
    /// </summary>
    public class SqlOfflineContent : SqlCommonTask, IOfflineContent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlOfflineContent"/> class.
        /// </summary>
        public SqlOfflineContent()
             : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlOfflineContent"/> class.
        /// </summary>
        /// <param name="context">Container context</param>
        public SqlOfflineContent(MlxContainer context)
        {
            this.Init(context);
        }

        /// <summary>
        /// Add OfflineContent item into the table and 
        /// mark the old row as not latest
        /// </summary>
        /// <param name="offlineContent">Offline content</param>
        public async Task AddOfflineContentAsync(OfflineContent offlineContent)
        {
            OfflineContent oldContent = await this.DbContext.OfflineContent.FirstOrDefaultAsync(c => (c.ContentUuid == offlineContent.ContentUuid || 
            c.CourseUuid == offlineContent.CourseUuid) 
            && c.IsLatest == true);

            if (oldContent != null)
            {
                oldContent.IsLatest = false;
                oldContent.UpdatedAt = System.DateTime.Now;
            }

            this.DbContext.OfflineContent.Add(offlineContent);
            await this.DbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Disable the Offline sync now ownward for given courseUuid
        /// </summary>
        /// <param name="courseUuid">Course Uuid</param>
        /// <returns> Task </returns>
        public async Task DisableOfflineSyncAsync(System.Guid? courseUuid)
        {
            OfflineContent offlineContent = await this.DbContext.OfflineContent.FirstOrDefaultAsync(c => (c.ContentUuid == courseUuid || c.CourseUuid == courseUuid) && c.IsLatest == true);

            if (offlineContent != null)
            {
                offlineContent.IsLatest = false;
                offlineContent.UpdatedAt = System.DateTime.Now;
                await this.DbContext.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Verify whether the offline content entry exists or not
        /// </summary>
        /// <param name="contentUuid">Content Uuid</param>
        /// <returns>bool</returns>
        public async Task<bool> IsOfflineContentExist(System.Guid? contentUuid)
        {
            OfflineContent offlineContent = await this.DbContext.OfflineContent.FirstOrDefaultAsync(c => c.ContentUuid == contentUuid && c.IsLatest == true);

            if (offlineContent != null) 
            {
                return true;
            }

            return false;
        }
    }
}
