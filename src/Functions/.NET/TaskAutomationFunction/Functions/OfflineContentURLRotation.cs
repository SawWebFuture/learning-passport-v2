// ***********************************************************************
// <copyright file="OfflineContentURLRotation.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// ***********************************************************************

namespace TaskAutomationFunction.Functions
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;

    /// <summary>
    /// Function to periodically rotate the SAS URLs of offline sync content
    /// </summary>
    public class OfflineContentURLRotation
    {
        /// <summary>
        /// Instance of data access factory.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of OfflineContentSyncJsonHelper.
        /// </summary>
        private readonly OfflineContentSyncJsonHelper contentJsonUpdateHelper;

        /// <summary>
        /// Max retry count for fetching offline sync course list.
        /// </summary>
        private readonly int maximumCourseListGetRetryCount = ConfigHelper.OfflineSasRotationCoursesGetRetryCount;

        /// <summary>
        /// Max retry count for rotating SAS URLs.
        /// </summary>
        private readonly int maximumUrlRotationRetryCount = ConfigHelper.OfflineSasRotationOperationRetryCount;

        /// <summary>
        /// Initializes a new instance of the <see cref="OfflineContentURLRotation"/> class.
        /// </summary>
        /// <param name="dataAccessFactory">Data access factory instance.</param>
        /// <param name="contentJsonUpdateHelper">Rotation helper instance.</param>
        public OfflineContentURLRotation(
            IDataAccessFactory dataAccessFactory,
            OfflineContentSyncJsonHelper contentJsonUpdateHelper)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.contentJsonUpdateHelper = contentJsonUpdateHelper;
        }

        /// <summary>
        /// Timer triggered function for updating offline content SAS URLs
        /// </summary>
        /// <param name="myTimer">Function schedule metadata</param>
        /// <param name="log">Logger instance</param>
        [FunctionName("OfflineContentURLRotation")]
        public async Task RunAsync([TimerTrigger("0 0 0 */5 * *")] TimerInfo myTimer, ILogger log)
        {
            if (ConfigHelper.OfflineCloud)
            {
                try
                {
                    log.LogInformation("OfflineContentURLRotation execution started.");

                    int currentCourseListGetRetryCount = 0;
                    int currentUrlRotationRetryCount = 0;
                    var offlineSyncCourseIdList = this.GetOfflineSyncCourseIds(currentCourseListGetRetryCount, log);
                    await this.RotateUrlsAsync(offlineSyncCourseIdList, currentUrlRotationRetryCount, log);

                    log.LogInformation("OfflineContentURLRotation executed successfully.");
                }
                catch (Exception ex)
                {
                    log.LogCritical($"Unhandled exception in OfflineContentURLRotation function. Exception: {ex.Message}.");
                    throw;
                }
            }
            else
            {
                log.LogInformation("Skipping function execution as 'OfflineCloud' property is false.");
            }
        }

        /// <summary>
        /// Returns the list of courses marked true for offline sync
        /// </summary>
        /// <param name="currentCourseListGetRetryCount">Get course list operation retry count</param>
        /// <param name="log">Logger instance</param>
        private List<int> GetOfflineSyncCourseIds(int currentCourseListGetRetryCount, ILogger log)
        {
            while (currentCourseListGetRetryCount < maximumCourseListGetRetryCount)
            {
                try
                {
                    log.LogInformation($"Fetching offline sync course IDs, attempt {currentCourseListGetRetryCount + 1}.");
                    var offlineSyncCourseIds = this.dataAccessFactory.GetCourseInstance().GetOfflineSyncCourseIds();
                    
                    log.LogInformation($"Fetched offline sync candidates sucessfully. CandidateCount: {offlineSyncCourseIds.Count}");
                    return offlineSyncCourseIds;
                }
                catch (Exception ex)
                {
                    log.LogWarning(ex, $"Exception while fetching course list, reattempting. Exception: {ex.Message}");
                    currentCourseListGetRetryCount++;
                }
            }

            throw new Exception("Retries exhausted for fetching offline sync course list.");
        }

        /// <summary>
        /// Rotates SAS URLs for all the offline sync courses
        /// </summary>
        /// <param name="courseIdList">List of courses for URL rotation</param>
        /// <param name="currentUrlRotationRetryCount">URL rotation operation retry count</param>
        /// <param name="log">Logger instance</param>
        private async Task RotateUrlsAsync(List<int> courseIdList, int currentUrlRotationRetryCount, ILogger log)
        {
            log.LogInformation($"Rotating SAS URLs, attempt {currentUrlRotationRetryCount + 1}.");

            List<int> rotationRetryCandidateCourses = new List<int>();

            foreach (int courseId in courseIdList)
            {
                try
                {
                    CourseDTO course = await this.dataAccessFactory.GetCourseInstance().GetAsync(courseId);
                    await this.contentJsonUpdateHelper.UploadCourseDataToBlobAsync(course);
                }
                catch (Exception ex)
                {
                    log.LogWarning(ex, $"Exception while rotating URLs. CourseID: {courseId}, Exception: {ex.Message}");
                    rotationRetryCandidateCourses.Add(courseId);
                }
            }

            if (rotationRetryCandidateCourses.Count > 0)
            {
                if (currentUrlRotationRetryCount < maximumUrlRotationRetryCount)
                {
                    log.LogInformation($"Retrying URL rotation for failed courses. CourseCount: {rotationRetryCandidateCourses.Count}");
                    
                    currentUrlRotationRetryCount++;
                    await Task.Delay(TimeSpan.FromSeconds(3 * currentUrlRotationRetryCount));
                    await RotateUrlsAsync(rotationRetryCandidateCourses, currentUrlRotationRetryCount, log);
                }
                else
                {
                    throw new Exception("Retries exhausted for URL rotation.");
                }
            }
        }
    }
}
