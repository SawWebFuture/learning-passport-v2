//-------------------------------------------------------------------------------------
// <copyright file="SummaryGenerationAsyncProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Async.Operations
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.ApplicationInsights;
    using Microsoft.ApplicationInsights.DataContracts;
    using Microsoft.Azure.Devices.Common;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.StAL;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Summary Generation Async Processor
    /// </summary>
    /// <seealso cref="SummaryGenerationAsyncProcessor" />
    public class SummaryGenerationAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger instance.
        /// </summary>
        private readonly ILogger<SummaryGenerationAsyncProcessor> logger;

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
        /// Instance of CognitiveSearchHelper to search for docs.
        /// </summary>
        private readonly CognitiveSearchHelper cognitiveSearchHelper;

        /// <summary>
        /// Instance of OpenAiAPIsHelper to summarize the content.
        /// </summary>
        private readonly OpenAiAPIsHelper openAiAPIsHelper;

        /// <summary>
        /// Instance of CloudStorageHelper to access blob storage.
        /// </summary>
        private readonly CloudStorageHelper cloudStorageHelper;

        /// <summary>
        /// Instance of EditCourseHelper
        /// </summary>
        private readonly EditCourseHelper editCourseHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="SummaryGenerationAsyncProcessor"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        /// <param name="secureAccessHelper">Instance of secureAccessHelper</param>
        /// <param name="videoIndexerAPIsHelper">Instance of VideoIndexerAPIsHelper</param>
        /// <param name="cognitiveSearchHelper">Instance of CognitiveSearchHelper</param>
        /// <param name="openAiAPIsHelper">Instance of OpenAiAPIsHelper</param>
        /// <param name="cloudStorageHelper">Instance of CloudStorageHelper</param>
        /// <param name="editCourseHelper">Instance of EditCourseHelper</param>
        public SummaryGenerationAsyncProcessor(
            ILogger<SummaryGenerationAsyncProcessor> logger, 
            IDataAccessFactory dataAccessFactory,
            SecureAccessHelper secureAccessHelper,
            VideoIndexerAPIsHelper videoIndexerAPIsHelper,
            CognitiveSearchHelper cognitiveSearchHelper,
            OpenAiAPIsHelper openAiAPIsHelper,
            CloudStorageHelper cloudStorageHelper,
            EditCourseHelper editCourseHelper)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.secureAccessHelper = secureAccessHelper;
            this.videoIndexerAPIsHelper = videoIndexerAPIsHelper;
            this.cognitiveSearchHelper = cognitiveSearchHelper;
            this.openAiAPIsHelper = openAiAPIsHelper;
            this.cloudStorageHelper = cloudStorageHelper;
            this.editCourseHelper = editCourseHelper;
        }

        /// <inheritdoc/>
        public override async Task ExecuteAsync(AsyncTaskExecutorMessage message)
        {
            SummaryGenerationMessage summaryGenerationMessage = JsonConvert.DeserializeObject<SummaryGenerationMessage>(message.Content);
            var CourseInstance = this.dataAccessFactory.GetCourseInstance();
            try
            {
                var course = await CourseInstance.GetAsync(summaryGenerationMessage.CourseId);
                var lessons = course.CourseItems.Select(c => c.Lesson.FirstOrDefault())
                    .Where(l =>
                    {
                        return l != null && (Constants.MediaLessonTypes.Contains((LessonType)l.LessonType)
                        || Constants.DocumentLessonTypes.Contains((LessonType)l.LessonType))
                        && !(l.SummaryGenerationStatus == (int)SummaryGenerationStatus.Generated);
                    });

                using (var operation = AppInsightsTelemetryHelper.StandardTelemetryClient.StartOperation<DependencyTelemetry>("SummaryGenerationTime"))
                {
                    foreach (var lesson in lessons)
                    {
                        if (lesson.LessonType != (int)LessonType.Summary)
                        {
                            var isSummaryGenerated = await SummarizeLessonAsync((LessonType)lesson.LessonType, summaryGenerationMessage.CourseId, lesson.LessonId, lesson.Title, lesson.DownloadUrl, (ContentLanguage)course.ContentLanguage);
                        }
                    }
                }

                await CourseInstance.UpdateCourseSummaryStatusAsync(summaryGenerationMessage.CourseId, (int)SummaryGenerationStatus.Generated);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.SummarizeContent));
                await CourseInstance.UpdateCourseSummaryStatusAsync(summaryGenerationMessage.CourseId, (int)SummaryGenerationStatus.Failed);
                throw;
            }
        }

        private async Task<bool> SummarizeLessonAsync(LessonType lessonType, int courseId, int lessonId, string lessonName, string url, ContentLanguage langCode)
        {
            var LessonInstance = this.dataAccessFactory.GetLessonInstance();
            await LessonInstance.UpdateSummaryGenerationStatusAsync(courseId, lessonId, (int)SummaryGenerationStatus.Processing);
            List<string> summaries = new ();
            string lessonContent = string.Empty;
            try
            {
                if (Constants.MediaLessonTypes.Contains(lessonType))
                {
                    var videoIndexerVideoId = await LessonInstance.GetVideoIndexerVideoIdAsync(lessonId);
                    (lessonContent, summaries) = await this.SummarizeMediaLessonAsync(courseId, lessonId, lessonName, videoIndexerVideoId, url, langCode);
                }
                else if (Constants.DocumentLessonTypes.Contains(lessonType))
                {
                    (lessonContent, summaries) = await this.SummarizeDocumentLessonAsync(courseId, lessonId, lessonName, url);
                }

                if (lessonContent != string.Empty)
                {
                    // If the content is very small, then the summary will not be generated,
                    // in that case use the extracted content as the summary
                    if (summaries.Count == 0)
                    {
                        summaries.Add(lessonContent);
                    }

                    SummaryResponse result = new (lessonName, lessonId)
                    {
                        LessonContent = lessonContent,
                        GeneratedSummary = summaries,
                        SummaryGenerationStatus = SummaryGenerationStatus.Generated
                    };
                    var summaryBlobUrl = await StoreBlobAsync(courseId, result);
                    summaryBlobUrl = ContentDeliveryHelper.GetRelativeContentUrl(summaryBlobUrl);
                    await LessonInstance.UpdateLessonSummaryStatusAndUrlAsync(courseId, lessonId, (int)SummaryGenerationStatus.Generated, summaryBlobUrl);
                    AppInsightsTelemetryHelper.TrackInfoMessage($"[ContentSummarization] GenerateSummary LessonId: {lessonId}");
                    AppInsightsTelemetryHelper.TrackInfoMessage($"[ContentSummarization] GenerateSummary ContentLenghtInWords: {lessonContent.Split(" ").Length}");
                    return true;
                }
                else
                {
                    // when there is no content to be summarized, update status for that lesson as failed and move on to next lesson
                    logger.LogError($"No content found for lesson: {lessonName}");
                    await LessonInstance.UpdateSummaryGenerationStatusAsync(courseId, lessonId, (int)SummaryGenerationStatus.Failed);
                    return false;
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.SummarizeContent));
                await LessonInstance.UpdateSummaryGenerationStatusAsync(courseId, lessonId, (int)SummaryGenerationStatus.Failed);
                throw;
            }
        }

        private async Task<(string, List<string>)> SummarizeMediaLessonAsync(int courseId, int lessonId, string lessonName, string videoIndexerVideoId, string url, ContentLanguage langCode)
        {
            var blobUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(url);
            blobUrl = this.secureAccessHelper.GetBlobSasUri(blobUrl);

            if (videoIndexerVideoId.IsNullOrWhiteSpace())
            {
                videoIndexerVideoId = await this.videoIndexerAPIsHelper.UploadMediaAsync(lessonName, blobUrl, langCode.ToString());
                await this.dataAccessFactory.GetLessonInstance().UpdateVideoIndexerVideoIdAsync(lessonId, videoIndexerVideoId);
            }

            var summaries = new List<string>();
            (var transcript, var ocr) = await this.videoIndexerAPIsHelper.GetTranscriptionAsync(videoIndexerVideoId);
            if (transcript.IsNullOrWhiteSpace() && ocr.IsNullOrWhiteSpace())
            {
                return (string.Empty, new List<string>());
            }

            if (!transcript.IsNullOrWhiteSpace())
            {
                summaries = summaries.Union(await this.openAiAPIsHelper.SummarizeAsync(courseId, lessonId, transcript)).ToList();
            }

            if (!ocr.IsNullOrWhiteSpace())
            {
                summaries = summaries.Union(await this.openAiAPIsHelper.SummarizeAsync(courseId, lessonId, ocr)).ToList();
            }

            var content = transcript + "\n" + ocr;
            content = content.Trim();
            return (content, summaries);
        }

        private async Task<(string, List<string>)> SummarizeDocumentLessonAsync(int courseId, int lessonId, string lessonName, string url)
        {
            var splitTexts = url.Split('/');
            var fileName = splitTexts.Last();
            var (isDocIndexed, result) = await this.cognitiveSearchHelper.SearchAsync(fileName);
            if (!isDocIndexed)
            {
                logger.LogError($"Document {fileName} not indexed for lesson: {lessonName}, marking the summary generation as failed. Please generate the summary again later.");
                throw new Exception($"Document {fileName} not indexed.");
            }

            var summaries = await this.openAiAPIsHelper.SummarizeAsync(courseId, lessonId, result);
            return (result, summaries);
        }

        /// <summary>
        /// Summarizes the given text asynchronously.
        /// </summary>
        /// <param name="courseId">Id of the course</param>
        /// <param name="summaryResponse">The text to be summarized.</param>
        /// <returns>Summarized text</returns>
        private async Task<string> StoreBlobAsync(int courseId, SummaryResponse summaryResponse)
        {
            var blobName = editCourseHelper.GetSummaryBlobNameFromArgs(courseId, summaryResponse.LessonId, summaryResponse.LessonName);
            var blobUrl = await this.cloudStorageHelper.StoreSummaryBlobAsync(blobName, summaryResponse);
            blobUrl = ContentDeliveryHelper.GetRelativeContentUrl(blobUrl, this.cloudStorageHelper.Storage.BlobEndpoint);
            return blobUrl;
        }
    }
}
