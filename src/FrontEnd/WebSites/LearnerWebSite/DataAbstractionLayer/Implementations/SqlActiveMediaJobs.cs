// ***********************************************************************
// <copyright file="SqlActiveMediaJobs.cs" company="Microsoft Corporation">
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
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DAL.Mapping;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;

    /// <summary>
    /// SQL Implementation of ILesson interface
    /// </summary>
    public class SqlActiveMediaJobs : SqlCommonTask, IActiveMediaJobs
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlActiveMediaJobs"/> class.
        /// </summary>
        public SqlActiveMediaJobs()
             : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlActiveMediaJobs"/> class.
        /// </summary>
        /// <param name="context">Container context</param>
        public SqlActiveMediaJobs(MlxContainer context)
        {
            this.Init(context);
        }

        /// <summary>
        /// Get Active Media Job instance by Asset Id.
        /// </summary>
        /// <param name="assetId">Asset Id</param>
        /// <returns>Return Active Media Job instance.</returns>
        public ActiveMediaJobs GetJobByAssetId(string assetId)
        {
            return (from amj in this.DbContext.ActiveMediaJobs 
                    where amj.AssetID.Equals(assetId)
                    select amj).FirstOrDefault();
        }

        /// <inheritdoc />
        public async Task<ActiveMediaJobDto> GetByAssetIdAsync(string assetId)
        {
            var activeMediaJob = await this.DbContext.ActiveMediaJobs
                .FirstAsync(j => j.AssetID.Equals(assetId));

            return activeMediaJob.ToDto();
        }

        /// <summary>
        /// Returns an instance of all lesson encoding statuses
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <returns>List of Lesson statuses</returns>
        public List<LessonStatus> GetLessonsStatus(int courseId)
        {
            string queued = ActiveMediaJobEncodingStatus.QUEUED.ToString();
            List<LessonStatus> lessonStatuses = (from amj in this.DbContext.ActiveMediaJobs
                              join l in this.DbContext.Lesson on amj.LessonId equals l.LessonId
                              join ci in this.DbContext.CourseItems on l.CourseItemId equals ci.CourseItemId
                              where ci.CourseId == courseId
                              select new LessonStatus
                              {
                                  LessonId = l.LessonId,
                                  ThumbnailProgress = Math.Round(amj.ThumbnailTaskProgress, 2),
                                  ThumbnailStatus = amj.ThumbnailStatus != null ? amj.ThumbnailStatus : queued,
                                  EncodingProgress = Math.Round(amj.EncodingTaskProgress, 2),
                                  EncodingStatus = amj.EncodingStatus != null ? amj.EncodingStatus : queued
                              }).ToList();

            return lessonStatuses;
        }

        /// <summary>
        /// Returns a list of all active media jobs
        /// </summary>
        /// <returns>List of all active media jobs</returns>
        public List<ActiveMediaJobs> GetAllActiveMediaJobs()
        {
            return this.DbContext.ActiveMediaJobs.ToList();
        }

        /// <inheritdoc />
        public async Task<List<ActiveMediaJobDto>> ListAsync()
        {
            var activeMediaJobs = await this.DbContext.ActiveMediaJobs.ToListAsync();
            return activeMediaJobs.Select(j => j.ToDto()).ToList();
        }

        /// <inheritdoc />
        public async Task AddAsync(string assetId, string jobName, int lessonId)
        {
            var activeJob = new ActiveMediaJobs
            {
                AssetID = assetId,
                JobId = jobName,
                ThumbnailTaskProgress = 0,
                EncodingTaskProgress = 0,
                ThumbnailTaskId = string.Empty,
                EncodingTaskId = string.Empty,
                JobType = (byte)ActiveMediaJobType.New,
                EncodingStatus = ActiveMediaJobEncodingStatus.QUEUED.ToString(),
                CreateDateTime = DateTime.UtcNow,
                LastUpdateDateTime = DateTime.UtcNow,
                ThumbnailStatus = null,
                LessonId = lessonId
            };

            this.DbContext.ActiveMediaJobs.Add(activeJob);
            await this.DbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Updates the status of the ActiveMediaJob
        /// </summary>
        /// <param name="jobId">Job Id</param>
        /// <param name="status">Job status</param>
        public async Task UpdateEncodingStatusAsync(string jobId, ActiveMediaJobEncodingStatus status)
        {
            var activeJob = await this.DbContext.ActiveMediaJobs.Where(x => x.JobId == jobId).FirstOrDefaultAsync();
            activeJob.ThumbnailStatus = status.ToString();
            activeJob.EncodingStatus = status.ToString();
            activeJob.LastUpdateDateTime = DateTime.UtcNow;

            if (status == ActiveMediaJobEncodingStatus.FINISHED || status == ActiveMediaJobEncodingStatus.ERROR)
            {
                activeJob.ThumbnailTaskProgress = 100;
                activeJob.EncodingTaskProgress = 100;
            }
            else if (status == ActiveMediaJobEncodingStatus.PENDING_RETRY)
            {
                activeJob.ThumbnailTaskProgress = 0;
                activeJob.EncodingTaskProgress = 0;
            }

            await this.DbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Updates the encoding progress of the ActiveMediaJob
        /// </summary>
        /// <param name="jobId">Job Id</param>
        /// <param name="progress">Progress of the job</param>
        /// <returns>A <see cref="Task"/> representing the result of the asynchronous operation.</returns>
        public async Task UpdateEncodingProgressAsync(string jobId, double progress)
        {
            var activeJob = await this.DbContext.ActiveMediaJobs.Where(x => x.JobId == jobId).FirstOrDefaultAsync();
            activeJob.ThumbnailTaskProgress = progress;
            activeJob.EncodingTaskProgress = progress;
            activeJob.LastUpdateDateTime = DateTime.UtcNow;
            await this.DbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Deletes the job from the active media jobs table
        /// </summary>
        /// <param name="jobId">Job Id</param>
        public async Task DeleteActiveMediaJobAsync(string jobId)
        {
            var activeJob = await this.DbContext.ActiveMediaJobs.Where(x => x.JobId == jobId).FirstOrDefaultAsync();
            if (activeJob != null)
            {
                this.DbContext.ActiveMediaJobs.Remove(activeJob);
                await this.DbContext.SaveChangesAsync();
            }
        }
    }
}
