// ***********************************************************************
// <copyright file="CourseServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.SqlClient;
    using System.Diagnostics.CodeAnalysis;
    using System.Dynamic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;

    using LocResources;
    using Microsoft.ApplicationInsights;
    using Microsoft.Extensions.Logging;
    
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.MCTEventFramework.Interface;
    using Microsoft.Learning.Mlx.MCTEventFramework.Models.MessageBody;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Helpers.Entities;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants; 

    /// <summary>
    /// CourseInternalService class
    /// </summary>
    public class CourseServiceInternal : ICourseServiceInternal
    {
        /// <summary>
        /// The list of file types, where camel case is being maintained
        /// </summary>
        private readonly HashSet<string> CamelCaseFileTypes = new HashSet<string>() { "Video", "Audio", "HTML", "ExternalLink" };

        /// <summary>
        /// DI injected ILogger instance for course service
        /// </summary>
        private readonly ILogger<CourseServiceInternal> logger;

        /// <summary>
        /// The event processor client
        /// </summary>
        private readonly IEventProcessorClient eventProcessorClient;

        /// <summary>
        /// Instance of IDataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of CourseDataProvider
        /// </summary>
        private readonly CourseDataProvider courseDataProvider;

        /// <summary>
        /// Instance of StandardisedTokenHelper.
        /// </summary>
        private readonly StandardisedTokenHelper tokenHelper;

        /// <summary>
        /// Instance of ConfigHelper
        /// </summary>
        private readonly ConfigHelper configHelper;

        /// <summary>
        /// Instance of MaskingHelper
        /// </summary>
        private readonly MaskingHelper maskingHelper;

        /// <summary>
        /// Private instance of the injected AsyncOperationOrchestrator
        /// </summary>
        private readonly AsyncOperationOrchestrator asyncOrchestrator;

        /// <summary>
        /// Instace of secure SecureAccessHelper
        /// </summary>
        private readonly SecureAccessHelper secureAccessHelper;

        /// <summary>
        /// Instance of UserContentProgressDeletionAsyncProcessor class.
        /// </summary>
        private readonly UserContentProgressDeletionAsyncProcessor userContentProgressDeletionAsyncProcessor;

        /// <summary>
        /// Telemetry client object from the DI container
        /// </summary>
        private readonly TelemetryClient telemetryClient;

        /// <summary>
        /// Instance of ICertificateServiceInternal to access certificate service.
        /// </summary>
        private readonly ICertificateServiceInternal certificateService;

        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly IQuizServiceInternal quizService;

        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly IUserProgressService userProgressService;

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseServiceInternal" /> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAcessFactory.</param>
        /// <param name="courseDataProvider">Intance of CourseDataProvider</param>
        /// <param name="eventProcessorClient">The event processor client.</param>
        /// <param name="tokenHelper">StandardisedTokenHelper instance.</param>
        /// <param name="asyncOrchestrator">Async Operation Orchestrator</param>
        /// <param name="secureAccessHelper">Instance of secure access helper</param>
        /// <param name="configHelper">The Config helper.</param>
        /// <param name="maskingHelper">The masking helper.</param>
        /// <param name="userContentProgressDeletionAsyncProcessor">Instance of UserContentProgressDeletionAsyncProcessor class.</param>
        /// <param name="telemetryClient">The telemetry client.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="certificateService">The certificate service.</param>
        /// <param name="quizService">Quiz service object by DI</param>
        /// <param name="userProgressService">User Porgess service object by DI</param>
        public CourseServiceInternal(
            IDataAccessFactory dataAccessFactory,
            CourseDataProvider courseDataProvider,
            IEventProcessorClient eventProcessorClient,
            StandardisedTokenHelper tokenHelper,
            AsyncOperationOrchestrator asyncOrchestrator,
            SecureAccessHelper secureAccessHelper,
            ConfigHelper configHelper,
            MaskingHelper maskingHelper,
            UserContentProgressDeletionAsyncProcessor userContentProgressDeletionAsyncProcessor,
            TelemetryClient telemetryClient,
            ILogger<CourseServiceInternal> logger,
            ICertificateServiceInternal certificateService,
            IQuizServiceInternal quizService,
            IUserProgressService userProgressService)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.courseDataProvider = courseDataProvider;
            this.eventProcessorClient = eventProcessorClient;
            this.tokenHelper = tokenHelper;
            this.asyncOrchestrator = asyncOrchestrator;
            this.secureAccessHelper = secureAccessHelper;
            this.configHelper = configHelper;
            this.maskingHelper = maskingHelper;
            this.userContentProgressDeletionAsyncProcessor = userContentProgressDeletionAsyncProcessor;
            this.telemetryClient = telemetryClient;
            this.logger = logger;
            this.certificateService = certificateService;
            this.quizService = quizService;
            this.userProgressService = userProgressService;
        }

        #region Public
        
        /// <summary>
        /// Delete course-user progress.
        /// </summary>
        /// <param name="currentUserId">Current user's identifier.</param>
        /// <param name="courseId">Course identifier.</param>
        /// <param name="userContact">User contact.</param>
        public async Task DeleteCourseUserProgressAsync(int currentUserId, int courseId, string userContact)
        {
            UserContentProgressDeletionMessage userContentProgressDeletionMessage = new UserContentProgressDeletionMessage()
            {
                ContentId = courseId,
                CurrentUserId = currentUserId,
                UserContact = userContact,
                IsLearningPath = false
            };
            
            await asyncOrchestrator.ProcessAsync(userContentProgressDeletionAsyncProcessor, userContentProgressDeletionMessage, AsyncTaskActionType.UserContentProgressDeletion);
        }

        /// <summary>
        /// Get user courses
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="contentLanguage">Content language</param>
        /// <param name="orgId">Organization Id</param>
        /// <returns>HttpResponseMessage object</returns>
        public async Task<ContentEntity> GetAllCoursesAsync(int userId, string contentLanguage, int orgId)
        {
            string currentLanguageCode = contentLanguage;
            Enum.TryParse(contentLanguage.Replace("-", "_").ToUpper(), true, out ContentLanguage contentLanguageEnum);
            ICourse courseDAO = dataAccessFactory.GetCourseInstance();

            ContentEntity contentEntity = new ContentEntity
            {
                CategoryEntityList = new List<CategoryEntity>(),
            };
            List<CommonModel> allCourseList = new List<CommonModel>();
            allCourseList = CommonHelper.HandleChildCourseByLanguage(courseDAO.GetAllSelfAndAutoEnrolledCourses(userId, (int)contentLanguageEnum, orgId), contentLanguage.ToUpper());

            List<int> offerList = allCourseList.Select(c => c.ParentId).Distinct().ToList();
            foreach (int offerId in offerList)
            {
                List<CommonModel> courseList = new List<CommonModel>();
                courseList = allCourseList.Where(c => c.ParentId == offerId).ToList();

                List<CourseEntity> courseEntity = courseList.Select(cl => new CourseEntity()
                {
                    ProductId = cl.Id,
                    CourseName = cl.Name,
                    CourseDescription = cl.Description,
                    CourseImage = secureAccessHelper.GetBlobSasUri(cl.Logo),
                    CompletionPercentage = cl.CompletionPercentage,
                    CourseItemCount = cl.ChildCount,
                    IsRegistered = cl.IsRegistered,
                    LastLessonID = cl.LastLessonID,
                    Priority = cl.Priority.ToString(),
                    ParentCourseId = cl.ParentCourseId,
                    ContentLanguage = cl.ContentLanguage,
                    ImportContentType = cl.ImportContentType,
                    ImportContentURL = courseDataProvider.AddTrackingParameter(cl.ImportContentType, cl.ImportContentURL)
                }).ToList();

                string parentName = null;
                if (!string.IsNullOrWhiteSpace(courseList.FirstOrDefault().LocalizedParentNames))
                {
                    List<LocalizedData> parentNames = JsonConvert.DeserializeObject<List<LocalizedData>>(courseList.FirstOrDefault().LocalizedParentNames);
                    if (parentNames.Exists((item) => string.Equals(item.LanguageCode, contentLanguage)))
                    {
                        parentName = parentNames.Find((item) => string.Equals(item.LanguageCode, contentLanguage)).Value;
                    }
                    else
                    {
                        parentName = courseList.FirstOrDefault().ParentName;
                    }
                }
                else
                {
                    parentName = courseList.FirstOrDefault().ParentName;
                }

                CategoryEntity categoryEntity = new CategoryEntity()
                {
                    CategoryId = offerId,
                    CategoryName = parentName,
                    CategoryDescription = courseList.FirstOrDefault().ParentDescription,
                    CategoryImage = secureAccessHelper.GetBlobSasUri(courseList.FirstOrDefault().ParentLogo),
                    Courses = courseEntity,
                };

                if (courseEntity.Count > 0)
                {
                    contentEntity.CategoryEntityList.Add(categoryEntity);
                }

                contentEntity.LearningPaths = await this.GetRegisteredLearningPathsAsync(userId, courseList, currentLanguageCode);
            }

            return contentEntity;
        }

        /// <summary>
        /// Create Token
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <param name="courseId">Course ID</param>
        /// <param name="contentLanguage">Content language</param>
        /// <returns>Token to access lesson content</returns>
        public async Task<MediaServicesToken> CreateTokenAsync(int userId, int courseId, ContentLanguage contentLanguage)
        {   
            CourseDTO childCourse = dataAccessFactory.GetCourseInstance().GetChildCourseByLanguage(courseId, (int)contentLanguage);
            if (childCourse != null)
            {
                courseId = childCourse.CourseID;
            }

            return await tokenHelper.CreateTokenAsync(courseId);
        }

        /// <summary>
        /// Get all non admin enrolled courses
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="registrationStatus">Registration status</param>
        /// <param name="contentLanguage">Content language</param>
        /// <returns>HttpResponseMessage object</returns>
        public async Task<ContentEntity> GetMyCoursesAsync(int userId, string registrationStatus, string contentLanguage)
        {
            string currentLanguageCode = contentLanguage;
            Enum.TryParse(contentLanguage.Replace("-", "_").ToUpper(), true, out ContentLanguage contentLanguageEnum);
            AppInsightsTelemetryHelper.TrackGetCoursesEvent();

            ContentEntity contentEntity = new ContentEntity
            {
                CategoryEntityList = new List<CategoryEntity>(),
            };

            List<CommonModel> myCourseList = new List<CommonModel>();

            // fetch registered courses 
            if ((CourseRegistrationStatus)Enum.Parse(typeof(CourseRegistrationStatus), registrationStatus) == CourseRegistrationStatus.Registered)
            {
                // [TODO] In future if there are lot of if else and based on that we need to call method on registered course list, we can decorator design pattern here.
                Dictionary<int, int> maxCourseUserPriorities = await this.dataAccessFactory.GetGroupInstance().GetCoursePrioritiesForUserAsync(userId);
                myCourseList = await this.GetAllRegisteredCoursesAsync(userId, (int)contentLanguageEnum);
                myCourseList = CommonHelper.GetUniqueCourseListWithMaxPriority(myCourseList, maxCourseUserPriorities);
                myCourseList = CommonHelper.HandleChildCourseByLanguage(myCourseList, contentLanguage.ToUpper());
                if (this.configHelper.GetLowerPriorityCourseViewBlockedForLearner())
                {
                    myCourseList = CommonHelper.BlockLowerPriorityCourseViewBlockedForLearner(myCourseList, CoursePriority.Required);
                }
            }

            contentEntity.LearningPaths = await this.GetRegisteredLearningPathsAsync(userId, myCourseList, currentLanguageCode);
            List<int> offerList = myCourseList.Select(c => c.ParentId).Distinct().ToList();
            foreach (int offerId in offerList)
            {
                List<CommonModel> courseList = new List<CommonModel>();
                courseList = myCourseList.Where(c => c.ParentId == offerId).ToList();

                List<CourseEntity> courseEntity = courseList.Select(cl => new CourseEntity()
                {
                    ProductId = cl.Id,
                    CourseName = cl.Name,
                    CourseDescription = cl.Description,
                    CourseImage = cl.Logo,
                    CompletionPercentage = cl.CompletionPercentage,
                    CourseItemCount = cl.ChildCount,
                    IsRegistered = cl.IsRegistered,
                    LastLessonID = cl.LastLessonID,
                    IsCertificateEnabled = cl.CertificateStatus != 0,
                    CourseCompletionDate = cl.CourseEndDateTime,
                    Priority = cl.Priority.ToString(),
                    ParentCourseId = cl.ParentCourseId,
                    ContentLanguage = cl.ContentLanguage,
                    ImportContentType = cl.ImportContentType,
                    ImportContentURL = courseDataProvider.AddTrackingParameter(cl.ImportContentType, cl.ImportContentURL)
                }).ToList();

                string parentName = null;
                if (!string.IsNullOrWhiteSpace(courseList.FirstOrDefault().LocalizedParentNames))
                {
                    List<LocalizedData> parentNames = JsonConvert.DeserializeObject<List<LocalizedData>>(courseList.FirstOrDefault().LocalizedParentNames);
                    if (parentNames.Exists((item) => string.Equals(item.LanguageCode, contentLanguage)))
                    {
                        parentName = parentNames.Find((item) => string.Equals(item.LanguageCode, contentLanguage)).Value;
                    }
                    else
                    {
                        parentName = courseList.FirstOrDefault().ParentName;
                    }
                }
                else
                {
                    parentName = courseList.FirstOrDefault().ParentName;
                }

                CategoryEntity categoryEntity = new CategoryEntity()
                {
                    CategoryId = offerId,
                    CategoryName = parentName,
                    CategoryDescription = courseList.FirstOrDefault().ParentDescription,
                    CategoryImage = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(courseList.FirstOrDefault().ParentLogo)),
                    Courses = courseEntity,
                };

                if (courseEntity.Count > 0)
                {
                    contentEntity.CategoryEntityList.Add(categoryEntity);
                }
            }

            // setting user total certificates count
            contentEntity.certificatesCount = await certificateService.GetAllCertificatesCountAsync(userId);

            return contentEntity;
        }

        /// <inheritdoc />
        public async Task<ContentEntity> ListRegisteredCoursesAsync(int userId, string contentLanguage)
        {
            ContentEntity contentEntity = new ContentEntity
            {
                CategoryEntityList = new List<CategoryEntity>()
            };

            Enum.TryParse(contentLanguage.Replace("-", "_").ToUpper(), true, out ContentLanguage contentLanguageEnum);
            var courseDataObj = this.dataAccessFactory.GetCourseInstance();

            // Fetch all registered courses for user (admin, self and group enrolled).            
            var registeredCoursesList = await courseDataObj.ListRegisteredCoursesForUserAsync(userId, (int)contentLanguageEnum);
            registeredCoursesList = this.FilterUniqueCoursesByMaximumPriority(registeredCoursesList);
            
            // filter basis parent course Id and content language sent in request
            registeredCoursesList = this.FilterCoursesByContentLanguage(registeredCoursesList, contentLanguageEnum);

            // filter lower priority courses if higher priority courses are incomplete
            // note: this is only when a particular app setting is enabled. Check
            // ConfigHelper.cs for more details.
            if (this.configHelper.GetLowerPriorityCourseViewBlockedForLearner())
            {
                registeredCoursesList = this.FilterLowerPriortyCourses(registeredCoursesList, CoursePriority.Required);
            }

            // fetch all registered learning paths with priority and admin enrolled course Ids list
            var learningPathCoursesList = await courseDataObj.ListLearningPathCoursesForUserAsync(userId);
            contentEntity.LearningPaths = this.ListEnrolledLearningPaths(contentLanguage, learningPathCoursesList, registeredCoursesList);

            var categoryIds = registeredCoursesList.Select(c => c.CategoryId).Distinct().ToList();
            foreach (var categoryId in categoryIds)
            {
                var coursesInCategory = registeredCoursesList
                                            .Where(c => c.CategoryId == categoryId)
                                            .Select(c => new CourseEntity
                                            {
                                                ProductId = c.ParentCourseId,
                                                CourseName = c.CourseName,
                                                CourseDescription = c.CourseDescription,
                                                CourseImage = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(c.CourseIconFileURL)),
                                                CompletionPercentage = c.CompletionPercentage,
                                                CourseItemCount = c.ChildCount,
                                                IsRegistered = true,
                                                IsCertificateEnabled = c.CertificateStatus != 0,
                                                CourseCompletionDate = c.CourseEndDateTime,
                                                Priority = ((CoursePriority)c.Priority).ToString(),
                                                ParentCourseId = c.ParentCourseId,
                                                ContentLanguage = c.ContentLanguage.ToString().Replace("_", "-"),
                                                ImportContentType = c.ImportContentType,
                                                ImportContentURL = courseDataProvider.AddTrackingParameter(c.ImportContentType, c.ImportContentURL)
                                            })
                                            .ToList();

                // formulate the category display name as per selected language                
                var courseInCategory = registeredCoursesList.FirstOrDefault(c => c.CategoryId == categoryId);

                var categoryName = this.GetEntityDataByLanguageCode(courseInCategory.LocalizedCategoryNames, contentLanguage)
                                        ?? courseInCategory.CategoryName;

                // category image and descriptions are no where used
                // in registered courses page. Omitting these in new api version
                var category = new CategoryEntity
                {
                    CategoryId = categoryId,
                    CategoryName = categoryName,
                    CategoryDescription = string.Empty,
                    Courses = coursesInCategory
                };

                contentEntity.CategoryEntityList.Add(category);
            }

            // setting user total certificates count
            contentEntity.certificatesCount = await certificateService.GetAllCertificatesCountAsync(userId);

            // call event tracking after all data has been successfully retrieved
            telemetryClient.TrackEvent($"{ServiceEventType.ListEnrolledCourses}");

            return contentEntity;
        }

        /// <summary>
        /// Get the course URLs
        /// </summary>
        /// <param name="userId">The context user Id</param>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        /// <returns>List of Secure Lesson Entity</returns>
        public async Task<List<SecureLessonEntity>> GetCourseValidLessonUrlsAsync(int userId, int courseId, string requestBaseUrl)
        {
            List<CourseContentItem> courseInfo = new List<CourseContentItem>();
            courseInfo.AddRange(await courseDataProvider.GetCourseLessonsAsync(courseId, true, userId, requestBaseUrl));

            List<SecureLessonEntity> lessons = new List<SecureLessonEntity>();
            foreach (CourseContentItem item in courseInfo)
            {
                lessons.Add(new SecureLessonEntity(((LessonResult)item.Data).Id, ContentDeliveryHelper.GetAbsoluteContentUrl(((LessonResult)item.Data).DownloadUrl)));
            }

            return lessons;
        }

        /// <summary>
        /// Updates the course module status.
        /// </summary>
        /// <param name="modulesList">Input modules statuses</param>
        /// <param name="user">The user.</param>
        /// <param name="currentLanguageCode">Cuttently active language</param>
        /// <returns>Http Response Message.</returns>
        public async Task<CourseModuleResponseList> UpdateCourseModuleStatusAsync(ModulesList modulesList, MlxUser user, string currentLanguageCode)
        {
            CoursesModuleResponseList response = await this.UpdateCourseModuleStatusAsync(modulesList, user.Id);
            foreach (int courseId in response.CourseIds)
            {
                // Passing additional param for sending module completion event.
                Dictionary<string, object> additionalParams = new Dictionary<string, object>
                {
                    { Constants.CourseItemId, response.CourseIdCourseItemIdsDict.GetValueOrDefault(courseId) },
                    { Constants.ModuleType, Constants.LessonItemType }
                };
                await userProgressService.EnsureCompletionAndGetCertificateIfApplicableAsync(user, courseId, currentLanguageCode, true /*log course completion*/, false, additionalParams);
            }

            return response.CourseModuleResponseList;
        }

        /// <summary>
        /// Updates last viewed progress for a lesson. This is to be utilized for intermediate progress updates for a lesson while the user is viewing it.
        /// </summary>
        /// <param name="courseItemId">Course Item ID</param>
        /// <param name="courseModuleProgress">Course Module Progress</param>
        /// <param name="user">The user.</param>
        /// <returns>Http Response Message.</returns>
        public async Task UpdateCourseModuleProgressAsync(int courseItemId, CourseModuleProgress courseModuleProgress, MlxUser user)
        {
            try
            {
                var courseItemDao = dataAccessFactory.GetCourseItemInstance();
                var courseId = courseItemDao.GetCourseIdByCourseItemId(courseItemId);
                ILearnerModuleProgress learnerModuleProgressDAO = dataAccessFactory.GetLearnerModuleProgressInstance();
                await learnerModuleProgressDAO.UpdateVideoLessonProgressDurationForUserAsync(user.Id, courseId, courseItemId, courseModuleProgress.VideoProgressDuration);
            }
            catch (Exception ex)
            {
                throw new HttpException(
                        httpStatus: HttpStatusCode.InternalServerError,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.VideoUpdationFailed,
                        innerException: ex);
            }
        }

        /// <summary>
        /// Gets the content of the course.
        /// </summary>
        /// <param name="user">The context user object.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="contentLanguage">The content language</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        /// <param name="removeCourseName">True, if the course name should be removed, false otherwise</param>
        /// <param name="apiVersion">API Version</param>
        /// <returns>List of content items with sequential learning status</returns>
        public async Task<CourseContent> GetCourseContentAsync(MlxUser user, int courseId, string contentLanguage, string requestBaseUrl, bool removeCourseName = false, int apiVersion = 4)
        {
            string currentLanguageCode = contentLanguage;
            Enum.TryParse(contentLanguage.Replace("-", "_").ToUpper(), true, out ContentLanguage contentLanguageEnum);
            ICourse courseDAO = dataAccessFactory.GetCourseInstance();
            CourseDTO course = await courseDAO.GetAsync(courseId);

            if (contentLanguageEnum != 0 && course.ContentLanguage != (int)contentLanguageEnum)
            {
                CourseDTO childCourse = courseDAO.GetChildCourseByLanguage(courseId, (int)contentLanguageEnum);
                if (childCourse != null)
                {
                    courseId = childCourse.CourseID;

                    // This is to fetch course data of appropriate course (child course or parent course).
                    course = childCourse;
                }
            }

            AppInsightsTelemetryHelper.TrackGetCourseContentEvent(courseId);

            List<CourseContentItem> courseInfo = new List<CourseContentItem>();
            Task<List<CourseContentItem>> getCourseQuizzesTask = courseDataProvider.GetCourseQuizzesAsync(true, user.Id, courseId);

            // TODO remove the certificate generation
            Task<LearnerCourseCertificate> learnerCourseCertificateTask = userProgressService.EnsureCompletionAndGetCertificateIfApplicableAsync(user, courseId, currentLanguageCode, false /*log course completion*/);
            List<CourseContentItem> lessonItems = await courseDataProvider.GetCourseLessonsAsync(courseId, true, user.Id, requestBaseUrl);
            List<CourseContentItem> quizItems = await getCourseQuizzesTask;

            if (apiVersion == 2)
            {
                quizItems = this.FilterMultipleChoiceQuestions(quizItems);
            }

            if (apiVersion != 4)
            {
                lessonItems.ForEach(l =>
                {
                    LessonResult lessonData = (LessonResult)l.Data;
                    lessonData.FileType = CamelCaseFileTypes.Contains(lessonData.LessonType) ? lessonData.LessonType : lessonData.LessonType.ToLower();
                    lessonData.LessonType = null;
                    lessonData.FileExtension = null;
                    lessonData.HierarchialLessonItems = null;
                    lessonData.AuxPdfUrl = string.Empty;
                    lessonData.AuxPptUrl = string.Empty;
                    lessonData.AuxVideoUrl = string.Empty;
                    lessonData.AuxWordUrl = string.Empty;
                    lessonData.AuxZipUrl = string.Empty;
                });
            }

            courseInfo.AddRange(lessonItems);
            quizItems.ForEach(q =>
                {
                    if (((Quiz)q.Data).QuizData != null && ((Quiz)q.Data).QuizData.QuizType == QuizType.Exam.ToString())
                    {
                        Quiz examData = q.Data as Quiz;
                        if (examData != null && examData.Questions != null)
                        {
                            examData.Questions.ForEach(x =>
                            {
                                if (examData.QuizData.IsAnswerCorrectnessHidden)
                                {
                                    x.Answer = null;
                                    x.IsCorrect = null;
                                }

                                //// Shuffle answer options only if the question type is shufflable - single correct and multi correct type of questions.
                                //// Shuffle answer options holds NO relevance for Fill Blank and True False type questions.
                                if (apiVersion > 2 && IsQuestionShufflable(x.QuestionTypeId))
                                {
                                    List<OptionsDetails> answerOptions = JObject.Parse(x.AnswerOptions)[Constants.AnswerOptions].Select((x, index) => new OptionsDetails { OptionId = index + 1, OptionName = x.ToString() }).ToList();
                                    string[] answerExplanations = !string.IsNullOrEmpty(x.UserAnswerExplanation) ? JObject.Parse(x.UserAnswerExplanation)[Constants.AnswerExplanations].Select(x => x.ToString()).ToArray() : null;
                                    List<int> correctAnswers = !string.IsNullOrEmpty(x.Answer) ? JObject.Parse(x.Answer)[Constants.CorrectAnswers].Select(x => Convert.ToInt32(x)).ToList() : null;

                                    if (x.IsShuffleAnswers)
                                    {
                                        List<OptionsDetails> shuffledOptions = ShuffleOptions(answerOptions, answerExplanations, ref correctAnswers);
                                    }

                                    var answerOptionObject = new { answerOptions = answerOptions };
                                    var answerExplanationObject = new { answerExplanations = answerExplanations };
                                    var correctAnswersObject = new { correctAnswers = correctAnswers };
                                    x.AnswerOptions = JsonConvert.SerializeObject(answerOptionObject);
                                    x.UserAnswerExplanation = JsonConvert.SerializeObject(answerExplanationObject);
                                    x.Answer = correctAnswers != null ? JsonConvert.SerializeObject(correctAnswersObject) : null;
                                }
                            });

                            q.Data = examData;
                            if (examData.QuizData != null && examData.QuizData.IsShuffleQuestions)
                            {
                                examData.Questions = Utils.ShuffleList<QuestionResult>(examData.Questions);
                                q.Data = examData;
                            }
                        }
                    }
                    else
                    {
                        Quiz quizData = q.Data as Quiz;
                        if (apiVersion > 2 && quizData != null && quizData.Questions != null)
                        {
                            quizData.Questions.Where(x => IsQuestionShufflable(x.QuestionTypeId)).ToList().ForEach(x =>
                            {
                                List<OptionsDetails> answerOptions = JObject.Parse(x.AnswerOptions)[Constants.AnswerOptions].Select((x, index) => new OptionsDetails { OptionId = index + 1, OptionName = x.ToString() }).ToList();
                                var answerOptionObject = new { answerOptions = answerOptions };
                                x.AnswerOptions = JsonConvert.SerializeObject(answerOptionObject);
                            });
                        }
                    }
                });

            courseInfo.AddRange(quizItems);
            courseInfo = courseInfo.OrderBy(x => x.DisplayOrder).ToList();

            LearnerCourseCertificate learnerCourseCertificate = await learnerCourseCertificateTask;
            CourseContentItem certificate = new CourseContentItem()
            {
                ItemType = Constants.CertificateItemType,
                IsPublished = true,
                Data = new Certificate
                {
                    Availability = ((CertificateStatus)learnerCourseCertificate.CourseCertificateStatus).ToString(),
                    URL = learnerCourseCertificate.CertificateUrl
                }
            };

            List<CourseContentItem> listCertificate = new List<CourseContentItem>();
            listCertificate.Add(certificate);
            courseInfo.AddRange(listCertificate);
            bool learningFlowType = course?.LearningFlowType > 0;

            string feedbackFormURL = this.GetFeedbackForm(user, course?.FeedbackFormURL, course.CourseName);
            CourseContent courseContent = new CourseContent()
            {
                CourseItems = courseInfo,
                LearningFlowType = learningFlowType,
                FeedbackFormUrl = feedbackFormURL,
                CourseDescription = course.Description
            };

            if (apiVersion == 4)
            {
                courseContent.ContentLanguage = ((ContentLanguage)course.ContentLanguage).ToString().Replace("_", "-");
                courseContent.CourseImage = course.CourseIconFileURL;
                courseContent.IsCertificateEnabled = course.CertificateStatus == 1;
            }

            if (!removeCourseName)
            {
                courseContent.CourseName = course.CourseName;
            }

            // emit course start event
            SendCourseStartEvent(user.Id, course.ParentCourseId, learnerCourseCertificate, user);

            return courseContent;
        }

        /// <summary>
        /// Get the course meta data
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <returns>Returns the LearnerCourseModel</returns>
        public CourseOutlineModel GetCourseMetaData(int courseId)
        {
            ICourse course = dataAccessFactory.GetCourseInstance();
            CourseOutlineModel courseModel = null;
            CourseDTO courseObj = course.Get(courseId);
            if (courseObj != null)
            {
                courseModel = new CourseOutlineModel
                {
                    CourseName = courseObj.CourseName,
                    CourseDescription = courseObj.Description,
                    ProductId = courseObj.CourseID,
                    CourseImage = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(courseObj.CourseIconFileURL)),
                    //// Here we are getting CourseItems as filled because we have enabled LazyLoadingEnabled property as true
                    //// http://www.entityframeworktutorial.net/lazyloading-in-entity-framework.aspx
                    CourseItems = courseObj.CourseItems.Where(l => l.Lesson.Count > 0)
                    .OrderBy(l => l.DisplayOrder)
                    .Select(l => l.Lesson.First().Title).ToList(),
                    ImportContentType = courseObj.ImportContentType,
                    ImportContentURL = courseObj.ImportContentURL,
                    CourseRegistrationFlow = (CourseRegistrationFlow)courseObj.CourseRegistrationFlow
                };
            }

            return courseModel;
        }

        /// <summary>
        /// List of users with email Address or first name or last name matches the search term for a given course Id.
        /// </summary>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="courseId">Course id.</param>
        /// <returns>List of users</returns>
        public List<Mlx.Models.User> SearchUsers(string searchTerm, int courseId)
        {
            return dataAccessFactory.GetUserInstance().SearchCourseUsers(searchTerm, courseId);
        }

        /// <summary>
        /// Get the category administrators.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="skip">Number of rows to skip.</param>
        /// <param name="pageSize">Required page size.</param>
        /// <param name="roleBitMask">Role bit mask.</param>
        /// <returns>Returns user and admin details</returns>
        public CourseOfferEntity GetCourseAdmins(int courseId, int skip, int pageSize, long roleBitMask)
        {
            CourseOfferEntity courseOfferEntity = dataAccessFactory.GetCourseAdminInstance().GetCoursesForAdmin(courseId, skip, pageSize, roleBitMask);

            if (ConfigHelper.IsProfileFieldsMaskEnabled)
            {
                courseOfferEntity.AdminModel.Users = courseOfferEntity.AdminModel.Users.ToList();
                courseOfferEntity.AdminModel.Admins = courseOfferEntity.AdminModel.Admins.ToList();
                maskingHelper.Mask(courseOfferEntity.AdminModel.Users, typeof(Mlx.Models.User));
                maskingHelper.Mask(courseOfferEntity.AdminModel.Admins, typeof(Mlx.Models.Admin));
            }

            return courseOfferEntity;
        }

        /// <summary>
        /// Marks the course as complete for the provided list of users
        /// </summary>
        /// <param name="courseId">The course identifier</param>
        /// <param name="currentUserId">The user identifier of the caller</param>
        /// <param name="userContacts">The list of user contacts</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        /// <returns>List of error messages if any for failed course user updates</returns>
        public async Task<IEnumerable<string>> CompleteUsersProgressAsync(int courseId, int currentUserId, UserContactsDataHolder userContacts, string requestBaseUrl)
        {
            // TODO - Mayukh, need to move this method to some other class, as QuizServiceInternal has a dependency on CourseServiceInternal
            // So it's not a good design,
            List<string> errorMessages = new List<string>();
            List<CourseContentItem> lessonContentItems = await this.courseDataProvider.GetCourseLessonsAsync(courseId, true, currentUserId, requestBaseUrl);
            List<CourseContentItem> quizContentItems = await this.courseDataProvider.GetCourseQuizzesAsync(true, currentUserId, courseId);
            if (lessonContentItems.Count == 0 && quizContentItems.Count == 0)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorCourseWithoutLessonQuiz);
            }

            List<ModulesList> modulesList = new List<ModulesList>();
            foreach (CourseContentItem lessonContentItem in lessonContentItems)
            {
                modulesList.Add(new ModulesList
                {
                    CourseModules = new List<CourseModule>
                                    {
                                        new CourseModule
                                        {
                                            Id = (lessonContentItem.Data as LessonResult).Id,
                                            Status = CourseModuleStatus.completed,
                                            Metadata = string.Empty
                                        }
                                    }
                });
            }

            Dictionary<int, Dictionary<int, Tuple<string, FillBlankQuestionUserAnswers>>> quizQuestionAnswers = new Dictionary<int, Dictionary<int, Tuple<string, FillBlankQuestionUserAnswers>>>();
            foreach (CourseContentItem quizContentItem in quizContentItems)
            {
                Quiz quiz = quizContentItem.Data as Quiz;
                Dictionary<int, Tuple<string, FillBlankQuestionUserAnswers>> questionAnswers = ParseQuizCorrectAnswersQuestionTypeWise(quiz);

                quizQuestionAnswers.Add(Convert.ToInt32(quiz.QuizData.Id), questionAnswers);
            }

            userContacts.UserContacts = userContacts.UserContacts.Distinct().ToList();
            List<MLXUser> users = dataAccessFactory.GetUserInstance().GetUsersList(userContacts.UserContacts);
            if (users.Count != userContacts.UserContacts.Count)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorInvalidUserContactsList);
            }

            foreach (MLXUser user in users)
            {
                try
                {
                    foreach (ModulesList moduleList in modulesList)
                    {
                        await this.UpdateCourseModuleStatusAsync(moduleList, user.UserID);
                    }

                    foreach (int quizId in quizQuestionAnswers.Keys)
                    {
                        MlxUser userModel = new MlxUser
                        {
                            Id = user.UserID,
                            FirstName = user.FirstName,
                            LastName = user.LastName,
                            EmailAddress = user.EmailAddress,
                            Phone = user.Phone,
                            ProfilePicUrl = user.ProfilePicUrl,
                            IsComplete = user.IsComplete ?? false
                        };
                        await quizService.SubmitAnswersToQuizAsync(userModel, courseId, quizId, quizQuestionAnswers[quizId], 1, -1, false);
                    }
                }
                catch (Exception ex)
                {
                    string errorMessage = string.Format(ErrorResource.ErrorUserCourseCompletion, user.EmailAddress);
                    errorMessages.Add(errorMessage);
                    logger.LogError(
                        new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.ErrorUserCourseCompletion,
                        innerException: ex), 
                        null);
                }
            }

            return errorMessages;
        }

        /// <summary>
        /// Marks the course as complete for user if course is from external content provider, for now it is MS learn
        /// </summary>
        /// <param name="courseId">The course identifier</param>
        /// <param name="user">The user identifier of the caller</param>
        /// <param name="contentLanguage">Content Language</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        public async Task CompleteCourseForUserAsync(int courseId, MlxUser user, string contentLanguage, string requestBaseUrl)
        {
            CourseDTO courseDetails = await this.dataAccessFactory.GetCourseInstance().GetAsync(courseId);
            List<CourseContentItem> lessonContentItems = await this.courseDataProvider.GetCourseLessonsAsync(courseId, true, user.Id, requestBaseUrl);

            if (lessonContentItems?.Any() != true || courseDetails.ImportContentType != (int)ImportContentType.MsLearn)
            {
                throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorInvalidParameterValue, courseId));
            }

            List<ModulesList> modulesList = new List<ModulesList>();
            foreach (CourseContentItem lessonContentItem in lessonContentItems)
            {
                modulesList.Add(new ModulesList
                {
                    CourseModules = new List<CourseModule>
                                    {
                                        new CourseModule
                                        {
                                            Id = (lessonContentItem.Data as LessonResult).Id,
                                            Status = CourseModuleStatus.completed,
                                            Metadata = string.Empty
                                        }
                                    }
                });
            }

            await this.UpdateCourseModuleStatusAsync(modulesList[0], user, contentLanguage);
        }

        /// <summary>
        /// Get groups for the course
        /// </summary>
        /// <param name="courseId">The course identifier</param>
        /// <returns>Groups for the course</returns>
        public Task<List<CourseGroupInfo>> GetCourseGroupsAsync(int courseId)
        {
            return dataAccessFactory.GetCourseInstance().GetCourseGroupsAsync(courseId);
        }

        /// <summary>
        /// Import lessons' progress for a course
        /// </summary>
        /// <param name="courseId">Course Id whose progress has to be imported</param>
        /// <param name="lessonProgress">Input modules statuses</param>
        /// <param name="currentLanguageCode">Currently active language</param>
        /// <returns>Http Response Message.</returns>
        public virtual async Task<CourseModuleResponseList> ImportLessonProgressAsync(int courseId, ImportLessonProgressHolder lessonProgress, string currentLanguageCode)
        {
            MLXUser user = await dataAccessFactory.GetUserInstance().GetUserBasedOnContactAsync(lessonProgress.UserContact);

            // Create module list and mlx user
            ModulesList modulesList = new ModulesList();
            modulesList.CourseModules = new List<CourseModule>();

            foreach (CourseModule lesson in lessonProgress.LessonProgress)
            {
                modulesList.CourseModules.Add(new CourseModule()
                {
                    Id = lesson.Id,
                    Status = lesson.Status,
                    Score = lesson.Score,
                    Metadata = lesson.Metadata
                });
            }

            MlxUser mlxUser = UserMapperHelper.GetUserVmFromEntity(user);

            return await this.UpdateCourseModuleStatusAsync(modulesList, mlxUser, currentLanguageCode);
        }

        /// <inheritdoc/>
        public async Task<string> GetConversationalBotAnswersAsync(StudyBuddyLearnerBotRequest request, int courseId, int userId)
            {
                using (var client = new HttpClient())
                {
                    dynamic requestData = new { Query = request.Query, ChatHistory = request.ChatHistory, CourseId = courseId, UserId = userId};

                    var json = JsonConvert.SerializeObject(requestData);
                    var content = new StringContent(json, Encoding.UTF8, Constants.ApplicationJson);

                    var url = ConfigHelper.OpenAIFunctionAppUrl + "/api/HttpTriggerConversationalBot";

                    var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromMinutes(3));

                    try
                    {
                        var response = await client.PostAsync(url, content, cancellationTokenSource.Token);
                        var responseString = await response.Content.ReadAsStringAsync();
                        return responseString;
                    }
                    catch (TaskCanceledException)
                    {
                        throw new HttpException(
                            httpStatus: HttpStatusCode.RequestTimeout,
                            code: ErrorCode.InternalServerError.ToString(),
                            message: ErrorResource.GetConversationalBotAnswersTimeout);
                    }
                }
            }

    #endregion Public

        /// <summary>
        /// Updates the course module status.
        /// </summary>
        /// <param name="modulesList">Module list.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Course Module Response List.</returns>
        internal async Task<CoursesModuleResponseList> UpdateCourseModuleStatusAsync(ModulesList modulesList, int userId)
        {
            // Currently this api is used only for lessons. If required later it can be modified to support for quiz as well.
            if (modulesList?.CourseModules?.Any() != true)
            {
                throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(ModulesList.CourseModules)));
            }

            if (modulesList.CourseModules.Count() <= 1)
            {
                return await this.SingleUpdateCourseModuleStatusAsync(modulesList.CourseModules, userId);
            }
            else
            {
                try
                {
                    ILearnerModuleProgress learnerModuleProgressDAO = dataAccessFactory.GetLearnerModuleProgressInstance();
                    List<LearnerModuleProgress> listOfUserLessons = learnerModuleProgressDAO.GetListOfUserLessons(userId);
                    return await this.BulkUpdateCourseModuleStatusAsync(listOfUserLessons, modulesList.CourseModules, userId);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, null, ScenarioTags.StatusUpdate));
                    return await this.SingleUpdateCourseModuleStatusAsync(modulesList.CourseModules, userId);
                }
            }
        }

        /// <summary>
        /// Parse question's correct answers type-wise.
        /// </summary>
        /// <returns>Correct answer question pair for each question of the quiz</returns>
        internal Dictionary<int, Tuple<string, FillBlankQuestionUserAnswers>> ParseQuizCorrectAnswersQuestionTypeWise(Quiz quiz)
        {
            Dictionary<int, Tuple<string, FillBlankQuestionUserAnswers>> questionAnswers = new Dictionary<int, Tuple<string, FillBlankQuestionUserAnswers>>();
            foreach (QuestionResult question in quiz.Questions)
            {
                QuizResultItem quizResult = new QuizResultItem
                {
                    QuestionId = question.Id,
                    Answer = question.Answer
                };

                string correctAnswerMultipleChoice = string.Empty;
                FillBlankQuestionCorrectAnswers correctAnswersFillBlank;
                FillBlankQuestionUserAnswers correctUserAnswersFillBlank;
                TrueFalseQuestionCorrectAnswers correctAnswerTrueFalse;
                switch (question.QuestionTypeId)
                {
                    case (int)QuestionType.SingleOptionCorrect:
                    case (int)QuestionType.MultipleOptionsCorrect:

                        Answers answer = JsonConvert.DeserializeObject<Answers>(question.Answer);
                        if (question.QuestionTypeId == (int)QuestionType.SingleOptionCorrect)
                        {
                            correctAnswerMultipleChoice = answer.CorrectAnswers.FirstOrDefault();
                        }
                        else
                        {
                            answer.CorrectAnswers.Sort();
                            correctAnswerMultipleChoice = string.Join(",", answer.CorrectAnswers);
                        }

                        questionAnswers.Add(quizResult.QuestionId, new Tuple<string, FillBlankQuestionUserAnswers>(correctAnswerMultipleChoice, null));
                        break;

                    case (int)QuestionType.FillBlank:

                        correctAnswersFillBlank = JsonConvert.DeserializeObject<FillBlankQuestionCorrectAnswers>(question.Answer);
                        correctUserAnswersFillBlank = new FillBlankQuestionUserAnswers();
                        correctUserAnswersFillBlank.FillBlankUserAnswers = new List<BlankUserAnswer>();
                        foreach (var elem in correctAnswersFillBlank.CorrectAnswers)
                        {
                            BlankUserAnswer blankUserAnswer = new BlankUserAnswer();
                            blankUserAnswer.BlankId = elem.BlankId;
                            blankUserAnswer.Answer = elem.Answers.FirstOrDefault();
                            correctUserAnswersFillBlank.FillBlankUserAnswers.Add(blankUserAnswer);
                        }

                        questionAnswers.Add(quizResult.QuestionId, new Tuple<string, FillBlankQuestionUserAnswers>(null, correctUserAnswersFillBlank));
                        break;

                    case (int)QuestionType.TrueFalse:

                        correctAnswerTrueFalse = JsonConvert.DeserializeObject<TrueFalseQuestionCorrectAnswers>(question.Answer);
                        questionAnswers.Add(quizResult.QuestionId, new Tuple<string, FillBlankQuestionUserAnswers>(correctAnswerTrueFalse.CorrectAnswers, null));
                        break;

                    default:
                        throw new HttpException(
                                httpStatus: HttpStatusCode.BadRequest,
                                code: ErrorCode.InvalidRequest.ToString(),
                                message: ErrorResource.ErrorInvalidQuestionType);
                }
            }

            return questionAnswers;
        }

        /// <summary>
        /// Adds the course users and increase enrollments.
        /// </summary>
        /// <param name="courseUsers">The course users.</param>
        internal void AddCourseUsersAndIncreaseEnrollments(List<CourseUsers> courseUsers)
        {
            ICourseUser courseUserDAO = dataAccessFactory.GetCourseUserInstance();
            courseUsers.ForEach(x =>
            {
                if (courseUserDAO.CheckIfCourseUsersExists(x.UserId, x.CourseId))
                {
                    courseUsers.Remove(x);
                }
            });

            if (courseUsers.Any())
            {
                courseUserDAO.AddCourseUsers(courseUsers);
            }
        }

        /// <summary>
        /// Update Course Module Status in atomic manner
        /// </summary>
        /// <param name="listOfUserLessons">The list of user lessons.</param>
        /// <param name="courseModules">The course modules.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Course Module Response List.</returns>
        internal async Task<CoursesModuleResponseList> BulkUpdateCourseModuleStatusAsync(List<LearnerModuleProgress> listOfUserLessons, List<CourseModule> courseModules, int userId)
        {
            // check this context once-pass or new
            using (var mlxcontext = CommonHelper.GetDatabaseContext())
            {
                CourseModuleResponseList responseList = new CourseModuleResponseList();
                List<int> updatedCourseIds = new List<int>();
                Dictionary<int, int> lastLessonOfCourses = new Dictionary<int, int>();
                Dictionary<int, List<int>> courseIdCourseItemIdsDict = new Dictionary<int, List<int>>();

                List<LearnerModuleProgress> listOfModulesProgress = new List<LearnerModuleProgress>();
                foreach (CourseModule courseModule in courseModules)
                {
                    try
                    {
                        var item = await dataAccessFactory.GetLessonInstance().GetCourseItemFromLessonAsync(courseModule.Id);
                        LearnerModuleProgress module = listOfUserLessons.Where(p => p.CourseItemId == item.CourseItemId).FirstOrDefault();
                        if (module == null)
                        {
                            module = new LearnerModuleProgress
                            {
                                UserId = userId,
                                CourseId = item.CourseId,
                                CourseItemId = item.CourseItemId,
                                Score = courseModule.Score,
                                Metadata = courseModule.Metadata,
                                AddedDate = DateTime.UtcNow,
                                IsComplete = Convert.ToBoolean(courseModule.Status)
                            };
                            if (module.IsComplete == true)
                            {
                                module.CompletedDate = DateTime.UtcNow;
                            }

                            listOfModulesProgress.Add(module);
                            responseList.CourseModuleResponseItemList.Add(new CourseModuleResponse(courseModule.Id, GlobalResource.Success));
                            updatedCourseIds.Add(item.CourseId);
                            if (!courseIdCourseItemIdsDict.ContainsKey(item.CourseId))
                            {
                                courseIdCourseItemIdsDict.Add(item.CourseId, new List<int>());
                            }

                            courseIdCourseItemIdsDict.GetValueOrDefault(item.CourseId).Add(item.CourseItemId);
                        }
                        else
                        {
                            LearnerModuleProgress dbmodule = mlxcontext.LearnerModuleProgress.Where(u => u.CourseItemId == module.CourseItemId && u.UserId == userId).FirstOrDefault();
                            bool isComplete = Convert.ToBoolean(courseModule.Status);

                            if (dbmodule.IsComplete != isComplete)
                            {
                                dbmodule.IsComplete = isComplete;
                                if (isComplete)
                                {
                                    dbmodule.CompletedDate = DateTime.UtcNow;
                                }
                                else
                                {
                                    dbmodule.CompletedDate = null;
                                }

                                updatedCourseIds.Add(item.CourseId);
                                if (!courseIdCourseItemIdsDict.ContainsKey(item.CourseId))
                                {
                                    courseIdCourseItemIdsDict.Add(item.CourseId, new List<int>());
                                }

                                courseIdCourseItemIdsDict.GetValueOrDefault(item.CourseId).Add(item.CourseItemId);
                            }

                            responseList.CourseModuleResponseItemList.Add(new CourseModuleResponse(courseModule.Id, GlobalResource.Success));
                        }

                        lastLessonOfCourses[item.CourseId] = courseModule.Id;
                    }
                    catch (Exception)
                    {
                        // log
                        responseList.CourseModuleResponseItemList.Add(new CourseModuleResponse(courseModule.Id, GlobalResource.Unsuccessful));
                    }
                }

                try
                {
                    mlxcontext.LearnerModuleProgress.AddRange(listOfModulesProgress);
                    await mlxcontext.SaveChangesAsync();

                    if (updatedCourseIds.Count() > 0)
                    {
                        updatedCourseIds = updatedCourseIds.Distinct().ToList();
                        var result = string.Join(",", updatedCourseIds);
                        mlxcontext.spUpdateLearnerCoursesProgress(userId, result);
                        foreach (var lastLessonOfCourse in lastLessonOfCourses)
                        {
                            mlxcontext.LearnerCourseActivity.Where(x => x.UserID == userId && x.CourseID == lastLessonOfCourse.Key).FirstOrDefault().LastLessonID = lastLessonOfCourse.Value;
                        }
                    }

                    await mlxcontext.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    throw new HttpException(
                            httpStatus: HttpStatusCode.InternalServerError,
                            code: ErrorCode.InternalServerError.ToString(),
                            message: ErrorResource.ErrorUpdatingCourseModuleStatus, 
                            innerException: ex);
                }

                CoursesModuleResponseList coursesModuleResponseList = new CoursesModuleResponseList()
                {
                    CourseModuleResponseList = responseList,
                    CourseIds = updatedCourseIds,
                    CourseIdCourseItemIdsDict = courseIdCourseItemIdsDict
                };
                return coursesModuleResponseList;
            }
        }

        /// <summary>
        /// Update Course Module Status in non atomic manner
        /// </summary>
        /// <param name="courseModules">The course modules.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Course Module Response List.</returns>
        internal async Task<CoursesModuleResponseList> SingleUpdateCourseModuleStatusAsync(List<CourseModule> courseModules, int userId)
        {
            CourseModuleResponseList responseList = new CourseModuleResponseList();
            List<int> updatedCourseIds = new List<int>();
            ILearnerModuleProgress learnerModuleProgressDAO = dataAccessFactory.GetLearnerModuleProgressInstance();
            Dictionary<int, List<int>> courseIdCourseItemIdsDict = new Dictionary<int, List<int>>();

            foreach (CourseModule courseModule in courseModules)
            {
                var item = await dataAccessFactory.GetLessonInstance().GetCourseItemFromLessonAsync(courseModule.Id);
                bool isComplete = Convert.ToBoolean(courseModule.Status);

                SqlParameter isLCAUpdatedParam = new SqlParameter("@IsLCAUpdated", SqlDbType.Bit)
                {
                    Direction = ParameterDirection.Output
                };

                await learnerModuleProgressDAO.UpdateLessonCompletionStatusAsync(userId, item.CourseId, item.CourseItemId, isComplete, null, courseModule.Score, courseModule.Metadata, isLCAUpdatedParam);
                updatedCourseIds.Add(item.CourseId);
                if (!courseIdCourseItemIdsDict.ContainsKey(item.CourseId))
                {
                    courseIdCourseItemIdsDict.Add(item.CourseId, new List<int>());
                }

                courseIdCourseItemIdsDict.GetValueOrDefault(item.CourseId).Add(item.CourseItemId);
                responseList.CourseModuleResponseItemList.Add(new CourseModuleResponse(courseModule.Id, GlobalResource.Success));
            }

            if (updatedCourseIds.Count() > 0)
            {
                updatedCourseIds = updatedCourseIds.Distinct().ToList();
            }

            CoursesModuleResponseList coursesModuleResponseList = new CoursesModuleResponseList()
            {
                CourseModuleResponseList = responseList,
                CourseIds = updatedCourseIds,
                CourseIdCourseItemIdsDict = courseIdCourseItemIdsDict
            };
            return coursesModuleResponseList;
        }

        /// <summary>
        /// Filter multiple choice correct type of questions.
        /// </summary>
        /// <returns>The filtered list of quizzes and questions.</returns>
        internal List<CourseContentItem> FilterMultipleChoiceQuestions(List<CourseContentItem> quizItems)
        {
            try
            {
                List<CourseContentItem> filteredQuizzes = new List<CourseContentItem>();

                foreach (var quiz in quizItems)
                {
                    List<QuestionResult> questions = ((Quiz)quiz.Data).Questions;
                    List<QuestionResult> filteredQuestions = new List<QuestionResult>();

                    foreach (var question in questions)
                    {
                        if (question.QuestionTypeId == (int)Mlx.Models.Enums.QuestionType.SingleOptionCorrect)
                        {
                            filteredQuestions.Add(question);
                        }
                    }

                    ((Quiz)quiz.Data).Questions = filteredQuestions;

                    if (filteredQuestions != null || filteredQuestions.Any())
                    {
                        filteredQuizzes.Add(quiz);
                    }
                }

                return filteredQuizzes;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Sends the course start event.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="learnerCourseCertificate">The learner course certificate.</param>
        /// <param name="currentUser">The current user.</param>
        internal void SendCourseStartEvent(int userId, int courseId, LearnerCourseCertificate learnerCourseCertificate, MlxUser currentUser)
        {
            if (configHelper.ShouldSendCourseStartEvent())
            {
                CourseStartEvent courseStartEvent = new CourseStartEvent(currentUser.FirstName, currentUser.LastName, userId, currentUser.EmailAddress, learnerCourseCertificate.CourseName, courseId, DateTime.UtcNow);
                this.eventProcessorClient.SendCourseStartEvent(courseStartEvent);
            }
        }

        /// <summary>
        /// Gets all registered Courses.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="contentLanguage">The content language.</param>
        /// <returns>List Common Model.</returns>
        internal async Task<List<CommonModel>> GetAllRegisteredCoursesAsync(int userId, int contentLanguage)
        {
            List<spGetRegisteredCourses_Result> courses = await dataAccessFactory.GetCourseInstance().GetRegisteredCoursesForUserAsync(userId, contentLanguage);
            return courses.Select(c => new CommonModel()
            {
                Id = c.CourseID,
                ParentId = c.OfferID,
                ParentName = c.OfferName,
                LocalizedParentNames = c.LocalizedOfferNames,
                ParentDefaultLanguageCode = c.DefaultLanguageCode,
                ParentDescription = c.OfferDesc,
                ParentLogo = c.Logo,
                Name = c.CourseName,
                Description = c.Description,
                Logo = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(c.CourseIconFileURL)),
                CompletionPercentage = c.CompletionPercentage ?? 0,
                IsRegistered = true,
                ChildCount = c.ChildCount ?? 0,
                CourseEndDateTime = c.CourseEndDateTime,
                CertificateStatus = Convert.ToInt32(c.CertificateStatus),
                ContentLanguage = ((ContentLanguage)c.ContentLanguage).ToString().Replace("_", "-"),
                ParentCourseId = c.ParentCourseId,
                EnrollmentType = c.CourseRegistrationFlow,
                ImportContentType = (ImportContentType)c.ImportContentType,
                ImportContentURL = c.ImportContentURL
            }).ToList();
        }

        /// <summary>
        /// Gets all registered learning paths.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="myCourseList">List of registered courses.</param>
        /// <param name="currentLanguageCode">Cuttently active language</param>
        /// <returns>List of learning paths.</returns>
        internal async Task<List<LearningPathResponseEntity>> GetRegisteredLearningPathsAsync(int userId, List<CommonModel> myCourseList, string currentLanguageCode)
        {
            List<LearningPathCourseWrapper> learningPathCourses = await this.dataAccessFactory.GetCourseInstance().GetRegisteredLearningPathCoursesForUserAsync(userId);
            Dictionary<int, CommonModel> courseInfoDictionary = myCourseList.GroupBy(course => course.Id)
                                                                             .ToDictionary(group => group.Key, group => group.ToList()[0]);
            learningPathCourses = learningPathCourses.Where(lpc => courseInfoDictionary.ContainsKey(lpc.CourseId)).ToList();
            List<LearningPathResponseEntity> learningPaths = new List<LearningPathResponseEntity>();

            // Create a Dictionary Of Course Objects for faster access
            Dictionary<int, int> learningPathPositionMap = new Dictionary<int, int>();
            Dictionary<int, (int, int)> learningpathCompletionMap = new Dictionary<int, (int, int)>();

            // Create the List of Learning paths from the list of courses assigned
            learningPathCourses.ForEach(lpc =>
            {
                LearningPathResponseEntity learningPath;
                (int, int) learningPathCompletionInfo;
                if (learningPathPositionMap.ContainsKey(lpc.LearningPathId))
                {
                    learningPathPositionMap.TryGetValue(lpc.LearningPathId, out int learningPathIndex);
                    learningPath = learningPaths[learningPathIndex];
                    learningpathCompletionMap.TryGetValue(lpc.LearningPathId, out learningPathCompletionInfo);
                }
                else
                {
                    string name = null;
                    string description = null;
                    if (!string.IsNullOrWhiteSpace(lpc.LearningPathLocalizedNames))
                    {
                        List<LocalizedData> localizedNames = JsonConvert.DeserializeObject<List<LocalizedData>>(lpc.LearningPathLocalizedNames);
                        if (localizedNames.Exists((item) => string.Equals(item.LanguageCode, currentLanguageCode)))
                        {
                            name = localizedNames.Find((item) => string.Equals(item.LanguageCode, currentLanguageCode))?.Value;
                        }

                        if (name == null)
                        {
                            name = lpc.LearningPathName;
                        }
                    }
                    else
                    {
                        name = lpc.LearningPathName;
                    }

                    if (!string.IsNullOrWhiteSpace(lpc.LearningPathLocalizedDescriptions))
                    {
                        List<LocalizedData> localizedDescriptions = JsonConvert.DeserializeObject<List<LocalizedData>>(lpc.LearningPathLocalizedDescriptions);

                        if (localizedDescriptions.Exists((item) => string.Equals(item.LanguageCode, currentLanguageCode)))
                        {
                            description = localizedDescriptions.Find((item) => string.Equals(item.LanguageCode, currentLanguageCode))?.Value;
                        }

                        if (description == null)
                        {
                            description = lpc.LearningPathDescription;
                        }
                    }
                    else
                    {
                        description = lpc.LearningPathDescription;
                    }

                    learningPath = new LearningPathResponseEntity
                    {
                        Id = lpc.LearningPathId,
                        Name = name,
                        Description = description,
                        Logo = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(lpc.LearningPathLogo)),
                        IsOrderRestrictionEnabled = lpc.IsOrderRestrictionEnabled,
                        Priority = CoursePriority.Default.ToString(),
                        AdminEnrolledCourseIds = new List<int>(),
                        CertificateStatus = lpc.CertificateStatus,
                        CertificateUrl = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(lpc.CertificateUrl))
                    };
                    learningPaths.Add(learningPath);
                    learningPathPositionMap.Add(lpc.LearningPathId, learningPaths.Count - 1);
                    learningPathCompletionInfo = (0, 0);
                }

                // Set Learning path's priority as maximum of it's course's priority
                courseInfoDictionary.TryGetValue(lpc.CourseId, out CommonModel courseInfo);
                Enum.TryParse(learningPath.Priority, out CoursePriority currentPriority);
                learningPath.Priority = ((CoursePriority)Math.Max((int)currentPriority, (int)courseInfo.Priority)).ToString();

                // Set the Completion percentage of a learning path based on it's course's completions
                int courseCompletions = learningPathCompletionInfo.Item1 + (courseInfo.CompletionPercentage == Constants.Hundred ? 1 : 0);
                int courseEnrollments = learningPathCompletionInfo.Item2 + 1;
                learningPath.CompletionPercentage = (courseCompletions * Constants.Hundred) / courseEnrollments;
                learningpathCompletionMap[lpc.LearningPathId] = (courseCompletions, courseEnrollments);

                // Add current course identifier to the list if the course is Admin managed.
                if (courseInfo.EnrollmentType == (int)CourseRegistrationFlow.AdminManaged)
                {
                    learningPath.AdminEnrolledCourseIds.Add(lpc.CourseId);
                }
            });

            return learningPaths;
        }

        /// <summary>
        /// Get the prefilled feedback form for the course.
        /// </summary>
        /// <param name="user">The user object.</param>
        /// <param name="feedbackFormUrl">Feedback form for the course.</param>
        /// <param name="courseName">Course name.</param>
        /// <returns>Prefilled feedback form.</returns>
        internal string GetFeedbackForm(MlxUser user, string feedbackFormUrl, string courseName)
        {
            if (!string.IsNullOrWhiteSpace(feedbackFormUrl))
            {
                feedbackFormUrl = feedbackFormUrl.Replace(Constants.PrefillFirstNameKey, user.FirstName);
                feedbackFormUrl = feedbackFormUrl.Replace(Constants.PrefillLastNameKey, user.LastName);

                if (!string.IsNullOrWhiteSpace(user.EmailAddress))
                {
                    feedbackFormUrl = feedbackFormUrl.Replace(Constants.PrefillContactKey, user.EmailAddress);
                }
                else
                {
                    feedbackFormUrl = feedbackFormUrl.Replace(Constants.PrefillContactKey, user.Phone);
                }

                feedbackFormUrl = feedbackFormUrl.Replace(Constants.PrefillCourseNameKey, courseName);
            }

            return feedbackFormUrl;
        }

        /// <summary>
        /// Shuffles the list with high degree of randomeness using Fisher Yate Algorithm.
        /// </summary>        
        /// <param name="options">Options to be shuffled</param>
        /// <param name="explanations">Corresponding explanations</param>
        /// <param name="correctAnswers">Correct Answer Options</param>
        internal List<OptionsDetails> ShuffleOptions(List<OptionsDetails> options, string[] explanations, ref List<int> correctAnswers)
        {
            Random rnd = Utils.ConcurrentRandom;
            for (int i = options.Count - 1; i > 0; i--)
            {
                int index = rnd.Next(i + 1);
                OptionsDetails option = options[index];
                options[index] = options[i];
                options[i] = option;

                if (explanations != null)
                {
                    string explanation = explanations[index];
                    explanations[index] = explanations[i];
                    explanations[i] = explanation;
                }
            }

            correctAnswers = correctAnswers != null ? correctAnswers.Select(c =>
            {
                c = options.FindIndex(x => x.OptionId == c);
                return c + 1;
            }).ToList() : null;

            return options;
        }

        #region internal methods for list registered courses for user

        /// <summary>
        /// Filter course list basis content language
        /// </summary>
        /// <param name="registeredCourses">List of registered courses after removing duplicate entries and selecting one with highest priority</param>
        /// <param name="contentLanguage">The content language (parsed from the accept-language header)</param>
        internal List<RegisteredCourse> FilterCoursesByContentLanguage(
            List<RegisteredCourse> registeredCourses,
            ContentLanguage contentLanguage)
        {
            if (registeredCourses == null || !registeredCourses.Any())
            {
                return registeredCourses;
            }

            var filteredRegisteredCourses = new List<RegisteredCourse>();

            foreach (var registeredCourse in registeredCourses)
            {
                if (registeredCourse.CourseId == registeredCourse.ParentCourseId)
                {
                    // if corresponding child course does not exist, add parent course to the list
                    var childCourseForCurrentParentCourse = registeredCourses
                                                                .FirstOrDefault(c => c.ParentCourseId == registeredCourse.CourseId && c.ContentLanguage == contentLanguage);

                    if (childCourseForCurrentParentCourse != null)
                    {
                        filteredRegisteredCourses.Add(childCourseForCurrentParentCourse);
                    }
                    else
                    {
                        // since child course for current content language does not exist, add the parent course itself
                        filteredRegisteredCourses.Add(registeredCourse);
                    }
                }
            }

            return filteredRegisteredCourses;
        }

        /// <summary>
        /// Filters the registered courses list to contain only the specified priority (hard coded to Required for now)
        /// if any courses of mentioned priorities are incomplete
        /// </summary>
        /// <param name="registeredCoursesFilteredByContentLanguage">The list of registered courses post filtering by content language</param>
        /// <param name="higherCoursePriority">The course priority level below which courses need to be filtered</param>
        /// <returns>List of filtered registered courses</returns>
        internal List<RegisteredCourse> FilterLowerPriortyCourses(
            List<RegisteredCourse> registeredCoursesFilteredByContentLanguage,
            CoursePriority higherCoursePriority)
        {
            if (registeredCoursesFilteredByContentLanguage == null || !registeredCoursesFilteredByContentLanguage.Any())
            {
                return registeredCoursesFilteredByContentLanguage;
            }

            if (registeredCoursesFilteredByContentLanguage.Any(c => c.Priority == (int)higherCoursePriority && c.CompletionPercentage != 100.0))
            {
                return registeredCoursesFilteredByContentLanguage.Where(c => c.Priority == (int)higherCoursePriority).ToList();
            }

            return registeredCoursesFilteredByContentLanguage;
        }

        /// <summary>
        /// Sanitizes the registered courses list by eliminating duplicate
        /// course results with different priorities by selecting the course
        /// with highest priority.
        /// The list from data layer may contain duplicate courses as the user might self enroll for the course
        /// and still get group enrolled for the same course.
        ///      1. Group enrolled courses can have any (0-3) priority
        ///      2. Self/admin enrolled courses will always have default (0) priority
        /// </summary>
        /// <param name="registeredCourses">List of registered courses fetched from data layer.</param>
        /// <returns>Filtered registered courses list</returns>
        internal List<RegisteredCourse> FilterUniqueCoursesByMaximumPriority(
            List<RegisteredCourse> registeredCourses)
        {
            if (registeredCourses == null || !registeredCourses.Any())
            {
                return registeredCourses;
            }

            // find the entity with maximum priority in every group bucket
            return registeredCourses.GroupBy(c => c.CourseId)
                                          .Select(g => 
                                            g.Aggregate((agg, next) => 
                                                next.Priority > agg.Priority ? next : agg))
                                          .ToList();
        }

        /// <summary>
        /// Gets the list of enrolled learning paths.
        /// This list is calculated basis the learning path courses
        /// that the user has been enrolled into
        /// </summary>
        /// <param name="currentLanguageCode">The content language as specified in the header</param>
        /// <param name="learningPathCourses">The courses that user is enrolled via learning paths (along with learning path data)</param>
        /// <param name="registeredCourses">The filtered registered courses list</param>
        internal List<LearningPathResponseEntity> ListEnrolledLearningPaths(
            string currentLanguageCode,
            List<LearningPathCourseWrapper> learningPathCourses,
            List<RegisteredCourse> registeredCourses)
        {
            // create registered courses dictionary for faster lookup
            var registeredCoursesLookup = registeredCourses.ToDictionary(c => c.ParentCourseId, c => c);

            // group the learning path course Ids per the learning path identifier
            // this gives all the enrolled learning paths for user with the value being the list
            // of courses that are part of the learning path
            var learningPaths = learningPathCourses.GroupBy(lpc => lpc.LearningPathId)
                                                   .ToDictionary(group => group.Key, group => group.Select(lpc => lpc.CourseId).ToList());

            var enrolledLearningPaths = new List<LearningPathResponseEntity>();

            foreach (var learningPath in learningPaths)
            {
                int maxPriorityForLearningPath = default;
                int learningPathCoursesCompleted = default;
                var adminEnrolledCoursesInLearningPath = new List<int>();

                foreach (var lpCourseId in learningPath.Value)
                {
                    // check for max of previous priorty and current lp course's priority
                    maxPriorityForLearningPath = Math.Max(maxPriorityForLearningPath, registeredCoursesLookup[lpCourseId].Priority);

                    // add to lp courses completed if course's completion percentage is 100%
                    // learning path completion is calculated basis the percentage of 100% completed courses
                    learningPathCoursesCompleted += registeredCoursesLookup[lpCourseId].CompletionPercentage == 100.0 ? 1 : 0;

                    // add to list of admin-enroll only courses that are part of the learning path
                    if (registeredCoursesLookup[lpCourseId].CourseRegistrationFlow == (int)CourseRegistrationFlow.AdminManaged)
                    {
                        adminEnrolledCoursesInLearningPath.Add(lpCourseId);
                    }
                }

                // get localized learning path name and description
                var courseInLearningPath = learningPathCourses.FirstOrDefault(lpc => lpc.LearningPathId == learningPath.Key);
                var learningPathName = this.GetEntityDataByLanguageCode(courseInLearningPath.LearningPathLocalizedNames, currentLanguageCode)
                                                    ?? courseInLearningPath.LearningPathName;

                var learningPathDescription = this.GetEntityDataByLanguageCode(courseInLearningPath.LearningPathLocalizedDescriptions, currentLanguageCode)
                                                    ?? courseInLearningPath.LearningPathDescription;

                // add learning path to the response list
                enrolledLearningPaths.Add(new LearningPathResponseEntity
                {
                    Id = learningPath.Key,
                    Name = learningPathName,
                    Description = learningPathDescription,
                    IsOrderRestrictionEnabled = courseInLearningPath.IsOrderRestrictionEnabled,
                    CertificateStatus = courseInLearningPath.CertificateStatus,
                    AdminEnrolledCourseIds = adminEnrolledCoursesInLearningPath,
                    CompletionPercentage = (learningPathCoursesCompleted * 100.0) / learningPath.Value.Count,
                    Priority = ((CoursePriority)maxPriorityForLearningPath).ToString(),
                    Logo = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(courseInLearningPath.LearningPathLogo)),
                    CertificateUrl = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(courseInLearningPath.CertificateUrl))
                });
            }

            return enrolledLearningPaths;
        }

        #endregion

        #region Private

        /// <summary>
        /// Checks the valid course and user access.
        /// </summary>
        /// <param name="questionTypeId">The question type identifier.</param>
        /// <returns>True, if shuffle is supported in question, false otherwise.</returns>
        [ExcludeFromCodeCoverage]
        private bool IsQuestionShufflable(int questionTypeId)
        {
            return questionTypeId == (int)QuestionType.SingleOptionCorrect || questionTypeId == (int)QuestionType.MultipleOptionsCorrect;
        }

        /// <summary>
        /// Gets the entity information basis the language header sent in request
        /// </summary>
        /// <param name="localizedData">The localized data in JSON string format</param>
        /// <param name="currentLanguageCode">The language code as sent in request header</param>
        /// <returns>The data in specific language code if specified, null otherwise</returns>
        private string GetEntityDataByLanguageCode(
            string localizedData,
            string currentLanguageCode)
        {
            if (string.IsNullOrWhiteSpace(localizedData))
            {
                return default;
            }

            try
            {
                var localizedDataObj = JsonConvert.DeserializeObject<List<LocalizedData>>(localizedData);
                if (!localizedDataObj.Exists(item => item.LanguageCode == currentLanguageCode))
                {
                    return default;
                }

                return localizedDataObj.Find(item => item.LanguageCode == currentLanguageCode)?.Value ?? default;
            }
            catch (JsonSerializationException ex)
            {
                logger.LogError(ex, "Deserialization failed: please check the JSON schema for localization data.");
                return default;
            }
        }

        #endregion Private
    }
}
