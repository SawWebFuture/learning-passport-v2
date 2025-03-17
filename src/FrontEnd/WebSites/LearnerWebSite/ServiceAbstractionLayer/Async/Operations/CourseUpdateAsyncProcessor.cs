//-------------------------------------------------------------------------------------
// <copyright file="CourseUpdateAsyncProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Async.Operations
{
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Newtonsoft.Json;

    /// <summary>
    /// Course Update Async processor. This handles all the updates to the course entity and notifies edge devices of the
    /// changes.
    /// </summary>
    public class CourseUpdateAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of OfflineContentSyncJsonHelper.
        /// </summary>
        private readonly OfflineContentSyncJsonHelper contentSyncJsonHelper;

        /// <summary>
        /// Instance of Cache Course service
        /// </summary>
        private readonly ICCourse cacheCourse;

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseUpdateAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        /// <param name="contentSyncJsonHelper">Instance of Course contentSyncJsonHelper</param>
        public CourseUpdateAsyncProcessor(
            ILogger<CourseUpdateAsyncProcessor> logger,
            IDataAccessFactory dataAccessFactory,
            OfflineContentSyncJsonHelper contentSyncJsonHelper)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.contentSyncJsonHelper = contentSyncJsonHelper;
            this.cacheCourse = new CacheCourse(logger, CacheFactory.GetCacheInstance());
        }

        /// <summary>
        /// execute the task 
        /// Create the entry into the offline content table for 
        /// content syncing
        /// </summary>
        /// <param name="message">Queue message object</param>
        public override async Task ExecuteAsync(AsyncTaskExecutorMessage message)
        {
            CourseUpdateMessage courseUpdateMessage = JsonConvert.DeserializeObject<CourseUpdateMessage>(message.Content);

            // Removing course from cache to process latest course content in web jobs
            cacheCourse.RemoveCourse(courseUpdateMessage.CourseId);

            CourseDTO course = await this.dataAccessFactory.GetCourseInstance().GetAsync(courseUpdateMessage.CourseId);

            if (courseUpdateMessage.Action == CourseAction.DisableOfflineSync)
            {
                this.dataAccessFactory.GetOfflineContentInstance().DisableOfflineSyncAsync(course.Uuid).GetAwaiter();
                return;
            }

            OfflineContent offlineContent = new OfflineContent
            {
                CourseUuid = (System.Guid)course.Uuid,
                ContentUuid = (System.Guid)course.Uuid,
                ActionType = (byte)GetContentSyncActionType(courseUpdateMessage.Action),
                IsLatest = true,
                CreatedAt = System.DateTime.Now,
                UpdatedAt = System.DateTime.Now
            };

            if (courseUpdateMessage.Action == CourseAction.Created || courseUpdateMessage.Action == CourseAction.Modified)
            {
                await this.contentSyncJsonHelper.UploadCourseDataToBlobAsync(course);
                var offer = this.dataAccessFactory.GetCourseInstance().GetProduct(courseUpdateMessage.CourseId);
                offlineContent.CategoryUuid = (System.Guid)offer.Uuid;
                offlineContent.CategoryName = offer.OfferName;
            }

            this.dataAccessFactory.GetOfflineContentInstance().AddOfflineContentAsync(offlineContent).GetAwaiter();
        }

        /// <summary>
        /// Gets corresponding content sync action type
        /// </summary>
        /// <param name="courseAction">Course Action</param>
        /// <returns>ContentSyncAction type</returns>
        private ContentSyncActionType GetContentSyncActionType(CourseAction courseAction)
        {
            ContentSyncActionType syncActionType = default;

            switch (courseAction)
            {
                case CourseAction.Created:
                    syncActionType = ContentSyncActionType.CourseUpload;
                    break;
                case CourseAction.Modified:
                    syncActionType = ContentSyncActionType.CourseUpload;
                    break;
                case CourseAction.Deleted:
                    syncActionType = ContentSyncActionType.CourseDelete;
                    break;
                default:
                    break;
            }

            return syncActionType;
        }
    }
}
