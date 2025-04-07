// <copyright file="FFMpegEncodingJobStatusCheckerJob.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.BackgroundJobs
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.MCTMediaServices;
    using Microsoft.Learning.Mlx.MCTMediaServices.Helpers;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Newtonsoft.Json;
    using Quartz;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;
    using Lesson = Microsoft.Learning.Mlx.DataAccess.Entities.Lesson;

    /// <summary>
    /// Background job for checking progress of the FFMPegEncodingJob.
    /// Concurrent execution is disallowed, thus preventing multiple instances of the job from running at the same time.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="FFMpegEncodingJobStatusCheckerJob"/> class.
    /// </remarks>
    /// <param name="logger">Logger.</param>
    /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
    [DisallowConcurrentExecution]
    public class FFMpegEncodingJobStatusCheckerJob(
        ILogger<FFMpegEncodingJobStatusCheckerJob> logger,
        IDataAccessFactory dataAccessFactory)
        : IJob
    {
        private readonly ILogger<FFMpegEncodingJobStatusCheckerJob> logger = logger;
        private readonly IDataAccessFactory dataAccessFactory = dataAccessFactory;

        /// <summary>
        /// Called by the Scheduler when an associated Trigger fires.
        /// </summary>
        /// <param name="jobExecutionContext">A context bundle containing Job environment metadata and settings.</param>
        /// <returns>Completed Task instance.</returns>
        public async Task Execute(IJobExecutionContext jobExecutionContext)
        {
            logger.LogInformation("FFMpeg encoding job status checker job started");
            logger.LogInformation("Getting Active Media Jobs from Database");

            var activeMediaJobs = await this.dataAccessFactory.GetActiveMediaJobsInstance().ListAsync();
            if (activeMediaJobs.Count == 0)
            {
                // Pause MediaServicesJob when there are no more active media jobs required to be polled.
                logger.LogInformation("No Active media jobs found, pausing the job");
                await jobExecutionContext.Scheduler.PauseJob(jobExecutionContext.JobDetail.Key);
                return;
            }

            logger.LogInformation("Found {activeMediaJobsCount} Active Media Jobs", activeMediaJobs.Count);

            var activeLessonIds = new HashSet<int>(activeMediaJobs.Select(aj => aj.LessonId));
            var activeLessons = await this.dataAccessFactory.GetLessonInstance().GetLessonsByLessonIdsAsync(activeLessonIds);

            /* Memory cache instance is not actually a Singleton.
               It is disposed and instantiated again on Purge calls.
               Therefore, a fresh reference to the cache instance has to be retrieved everytime.
               TODO: Move caching layer to a better DI & Singleton based pattern. */
            ICCourse cacheCourse = new CacheCourse(logger, CacheFactory.GetCacheInstance());

            foreach (var activeJob in activeMediaJobs)
            {
                using (logger.BeginScope("AssetId: {assetId} - JobId: {jobId} - LessonId: {lessonId} - CreateDateTime: {CreateDateTime} - LastUpdateDateTime: {LastUpdateDateTime} - Status: {encodingStatus} ", activeJob.AssetID, activeJob.JobId, activeJob.LessonId, activeJob.CreateDateTime, activeJob.LastUpdateDateTime, activeJob.EncodingStatus))
                {
                    try
                    {
                        // Check if we can parse the encoding status.
                        if (!Enum.TryParse(activeJob.EncodingStatus, out ActiveMediaJobEncodingStatus currentEncodingStatus))
                        {
                            logger.LogError("Error when parsing the Active Media Job status");
                            continue;
                        }

                        logger.LogInformation("Processing Active Media Job with status: {encodingStatus}", currentEncodingStatus.ToString());

                        switch (currentEncodingStatus)
                        {
                            case ActiveMediaJobEncodingStatus.ERROR:
                                await ProcessErrorEncodingStatusAsync(activeJob, activeLessons, cacheCourse);
                                break;
                            case ActiveMediaJobEncodingStatus.FINISHED:
                                await ProcessFinalEncodingStatusAsync(activeJob, activeLessons, cacheCourse);
                                break;
                            case ActiveMediaJobEncodingStatus.QUEUED:
                            case ActiveMediaJobEncodingStatus.RUNNING:
                            case ActiveMediaJobEncodingStatus.PENDING_RETRY:
                                await ProcessIntermediateEncodingStatusAsync(activeJob, activeMediaJobs);
                                break;
                            default:
                                logger.LogInformation("Active Media Job has a state that does not perform any action: {encodingStatus}", currentEncodingStatus.ToString());
                                continue;
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.MediaServiceWebJob));
                    }
                }
            }
        }

        /// <summary>
        /// Processes active media jobs that are in a Finished state.
        /// </summary>
        /// <param name="activeJob"> active media job </param>
        /// <param name="activeLessons"> active lessons </param>
        /// <param name="cacheCourse"> course cache </param>
        private async Task ProcessFinalEncodingStatusAsync(ActiveMediaJobDto activeJob, Dictionary<int, Lesson> activeLessons, ICCourse cacheCourse)
        {
            var activeLesson = activeLessons[activeJob.LessonId];
            logger.LogInformation("Lesson Data - DownloadUrl {DownloadUrl} - ThumbnailUrl {ThumbnailUrl} - Url: {Url} - VideoAsset: {VideoAsset}", activeLesson.DownloadUrl, activeLesson.ThumbnailUrl, activeLesson.Url, activeLesson.VideoAsset);

            int courseId = this.dataAccessFactory.GetCourseItemInstance().GetCourseIdByCourseItemId(activeLesson.CourseItemId);

            logger.LogInformation("Updating Lesson Urls (Url, PlaybackUrl, DownloadUrl, ThumbnailUrl, VideoAsset)");

            // The assetId is obtained by parsing the AssetID property of the ActiveMediaJob (e.g. "AssetID:input-1ef56fd6-6b8a-479e-9682-ad220c314d40")
            var assetId = activeJob.AssetID[14..];
            string url = MediaAssetsHelper.GetDashManifestUrl(assetId);
            string playbackUrl = MediaAssetsHelper.GetDashManifestUrl(assetId);
            string downloadUrl = MediaAssetsHelper.GetDownloarUrl(assetId);

            var isVideoFile = Commons.Constants.SupportedUploadContentVideoFileExtensions.Contains(activeLesson.FileExtension, StringComparer.OrdinalIgnoreCase);
            string thumbnailUrl = isVideoFile ? MediaAssetsHelper.GetThumbnailUrl(assetId) : string.Empty;

            // Store the input and output asset ids.
            string videoAsset = JsonConvert.SerializeObject(new MediaAsset
            {
                InputMediaAssetName = activeJob.AssetID[8..],
                ThumbnailAssetName = isVideoFile ? MediaAssetsHelper.GetOutputRelativePath(assetId) : string.Empty,
                OutputMediaAssetName = MediaAssetsHelper.GetOutputRelativePath(assetId),
            });

            await this.dataAccessFactory.GetLessonInstance().UpdateLessonUrlsAsync(activeLesson.LessonId, url, playbackUrl, downloadUrl, isVideoFile, thumbnailUrl, videoAsset);
            logger.LogInformation("Updated Lesson in Database");

            // Clear cached course metadata to reflect updated lesson values.
            logger.LogInformation("Removing Course Metadata from cache");
            cacheCourse.RemoveCourseMetaData(courseId);

            await DeleteActiveMediaJobIfExceedsTimeAsync(activeJob);
        }

        /// <summary>
        /// Processes active media jobs that are in Error state.
        /// </summary>
        /// <param name="activeJob"> active media job </param>
        /// <param name="activeLessons"> active lessons </param>
        /// <param name="cacheCourse"> course cache </param>
        private async Task ProcessErrorEncodingStatusAsync(ActiveMediaJobDto activeJob, Dictionary<int, Lesson> activeLessons, ICCourse cacheCourse)
        {
            string encodingJobErrorMessage = string.Format(
                    ErrorResource.ErrorFFmpegEncodingJobFailed,
                    ActiveMediaJobEncodingStatus.ERROR.ToString(),
                    "The FFmpeg encoding Pipeline finished in Error");

            await DeleteActiveMediaJobIfExceedsTimeAsync(activeJob);

            throw new SangamException(
                string.Format(
                    ErrorResource.ErrorFFmpegEncodingJobFailed,
                    encodingJobErrorMessage,
                    encodingJobErrorMessage),
                ErrorResourceCode.ErrorFFmpegEncodingJobFailed,
                HttpStatusCode.InternalServerError,
                Severity.Significant);
        }

        /// <summary>
        /// Delete active media job if it has been in same state for more than 1 minute.
        /// </summary>
        /// <param name="activeJob"> active media job </param>
        private async Task DeleteActiveMediaJobIfExceedsTimeAsync(ActiveMediaJobDto activeJob)
        {
            // Admin UI depends on the final job state to refresh the page. Hence when a job
            // is finished, it is not instantly removed from the active media jobs table, to
            // provide UI with sufficient time to observe a finished state in its subsequent
            // polls and auto-refresh without having the admin to do it manually.
            logger.LogInformation("Checking if Active Media Job is in the same state for more than 1 minute");
            if ((DateTime.UtcNow - activeJob.LastUpdateDateTime).TotalMinutes > 1)
            {
                logger.LogInformation("Active Media Job has been in the same status for more than 1 minute and will be removed");
                await this.dataAccessFactory.GetActiveMediaJobsInstance().DeleteActiveMediaJobAsync(activeJob.AssetID);
            }
        }

        private async Task ProcessIntermediateEncodingStatusAsync(ActiveMediaJobDto activeJob, List<ActiveMediaJobDto> activeMediaJobs)
        {
            var totalMinutes = (DateTime.UtcNow - activeJob.LastUpdateDateTime).TotalMinutes;
            logger.LogInformation("Processing Intermediate Encoding status, total minutes: {totalMinutes}", totalMinutes);
            if (totalMinutes <= MediaConstants.MaxTimeInMinutesInNonFinalState)
            {
                logger.LogInformation("The active media job did not exceed the maximum time ({MaxTimeInMinutesInNonFinalState} minutes) in a non-final state.", MediaConstants.MaxTimeInMinutesInNonFinalState);
                return;
            }

            var intermediateStatusExceptRunning = new[] { ActiveMediaJobEncodingStatus.QUEUED.ToString(), ActiveMediaJobEncodingStatus.PENDING_RETRY.ToString() };

            // If the encoding status is QUEUED or PENDING_RETRY, check if there are any active jobs in RUNNING state that have not exceeded the maximum time in non final state.
            if (intermediateStatusExceptRunning.Contains(activeJob.EncodingStatus) && activeMediaJobs.Any(x => x.EncodingStatus == ActiveMediaJobEncodingStatus.RUNNING.ToString()
                        && (DateTime.UtcNow - x.LastUpdateDateTime).TotalMinutes <= MediaConstants.MaxTimeInMinutesInNonFinalState))
            {
                // In this scenario, we cannot determine if the job in QUEUED/PENDING_RETRY state is stuck or not as there are active jobs in RUNNING state that have not exceeded
                // the maximum time in non final state.
                // The job could be in QUEUED/PENDING_RETRY state because the encoding job is waiting for a resource to be available (container apps reached the maximum concurrency)
                // or because it could not be processed.
                // We have to wait for the active jobs in RUNNING state to finish or exceed the maximum time in non final state to determine if the job in QUEUED/PENDING_RETRY state is stuck.
                logger.LogInformation("The active media job exceeded the maximum time ({MaxTimeInMinutesInNonFinalState} minutes) but Found another active media job Running.", MediaConstants.MaxTimeInMinutesInNonFinalState);
                return;
            }

            // The job has been in a non-final state for more than the maximum time allowed and it is considered stuck.
            logger.LogWarning("The encoding job {jobId} has been in {status} state for {totalTime} minutes. Setting the encoding status to ERROR.", activeJob.JobId, activeJob.EncodingStatus, totalMinutes);
            await this.dataAccessFactory.GetActiveMediaJobsInstance().UpdateEncodingStatusAsync(activeJob.AssetID, ActiveMediaJobEncodingStatus.ERROR);
        }
    }
}
