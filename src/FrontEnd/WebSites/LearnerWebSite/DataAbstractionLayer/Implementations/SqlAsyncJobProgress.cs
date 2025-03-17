// ***********************************************************************
// <copyright file="SqlAsyncJobProgress.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// SQL implementation for AuditLog schema.
    /// </summary>
    /// <seealso cref="IAuditLog" />
    public class SqlAsyncJobProgress : SqlCommonTask, IAsyncJobProgress
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlAsyncJobProgress"/> class.
        /// </summary>
        public SqlAsyncJobProgress()
             : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlAsyncJobProgress"/> class.
        /// </summary>
        /// <param name="context">The MLX container.</param>
        public SqlAsyncJobProgress(MlxContainer context)
        {
            this.Init(context);
        }

        /// <inheritdoc/>
        public async Task AddJobAsync(AsyncTaskExecutorMessage queueMessage, Guid trackingId)
        {
            Guid jobId = Guid.Parse(queueMessage.MessageId);

            this.DbContext.AsyncJobProgress.Add(new AsyncJobProgress
            {
                JobId = jobId,
                JobStatus = (byte)AsyncJobStatus.Submitted,
                JobType = (int)queueMessage.AsyncTaskActionType,
                CreateDateTime = DateTime.UtcNow,
                LastUpdateDateTime = DateTime.UtcNow,
                TrackingId = trackingId
            });

            await this.DbContext.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public Task<AsyncJobProgress> GetJobProgressAsync(string jobId)
        {
            Guid jobIdGuid = Guid.Parse(jobId);
            return this.DbContext.AsyncJobProgress.FindAsync(jobIdGuid);
        }

        /// <inheritdoc/>
        public async Task UpdateJobStatusAsync(string jobId, double progress, AsyncJobStatus jobStatus, Dictionary<string, string> exceptionMetaData = null)
        {
            Guid jobIdGuid = Guid.Parse(jobId);
            AsyncJobProgress currentProgress = await this.DbContext.AsyncJobProgress.FindAsync(jobIdGuid);
            if (currentProgress != null)
            {
                currentProgress.Progress = progress;
                currentProgress.JobStatus = (byte)jobStatus;
                currentProgress.LastUpdateDateTime = DateTime.UtcNow;
                if (progress == 100.0d)
                {
                    currentProgress.CompletionDateTime = DateTime.UtcNow;
                }

                if (exceptionMetaData != null)
                {
                    currentProgress.Metadata = exceptionMetaData.ToJsonString();
                }

                await this.DbContext.SaveChangesAsync();
            }
        }

        /// <inheritdoc/>
        public async Task<List<AsyncJobProgress>> GetJobsProgressByTrackingIdsAsync(List<string> trackingIds)
        {
            List<Guid> trackingIdsGuid = trackingIds.Select(t => Guid.Parse(t)).ToList();
            return await this.DbContext.AsyncJobProgress.AsNoTracking().Where(c => trackingIdsGuid.Contains((Guid)c.TrackingId)).ToListAsync();
        }
    }
}