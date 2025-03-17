// **************************************************************************
// <copyright file="ContentSyncServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// **************************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Interfaces;

    /// <summary>
    /// Class EdgeDeviceServiceInternal
    /// </summary>
    public class ContentSyncServiceInternal : IContentSyncServiceInternal
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<ContentSyncServiceInternal> logger;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Private instance of the injected AsyncOperationOrchestrator
        /// </summary>
        private readonly AsyncOperationOrchestrator asyncOrchestrator;

        /// <summary>
        /// Instance of ConfigHelper
        /// </summary>
        private readonly ConfigHelper configHelper;

        /// <summary>
        /// Private instance of the injected CourseUpdateAsyncProcessor
        /// </summary>
        private readonly CourseUpdateAsyncProcessor courseUpdateAsyncProcessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="EdgeDeviceServiceInternal" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of Data Access Factory injected via Dependency Injection</param>
        /// <param name="asyncOrchestrator">Async operation orchestrator</param>
        /// <param name="configHelper">Instance of ConfigHelper</param>
        /// <param name="courseUpdateAsyncProcessor"> Instance of  CourseUpdateAsyncProcessor.</param>
        public ContentSyncServiceInternal(ILogger<ContentSyncServiceInternal> logger, IDataAccessFactory dataAccessFactory, AsyncOperationOrchestrator asyncOrchestrator, ConfigHelper configHelper, CourseUpdateAsyncProcessor courseUpdateAsyncProcessor)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.asyncOrchestrator = asyncOrchestrator;
            this.configHelper = configHelper;
            this.courseUpdateAsyncProcessor = courseUpdateAsyncProcessor;
        }

        /// <inheritdoc/>
        public async Task DeleteCourseOnEdgeDevicesAsync(int courseId, int userId)
        {
            // Check if instance is an offline cloud and course has been marked for offline sync before sending delete message
            if (configHelper.IsOfflineCloud())
            {
                logger.LogInformation($"Course Delete content sync operation triggered for Course Id - {courseId} by User Id - {userId}");
                CourseDTO course = await this.dataAccessFactory.GetCourseInstance().GetAsync(courseId);
                if (!course.IsPublished)
                {
                    throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorDeleteUnpublishedCourseEdgeDevice, courseId));
                }

                logger.LogInformation($"Publishing Course Delete message for Course Id - {courseId} by User Id - {userId}");

                CourseUpdateMessage courseUpdateMessage = new CourseUpdateMessage
                {
                    CourseId = courseId,
                    Action = CourseAction.Deleted
                };

                await asyncOrchestrator.ProcessAsync(courseUpdateAsyncProcessor, courseUpdateMessage, AsyncTaskActionType.CourseUpdate);
            }
            else
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: ErrorResource.ErrorInvalidOperationOfflineCloud);
            }
        }
    }
}