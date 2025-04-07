// ***********************************************************************
// <copyright file="EditCourseServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Globalization;
    using System.IO;
    using System.IO.Compression;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Net.Mime;
    using System.Threading.Tasks;
    using LocResources;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.StaticFiles;
    using Microsoft.Azure.Devices.Common;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Contracts;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Commons.Extensions;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.FrontEnd.Models;
    using Microsoft.Learning.Mlx.MCTMediaServices.Interfaces;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.Models.Users;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Helpers.Entities;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.BulkContent;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using Microsoft.Learning.Mlx.StAL;
    using Newtonsoft.Json;
    using ProtoBuf;
    using static Microsoft.Learning.Mlx.Commons.Constants;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class Edit Course Service Internal
    /// </summary>
    public class EditCourseServiceInternal : IEditCourseServiceInternal
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<EditCourseServiceInternal> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of CloudStorageHelper.
        /// </summary>
        private readonly CloudStorageHelper cloudStorageHelper;

        /// <summary>
        /// Instance of BlobOperation.
        /// </summary>
        private readonly BlobOperation blobOperation;

        /// <summary>
        /// Instance of UserDataImportHelper class.
        /// </summary>
        private readonly UserDataImportHelper userDataImportHelper;

        /// <summary>
        /// Notification helper instance used to publish notifications.
        /// </summary>
        private readonly NotificationHelper notificationHelper;

        /// <summary>
        /// Instance of CourseDataProvider
        /// </summary>
        private readonly CourseDataProvider courseDataProvider;

        /// <summary>
        /// Instance of ContentExchangeHelper.
        /// </summary>
        private readonly ContentExchangeHelper contentExchangeHelper;

        /// <summary>
        /// Instance of BackgroundJobsHelper.
        /// </summary>
        private readonly BackgroundJobsHelper backgroundJobsHelper;

        /// <summary>
        /// Instance of FFMpegHelper.
        /// </summary>
        private readonly IEncodingService encodingService;

        /// <summary>
        /// Instance of FileHelper
        /// </summary>
        private readonly FileHelper fileHelper;

        /// <summary>
        /// Instance of FileExtensionContentTypeProvider
        /// </summary>
        private readonly FileExtensionContentTypeProvider contentTypeProvider = new FileExtensionContentTypeProvider();

        /// <summary>
        /// Instance of EditCourseHelper
        /// </summary>
        private readonly EditCourseHelper editCourseHelper;

        /// <summary>
        /// Private instance of the injected AsyncOperationOrchestrator
        /// </summary>
        private readonly AsyncOperationOrchestrator asyncOrchestrator;

        /// <summary>
        /// Instance of UpdateCourseCompletionAsyncProcessor class.
        /// </summary>
        private readonly CourseCompletionUpdateAsyncProcessor updateCourseCompletionAsyncProcessor;

        /// <summary>
        /// Private instance of the injected CourseUpdateAsyncProcessor
        /// </summary>
        private readonly CourseUpdateAsyncProcessor courseUpdateAsyncProcessor;

        /// <summary>
        /// Private instance of the injected CourseDeletionAsyncProcessor
        /// </summary>
        private readonly CourseDeletionAsyncProcessor courseDeletionAsyncProcessor;

        /// <summary>
        /// Instance of secure access Helper
        /// </summary>
        private readonly SecureAccessHelper secureAccessHelper;

        /// <summary>
        /// Private instance of the injected AssignCourseToUsersAsyncProcessor
        /// </summary>
        private readonly AssignCourseToUsersAsyncProcessor assignCourseToUsersAsyncProcessor;

        /// <summary>
        /// Private Instance of IndexDocFilesAsyncProcessor.
        /// </summary>
        private readonly IndexDocFilesAsyncProcessor indexDocFilesAsyncProcessor;

        /// <summary>
        /// Private Instance of IndexMediaFileAsyncProcessor.
        /// </summary>
        private readonly IndexMediaFileAsyncProcessor indexMediaFileAsyncProcessor;

        /// <summary>
        /// Private instance of the injected SummaryGenerationAsyncProcessor
        /// </summary>
        private readonly SummaryGenerationAsyncProcessor summaryGenerationAsyncProcessor;

        /// <summary>
        /// Instance of IPDFHelper
        /// </summary>
        private readonly IPDFHelper pdfHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="EditCourseServiceInternal" /> class from being created.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory"> Instance of dataAccessorFactory </param>
        /// <param name="cloudStorageHelper"> Instance of CloudStorageHelper </param>
        /// <param name="userDataImportHelper"> Instance of user data import helper.</param>
        /// <param name="notificationHelper">Instance of notification helper to publish notifications.</param>
        /// <param name="contentExchangeHelper">Instance of ContentExchangeHelper</param>
        /// <param name="courseDataProvider">Instance of CourseDataProvider</param>
        /// <param name="backgroundJobsHelper">Instance of BackgroundJobsHelper</param>
        /// <param name="blobOperation">Instance of BlobOperation</param>
        /// <param name="encodingService">Instance of IEncodingService</param>
        /// <param name="fileHelper">Instance of FileHelper</param>
        /// <param name="asyncOrchestrator">Async Operation Orchestrator</param>
        /// <param name="updateCourseCompletionAsyncProcessor">Instance of UpdateCourseCompletionAsyncProcessor class.</param>
        /// <param name="courseUpdateAsyncProcessor"> Instance of  CourseUpdateAsyncProcessor.</param>
        /// <param name="courseDeletionAsyncProcessor">Instance of CourseDeletionAsyncProcessor.</param>
        /// <param name="secureAccessHelper">Instance of SecureAccessHelper</param>
        /// <param name="assignCourseToUsersAsyncProcessor">Instance of AssignCourseToUsersAsyncProcessor.</param>
        /// <param name="editCourseHelper">Instance of EditCourseHelper</param>
        /// <param name="indexDocFilesAsyncProcessor">Instance of IndexDocFilesAsyncProcessor</param>
        /// <param name="pdfHelper">Instance of PDF helper</param>
        /// <param name="summaryGenerationAsyncProcessor">Instance of summary generation processor</param>
        /// <param name="indexMediaFileAsyncProcessor">Instance of IndexMediaFileAsyncProcessor</param>
        public EditCourseServiceInternal(
            ILogger<EditCourseServiceInternal> logger,
            IDataAccessFactory dataAccessFactory,
            CloudStorageHelper cloudStorageHelper,
            UserDataImportHelper userDataImportHelper,
            NotificationHelper notificationHelper,
            ContentExchangeHelper contentExchangeHelper,
            CourseDataProvider courseDataProvider,
            BackgroundJobsHelper backgroundJobsHelper,
            BlobOperation blobOperation,
            IEncodingService encodingService,
            FileHelper fileHelper,
            AsyncOperationOrchestrator asyncOrchestrator,
            CourseCompletionUpdateAsyncProcessor updateCourseCompletionAsyncProcessor,
            CourseUpdateAsyncProcessor courseUpdateAsyncProcessor,
            CourseDeletionAsyncProcessor courseDeletionAsyncProcessor,
            SecureAccessHelper secureAccessHelper,
            AssignCourseToUsersAsyncProcessor assignCourseToUsersAsyncProcessor,
            EditCourseHelper editCourseHelper,
            IndexDocFilesAsyncProcessor indexDocFilesAsyncProcessor,
            IPDFHelper pdfHelper,
            SummaryGenerationAsyncProcessor summaryGenerationAsyncProcessor,
            IndexMediaFileAsyncProcessor indexMediaFileAsyncProcessor)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.cloudStorageHelper = cloudStorageHelper;
            this.userDataImportHelper = userDataImportHelper;
            this.notificationHelper = notificationHelper;
            this.contentExchangeHelper = contentExchangeHelper;
            this.courseDataProvider = courseDataProvider;
            this.backgroundJobsHelper = backgroundJobsHelper;
            this.blobOperation = blobOperation;
            this.encodingService = encodingService;
            this.fileHelper = fileHelper;
            this.asyncOrchestrator = asyncOrchestrator;
            this.updateCourseCompletionAsyncProcessor = updateCourseCompletionAsyncProcessor;
            this.courseUpdateAsyncProcessor = courseUpdateAsyncProcessor;
            this.courseDeletionAsyncProcessor = courseDeletionAsyncProcessor;
            this.secureAccessHelper = secureAccessHelper;
            this.assignCourseToUsersAsyncProcessor = assignCourseToUsersAsyncProcessor;
            this.editCourseHelper = editCourseHelper;
            this.indexDocFilesAsyncProcessor = indexDocFilesAsyncProcessor;
            this.pdfHelper = pdfHelper;
            this.summaryGenerationAsyncProcessor = summaryGenerationAsyncProcessor;
            this.indexMediaFileAsyncProcessor = indexMediaFileAsyncProcessor;
        }

        /// <summary>
        /// Adds the update lesson.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="lessonContent">The lesson object.</param>
        /// <param name="userId">User Id.</param>
        /// <param name="courseItemUuid">Course Item Uuid</param>
        /// <returns>Lesson id</returns>
        public async Task<int> AddUpdateLessonAsync(int courseId, Mlx.Models.Lesson lessonContent, int userId, string courseItemUuid = null)
        {
            if (!string.IsNullOrWhiteSpace(lessonContent.FileExtension))
            {
                lessonContent.FileExtension = lessonContent.FileExtension.StartsWith(".") ? lessonContent.FileExtension.ToLower() : string.Concat(".", lessonContent.FileExtension.ToLower());
            }

            lessonContent.DownloadUrl = !lessonContent.DownloadUrl.IsNullOrWhiteSpace() ? lessonContent.DownloadUrl.Split('?').FirstOrDefault() : lessonContent.DownloadUrl;
            if (lessonContent.LessonType != LessonType.ExternalLink)
            {
                // for a successful update, relative url should be used instead of absolute url
                lessonContent.DownloadUrl = ContentDeliveryHelper.GetRelativeContentUrl(lessonContent.DownloadUrl);
                lessonContent.ThumbnailUrl = ContentDeliveryHelper.GetRelativeContentUrl(lessonContent.ThumbnailUrl);
                lessonContent.Url = ContentDeliveryHelper.GetRelativeContentUrl(lessonContent.Url);
            }

            ILesson lessonDAO = dataAccessFactory.GetLessonInstance();

            if (lessonContent.LessonType == LessonType.Summary)
            {
                var summaryLesson = await lessonDAO.GetSummaryLessonAsync(courseId);
                if (summaryLesson != null)
                {
                    lessonContent.Id = summaryLesson.LessonId.ToString();
                }
            }
            
            int lessonId = lessonDAO.AddUpdateLesson(lessonContent, courseId, userId, courseItemUuid);
            if (!ConfigHelper.HubDevice && (lessonContent.LessonType == LessonType.Audio || lessonContent.LessonType == LessonType.Video))
            {
                await this.encodingService.EncodeAsync(lessonContent.Url, lessonContent.OriginalMediaBlobUrl, lessonId);
                await this.backgroundJobsHelper.ResumeMediaServicesJobAsync();
            }

            // Generating function app endpoints if openai chatbot is enabled and lesson type is not an external link or media
            if (!string.IsNullOrWhiteSpace(ConfigHelper.OpenAIFunctionAppUrl) && ConfigHelper.OpenAIChatBotEnabled && lessonContent.LessonType != LessonType.ExternalLink && lessonContent.LessonType != LessonType.Video)
            {
                var messageContent = new NewLessonAdditionOpenAIQueueMessage(lessonContent.DownloadUrl.Split('/').Last(), lessonId.ToString(), courseId.ToString());
                await asyncOrchestrator.ProcessAsync(messageContent, AsyncTaskActionType.LessonVectorizeUsingOpenAI);
            }

            if ((ConfigHelper.IsContentSummarizationEnabled || ConfigHelper.OpenAIChatBotEnabled) && SAL.Constants.IndexableDocumentTypes.Contains(lessonContent.LessonType))
            {
                await asyncOrchestrator.ProcessAsync(indexDocFilesAsyncProcessor, new InitiateIndexerMessage { MessageCreationDateTime = DateTimeOffset.Now }, AsyncTaskActionType.IndexDocFiles);
            }

            if ((ConfigHelper.IsContentSummarizationEnabled || ConfigHelper.OpenAIChatBotEnabled) && !ConfigHelper.VideoIndexerAccountId.IsNullOrWhiteSpace() && !ConfigHelper.VideoIndexerUploadVideoUrl.IsNullOrWhiteSpace() 
                && SAL.Constants.MediaLessonTypes.Contains(lessonContent.LessonType) && !lessonContent.OriginalMediaBlobUrl.IsNullOrWhiteSpace())
            {
                var languageCode = await this.dataAccessFactory.GetCourseInstance().GetContentLanguageCodeAsync(courseId);
                IndexMediaFileProcessorMessage message = new ()
                {
                    CourseId = courseId,
                    LessonId = lessonId,
                    Name = lessonContent.Title,
                    Url = lessonContent.OriginalMediaBlobUrl,
                    LanguageCode = ((ContentLanguage)languageCode).ToString()
                };
                await asyncOrchestrator.ProcessAsync(indexMediaFileAsyncProcessor, message, AsyncTaskActionType.IndexMediaFile);
            }

            return lessonId;
        }

        /// <summary>
        /// Bulk add course items in a course
        /// </summary>
        /// <param name="courseId">The course id</param>
        /// <param name="userId">The user Id.</param>
        /// <param name="fileNames">File names (Zip/JSON) for bulk upload content.</param>
        public async Task AddCourseItemsAsync(int courseId, int userId, List<string> fileNames)
        {
            foreach (string fileName in fileNames)
            {
                CourseBulk courseBulk = new CourseBulk(), courseBulkOverride = new CourseBulk();
                string localFilePath = cloudStorageHelper.DownloadFileFromContainerToLocalDir(ClientContentUploadContainer, fileName, TempDirectory);
                await cloudStorageHelper.DeleteBlobAsync(fileName, ClientContentUploadContainer, ClientContentUploadContainer);

                string currentDirectory = string.Empty;
                if (Path.GetExtension(localFilePath).Equals(".zip"))
                {
                    courseBulk.ContentSource = SourceType.Zip;

                    // Creating new directory with random name to ensure thread safety when multiple bulk upload calls are made
                    currentDirectory = Path.Combine(TempDirectory, CommonHelper.GenerateRandomString());

                    if (!Directory.Exists(currentDirectory))
                    {
                        Directory.CreateDirectory(currentDirectory);
                    }

                    // Extracting the zip file
                    ZipFile.ExtractToDirectory(localFilePath, currentDirectory);

                    // Deleting the zip file
                    File.Delete(localFilePath);

                    try
                    {
                        courseBulk.Lessons.AddRange(this.contentExchangeHelper.BulkValidateLessonFiles(currentDirectory, courseBulkOverride));

                        // TODO: Support for adding quizzes via zip file
                        courseBulk.Quizzes = new List<KCBulk>();
                    }
                    catch (Exception)
                    {
                        Directory.Delete(currentDirectory, true);
                        throw;
                    }
                }
                else
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.ErrorInvalidBulkUploadFileType);
                }

                _ = Task.Run(async () =>
                {
                    try
                    {
                        Task bootstrapLessonTask = this.AddUpdateLessonsAsync(courseId, userId, courseBulk);
                        await this.AddUpdateKCsAsync(courseId, userId, courseBulk);
                        await bootstrapLessonTask;
                    }
                    finally
                    {
                        if (!string.IsNullOrWhiteSpace(currentDirectory))
                        {
                            Directory.Delete(currentDirectory, true);
                        }
                    }
                });
                await asyncOrchestrator.ProcessAsync(indexDocFilesAsyncProcessor, new InitiateIndexerMessage { MessageCreationDateTime = DateTimeOffset.Now }, AsyncTaskActionType.IndexDocFiles);
            }
        }

        /// <summary>
        /// Adds or Updates the entire list of lessons into the provided course id. For Update, lesson UUID is required.
        /// </summary>
        /// <param name="courseId">The course id</param>
        /// <param name="userId">The user id</param>
        /// <param name="courseBulk">The root object</param>
        /// <param name="retryCount">Remaining retry count for current recursion stack</param>
        /// <param name="contentSync">Content sync flag</param>
        public async Task AddUpdateLessonsAsync(int courseId, int userId, CourseBulk courseBulk, int retryCount = Constants.BulkUploadMaxRetryCount, bool contentSync = false)
        {
            // For parallely collecting exceptions in all threads
            ConcurrentQueue<Exception> exceptions = new ConcurrentQueue<Exception>();
            ConcurrentQueue<LessonBulk> failedLessons = new ConcurrentQueue<LessonBulk>();
            await courseBulk.Lessons.ForEachAsync(Constants.BulkUploadMaxDegreeOfParallelism, async lesson =>
            {
                // Parallely creating all lessons inside a course
                try
                {
                    logger.LogInformation($"AddUpdate LessonUUID: {lesson.Uuid}, under CourseUUID: {courseBulk.Uuid}");
                    if (lesson.LessonType != LessonType.ExternalLink)
                    {
                        string uploadType = lesson.LessonType == LessonType.Scorm1_2 ? SAL.Constants.ScormLessonUploadType : SAL.Constants.LessonUploadType;
                        ContentUrls contentUrls = await this.contentExchangeHelper.UploadGenericFileToBlobAsync(lesson.DownloadUrl, courseId.ToString(), uploadType, string.Empty, courseBulk.ContentSource, contentSync);
                        if (!contentUrls.OriginalMediaBlobUrl.IsNullOrWhiteSpace())
                        {
                            lesson.OriginalMediaBlobUrl = contentUrls.OriginalMediaBlobUrl;
                        }

                        lesson.Url = contentUrls.Url;
                        lesson.DownloadUrl = contentUrls.DownloadUrl;
                        lesson.Metadata = contentUrls.AdditionalInfo;
                        if (ConfigHelper.HubDevice && !string.IsNullOrWhiteSpace(lesson.ThumbnailUrl))
                        {
                            lesson.ThumbnailUrl = (await this.contentExchangeHelper.UploadGenericFileToBlobAsync(lesson.ThumbnailUrl, string.Empty, "image", "Course", courseBulk.ContentSource, contentSync)).Url;
                        }
                        else
                        {
                            lesson.ThumbnailUrl = contentUrls.ThumbnailUrl;
                        }
                    }
                    else
                    {
                        // Handling ExternalLink based content separately
                        lesson.Url = lesson.DownloadUrl;
                        lesson.ThumbnailUrl = string.Empty;
                    }

                    LessonDTO lessonDTO = lesson.Uuid != null ? await this.dataAccessFactory.GetLessonInstance().GetLessonByUUIDAsync(lesson.Uuid) : default;
                    if (lessonDTO != default(LessonDTO))
                    {
                        lesson.Id = lessonDTO.LessonId.ToString();
                    }

                    await this.AddUpdateLessonAsync(courseId, lesson, userId, lesson.CourseItemUuid);
                }
                catch (Exception ex)
                {
                    exceptions.Enqueue(ex);
                    failedLessons.Enqueue(lesson);
                }
            });

            if (exceptions.Count > 0)
            {
                // Logging corresponding aggregate exception if any
                logger.LogError(
                    new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: string.Format(ErrorResource.ErrorBootstrapLessons, failedLessons.Count, Constants.BulkUploadMaxRetryCount - retryCount),
                    innerException: new AggregateException(exceptions)),
                    ErrorResource.ErrorBootstrapLessons);

                if (retryCount > 0)
                {
                    courseBulk.Lessons = failedLessons.ToList();
                    logger.LogInformation(string.Format("Error in AddUpdateLessonsAsync! Number of failed lessons: {0}, No. of retries remaining: {1}", failedLessons.Count, retryCount - 1));
                    await this.AddUpdateLessonsAsync(courseId, userId, courseBulk, retryCount - 1, contentSync);
                }
            }
        }

        /// <summary>
        /// Adds or Updates the entire list of knowledge check items into the provided course id. For Update, kc UUID is required.
        /// </summary>
        /// <param name="courseId">The course id</param>
        /// <param name="userId">The user id</param>
        /// <param name="courseBulk">The root object</param>
        /// <param name="retryCount">Remaining retry count for current recursion stack</param>
        public async Task AddUpdateKCsAsync(int courseId, int userId, CourseBulk courseBulk, int retryCount = Constants.BulkUploadMaxRetryCount)
        {
            // For parallely collecting exceptions in all threads
            ConcurrentQueue<Exception> exceptions = new ConcurrentQueue<Exception>();
            ConcurrentQueue<KCBulk> failedKCs = new ConcurrentQueue<KCBulk>();

            await courseBulk.Quizzes.ForEachAsync(Constants.BulkUploadMaxDegreeOfParallelism, async quiz =>
            {
                // Parallely adding quizzes inside a course
                bool quizSyncstatus = false;
                int currentRetry = 0;
                int maxRetry = ConfigHelper.HubDevice ? Constants.EdgeDeviceQuizSyncMaxRetryCount : 1;

                while (!quizSyncstatus && currentRetry < maxRetry)
                {
                    try
                    {
                        logger.LogDebug($"AddUpdateKC QuizUUID: {quiz.Uuid}, under CourseUUID: {courseBulk.Uuid} ");
                        List<int> questionIds = new List<int>();
                        await quiz.Questions.ForEachAsync(Constants.BulkUploadMaxDegreeOfParallelism, async questionContent =>
                        {
                            logger.LogDebug($"AddUpdateKC QuestionUUID: {questionContent.Uuid}, for QuizUUID: {quiz.Uuid}, under CourseUUID: {courseBulk.Uuid}");
                            QuestionDTO questionDTO = questionContent.Uuid != null ? await this.dataAccessFactory.GetQuestionInstance().GetQuestionByUUIDAsync(questionContent.Uuid) : default;
                            var questionId = questionDTO != default(QuestionDTO) ? questionDTO.QuestionId : -1;
                            questionIds.Add(this.AddUpdateQuestion(courseId, questionId, questionContent, userId));

                            if (ConfigHelper.HubDevice)
                            {
                                var assessmentImages = questionContent.AssessmentImages;
                                if (assessmentImages != null && assessmentImages.Count > 0)
                                {
                                    await assessmentImages.ForEachAsync(Constants.BulkUploadMaxDegreeOfParallelism, async imageUrl =>
                                    {
                                        int imageUploadRetryCount = Constants.AssessmentImageDownloadAndUploadMaxRetryCount;
                                        bool imageUploadstatus = false;

                                        while (imageUploadRetryCount > 0 && !imageUploadstatus)
                                        {
                                            try
                                            {
                                                using var httpClient = new HttpClient();
                                                using var response = await httpClient.GetAsync(imageUrl);

                                                if (response.IsSuccessStatusCode && response.Content != null)
                                                {
                                                    var content = await response.Content.ReadAsByteArrayAsync();

                                                    string[] urlParts = imageUrl.Split("images/");
                                                    string blobname = urlParts[1].Split('?')[0];

                                                    var contentUrl = await this.cloudStorageHelper.UploadBlobAsync(blobname, "image", new MemoryStream(content), "images");
                                                    imageUploadstatus = true;
                                                }
                                            }
                                            catch (Exception)
                                            {
                                                imageUploadRetryCount--;
                                                if (imageUploadRetryCount == 0)
                                                {
                                                    throw new Exception(string.Format("Assessment Images Upload Failed: {0}", imageUrl));
                                                }
                                            }
                                        }
                                    });
                                }
                            }
                        });

                        KCDTO kcDTO = quiz.Uuid != null ? await this.dataAccessFactory.GetKCInstance().GetKCByUUIDAsync(quiz.Uuid) : default;
                        if (kcDTO != default(KCDTO))
                        {
                            quiz.Id = kcDTO.KCId.ToString();
                        }

                        int kcId = this.AddUpdateKC(courseId, quiz, userId, quiz.CourseItemUuid);
                        kcId = Convert.ToInt32(kcId.ToString().Substring(QuizIdPrefix.Length));

                        AddKCQuestions kcQuestions = new AddKCQuestions
                        {
                            QuestionsIdsString = string.Join(",", questionIds),
                            RemoveOldQuestions = true
                        };

                        this.AddQuestionsToKC(courseId, kcId, kcQuestions, userId);
                        quizSyncstatus = true; 
                    }
                    catch (Exception ex)
                    {
                        currentRetry++;
                        if (currentRetry == maxRetry)
                        {
                            exceptions.Enqueue(ex);
                            failedKCs.Enqueue(quiz);
                        }
                    }
                }
            });

            if (exceptions.Count > 0)
            {
                // Logging corresponding aggregate exception if any
                logger.LogError(
                    new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: string.Format(ErrorResource.ErrorBootstrapKCs, failedKCs.Count, Constants.BulkUploadMaxRetryCount - retryCount),
                    innerException: new AggregateException(exceptions)),
                    ErrorResource.ErrorBootstrapKCs);

                // Throwing corresponding aggregate exception if any
                if (retryCount > 0)
                {
                    courseBulk.Quizzes = failedKCs.ToList();
                    await this.AddUpdateKCsAsync(courseId, userId, courseBulk, retryCount - 1);
                }
            }
        }

        /// <summary>
        /// Gets all active media jobs for the required course
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="userId">User Id</param>
        /// <returns>List of all active media jobs</returns>
        public List<LessonStatus> GetLessonsStatus(int courseId, int userId)
        {
            return dataAccessFactory.GetActiveMediaJobsInstance().GetLessonsStatus(courseId);
        }

        /// <summary>
        /// Add or update KC.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="knowledgeCheckContent">The KC object.</param>
        /// <param name="userId">User Id</param>
        /// <param name="courseItemUuid">CourseItem Uuid</param>
        /// <returns>KC Id.</returns>
        public int AddUpdateKC(int courseId, Mlx.Models.KC knowledgeCheckContent, int userId, string courseItemUuid = null)
        {
            knowledgeCheckContent.StartTime = knowledgeCheckContent.StartTime ?? DateTime.UtcNow.AddDays(-7).ToString(CultureInfo.InvariantCulture);
            knowledgeCheckContent.EndTime = knowledgeCheckContent.EndTime ?? DateTime.UtcNow.AddDays(7).ToString(CultureInfo.InvariantCulture);

            IKC knowledgeCheckDAO = dataAccessFactory.GetKCInstance();
            int knowledgeCheckId = knowledgeCheckDAO.AddUpdateKC(knowledgeCheckContent, courseId, userId, courseItemUuid);

            return Convert.ToInt32(QuizIdPrefix + Convert.ToString(knowledgeCheckId, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Removes the course item.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="courseItemContent">The course Item Content</param>
        /// <param name="userId">User Id</param>
        public async Task RemoveCourseItemAsync(int courseId, RemoveCourseItem courseItemContent, int userId)
        {
            logger.LogDebug($"RemoveCourseItemAsync courseItemId: {courseItemContent.CourseItemId}, under courseId: {courseId}");
            // Get the lesson object for a given courseItemId if exists
            ILesson lessonDAO = dataAccessFactory.GetLessonInstance();
            DataAccess.Entities.Lesson lessonObj = lessonDAO.GetLessonFromCourseItemId(courseItemContent.CourseItemId);

            ICourseItem courseItemDAO = dataAccessFactory.GetCourseItemInstance(Constants.DbTimeoutForCourseItemDeletion);

            // bool isCourseItemPublished = courseItemDAO.IsPublished(courseItemContent.CourseItemId);
            courseItemDAO.Delete(courseId, courseItemContent.CourseItemId, courseItemContent.Title, userId);

            if (lessonObj != null)
            {
                await this.RemoveDataFromBlobAsync(lessonObj);

                // Remove document corresponding to this lesson, if it was in published state, from the search index
                // if (isCourseItemPublished)
                // {
                //    SearchServiceFactory.GetContentKnowledgeBase().DeleteDocumentsFromCKBIndexAsync(new List<string> { lessonObj.CourseItemId.ToString() });
                // }
            }
        }

        /// <summary>
        /// Adds or updates the text tracks to lesson.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="language">The language.</param>
        /// <param name="textTrackFile">The text track file.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task AddUpdateTextTracksToLessonAsync(int courseId, int lessonId, string language, IFormFile textTrackFile, int userId)
        {
            // Checks for allowed extensions of text tracks
            string fileExtension = Path.GetExtension(textTrackFile.FileName).ToLower(CultureInfo.InvariantCulture);
            if (!SupportedVideoTextTracksFileExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorFileExtensionNotSupported);
            }

            ILesson lessonDAO = dataAccessFactory.GetLessonInstance();
            DataAccess.Entities.Lesson lessonObj = await lessonDAO.GetAsync(lessonId);

            if (lessonObj != null && lessonObj.LessonType == (int)LessonType.Video)
            {
                string assetName = this.GetAssetNameForTextTracksFromLesson(lessonObj);
                if (!string.IsNullOrWhiteSpace(assetName))
                {
                    string subtitlesUrl = await this.contentExchangeHelper.UploadSubtitlesAsync(
                        textTrackFile.OpenReadStream(),
                        textTrackFile.ContentType,
                        CommonHelper.ConvertToValidFileName(textTrackFile.FileName),
                        assetName);

                    VideoTextTracks videoTextTracks = this.GetUpdatedVideoTextTracksForLesson(lessonObj, subtitlesUrl, language);
                    string textTracksjson = JsonConvert.SerializeObject(videoTextTracks);
                    lessonDAO.AddUpdateTextTracksToLesson(courseId, lessonId, textTracksjson);
                }
            }
            else
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(lessonId)));
            }
        }

        /// <summary>
        /// Removes the text tracks from lesson.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="language">The language.</param>
        /// <param name="userId">The user identifier.</param>
        public async Task RemoveTextTracksFromLessonAsync(int courseId, int lessonId, string language, int userId)
        {
            ILesson lessonDAO = dataAccessFactory.GetLessonInstance();
            DataAccess.Entities.Lesson lessonObj = await lessonDAO.GetAsync(lessonId);

            // TODO: mayukh: file type cleanup
            if (lessonObj != null && lessonObj.LessonType == (int)LessonType.Video)
            {
                if (lessonObj.VideoTextTracks != null)
                {
                    VideoTextTracks videoTextTracks = JsonConvert.DeserializeObject<VideoTextTracks>(lessonObj.VideoTextTracks);

                    if (videoTextTracks.TextTracks != null && videoTextTracks.TextTracks.Any(x => x.Label.Equals(language)))
                    {
                        string subtitlesUrl = videoTextTracks.TextTracks.First(x => x.Label.Equals(language)).Source;
                        videoTextTracks.TextTracks.RemoveAll(x => x.Label.Equals(language));

                        //// Asynchronous deletion of text track file
                        await this.RemoveBlobDataAsync(subtitlesUrl);

                        string textTracksjson = JsonConvert.SerializeObject(videoTextTracks);
                        lessonDAO.AddUpdateTextTracksToLesson(courseId, lessonId, textTracksjson);
                    }
                    else
                    {
                        throw new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: ErrorResource.ErrorTextTrackNotFound);
                    }
                }
            }
            else
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(lessonId)));
            }
        }

        /// <summary>
        /// Adds the questions to KC.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="knowledgeCheckId">Knowledge check Id.</param>
        /// <param name="questionContent">Questions content.</param>
        /// <param name="userId">User Id.</param>
        public void AddQuestionsToKC(int courseId, int knowledgeCheckId, AddKCQuestions questionContent, int userId)
        {
            IKC knowledgeCheckDAO = dataAccessFactory.GetKCInstance();
            knowledgeCheckDAO.AddQuestionsToKC(knowledgeCheckId, questionContent, courseId, userId);
        }

        /// <summary>
        /// Adds the update question.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="inputQuestionId">The question identifier.</param>
        /// <param name="questionContent">The question content.</param>
        /// <param name="userId">User Id.</param>
        /// <returns>System Integer.</returns>
        public int AddUpdateQuestion(int courseId, int inputQuestionId, AddUpdateQuestion questionContent, int userId)
        {
            questionContent.Content = ContentDeliveryHelper.GetRelativeContentUrlFromManifestPath(questionContent.Content);
            questionContent.AnswerOptions = ContentDeliveryHelper.GetRelativeContentUrl(questionContent.AnswerOptions);
            AssessmentsValidationHelper.ValidateQuestion(questionContent);

            if (questionContent.Type == (int)QuestionType.FillBlank)
            {
                questionContent.AnswerOptions = string.Empty;
            }

            if (questionContent.Type == (int)QuestionType.TrueFalse)
            {
                questionContent.Comments = string.Empty;
            }

            IQuestion questionDAO = dataAccessFactory.GetQuestionInstance();
            int savedQuestionId = questionDAO.Add(courseId, inputQuestionId, questionContent, userId);

            // tags for question
            if (string.IsNullOrWhiteSpace(questionContent.Tags))
            {
                questionContent.Tags = string.Empty;
            }

            questionDAO.AddQuestionTags(savedQuestionId, questionContent.Tags, userId);

            return savedQuestionId;
        }

        /// <summary>
        /// Publishes the course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="userId">User Id.</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        /// <returns>Lesson and Quiz Publish Info.</returns>
        public async Task<LessonQuizPublishInfo> PublishCourseAsync(int courseId, int userId, string requestBaseUrl)
        {
            logger.LogDebug($"PublishCourseAsync Publishing courseId: {courseId}");

            bool noLesson = false, noQuiz = false, lessonWithoutContent = false, quizWithoutQuestion = false, videoUploadInProgress = false;

            List<CourseContentItem> lessonList = await courseDataProvider.GetCourseLessonsAsync(courseId, false, 0, requestBaseUrl, false, false);
            LessonQuizPublishInfo response = new LessonQuizPublishInfo();

            if (lessonList.Count() == 0)
            {
                noLesson = true;
                response.ErrorMessageLesson = LessonCoursePublishStatus.NoLessons.ToString();
            }

            foreach (var item in lessonList)
            {
                LessonResult lesson = (LessonResult)item.Data;
                if (string.IsNullOrWhiteSpace(lesson.Url))
                {
                    lessonWithoutContent = true;
                    response.ErrorMessageLesson = LessonCoursePublishStatus.NoContentInLesson.ToString();
                    response.IndexOfLesson = lessonList.FindIndex(a => a == item) + 1;
                    break;
                }
                else if (!this.IsEncodingSuccessful(lesson.Url))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorVideoEncodingFailed, lesson.Title));
                }
                else if (lesson.Url.StartsWith(GlobalResource.AssetIDPrefix))
                {
                    videoUploadInProgress = true;
                    response.ErrorMessageLesson = LessonCoursePublishStatus.VideoUploadInProgress.ToString();
                    break;
                }
            }

            List<QuizContent> quizContentList = await courseDataProvider.GetCourseQuizzesContentForPublishingAsync(courseId);
            if (quizContentList.Count() == 0)
            {
                noQuiz = true;
                response.ErrorMessageQuiz = QuizCoursePublishStatus.NoQuizzes.ToString();
            }

            int quizIndex = 0;
            foreach (var item in quizContentList)
            {
                quizIndex++;
                if (item.NumberOfQuestions == 0)
                {
                    quizWithoutQuestion = true;
                    response.ErrorMessageQuiz = QuizCoursePublishStatus.NoQuestionInQuiz.ToString();
                    response.IndexOfQuiz = quizIndex;
                    break;
                }
            }

            if ((noQuiz && noLesson) || lessonWithoutContent || quizWithoutQuestion || videoUploadInProgress)
            {
                return response;
            }

            ICourse courseDAO = dataAccessFactory.GetCourseInstance();
            var course = await courseDAO.GetAsync(courseId);

            //// Stores the publish status of the course BEFORE the course is (re)published
            bool coursePublishStatusPast = course.IsPublished;
            courseDAO.PublishCourseItems(courseId, userId);

            //// Add, delete courseitem then reset progress of users
            UpdateCourseCompletionMessage updateCompletionStatusMessage = new UpdateCourseCompletionMessage
            {
                CourseId = courseId
            };

            await asyncOrchestrator.ProcessAsync(updateCourseCompletionAsyncProcessor, updateCompletionStatusMessage, AsyncTaskActionType.CourseCompletionUpdate);

            // If the instance is an offline cloud and Offline sync is enabled, then publish course addition messages to edge devices.
            if (ConfigHelper.OfflineCloud && course.OfflineSync)
            {
                CourseUpdateMessage courseUpdateMessage = new CourseUpdateMessage
                {
                    CourseId = courseId,

                    // FYI: creation and modification both are same for an edge device.
                    Action = CourseAction.Created
                };

                await this.asyncOrchestrator.ProcessAsync(courseUpdateAsyncProcessor, courseUpdateMessage, AsyncTaskActionType.CourseUpdate);
            }

            //// Not checking the publsih status now as the PublishCourseItems SP either sets the PublishStatus of course to 1 or throws an exception

            //// Generate notification for ALL users in the system when an AUTO ENROLL course is published for the FIRST time
            if (coursePublishStatusPast == false && course.CourseRegistrationFlow == 1)
            {
                IUser userDataAccess = dataAccessFactory.GetUserInstance();
                List<int> userIdList = userDataAccess.GetAllUserIds();
                List<CourseInfo> courseList = new List<CourseInfo>
                {
                    new CourseInfo { CourseIdKey = course.CourseID, CourseName = course.CourseName }
                };
                _ = Task.Run(() => notificationHelper.GenerateCourseNotification(courseList, userId, userIdList, GlobalResource.NotificationMessage1, (byte)CourseRegistrationFlow.OpenToAll));
            }

            // Trigger indexer to add newly published documents into the search index
            // SearchServiceFactory.GetContentKnowledgeBase().SyncSearchIndexFromSqlDbAsync();
            return new LessonQuizPublishInfo()
            {
                ErrorMessageLesson = QuizCoursePublishStatus.Content.ToString(),
                ErrorMessageQuiz = QuizCoursePublishStatus.Content.ToString()
            };
        }

        /// <summary>
        /// Gets the course's content.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="userId">User Id.</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        /// <returns>Course content.</returns>
        public async Task<List<CourseContentItem>> GetCourseContentAsync(int courseId, int userId, string requestBaseUrl)
        {
            return await this.GetCourseContentAsync(courseId, false, userId, requestBaseUrl);
        }

        /// <summary>
        /// Import questions
        /// </summary>
        /// <param name="request">Incoming request</param>
        /// <param name="source">Source of questions</param>
        /// <param name="userId">User Id</param>
        /// <param name="file">Incoming file</param>
        /// <returns>Imported questions</returns>
        public StringResult ImportQuestions(HttpRequest request, string source, int userId, IFormFile file)
        {
            ImportQuestionsSource sourceType = this.ValidateAndReturnInputSourceType(source);

            if (sourceType.Equals(ImportQuestionsSource.CSV))
            {
                //// WebOperationContext.Current.OutgoingResponse.Headers.Add(HttpResponseHeader.CacheControl, "no-cache");
                MemoryStream ms = new MemoryStream();
                file.OpenReadStream().CopyTo(ms);
                byte[] byteArray = ms.ToArray();
                file.OpenReadStream().Position = 0;
                var csvParser = new MecCsvParser(logger, file.OpenReadStream(), dataAccessFactory);

                StringResult messageToClient = new StringResult();
                List<QuestionsCSVData> questionsFromCSV = csvParser.ParseCsv();

                fileHelper.SaveQuestionRecordsToDB(questionsFromCSV, out int importedQuestions, userId);
                messageToClient.Count = importedQuestions;
                messageToClient.Questions = this.GetQuestions(userId).Take(importedQuestions);
                messageToClient.Result = GlobalResource.Serv_Impl_EditCourse_Success1 + importedQuestions + GlobalResource.Serv_Impl_EditCourse_Success2 + questionsFromCSV.Count + ". ";
                return messageToClient;
            }
            else
            {
                /*
                 * This code would not be currently hit. Writing it for any future change in ImportQuestionsSource type.
                 */
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(source)));
            }
        }

        /// <summary>
        /// Uploads the course metadata.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="changedCourse">The changed course.</param>
        /// <param name="userId">User Id.</param>
        /// <returns>System String.</returns>
        public async Task<string> UploadCourseMetadataAsync(int courseId, CourseMetadata changedCourse, int userId)
        {
            logger.LogDebug($"Inside UploadCourseMetadata. Params: {courseId} {changedCourse} {userId}");

            Enum.TryParse(changedCourse.ContentLanguage.Replace("-", "_").ToUpper(), out ContentLanguage contentLanguage);
            string errorMessage = string.Empty;
            var institutionTypeNames = Constants.InstitutionTypeNames.Split(',').Select(s => s.Trim()).ToArray();

            ICourse courseDAO = dataAccessFactory.GetCourseInstance();
            CourseDTO course = await courseDAO.GetAsync(courseId);

            IProduct productDAO = dataAccessFactory.GetProductInstance();
            Product product = productDAO.Get(courseId);

            if (string.IsNullOrWhiteSpace(changedCourse.CourseName.Trim()))
            {
                errorMessage += string.Format(GlobalResource.Serv_Impl_EditCourse_CourseEmpty, CultureInfo.CurrentCulture.TextInfo.ToTitleCase(institutionTypeNames[5].ToLower()));
            }
            else
            {
                course.CourseName = changedCourse.CourseName.Trim();
            }

            if (string.IsNullOrWhiteSpace(changedCourse.StartDate))
            {
                course.CourseStartDate = null;
            }
            else
            {
                course.CourseStartDate = DateTime.Parse(changedCourse.StartDate.TrimEnd('Z'), CultureInfo.InvariantCulture);
            }

            if (string.IsNullOrWhiteSpace(changedCourse.EndDate))
            {
                course.CourseStartDate = null;
            }
            else
            {
                course.CourseEndDate = DateTime.Parse(changedCourse.EndDate.TrimEnd('Z'), CultureInfo.InvariantCulture);
            }

            course.CourseRegistrationFlow = (byte)changedCourse.CourseRegistrationFlow;
            course.Description = changedCourse.CourseDesc.Trim();
            course.CourseIconFileURL = ContentDeliveryHelper.GetRelativeContentUrl(changedCourse.ImgUrl);
            course.RegCode = changedCourse.RegCode != null ? changedCourse.RegCode.Trim() : string.Empty;
            if (changedCourse.CertificateStatus == CertificateStatus.CompletionStatus && courseDAO.ContainsExamQuiz(courseId))
            {
                course.CertificateStatus = (byte)CertificateStatus.CertificationQuiz;
            }
            else
            {
                course.CertificateStatus = (byte)changedCourse.CertificateStatus;
            }

            course.LearningFlowType = (byte)changedCourse.LearningFlowType;

            ICertificateTemplate certificateTemplateDAO = dataAccessFactory.GetCertificateTemplateInstance();
            if (certificateTemplateDAO.IsValidTemplate(changedCourse.CertificateTemplateId))
            {
                course.CertificateTemplateId = changedCourse.CertificateTemplateId;
            }
            else
            {
                errorMessage += GlobalResource.Serv_Impl_EditCourse_InvalidCertificateTemplateId;
            }

            course.FeedbackFormURL = changedCourse.FeedbackFormUrl;
            course.ContentLanguage = (int)contentLanguage;

            // Check if instance is a offline cloud
            if (ConfigHelper.OfflineCloud && (course.OfflineSync || changedCourse.OfflineSync))
            {
                // 1 conditions are checked before syncing the course:-
                // Ensure that course has already been published. If course has not been published, then sync message is not sent since, on FIRST time PUBLISH course will get synced anyway.
                //    This is to ensure that a course without any content (which can happen if course is not published yet) does not get synced on edge device.
                if (course.IsPublished)
                {
                    CourseUpdateMessage courseUpdateMessage = new CourseUpdateMessage
                    {
                        CourseId = courseId,

                        // FYI: creation and modification both are same for an edge device.
                        Action = changedCourse.OfflineSync ? CourseAction.Created : CourseAction.DisableOfflineSync
                    };

                    await this.asyncOrchestrator.ProcessAsync(courseUpdateAsyncProcessor, courseUpdateMessage, AsyncTaskActionType.CourseUpdate);
                }
            }

            course.OfflineSync = changedCourse.OfflineSync;

            product.Tags = changedCourse.Tags;
            product.ProductName = changedCourse.CourseName;
            product.ProductDesc = changedCourse.CourseDesc.Trim();
            product.CourseImage = changedCourse.ImgUrl;
            List<CourseCategoryInfo> childCourseList = courseDAO.GetChildCourses(courseId);

            if (childCourseList?.Any() == true && changedCourse.CourseRegistrationFlow == CourseRegistrationFlow.OpenToAll)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: GlobalResource.Serv_Impl_EditCourse_AutoEnrolledCoursesCantHaveChildCourses);
            }

            if (string.IsNullOrWhiteSpace(errorMessage))
            {
                if (changedCourse.ParentCourseId != courseId)
                {
                    CourseDTO parentCourse = await courseDAO.GetAsync(changedCourse.ParentCourseId);

                    // Parent course id must be valid.
                    if (parentCourse == null || parentCourse.CourseRegistrationFlow == (int)CourseRegistrationFlow.OpenToAll)
                    {
                        throw new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(changedCourse.ParentCourseId)));
                    }

                    int grandParentCourseId = parentCourse.ParentCourseId;

                    // There should be no parent course to the parent course, parent course id of the parent course should be equal to the course Id.
                    if (grandParentCourseId == parentCourse.CourseID)
                    {
                        // [TODO] move to common method
                        // Copy non editable data from the parent course.
                        course.LearningFlowType = parentCourse.LearningFlowType;
                        course.RegCode = parentCourse.RegCode;
                        course.CourseRegistrationFlow = parentCourse.CourseRegistrationFlow;
                        course.LearningFlowType = parentCourse.LearningFlowType;
                        course.OrgId = parentCourse.OrgId;
                        course.FeedbackFormURL = parentCourse.FeedbackFormURL;
                    }
                    else
                    {
                        throw new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(parentCourse.ParentCourseId)));
                    }
                }
                else
                {
                    if (course.ParentCourseId != course.CourseID)
                    {
                        throw new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(course.ParentCourseId)));
                    }

                    // Update child course.
                    if (childCourseList != null && childCourseList.Count > 0)
                    {
                        childCourseList.ForEach(childCourse =>
                        {
                            CourseDTO childCourseData = courseDAO.Get(childCourse.Id);
                            childCourseData.LearningFlowType = course.LearningFlowType;
                            childCourseData.RegCode = course.RegCode;
                            childCourseData.CourseRegistrationFlow = course.CourseRegistrationFlow;
                            childCourseData.LearningFlowType = course.LearningFlowType;
                            childCourseData.OrgId = course.OrgId;
                            childCourseData.FeedbackFormURL = course.FeedbackFormURL;
                            courseDAO.ModifyCourse(childCourseData.CourseID, childCourseData);
                        });
                    }
                }

                course.ParentCourseId = changedCourse.ParentCourseId;
                courseDAO.ModifyCourse(courseId, course);
                productDAO.MarkModified(product);

                // Trigger indexer to update corresponding documents in the search index
                // SearchServiceFactory.GetContentKnowledgeBase().SyncSearchIndexFromSqlDbAsync();
                return "true";
            }
            else
            {
                return string.Concat(GlobalResource.Serv_Impl_EditCourse_ErSave, errorMessage);
            }
        }

        /// <summary>
        /// Get all child courses.
        /// </summary>
        /// <param name="parentCourseId">Course identifier</param>
        /// <returns>List of child courses.</returns>
        public List<CourseCategoryInfo> GetChildCourses(int parentCourseId)
        {
            ICourse courseDAO = dataAccessFactory.GetCourseInstance();
            List<CourseCategoryInfo> childCoursesInfos = courseDAO.GetChildCourses(parentCourseId);

            if (childCoursesInfos != null)
            {
                foreach (CourseCategoryInfo info in childCoursesInfos)
                {
                    info.Logo = secureAccessHelper.GetBlobSasUri(info.Logo);
                }
            }

            return childCoursesInfos;
        }

        /// <summary>
        /// Deletes the course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="userId">User Id.</param>
        public async Task DeleteCourseAsync(int courseId, int userId)
        {
            DeleteCourseMessage deleteCourseMessage = new DeleteCourseMessage
            {
                AdminUserId = userId,
                CourseId = courseId
            };

            CourseDTO course = await this.dataAccessFactory.GetCourseInstance().GetAsync(courseId);

            // Check if course has been marked for offline sync before sending delete message
            if (ConfigHelper.OfflineCloud && course.OfflineSync)
            {
                CourseUpdateMessage courseUpdateMessage = new CourseUpdateMessage
                {
                    CourseId = courseId,
                    Action = CourseAction.Deleted
                };

                await asyncOrchestrator.ProcessAsync(courseUpdateAsyncProcessor, courseUpdateMessage, AsyncTaskActionType.CourseUpdate);
            }

            await asyncOrchestrator.ProcessAsync(courseDeletionAsyncProcessor, deleteCourseMessage, AsyncTaskActionType.DeleteCourse);
        }

        /// <summary>
        /// Updates the items order.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="courseItemIdsCsvContent">The item ids CSV.</param>
        /// <param name="userId">User Id.</param>
        public void UpdateItemsOrder(int courseId, UpdateItemsOrder courseItemIdsCsvContent, int userId)
        {
            logger.LogDebug($"UpdateItemsOrder Items order: '{LoggerHelper.ScrubLog(courseItemIdsCsvContent.CourseItemIdsCsv)}' for CourseId: {courseId}");
            ICourseItem courseItemDAO = dataAccessFactory.GetCourseItemInstance();
            courseItemDAO.UpdateItemsOrder(courseId, courseItemIdsCsvContent.CourseItemIdsCsv, userId);
        }

        /// <summary>
        /// Removes users from course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="usersToRemove">The users to remove.</param>
        /// <param name="currentUserId">The current user identifier.</param>
        public void RemoveUsersFromCourse(int courseId, UserIdDataHolder usersToRemove, int currentUserId)
        {
            foreach (int userId in usersToRemove.Ids)
            {
                int errorCode = dataAccessFactory.GetCourseUserInstance().RemoveUserFromCourse(courseId, userId, currentUserId);

                if (errorCode != 0)
                {
                    if (errorCode == ErrorResourceCode.ErrorAutoEnrollCourseUserDeletion)
                    {
                        throw new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: ErrorResource.ErrorAutoEnrollCourseUserDeletion);
                    }
                    else
                    {
                        throw new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: ErrorResource.ErrorCourseUserDeletionGeneric);
                    }
                }
            }
        }

        /// <summary>
        /// Adds admins to a course
        /// </summary>
        /// <param name="courseId">the product id</param>
        /// <param name="adminsToAdd">The admins to add.</param>
        /// <param name="currentUserId">The current user identifier.</param>
        public void AddCourseAdmins(int courseId, ContactsDataHolder adminsToAdd, int currentUserId)
        {
            var courseAdminInstance = dataAccessFactory.GetCourseAdminInstance();
            foreach (string adminContact in adminsToAdd.Contacts)
            {
                courseAdminInstance.AddCourseAdmin(adminContact, courseId, currentUserId);
            }
        }

        /// <summary>
        /// Removes course admins.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="adminsToRemove">The admins to remove.</param>
        /// <param name="currentUserId">The current user identifier.</param>
        public void RemoveCourseAdmins(int courseId, ContactsDataHolder adminsToRemove, int currentUserId)
        {
            foreach (string adminContact in adminsToRemove.Contacts)
            {
                dataAccessFactory.GetCourseAdminInstance().RemoveCourseAdmin(adminContact, courseId, currentUserId);
            }
        }

        /// <inheritdoc/>
        public void RemoveCourseAdmin(int courseId, int adminUserId, int currentUserId)
        {
            IUser userDAO = dataAccessFactory.GetUserInstance();
            ContactsDataHolder contactsDataHolder = new ContactsDataHolder
            {
                Contacts = new List<string>
                {
                    userDAO.Get(adminUserId).EmailAddress
                }
            };

            this.RemoveCourseAdmins(courseId, contactsDataHolder, currentUserId);
        }

        /// <inheritdoc/>
        public async Task AssignCourseToUsersAsync(
            int courseId,
            List<UserDto> users,
            int apiCaller,
            bool isAsync,
            int errorLimit)
        {
            try
            {
                CourseDTO course = await dataAccessFactory.GetCourseInstance().GetAsync(courseId);
                if (users.Count() > 0 && course.CourseRegistrationFlow != 1)
                {
                    (List<UserDto> newUsers, List<MLXUser> existingUsers) = await NewAndExistingUsersAsync(users);
                    var existingUserIds = existingUsers.Select(u => u.UserID).ToList();

                    if (newUsers.Count > 0)
                    {
                        throw new HttpException(
                                httpStatus: HttpStatusCode.BadRequest,
                                code: ErrorCode.InvalidRequest.ToString(),
                                message: ErrorResource.ErrorCourseUserAdditionDisallowed);
                    }

                    CanCourseBeAssignedToUsers(course, existingUsers, errorLimit);

                    var id = Guid.NewGuid().ToString();
                    await UploadUserIdsToBlobAsync(id, existingUserIds);

                    var assignCourseToUsersMsg = new AssignCourseToUsersMessage
                    {
                        Id = id,
                        ContainerName = Constants.UsersBulkOperationsContainerName,
                        CourseId = course.CourseID,
                        ApiCaller = apiCaller,
                    };

                    logger.LogInformation($"Pushing : {nameof(AssignCourseToUsersAsyncProcessor)} message. Id : {id}.");
                    await asyncOrchestrator.ProcessV2Async(
                        assignCourseToUsersAsyncProcessor,
                        assignCourseToUsersMsg,
                        AsyncTaskActionType.AssignCourseToUsers,
                        !isAsync);
                }
            }
            catch (Exception exp)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.ErrorCourseUserAssignment,
                    innerException: exp);
            }
        }

        /// <summary>
        /// Summarizes content of the provided download urls
        /// </summary>
        /// <param name="userId">Id of the user requesting for summarization</param>
        /// <param name="courseId">Id of the course for which summary needs to be generated</param>
        /// <param name="forceGenerate">Flag to determine if the summary generation is forced.</param>
        /// <returns>Summarized content</returns>
        public async Task<SummarizeContentResponse> SummarizeContentAsync(int userId, int courseId, bool forceGenerate = false)
        {
            var course = await this.dataAccessFactory.GetCourseInstance().GetAsync(courseId);
            var summaryStatus = (SummaryGenerationStatus)course.SummaryGenerationStatus;
            SummarizeContentResponse response;

            if (forceGenerate)
            {
                summaryStatus = SummaryGenerationStatus.None;
            }

            switch (summaryStatus)
            {
                case SummaryGenerationStatus.None:
                    SummaryGenerationMessage message = new ()
                    {
                        CourseId = course.CourseID,
                        ContentLanguage = course.ContentLanguage.ToString(),
                        ForceGenerate = forceGenerate
                    };
                    await this.dataAccessFactory.GetCourseInstance().UpdateCourseSummaryStatusAsync(course.CourseID, (int)SummaryGenerationStatus.Processing);
                    await asyncOrchestrator.ProcessAsync(summaryGenerationAsyncProcessor, message, AsyncTaskActionType.SummaryGeneration);
                    response = new SummarizeContentResponse()
                    {
                        SummaryGenerationStatus = SummaryGenerationStatus.Processing.ToString(),
                        Message = GlobalResource.SummaryGenerationInProgress
                    };
                    AppInsightsTelemetryHelper.TrackInfoMessage($"[ContentSummarization] GenerateSummary UserId: {userId}");
                    AppInsightsTelemetryHelper.TrackInfoMessage($"[ContentSummarization] GenerateSummary CourseId: {courseId}");
                    break;
                case SummaryGenerationStatus.Processing:
                    response = new SummarizeContentResponse()
                    {
                        SummaryGenerationStatus = summaryStatus.ToString(),
                        Message = GlobalResource.SummaryGenerationInProgress
                    };
                    break;
                case SummaryGenerationStatus.Failed:
                    response = new SummarizeContentResponse()
                    {
                        SummaryGenerationStatus = summaryStatus.ToString(),
                        Message = GlobalResource.SummaryGenerationFailed
                    };
                    break;
                case SummaryGenerationStatus.Generated:
                    response = await HandleCompletedSummaryForCourseAsync(course, forceGenerate);
                    break;
                default:
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.ErrorInvalidSummaryGenerationStatus);
            }

            return response;
        }

        /// <summary>
        /// Gets the summaries of the Lessons passed
        /// </summary>
        /// <param name="courseId">Id of the course</param>
        /// <returns>List of summaries</returns>
        public async Task<List<SummaryResponse>> GetSummariesAsync(int courseId)
        {
            List<SummaryResponse> summaryResponses = new List<SummaryResponse>();
            var course = await this.dataAccessFactory.GetCourseInstance().GetAsync(courseId, true);
            var lessonObjs = course.CourseItems.OrderBy(ci => ci.DisplayOrder).Select(c => c.Lesson.FirstOrDefault());
            foreach (LessonDTO lesson in lessonObjs)
            {
                if (lesson.SummaryGenerationStatus == (int)SummaryGenerationStatus.None)
                {
                    continue;
                }
                else if (lesson.SummaryGenerationStatus == (int)SummaryGenerationStatus.Generated)
                {
                    string summaryBlob = await GetBlobAsync(courseId, lesson.LessonId, lesson.Title);
                    SummaryResponse response = JsonConvert.DeserializeObject<SummaryResponse>(summaryBlob);
                    response.SummaryGenerationStatus = (SummaryGenerationStatus)lesson.SummaryGenerationStatus;
                    if (response.ModifiedSummary.IsNullOrWhiteSpace())
                    {
                        response.ModifiedSummary = string.Join("\n", response.GeneratedSummary);
                    }

                    response.LessonContent = null;
                    response.GeneratedSummary = null;
                    summaryResponses.Add(response);
                }
                else if (lesson.SummaryGenerationStatus == (int)SummaryGenerationStatus.Processing)
                {
                    summaryResponses.Add(new SummaryResponse(lesson.Title, lesson.LessonId)
                    {
                        GeneratedSummary = new List<string>()
                        {
                            GlobalResource.SummaryGenerationInProgress
                        },
                        SummaryGenerationStatus = (SummaryGenerationStatus)lesson.SummaryGenerationStatus
                    });
                }
            }

            return summaryResponses;
        }

        /// <summary>
        /// Generates a pdf file from the content provided
        /// </summary>
        /// <param name="userId">Id of the user generating the PDF from summary</param>
        /// <param name="courseId">Id of the course</param>
        /// <param name="request">Request object containing the content to be summarized</param>
        /// <returns>Memory stream of the generated pdf file</returns>
        public async Task<MemoryStream> GetPdfFromSummaryAsync(int userId, int courseId, SummaryRequest request)
        {
            // update blob file
            string html = $"<div style='text-align:center'><h2>Recap of {request.CourseName}</h2></div>";
            foreach (UserSummary summary in request.UserSummaries)
            {
                html += $"<div><h3>Recap of {summary.LessonName}</h3>";
                html += $"<p>{summary.ModifiedSummary}</p></div>";
                await UpdateBlobAsync(userId, courseId, summary);
            }

            // create pdf
            var doc = await pdfHelper.CreatePDFFromHtmlAsync(html);

            // return response
            return doc;
        }

        /// <summary>
        /// Handles the Summary generated scenario for a given course
        /// </summary>
        /// <param name="course">Course object reference</param>
        /// <param name="forceGenerate">Flag which represents if the generation should be forced</param>
        /// <returns>Summarize Content Response</returns>
        internal async Task<SummarizeContentResponse> HandleCompletedSummaryForCourseAsync(CourseDTO course, bool forceGenerate)
        {
            var inCompleteLessons = course.CourseItems.Select(ci => ci.Lesson.FirstOrDefault()).Where(l => l.SummaryGenerationStatus == (int)SummaryGenerationStatus.None);
            SummarizeContentResponse response;
            if (forceGenerate || inCompleteLessons.Any())
            {
                SummaryGenerationMessage message = new SummaryGenerationMessage()
                {
                    CourseId = course.CourseID,
                    ContentLanguage = course.ContentLanguage.ToString(),
                    ForceGenerate = forceGenerate
                };
                await asyncOrchestrator.ProcessAsync(summaryGenerationAsyncProcessor, message, AsyncTaskActionType.SummaryGeneration);
                response = new SummarizeContentResponse()
                {
                    SummaryGenerationStatus = SummaryGenerationStatus.Processing.ToString(),
                    Message = GlobalResource.SummaryGenerationInProgress
                };
            }
            else
            {
                response = new SummarizeContentResponse()
                {
                    SummaryGenerationStatus = ((SummaryGenerationStatus)course.SummaryGenerationStatus).ToString(),
                    Message = GlobalResource.SummaryGenerationCompleted
                };
            }

            return response;
        }

        /// <summary>
        /// Retreives the summary blob content from the storage
        /// </summary>
        /// <param name="courseId">Id of the course</param>
        /// <param name="lessonId">Id of the lesson</param>
        /// <param name="lessonName">Name of the lesson</param>
        /// <returns>Summarized text</returns>
        internal async Task<string> GetBlobAsync(int courseId, int lessonId, string lessonName)
        {
            try
            {
                string blobName = editCourseHelper.GetSummaryBlobNameFromArgs(courseId, lessonId, lessonName);
                if (!await cloudStorageHelper.CheckIfBlobExistsAsync(blobName, SummariesContainerName))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.NotFound,
                        code: ErrorCode.ResourseNotFound.ToString(),
                        message: string.Format(ErrorResource.ErrorNoSummaryFoundForLesson, lessonName));
                }

                var blobContent = await cloudStorageHelper.DownloadFileAsync(SummariesContainerName, blobName);
                using (var memoryStream = new MemoryStream(blobContent))
                {
                    using (var streamReader = new StreamReader(memoryStream))
                    {
                        string content = await streamReader.ReadToEndAsync();
                        return content;
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogInformation(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.SummarizeContent));
                throw new HttpException(
                        httpStatus: HttpStatusCode.InternalServerError,
                        code: ErrorCode.InternalServerError.ToString(),
                        message: ErrorResource.ErrorCPFInternalServerError);
            }
        }

        /// <summary>
        /// Updates the content of the summary blob in the storage
        /// </summary>
        /// <param name="userId">Id of the user updating the summary</param>
        /// <param name="courseId">Id of the course</param>
        /// <param name="userSummary">The text to be summarized.</param>
        /// <returns>Summarized text</returns>
        internal async Task<bool> UpdateBlobAsync(int userId, int courseId, UserSummary userSummary)
        {
            try
            {
                string blobName = editCourseHelper.GetSummaryBlobNameFromArgs(courseId, int.Parse(userSummary.LessonId), userSummary.LessonName);
                var blobContent = await cloudStorageHelper.DownloadFileAsync(SummariesContainerName, blobName);
                using (var memoryStream = new MemoryStream(blobContent))
                {
                    using (var streamReader = new StreamReader(memoryStream))
                    {
                        string content = await streamReader.ReadToEndAsync();
                        SummaryResponse summaryResponse = JsonConvert.DeserializeObject<SummaryResponse>(content);
                        var generatedSummary = summaryResponse.ModifiedSummary ?? string.Join("\n", summaryResponse.GeneratedSummary);
                        if (userSummary.ModifiedSummary != generatedSummary)
                        {
                            var differences = StringHelper.CalcLevenshteinDistance(generatedSummary, userSummary.ModifiedSummary);
                            AppInsightsTelemetryHelper.TrackInfoMessage($"[ContentSummarization] UpdateSummary LessonId: {summaryResponse.LessonId}");
                            AppInsightsTelemetryHelper.TrackInfoMessage($"[ContentSummarization] UpdateSummary CourseId: {courseId}");
                            AppInsightsTelemetryHelper.TrackInfoMessage($"[ContentSummarization] UpdateSummary UserId: {userId}");
                            AppInsightsTelemetryHelper.TrackInfoMessage($"[ContentSummarization] UpdateSummary DegreeOfChangeInCharacters: {differences}");
                        }

                        summaryResponse.ModifiedSummary = userSummary.ModifiedSummary;
                        byte[] serializedObject = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(summaryResponse);
                        using (var updatedMS = new MemoryStream(serializedObject))
                        {
                            await cloudStorageHelper.DeleteBlobAsync(blobName, SummariesContainerName, string.Empty);
                            var url = await cloudStorageHelper.UploadBlobAsync(blobName, MediaTypeNames.Application.Json, updatedMS, SummariesContainerName);
                            if (!string.IsNullOrEmpty(url))
                            {
                                return true;
                            }
                        }
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                logger.LogInformation(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.SummarizeContent));
                throw new HttpException(
                        httpStatus: HttpStatusCode.InternalServerError,
                        code: ErrorCode.InternalServerError.ToString(),
                        message: ErrorResource.ErrorCPFInternalServerError);
            }
        }

        /// <summary>
        /// Create 2 separate list of users
        /// 1. New users to be added.
        /// 2. Existing users to be updated.
        /// </summary>
        internal async Task<(List<UserDto>, List<MLXUser>)> NewAndExistingUsersAsync(List<UserDto> users)
        {
            var newUsers = new List<UserDto>();
            var existingUsers = new List<MLXUser>();

            var userIdentities = users.Select(u => u.Identity).ToList();

            IUser userInstance = dataAccessFactory.GetUserInstance();

            // Existing users.
            List<MLXUser> mlxUsers = await userInstance.ListUsersAsync(userIdentities);

            var usersMap = new Dictionary<string, MLXUser>();
            foreach (var mlxUser in mlxUsers)
            {
                usersMap.Add(mlxUser.EmailAddress, mlxUser);
            }

            foreach (var user in users)
            {
                // Check if user existed.
                usersMap.TryGetValue(user.Identity, out MLXUser existingUser);
                if (existingUser == null)
                {
                    newUsers.Add(user);
                }
                else
                {
                    existingUsers.Add(existingUser);
                }
            }

            return (newUsers, existingUsers);
        }

        /// <summary>
        /// Checking is user organization updated is triggered from add user to group flow.
        /// </summary>
        internal void CanCourseBeAssignedToUsers(CourseDTO course, List<MLXUser> existingUsers, int errorLimit)
        {
            // Before assignment check if course is in default organization and (multi org and global content) is switched on.
            //    Then course can be assigned to user in any org.
            //    Else match user org and course org.
            if (course.OrgId == Constants.DefaultOrganizationId && (ConfigHelper.IsMultiOrgDeployment && ConfigHelper.IsGlobalContentEnabled))
            {
                return;
            }

            var exceptions = new List<Exception>();
            foreach (var existingUser in existingUsers)
            {
                if (course.OrgId != existingUser.OrganizationID)
                {
                    exceptions.Add(new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: string.Format(ErrorResource.ErrorSingleCourseUserAssignment, course.CourseName, existingUser.EmailAddress)));

                    // Error limit encountered check.
                    // In case of 'errorLimit' is touched return.
                    if (exceptions.Count >= errorLimit)
                    {
                        throw new HttpAggregateException(string.Format(ErrorResource.AggregateException, errorLimit), exceptions);
                    }
                }
            }

            if (exceptions.Count > 0)
            {
                throw new HttpAggregateException(exceptions);
            }
        }

        /// <summary>
        /// Uploads user ids to blob storage.
        /// </summary>
        internal async Task UploadUserIdsToBlobAsync(string id, List<int> existingUserIds)
        {
            var ms = new MemoryStream();
            Serializer.Serialize(ms, existingUserIds);
            ms.Position = 0;

            await this.cloudStorageHelper.UploadBlobAsync(
                id,
                MediaTypeNames.Application.Octet,
                ms,
                Constants.UsersBulkOperationsContainerName,
                false);
        }

        /// <summary>
        /// Gets the questions.
        /// </summary>
        /// <param name="userId">User Id.</param>
        /// <returns>Get Questions.</returns>
        internal IEnumerable<spGetQuestions_Result> GetQuestions(int userId)
        {
            //// WebOperationContext.Current.OutgoingResponse.Headers.Add(HttpResponseHeader.CacheControl, "no-cache");
            IEnumerable<spGetQuestions_Result> questions = dataAccessFactory.GetQuestionInstance().GetQuestionsForUser(userId);
            foreach (spGetQuestions_Result question in questions)
            {
                if (string.IsNullOrWhiteSpace(question.tagList))
                {
                    question.tagList = string.Empty;
                }
            }

            return questions;
        }

        /// <summary>
        /// Gets the asset name identifier for text tracks from lesson.
        /// </summary>
        /// <param name="lessonObj">The lesson object.</param>
        /// <returns>The Asset name.</returns>
        internal string GetAssetNameForTextTracksFromLesson(DataAccess.Entities.Lesson lessonObj)
        {
            string assetName = string.Empty;
            if (lessonObj.Url.StartsWith(GlobalResource.AssetIDPrefix))
            {
                assetName = lessonObj.Url.Substring(GlobalResource.AssetIDPrefix.Length);
            }
            else if (lessonObj.VideoAsset != null)
            {
                MediaAsset mediaAsset = JsonConvert.DeserializeObject<MediaAsset>(lessonObj.VideoAsset);
                if (mediaAsset != null)
                {
                    assetName = mediaAsset.OutputMediaAssetName;
                }
            }

            return assetName;
        }

        /// <summary>
        /// Gets the updated video text tracks for lesson.
        /// </summary>
        /// <param name="lessonObj">The lesson object.</param>
        /// <param name="subtitlesUrl">The subtitles URL.</param>
        /// <param name="language">The language.</param>
        /// <returns>Video Text Tracks</returns>
        internal VideoTextTracks GetUpdatedVideoTextTracksForLesson(DataAccess.Entities.Lesson lessonObj, string subtitlesUrl, string language)
        {
            VideoTextTracks videoTextTracks = new VideoTextTracks();
            if (lessonObj.VideoTextTracks != null)
            {
                videoTextTracks = JsonConvert.DeserializeObject<VideoTextTracks>(lessonObj.VideoTextTracks);
            }

            if (videoTextTracks.TextTracks == null)
            {
                videoTextTracks.TextTracks = new List<TextTrack>();
            }
            else
            {
                videoTextTracks.TextTracks.RemoveAll(x => x.Label.Equals(language));
            }

            videoTextTracks.TextTracks.Add(new TextTrack()
            {
                Source = subtitlesUrl,
                Label = language
            });

            return videoTextTracks;
        }

        /// <summary>
        /// Gets the course content
        /// </summary>
        /// <param name="courseId">The course Id.</param>
        /// <param name="published">if set to <c>true</c> [published].</param>
        /// <param name="userId">User Id.</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        /// <returns>Course content.</returns>
        internal async Task<List<CourseContentItem>> GetCourseContentAsync(int courseId, bool published, int userId, string requestBaseUrl)
        {
            ICourse courseDao = dataAccessFactory.GetCourseInstance();

            List<CourseContentItem> courseInfo = new List<CourseContentItem>();
            courseInfo.AddRange(await courseDataProvider.GetCourseLessonsAsync(courseId, published, userId, requestBaseUrl, ignoreCacheForSummaryGeneration: true));
            courseInfo.AddRange(await courseDataProvider.GetCourseQuizzesAsync(published, userId, courseId));
            courseInfo = courseInfo.OrderBy(x => x.DisplayOrder).ToList();
            return courseInfo;
        }

        /// <summary>
        /// Validate and return input source type
        /// </summary>
        /// <param name="source">Source type</param>
        /// <returns>Enumeration of source</returns>
        internal ImportQuestionsSource ValidateAndReturnInputSourceType(string source)
        {
            if (string.IsNullOrWhiteSpace(source))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(source)));
            }
            else
            {
                try
                {
                    return (ImportQuestionsSource)Enum.Parse(typeof(ImportQuestionsSource), source);
                }
                catch (Exception ex)
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(source)),
                        innerException: ex);
                }
            }
        }

        /// <summary>
        /// Remove the data from Blob.
        /// </summary>
        /// <param name="uri">Url of the blob to be deleted</param>
        private async Task RemoveBlobDataAsync(string uri)
        {
            await this.blobOperation.RemoveBlobDataAsync(uri);
        }

        /// <summary>
        /// Remove the data from Blob.
        /// </summary>
        /// <param name="lessonObj">Lesson object for a given lesson id.</param>
        private async Task RemoveDataFromBlobAsync(DataAccess.Entities.Lesson lessonObj)
        {
            // Get the Blob uri from lesson table for a given LessonID
            await this.blobOperation.RemoveBlobDataAsync(lessonObj);
        }

        /// <summary>
        /// Check if Active Media Job is completed or not for Lesson.
        /// </summary>
        /// <param name="lessonURL">The lesson URL.</param>
        /// <returns>True if encoding is completed, False otherwise.</returns>
        [ExcludeFromCodeCoverage]
        private bool IsEncodingSuccessful(string lessonURL)
        {
            if (lessonURL.StartsWith(GlobalResource.AssetIDPrefix) && dataAccessFactory.GetActiveMediaJobsInstance().GetJobByAssetId(lessonURL.Substring(GlobalResource.AssetIDPrefix.Length)) == null)
            {
                return false;
            }

            return true;
        }
    }
}
