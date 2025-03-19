// <copyright file="OfflineContentURLRotation.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace CommunityTraining.TaskFunctionApp.Functions;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.Azure.Functions.Worker;

using Microsoft.Extensions.Logging;

using Microsoft.Learning.Mlx.Commons;
using Microsoft.Learning.Mlx.DAL;
using Microsoft.Learning.Mlx.Models;
using Microsoft.Learning.Mlx.SAL.Helpers;

/// <summary>
/// Function to periodically rotate the SAS URLs of offline sync content.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="OfflineContentURLRotation"/> class.
/// </remarks>
/// <param name="dataAccessFactory">Data access factory instance.</param>
/// <param name="contentJsonUpdateHelper">Rotation helper instance.</param>
public class OfflineContentURLRotation(
    ILogger<OfflineContentURLRotation> logger,
    IDataAccessFactory dataAccessFactory,
    OfflineContentSyncJsonHelper contentJsonUpdateHelper)
{
    private readonly ILogger<OfflineContentURLRotation> logger = logger;
    private readonly IDataAccessFactory dataAccessFactory = dataAccessFactory;
    private readonly OfflineContentSyncJsonHelper contentJsonUpdateHelper = contentJsonUpdateHelper;

    /// <summary>
    /// Max retry count for fetching offline sync course list.
    /// </summary>
    private readonly int maximumCourseListGetRetryCount = ConfigHelper.OfflineSasRotationCoursesGetRetryCount;

    /// <summary>
    /// Max retry count for rotating SAS URLs.
    /// </summary>
    private readonly int maximumUrlRotationRetryCount = ConfigHelper.OfflineSasRotationOperationRetryCount;

    /// <summary>
    /// Timer triggered function for updating offline content SAS URLs.
    /// </summary>
    /// <param name="timerInfo">Function schedule metadata.</param>
    /// <returns>Task.</returns>
    [Function(nameof(OfflineContentURLRotation))]
    public async Task RunAsync(
        [TimerTrigger("0 0 0 */5 * *")] TimerInfo timerInfo)
    {
        if (ConfigHelper.OfflineCloud)
        {
            try
            {
                this.logger.LogInformation("OfflineContentURLRotation execution started.");

                int currentCourseListGetRetryCount = 0;
                int currentUrlRotationRetryCount = 0;
                var offlineSyncCourseIdList = this.GetOfflineSyncCourseIds(currentCourseListGetRetryCount);
                await this.RotateUrlsAsync(offlineSyncCourseIdList, currentUrlRotationRetryCount);

                this.logger.LogInformation("OfflineContentURLRotation executed successfully.");
            }
            catch (Exception ex)
            {
                this.logger.LogCritical(ex, "Exception occured during offline content URL rotation.");
                throw;
            }
        }
        else
        {
            this.logger.LogInformation("Skipping function execution as 'OfflineCloud' property is false.");
        }
    }

    /// <summary>
    /// Returns the list of courses marked true for offline sync.
    /// </summary>
    /// <param name="currentCourseListGetRetryCount">Get course list operation retry count.</param>
    private List<int> GetOfflineSyncCourseIds(int currentCourseListGetRetryCount)
    {
        while (currentCourseListGetRetryCount < this.maximumCourseListGetRetryCount)
        {
            try
            {
                this.logger.LogInformation("Fetching offline sync course IDs, attempt {retryCount}.", currentCourseListGetRetryCount + 1);
                var offlineSyncCourseIds = this.dataAccessFactory.GetCourseInstance().GetOfflineSyncCourseIds();

                this.logger.LogInformation("Fetched offline sync candidates sucessfully. CandidateCount: {count}", offlineSyncCourseIds.Count);
                return offlineSyncCourseIds;
            }
            catch (Exception ex)
            {
                this.logger.LogWarning(ex, "Unable to fetch course list.");
                currentCourseListGetRetryCount++;
            }
        }

        throw new Exception("Retries exhausted for fetching offline sync course list.");
    }

    /// <summary>
    /// Rotates SAS URLs for all the offline sync courses.
    /// </summary>
    /// <param name="courseIdList">List of courses for URL rotation.</param>
    /// <param name="currentUrlRotationRetryCount">URL rotation operation retry count.</param>
    private async Task RotateUrlsAsync(List<int> courseIdList, int currentUrlRotationRetryCount)
    {
        this.logger.LogInformation("Rotating SAS URLs, attempt {retryCount}.", currentUrlRotationRetryCount + 1);

        var rotationRetryCandidateCourses = new List<int>();

        foreach (int courseId in courseIdList)
        {
            try
            {
                CourseDTO course = await this.dataAccessFactory.GetCourseInstance().GetAsync(courseId);
                await this.contentJsonUpdateHelper.UploadCourseDataToBlobAsync(course);
            }
            catch (Exception ex)
            {
                this.logger.LogWarning(ex, "Unable to rotate content sync URL for course: {courseId}", courseId);
                rotationRetryCandidateCourses.Add(courseId);
            }
        }

        if (rotationRetryCandidateCourses.Count > 0)
        {
            if (currentUrlRotationRetryCount < this.maximumUrlRotationRetryCount)
            {
                this.logger.LogInformation("Retrying URL rotation for failed courses. CourseCount: {count}", rotationRetryCandidateCourses.Count);

                currentUrlRotationRetryCount++;
                await Task.Delay(TimeSpan.FromSeconds(3 * currentUrlRotationRetryCount));
                await this.RotateUrlsAsync(rotationRetryCandidateCourses, currentUrlRotationRetryCount);
            }
            else
            {
                throw new Exception("Retries exhausted for URL rotation.");
            }
        }
    }
}
