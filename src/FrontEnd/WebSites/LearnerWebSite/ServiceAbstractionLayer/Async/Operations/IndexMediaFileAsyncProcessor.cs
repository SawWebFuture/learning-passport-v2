// ***********************************************************************
// <copyright file="IndexMediaFileAsyncProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Async.Operations
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Microsoft.Learning.Mlx.StAL;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Async Processor to index medai files
    /// </summary>
    public class IndexMediaFileAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<IndexMediaFileAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of secure access Helper
        /// </summary>
        private readonly SecureAccessHelper secureAccessHelper;

        /// <summary>
        /// Instance of VideoIndexerAPIsHelper
        /// </summary>
        private readonly VideoIndexerAPIsHelper videoIndexerAPIsHelper;

        /// <summary>
        /// Instance of EditCourseHelper
        /// </summary>
        private readonly EditCourseHelper editCourseHelper;

        /// <summary>
        /// Instance of CloudStorageHelper to access blob storage.
        /// </summary>
        private readonly CloudStorageHelper cloudStorageHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="EditCourseServiceInternal" /> class from being created.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        /// <param name="secureAccessHelper">Instance of secureAccessHelper</param>
        /// <param name="videoIndexerAPIsHelper">Instance of VideoIndexerAPIsHelper</param>
        /// <param name="editCourseHelper">Instance of EditCourseHelper</param>
        /// <param name="cloudStorageHelper">Instance of CloudStorageHelper</param>
        public IndexMediaFileAsyncProcessor(
            ILogger<IndexMediaFileAsyncProcessor> logger,
            IDataAccessFactory dataAccessFactory,
            SecureAccessHelper secureAccessHelper,
            VideoIndexerAPIsHelper videoIndexerAPIsHelper,
            EditCourseHelper editCourseHelper,
            CloudStorageHelper cloudStorageHelper)
        {
            this.logger = logger;
            this.secureAccessHelper = secureAccessHelper;
            this.dataAccessFactory = dataAccessFactory;
            this.videoIndexerAPIsHelper = videoIndexerAPIsHelper;
            this.editCourseHelper = editCourseHelper;
            this.cloudStorageHelper = cloudStorageHelper;
        }

        /// <inheritdoc/>
        public override async Task ExecuteAsync(AsyncTaskExecutorMessage message)
        {
            IndexMediaFileProcessorMessage processorMessage = JsonConvert.DeserializeObject<IndexMediaFileProcessorMessage>(message.Content);
            try
            {
                var blobUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(processorMessage.Url);
                blobUrl = this.secureAccessHelper.GetBlobSasUri(blobUrl);
                var videoId = await this.videoIndexerAPIsHelper.UploadMediaAsync(processorMessage.Name, blobUrl, processorMessage.LanguageCode);
                await this.dataAccessFactory.GetLessonInstance().UpdateVideoIndexerVideoIdAsync(processorMessage.LessonId, videoId);
                await UploadInsightsToBlobAsync(videoId, processorMessage.CourseId, processorMessage.LessonId, processorMessage.Name);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.IndexMediaFiles));
            }
        }

        /// <summary>
        /// Retrievs insights from VideoIndexer and stores them in blob storage
        /// </summary>
        /// <param name="videoId">Video Id from Video Indexer for the media file</param>
        /// <param name="courseId">Id of the course</param>
        /// <param name="lessonId">Id of the lesson</param>
        /// <param name="lessonName">Name of the lesson</param>
        private async Task UploadInsightsToBlobAsync(string videoId, int courseId, int lessonId, string lessonName)
        {
            (var transcripts, var ocr) = await this.videoIndexerAPIsHelper.GetTranscriptionAsync(videoId);
            var lessonContent = transcripts + "\n" + ocr;
            SummaryResponse result = new (lessonName, lessonId)
            {
                LessonContent = lessonContent
            };
            var blobName = this.editCourseHelper.GetSummaryBlobNameFromArgs(courseId, lessonId, lessonName);
            var summaryUrl = await this.cloudStorageHelper.StoreSummaryBlobAsync(blobName, result);
            summaryUrl = ContentDeliveryHelper.GetRelativeContentUrl(summaryUrl, cloudStorageHelper.Storage.BlobEndpoint);
            await this.dataAccessFactory.GetLessonInstance().UpdateLessonSummaryStatusAndUrlAsync(courseId, lessonId, (int)SummaryGenerationStatus.None, summaryUrl);
        }
    }
}
