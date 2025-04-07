// ***********************************************************************************
// <copyright file="EditCourseServiceInternalTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
//
namespace MlxLearningWebSite.Tests.SAL
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Net;
    using System.Net.Http;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using Azure.Storage.Blobs;
    using LocResources;

    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.StaticFiles;
    using Microsoft.Azure.Search;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Contracts;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.DAL.Storage;
    using Microsoft.Learning.Mlx.MCTMediaServices.Implementations;
    using Microsoft.Learning.Mlx.MCTMediaServices.Interfaces;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Helpers.Entities;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.BulkContent;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using Microsoft.Learning.Mlx.SAL.NotificationLayer.Implementation;
    using Microsoft.Learning.Mlx.StAL;

    using Moq;
    using Quartz;
    using Xunit;

    using DALEntities = Microsoft.Learning.Mlx.DataAccess.Entities;
    using Lesson = Microsoft.Learning.Mlx.Models.Lesson;

    /// <summary>
    /// Edit Course service Internal Test Class.
    /// </summary>
    public class EditCourseServiceInternalTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly Mock<CloudStorageHelper> mockCloudStorageHelper;

        private readonly Mock<BlobOperation> mockBlobOperation;

        private readonly Mock<NotificationHelper> mockNotificationHelper;

        private readonly Mock<CourseDataProvider> mockCourseDataProvider;

        private readonly Mock<ContentExchangeHelper> mockContentExchangeHelper;

        private readonly Mock<BackgroundJobsHelper> mockBackgroundJobsHelper;

        private readonly Mock<FileHelper> mockFileHelper;

        private readonly Mock<IHttpClientFactory> mockHttpClientFactory;

        private readonly Mock<AsyncOperationOrchestrator> mockAsyncOrchestrator;

        private readonly Mock<QueueServiceProvider> mockQueueServiceProvider;

        private readonly Mock<ConfigHelper> mockConfigHelper;

        private readonly Mock<ILesson> mockILesson;

        private readonly Mock<ICourseItem> mockICourseItem;

        private readonly EditCourseServiceInternal editCourseServiceInternal;
        private readonly Mock<CourseCompletionUpdateAsyncProcessor> mockUpdateCourseCompletionAsyncProcessor;
        private readonly Mock<OfflineContentSyncJsonHelper> mockOfflineContentSyncJsonHelper;
        private readonly Mock<CourseUpdateAsyncProcessor> mockCourseUpdateAsyncProcessor;
        private readonly Mock<CourseDeletionAsyncProcessor> mockCourseDeletionAsyncProcessor;
        private readonly Mock<CognitiveSearchHelper> mockCognitiveSearchHelper;

        public EditCourseServiceInternalTests()
        {
            var mockLogger = new Mock<ILogger<EditCourseServiceInternal>>();

            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockHttpClientFactory = new Mock<IHttpClientFactory>();

            mockCloudStorageHelper = TestMockFactory.GetMockCloudStorageHelper();
            mockBlobOperation = new Mock<BlobOperation>(new Mock<ILogger<BlobOperation>>().Object, mockCloudStorageHelper.Object);
            mockConfigHelper = new Mock<ConfigHelper>();

            mockQueueServiceProvider = new Mock<QueueServiceProvider>(mockCloudStorageHelper.Object);

            mockAsyncOrchestrator = TestMockFactory.GetMockAsyncOrchestrator(mockDataAccessFactory, mockQueueServiceProvider, mockConfigHelper);

            var mockManageUser = new Mock<IManageUserService>();
            var mockUserAdditionAsyncProcessor = new Mock<UserAdditionAsyncProcessor>(new Mock<ILogger<UserAdditionAsyncProcessor>>().Object, mockDataAccessFactory.Object);
            var mockSmartGroupOperationHelper = new Mock<SmartGroupOperationHelper>(new Mock<ILogger<SmartGroupOperationHelper>>().Object, mockDataAccessFactory.Object);
            var mockSmartGroupUserUpdationAsyncProcessor = new Mock<SmartGroupUserUpdationAsyncProcessor>(new Mock<ILogger<SmartGroupUserUpdationAsyncProcessor>>().Object, mockDataAccessFactory.Object, mockSmartGroupOperationHelper.Object);
            var mockUserDataImportHelper = new Mock<UserDataImportHelper>(new Mock<ILogger<UserDataImportHelper>>().Object, mockDataAccessFactory.Object, mockAsyncOrchestrator.Object, mockUserAdditionAsyncProcessor.Object, mockSmartGroupUserUpdationAsyncProcessor.Object, mockManageUser.Object);

            mockILesson = new Mock<ILesson>();
            mockICourseItem = new Mock<ICourseItem>();

            Mock<NotificationProcessorFactory> mockNotificationProcessorFactory = new Mock<NotificationProcessorFactory>(new Mock<ILogger<NotificationProcessorFactory>>().Object, mockDataAccessFactory.Object, mockConfigHelper.Object);
            mockNotificationHelper = new Mock<NotificationHelper>(mockDataAccessFactory.Object, mockNotificationProcessorFactory.Object, mockConfigHelper.Object);
            var mockCacheBlobSas = new Mock<ICBlobSAS>();
            var mockSecureAccessHelper = new Mock<SecureAccessHelper>(mockCloudStorageHelper.Object, mockCacheBlobSas.Object);
            mockCourseDataProvider = new Mock<CourseDataProvider>(mockSecureAccessHelper.Object, mockDataAccessFactory.Object, mockCloudStorageHelper.Object);
            var mockScheduler = new Mock<ISchedulerFactory>();            
            mockBackgroundJobsHelper = new Mock<BackgroundJobsHelper>(mockScheduler.Object);
            mockBlobOperation = new Mock<BlobOperation>(new Mock<ILogger<BlobOperation>>().Object, mockCloudStorageHelper.Object);
            mockFileHelper = new Mock<FileHelper>(mockDataAccessFactory.Object);

            var mockBlobStore = new Mock<BlobStore>(mockCloudStorageHelper.Object);
            var mockCommonImageHelper = new Mock<CommonImageHelper>(new Mock<ILogger<CommonImageHelper>>().Object, mockDataAccessFactory.Object, mockCloudStorageHelper.Object, mockBlobStore.Object);
            var mockFileExtensionContentTypeProvider = new Mock<FileExtensionContentTypeProvider>();
            var mockScormHelper = new Mock<ScormHelper>();
            mockSecureAccessHelper = new Mock<SecureAccessHelper>(mockCloudStorageHelper.Object, mockCacheBlobSas.Object);

            mockContentExchangeHelper = new Mock<ContentExchangeHelper>(mockBlobStore.Object, mockCommonImageHelper.Object, mockFileExtensionContentTypeProvider.Object, mockScormHelper.Object, mockCloudStorageHelper.Object);
            mockUpdateCourseCompletionAsyncProcessor = new Mock<CourseCompletionUpdateAsyncProcessor>(new Mock<ILogger<CourseCompletionUpdateAsyncProcessor>>().Object, mockDataAccessFactory.Object);
            mockOfflineContentSyncJsonHelper = new Mock<OfflineContentSyncJsonHelper>(mockDataAccessFactory.Object, mockCourseDataProvider.Object, mockCloudStorageHelper.Object, mockSecureAccessHelper.Object);
            mockCourseUpdateAsyncProcessor = new Mock<CourseUpdateAsyncProcessor>(new Mock<ILogger<CourseUpdateAsyncProcessor>>().Object, mockDataAccessFactory.Object, mockOfflineContentSyncJsonHelper.Object);
            mockCourseDeletionAsyncProcessor = new Mock<CourseDeletionAsyncProcessor>(new Mock<ILogger<CourseDeletionAsyncProcessor>>().Object, mockDataAccessFactory.Object);

            var searchClient = new SearchServiceClient(TestConstants.TestSearchServiceName, new SearchCredentials(TestConstants.TestSearchAdminApiKey));
            mockCognitiveSearchHelper = new Mock<CognitiveSearchHelper>(searchClient, new Mock<ILogger<CognitiveSearchHelper>>().Object);
            var mockIndexSummarizableDocsAsyncProcessor = new Mock<IndexDocFilesAsyncProcessor>(new Mock<ILogger<IndexDocFilesAsyncProcessor>>().Object, mockCognitiveSearchHelper.Object);

            var mockVideoIndexerHelper = new Mock<VideoIndexerAPIsHelper>(new Mock<ILogger<VideoIndexerAPIsHelper>>().Object, mockHttpClientFactory.Object);
            var mockOpenAiAPIsHelper = new Mock<OpenAiAPIsHelper>(new Mock<ILogger<OpenAiAPIsHelper>>().Object);
            var mockBlobServiceClient = new Mock<BlobServiceClient>();
            var mockBlobContainerClient = new Mock<BlobContainerClient>();
            mockBlobServiceClient.Setup(mockBlobServiceClient => mockBlobServiceClient.GetBlobContainerClient(It.IsAny<string>())).Returns(mockBlobContainerClient.Object);
            
            var mockPdfHelper = new Mock<IPDFHelper>();
            var mockAsyncOperationOrchestrator = new Mock<AsyncOperationOrchestrator>(mockQueueServiceProvider.Object, mockConfigHelper.Object, mockDataAccessFactory.Object);

            var mockEditCourseHelper = new Mock<EditCourseHelper>(
                mockDataAccessFactory.Object, 
                mockUserDataImportHelper.Object, 
                mockNotificationHelper.Object);

            var mockIndexMediaFileAsyncProcessor = new Mock<IndexMediaFileAsyncProcessor>(
                new Mock<ILogger<IndexMediaFileAsyncProcessor>>().Object, 
                mockDataAccessFactory.Object, 
                mockSecureAccessHelper.Object, 
                mockVideoIndexerHelper.Object,
                mockEditCourseHelper.Object,
                mockCloudStorageHelper.Object);

            var mockSummaryGenerationProcessor = new Mock<SummaryGenerationAsyncProcessor>(
                new Mock<ILogger<SummaryGenerationAsyncProcessor>>().Object,
                mockDataAccessFactory.Object,
                mockSecureAccessHelper.Object,
                mockVideoIndexerHelper.Object,
                mockCognitiveSearchHelper.Object,
                mockOpenAiAPIsHelper.Object,
                mockCloudStorageHelper.Object,
                mockEditCourseHelper.Object);

            var mockAssignCourseToUsersAsyncProcessor = new Mock<AssignCourseToUsersAsyncProcessor>(
                null,
                mockDataAccessFactory.Object,
                mockCloudStorageHelper.Object,
                mockNotificationHelper.Object);

            var mockEncodingService = new Mock<IEncodingService>();


            editCourseServiceInternal = new EditCourseServiceInternal(
                mockLogger.Object,
                mockDataAccessFactory.Object,
                mockCloudStorageHelper.Object,
                mockUserDataImportHelper.Object,
                mockNotificationHelper.Object,
                mockContentExchangeHelper.Object,
                mockCourseDataProvider.Object,
                mockBackgroundJobsHelper.Object,
                mockBlobOperation.Object,
                mockEncodingService.Object,
                mockFileHelper.Object,
                mockAsyncOrchestrator.Object,
                mockUpdateCourseCompletionAsyncProcessor.Object,
                mockCourseUpdateAsyncProcessor.Object,
                mockCourseDeletionAsyncProcessor.Object,
                mockSecureAccessHelper.Object,
                mockAssignCourseToUsersAsyncProcessor.Object,
                mockEditCourseHelper.Object,
                mockIndexSummarizableDocsAsyncProcessor.Object,
                mockPdfHelper.Object,
                mockSummaryGenerationProcessor.Object,
                mockIndexMediaFileAsyncProcessor.Object);
        }

        [Fact]
        public async Task UploadCourseMetadata_Error_AutoEnrolledCourseCantHaveChildCourses()
        {
            int courseId = 1;
            int userId = 1;
            CourseMetadata courseMetadata = new CourseMetadata();
            courseMetadata.ContentLanguage = "en-US";
            courseMetadata.ParentCourseId = 4;
            courseMetadata.RegCode = "Registration code";
            courseMetadata.CourseName = "Microsoft Course";
            courseMetadata.CourseRegistrationFlow = CourseRegistrationFlow.OpenToAll;
            courseMetadata.Authors = "changedCourse.Authors";
            courseMetadata.Skype = "changedCourse.Skype";
            courseMetadata.Lync = "Lync";
            courseMetadata.EndDate = new System.DateTime(1994, 10, 09).ToString();
            courseMetadata.StartDate = new System.DateTime(1994, 10, 09).ToString();
            courseMetadata.CourseDesc = "Course description.";
            courseMetadata.ImgUrl = "https:://CourseIconfile.microsoft.com/";
            courseMetadata.CertificateStatus = CertificateStatus.CertificationQuiz;
            courseMetadata.CertificateTemplateId = 1;
            courseMetadata.LearningFlowType = LearningFlowType.LearningFlowOrderedType;

            Mock<ICourse> mockICourse = new Mock<ICourse>();
            CourseDTO course = new CourseDTO
            {
                CourseID = 1,
                ParentCourseId = 4,
                CourseRegistrationFlow = 2,
                CourseStartDate = new System.DateTime(1994, 10, 09),
                CourseName = "MCT Course",
            };

            CourseCategoryInfo courseCategoryInfo = new CourseCategoryInfo();
            List<CourseCategoryInfo> childCourseList = new List<CourseCategoryInfo>();
            childCourseList.Add(courseCategoryInfo);

            Mock<IUser> mockIUser = new Mock<IUser>();
            mockIUser.Setup(mock => mock.GetUsersCount()).Returns(100);

            Mock<ICertificateTemplate> mockICertificateTemplate = new Mock<ICertificateTemplate>();
            mockICertificateTemplate.Setup(mock => mock.IsValidTemplate(courseMetadata.CertificateTemplateId)).Returns(true);

            mockICourse.Setup(mock => mock.GetAsync(courseId, It.IsAny<bool>())).ReturnsAsync(course);
            mockICourse.Setup(mock => mock.GetChildCourses(courseId)).Returns(childCourseList);

            Mock<IProduct> mockIProduct = new Mock<IProduct>();
            DALEntities.Product product = new DALEntities.Product();
            mockIProduct.Setup(mock => mock.Get(courseId)).Returns(product);

            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockICourse.Object);
            mockDataAccessFactory.Setup(mock => mock.GetProductInstance(It.IsAny<DatabaseType>())).Returns(mockIProduct.Object);
            mockDataAccessFactory.Setup(mock => mock.GetCertificateTemplateInstance()).Returns(mockICertificateTemplate.Object);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockIUser.Object);

            var mockCourseAdminDAO = new Mock<ICourseAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(It.IsAny<DatabaseType>())).Returns(mockCourseAdminDAO.Object);
            mockCourseAdminDAO.Setup(mock => mock.CanAdminCourse(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            
            var ex = await Assert.ThrowsAsync<HttpException>(() => editCourseServiceInternal.UploadCourseMetadataAsync(courseId, courseMetadata, userId));

            Assert.Equal(GlobalResource.Serv_Impl_EditCourse_AutoEnrolledCoursesCantHaveChildCourses, ex.Message);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            mockDataAccessFactory.Verify(mock => mock.GetCourseInstance(It.IsAny<int?>()), Times.Once());
            mockDataAccessFactory.Verify(mock => mock.GetProductInstance(It.IsAny<DatabaseType>()), Times.Once);
            mockICourse.Verify(mock => mock.Get(courseMetadata.ParentCourseId), Times.Never);
        }

        [Fact]
        public async Task UploadCourseMetadata_Error_ParentCourseDoesnotExistInDB()
        {
            int courseId = 1;
            int userId = 1;
            int parentCourseId = 4;
            CourseMetadata courseMetadata = GetCourseMetadata();
            courseMetadata.ParentCourseId = parentCourseId;

            Mock<ICourse> mockICourse = new Mock<ICourse>();
            CourseDTO course = new CourseDTO();
            course.CourseID = 1;
            course.ParentCourseId = parentCourseId;
            course.CourseRegistrationFlow = 2;
            course.CourseStartDate = new System.DateTime(1994, 10, 09);
            course.CourseName = "MCT Course";
            CourseCategoryInfo courseCategoryInfo = new CourseCategoryInfo();
            List<CourseCategoryInfo> childCourseList = new List<CourseCategoryInfo>();
            childCourseList.Add(courseCategoryInfo);

            Mock<IUser> mockIUser = new Mock<IUser>();
            mockIUser.Setup(mock => mock.GetUsersCount()).Returns(100);

            Mock<ICertificateTemplate> mockICertificateTemplate = new Mock<ICertificateTemplate>();
            mockICertificateTemplate.Setup(mock => mock.IsValidTemplate(courseMetadata.CertificateTemplateId)).Returns(true);

            mockICourse.Setup(mock => mock.GetAsync(courseId, It.IsAny<bool>())).ReturnsAsync(course);
            mockICourse.Setup(mock => mock.GetChildCourses(courseId)).Returns(childCourseList);
            mockICourse.Setup(mock => mock.GetAsync(courseMetadata.ParentCourseId, It.IsAny<bool>())).ReturnsAsync((CourseDTO)null);

            Mock<IProduct> mockIProduct = new Mock<IProduct>();
            DALEntities.Product product = new DALEntities.Product();
            mockIProduct.Setup(mock => mock.Get(courseId)).Returns(product);

            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockICourse.Object);
            mockDataAccessFactory.Setup(mock => mock.GetProductInstance(It.IsAny<DatabaseType>())).Returns(mockIProduct.Object);
            mockDataAccessFactory.Setup(mock => mock.GetCertificateTemplateInstance()).Returns(mockICertificateTemplate.Object);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockIUser.Object);
            
            var mockCourseAdminDAO = new Mock<ICourseAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(It.IsAny<DatabaseType>())).Returns(mockCourseAdminDAO.Object);
            mockCourseAdminDAO.Setup(mock => mock.CanAdminCourse(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            var ex = await Assert.ThrowsAsync<HttpException>(() => editCourseServiceInternal.UploadCourseMetadataAsync(courseId, courseMetadata, userId));

            Assert.Equal(string.Format(ErrorResource.ErrorInvalidParameterValue, "ParentCourseId"), ex.Message);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            mockDataAccessFactory.Verify(mock => mock.GetCourseInstance(It.IsAny<int?>()), Times.Once());
            mockDataAccessFactory.Verify(mock => mock.GetProductInstance(It.IsAny<DatabaseType>()), Times.Once);
            mockICourse.Verify(mock => mock.GetAsync(courseMetadata.ParentCourseId, It.IsAny<bool>()), Times.Once);
        }

        [Fact]
        public async Task AddUpdateLesson_Success_Async()
        {
            Lesson lessonContent = new Lesson() { Id = "1", ThumbnailUrl = "https://dummystorageaccountname.blob.core.windows.net", FileType = FileType.Doc.ToString() };

            int courseId = 1;
            int userId = 1;
            int lessonId = 1;

            var mockCourseAdminDAO = new Mock<ICourseAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(It.IsAny<DatabaseType>())).Returns(mockCourseAdminDAO.Object);
            mockCourseAdminDAO.Setup(mock => mock.CanAdminCourse(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            mockDataAccessFactory.Setup(mock => mock.GetLessonInstance()).Returns(mockILesson.Object);
            mockILesson.Setup(mock => mock.AddUpdateLesson(It.IsAny<Lesson>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(lessonId);
            mockILesson.Setup(mock => mock.GetAsync(It.IsAny<int>())).ReturnsAsync(null as DALEntities.Lesson);
            mockBackgroundJobsHelper.Setup(mock => mock.ResumeMediaServicesJobAsync()).Verifiable();
            
            int response = await editCourseServiceInternal.AddUpdateLessonAsync(courseId, lessonContent, userId);
            Assert.Equal(lessonId, response);

            mockDataAccessFactory.Verify(mock => mock.GetLessonInstance(), Times.Once);
            mockILesson.Verify(mock => mock.AddUpdateLesson(It.IsAny<Lesson>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Once);
            mockBackgroundJobsHelper.Verify(mock => mock.ResumeMediaServicesJobAsync(), Times.Never);
        }

        [Fact]
        public async Task AddUpdate_AddVideoLesson_Success_Async()
        {
            Lesson lessonContent = new Lesson() { Id = "1", ThumbnailUrl = "https://dummystorageaccountname.blob.core.windows.net", LessonType = LessonType.Video, FileExtension = "mp4" };

            int courseId = 1;
            int userId = 1;
            int lessonId = 1;
            var mockCourseAdminDAO = new Mock<ICourseAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(It.IsAny<DatabaseType>())).Returns(mockCourseAdminDAO.Object);
            mockCourseAdminDAO.Setup(mock => mock.CanAdminCourse(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            mockDataAccessFactory.Setup(mock => mock.GetLessonInstance()).Returns(mockILesson.Object);
            mockILesson.Setup(mock => mock.AddUpdateLesson(It.IsAny<Lesson>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(lessonId);
            mockILesson.Setup(mock => mock.GetAsync(It.IsAny<int>())).ReturnsAsync(null as DALEntities.Lesson);
            mockBackgroundJobsHelper.Setup(mock => mock.ResumeMediaServicesJobAsync()).Verifiable();
            mockBlobOperation.Setup(mock => mock.RemoveBlobDataAsync(It.IsAny<DALEntities.Lesson>())).Verifiable();
            
            int response = await editCourseServiceInternal.AddUpdateLessonAsync(courseId, lessonContent, userId);
            Assert.Equal(lessonId, response);

            mockDataAccessFactory.Verify(mock => mock.GetLessonInstance(), Times.Once);
            mockILesson.Verify(mock => mock.AddUpdateLesson(It.IsAny<Lesson>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Once);
            mockBackgroundJobsHelper.Verify(mock => mock.ResumeMediaServicesJobAsync(), Times.Once);
            mockBlobOperation.Verify(mock => mock.RemoveBlobDataAsync(It.IsAny<DALEntities.Lesson>()), Times.Never);
        }

        [Fact]
        public async Task AddUpdate_WhenQuiz_Success_Async()
        {
            Lesson lessonContent = new Lesson() { Id = "10001", FileType = "ExternalLink" };

            int courseId = 1;
            int userId = 1;
            int lessonId = 1;

            var mockCourseAdminDAO = new Mock<ICourseAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(It.IsAny<DatabaseType>())).Returns(mockCourseAdminDAO.Object);
            mockCourseAdminDAO.Setup(mock => mock.CanAdminCourse(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            mockDataAccessFactory.Setup(mock => mock.GetLessonInstance()).Returns(mockILesson.Object);
            mockILesson.Setup(mock => mock.GetAsync(It.IsAny<int>())).ReturnsAsync(null as DALEntities.Lesson);
            mockILesson.Setup(mock => mock.AddUpdateLesson(It.IsAny<Lesson>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(lessonId);
            mockBackgroundJobsHelper.Setup(mock => mock.ResumeMediaServicesJobAsync()).Verifiable();
            mockBlobOperation.Setup(mock => mock.RemoveBlobDataAsync(It.IsAny<DALEntities.Lesson>())).Verifiable();
            
            int response = await editCourseServiceInternal.AddUpdateLessonAsync(courseId, lessonContent, userId);
            Assert.Equal(lessonId, response);

            mockDataAccessFactory.Verify(mock => mock.GetLessonInstance(), Times.Once);
            mockILesson.Verify(mock => mock.AddUpdateLesson(It.IsAny<Lesson>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Once);
            mockILesson.Verify(mock => mock.GetAsync(It.IsAny<int>()), Times.Never);
            mockBackgroundJobsHelper.Verify(mock => mock.ResumeMediaServicesJobAsync(), Times.Never);
            mockBlobOperation.Verify(mock => mock.RemoveBlobDataAsync(It.IsAny<DALEntities.Lesson>()), Times.Never);
        }

        [Fact]
        public void UpdateItemsOrder_When_Success()
        {
            int courseId = 1;
            int userId = 1;
            UpdateItemsOrder updateItemsOrder = new UpdateItemsOrder();
            updateItemsOrder.CourseItemIdsCsv = "1";
            mockDataAccessFactory.Setup(mock => mock.GetCourseItemInstance(It.IsAny<int?>())).Returns(mockICourseItem.Object);
            mockICourseItem.Setup(mock => mock.UpdateItemsOrder(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Verifiable();

            editCourseServiceInternal.UpdateItemsOrder(courseId, updateItemsOrder, userId);

            mockDataAccessFactory.Verify(mock => mock.GetCourseItemInstance(It.IsAny<int?>()), Times.Once);
            mockICourseItem.Verify(mock => mock.UpdateItemsOrder(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>()), Times.Once);
        }

        #region Knowledge Check UTs
        [Theory]
        [MemberData(nameof(KCData))]
        public void AddUpdateKC_Success_ValidRequestData(KC testKC, int displayOrder)
        {
            var mockIKC = new Mock<IKC>();
            var courseId = 1;
            var userId = 1;
            var dbKCId = 35; // returned by sql
            var returnKCId = Convert.ToInt32(Constants.QuizIdPrefix + Convert.ToString(dbKCId, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);

            KC formalParamKC = null;
            mockIKC.Setup(m => m.AddUpdateKC(It.IsAny<KC>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()))
                   .Returns(dbKCId)
                   .Callback<KC, int, int, string>((x, y, z, a) => formalParamKC = x);

            var mockCourseAdminDAO = new Mock<ICourseAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(It.IsAny<DatabaseType>())).Returns(mockCourseAdminDAO.Object);
            mockCourseAdminDAO.Setup(mock => mock.CanAdminCourse(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            mockDataAccessFactory.Setup(mock => mock.GetKCInstance()).Returns(mockIKC.Object);

            var result = editCourseServiceInternal.AddUpdateKC(courseId, testKC, userId);

            Assert.IsType<int>(result);
            Assert.Equal(returnKCId, result);
            Assert.Equal(displayOrder, formalParamKC.DisplayOrder);
            mockIKC.Verify(m => m.AddUpdateKC(testKC, courseId, userId, It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public void AddUpdateQuestion_Success_ValidData()
        {
            var questionId = -1; // -1 indicates addition
            var userId = 1;
            var courseId = 1;
            var resultQuestionId = 25;
            var mockQuestionData = TestConstants.GetTestQuestion();

            var mockIQuestion = new Mock<IQuestion>();
            mockIQuestion.Setup(m => m.Add(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<AddUpdateQuestion>(), It.IsAny<int>())).Returns(resultQuestionId);
            mockDataAccessFactory.Setup(m => m.GetQuestionInstance()).Returns(mockIQuestion.Object);
            var mockCourseAdminDAO = new Mock<ICourseAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(It.IsAny<DatabaseType>())).Returns(mockCourseAdminDAO.Object);
            mockCourseAdminDAO.Setup(mock => mock.CanAdminCourse(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            
            var result = editCourseServiceInternal.AddUpdateQuestion(courseId, questionId, mockQuestionData, userId);

            Assert.IsType<int>(result);
            Assert.Equal(resultQuestionId, result);
            mockIQuestion.Verify(m => m.Add(courseId, questionId, mockQuestionData, userId), Times.Once);
            mockIQuestion.Verify(m => m.AddQuestionTags(result, It.IsAny<string>(), userId), Times.Once);
        }

        [Fact]
        public void AddQuestionsToKC_Success_ValidData()
        {
            var mockIKC = new Mock<IKC>();
            var mockData = new AddKCQuestions
            {
                QuestionsIdsString = "3007,3008",
                RemoveOldQuestions = true
            };
            var userId = 1;
            var courseId = 1;
            var kcId = 1;
            mockDataAccessFactory.Setup(m => m.GetKCInstance()).Returns(mockIKC.Object);

            var mockCourseAdminDAO = new Mock<ICourseAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(It.IsAny<DatabaseType>())).Returns(mockCourseAdminDAO.Object);
            mockCourseAdminDAO.Setup(mock => mock.CanAdminCourse(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            
            editCourseServiceInternal.AddQuestionsToKC(courseId, kcId, mockData, userId);
            mockIKC.Verify(m => m.AddQuestionsToKC(kcId, mockData, courseId, userId), Times.Once);
        }
        #endregion

        /// <summary>
        /// List of invalid identifiers
        /// </summary>
        public static IEnumerable<object[]> InvalidIds => new List<object[]>
        {
            new object[] { 0 },
            new object[] { int.MinValue }
        };

        /// <summary>
        /// List of sample KC test data
        /// </summary>
        public static IEnumerable<object[]> KCData => new List<object[]>
        {
            new object[] { TestConstants.GetTestPracticeQuiz(), 0 },
            new object[] { TestConstants.GetTestExam(), 10 }
        };

        [Fact]
        public async Task DeleteCourse_ShouldCallAsyncProcessorWithCorrectParams()
        {
            Mock<ICourse> courseDao = new Mock<ICourse>();
            CourseDTO course = new CourseDTO
            {
                CourseID = 1,
                ParentCourseId = 4,
                CourseRegistrationFlow = 2,
                CourseStartDate = new System.DateTime(1994, 10, 09),
                CourseName = "MCT Course",
            };
            courseDao.Setup(m => m.Get(It.IsAny<int>())).Returns(course);

            var mockCourseAdminDAO = new Mock<ICourseAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(It.IsAny<DatabaseType>())).Returns(mockCourseAdminDAO.Object);
            mockCourseAdminDAO.Setup(mock => mock.CanAdminCourse(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(null)).Returns(courseDao.Object);
            await editCourseServiceInternal.DeleteCourseAsync(1, 1);
            mockAsyncOrchestrator.Verify(mock => mock.ProcessAsync(It.IsAny<CourseDeletionAsyncProcessor>(), It.IsAny<DeleteCourseMessage>(), AsyncTaskActionType.DeleteCourse, It.IsAny<bool>()), Times.Once());
        }

        [Fact]
        public async Task PublishCourse_Fails_IfNoLessonsAndQuizInCourse()
        {
            int courseId = 1;
            int userId = 2;

            // setup
            var mockCourseAdminDAO = new Mock<ICourseAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(It.IsAny<DatabaseType>())).Returns(mockCourseAdminDAO.Object);
            mockCourseAdminDAO.Setup(mock => mock.CanAdminCourse(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            mockCourseDataProvider.Setup(c => c.GetCourseLessonsAsync(courseId, false, 0, It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>())).ReturnsAsync(new List<CourseContentItem>());
            mockCourseDataProvider.Setup(c => c.GetCourseQuizzesContentForPublishingAsync(courseId)).ReturnsAsync(new List<QuizContent>());
            
            var result = await editCourseServiceInternal.PublishCourseAsync(courseId, userId, string.Empty);

            Assert.Equal(result.ErrorMessageLesson, LessonCoursePublishStatus.NoLessons.ToString());
            Assert.Equal(result.ErrorMessageQuiz, QuizCoursePublishStatus.NoQuizzes.ToString());
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public async Task PublishCourse_Fails_IfLessonWithoutContent(string invalidUrl)
        {
            int courseId = 1;
            int userId = 2;
            var validLesson = new CourseContentItem { Data = new LessonResult { Id = 1, Title = "Valid Lesson", Url = "http://validLesson.url" } };
            var invalidLesson = new CourseContentItem { Data = new LessonResult { Id = 1, Title = "InValid Lesson", Url = invalidUrl } };

            // setup
            var mockCourseAdminDAO = new Mock<ICourseAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(It.IsAny<DatabaseType>())).Returns(mockCourseAdminDAO.Object);
            mockCourseAdminDAO.Setup(mock => mock.CanAdminCourse(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            mockCourseDataProvider.Setup(c => c.GetCourseLessonsAsync(courseId, false, 0, It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>())).ReturnsAsync(new List<CourseContentItem>() { validLesson, invalidLesson });
            mockCourseDataProvider.Setup(c => c.GetCourseQuizzesContentForPublishingAsync(courseId)).ReturnsAsync(new List<QuizContent>());
            
            var result = await editCourseServiceInternal.PublishCourseAsync(courseId, userId, string.Empty);

            Assert.Equal(result.ErrorMessageLesson, LessonCoursePublishStatus.NoContentInLesson.ToString());
            Assert.Equal(2, result.IndexOfLesson);
        }

        [Fact]
        public async Task PublishCourse_Throws_IfVideoLessonAndEncodingNotSuccessful()
        {
            int courseId = 1;
            int userId = 2;

            // mock setup
            Mock<IActiveMediaJobs> mockMediaJobs = new Mock<IActiveMediaJobs>();
            mockMediaJobs.Setup(m => m.GetJobByAssetId(It.IsAny<string>())).Returns((DALEntities.ActiveMediaJobs)null);
            mockDataAccessFactory.Setup(m => m.GetActiveMediaJobsInstance(It.IsAny<DatabaseType>())).Returns(mockMediaJobs.Object);
            var mockCourseAdminDAO = new Mock<ICourseAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(It.IsAny<DatabaseType>())).Returns(mockCourseAdminDAO.Object);
            mockCourseAdminDAO.Setup(mock => mock.CanAdminCourse(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            var validLesson = new CourseContentItem { Data = new LessonResult { Id = 1, Title = "Valid Lesson", Url = GlobalResource.AssetIDPrefix + "assetName" } };
            mockCourseDataProvider.Setup(c => c.GetCourseLessonsAsync(courseId, false, 0, It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>())).ReturnsAsync(new List<CourseContentItem>() { validLesson });
            mockCourseDataProvider.Setup(c => c.GetCourseQuizzesContentForPublishingAsync(courseId)).ReturnsAsync(new List<QuizContent>());

            var ex = await Assert.ThrowsAsync<HttpException>(() => editCourseServiceInternal.PublishCourseAsync(courseId, userId, string.Empty));
            Assert.Equal(string.Format(ErrorResource.ErrorVideoEncodingFailed, "Valid Lesson"), ex.Message);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
        }

        [Fact]
        public async Task PublishCourse_Fails_IfVideoLessonAndEncodingNotComplete()
        {
            int courseId = 1;
            int userId = 2;

            // mock setup
            Mock<IActiveMediaJobs> mockMediaJobs = new Mock<IActiveMediaJobs>();
            Mock<DALEntities.ActiveMediaJobs> mockJob = new Mock<DALEntities.ActiveMediaJobs>();
            mockMediaJobs.Setup(m => m.GetJobByAssetId(It.IsAny<string>())).Returns(mockJob.Object);
            mockDataAccessFactory.Setup(m => m.GetActiveMediaJobsInstance(It.IsAny<DatabaseType>())).Returns(mockMediaJobs.Object);
            var mockCourseAdminDAO = new Mock<ICourseAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(It.IsAny<DatabaseType>())).Returns(mockCourseAdminDAO.Object);
            mockCourseAdminDAO.Setup(mock => mock.CanAdminCourse(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            var validLesson = new CourseContentItem { Data = new LessonResult { Id = 1, Title = "Valid Lesson", Url = GlobalResource.AssetIDPrefix + "assetName" } };
            mockCourseDataProvider.Setup(c => c.GetCourseLessonsAsync(courseId, false, 0, It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>())).ReturnsAsync(new List<CourseContentItem>() { validLesson });
            mockCourseDataProvider.Setup(c => c.GetCourseQuizzesContentForPublishingAsync(courseId)).ReturnsAsync(new List<QuizContent>());
            
            var result = await editCourseServiceInternal.PublishCourseAsync(courseId, userId, string.Empty);
            Assert.Equal(result.ErrorMessageLesson, LessonCoursePublishStatus.VideoUploadInProgress.ToString());
            mockMediaJobs.Verify(mock => mock.GetJobByAssetId("assetName"), Times.Once());
        }

        [Fact]
        public async Task PublishCourse_Fails_IfQuizHasNoQuestions()
        {
            int courseId = 1;
            int userId = 2;

            // setup
            var mockCourseAdminDAO = new Mock<ICourseAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(It.IsAny<DatabaseType>())).Returns(mockCourseAdminDAO.Object);
            mockCourseAdminDAO.Setup(mock => mock.CanAdminCourse(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            var validLesson = new CourseContentItem { Data = new LessonResult { Id = 1, Title = "Valid Lesson", Url = "http://validLesson.url" } };
            mockCourseDataProvider.Setup(c => c.GetCourseLessonsAsync(courseId, false, 0, It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>())).ReturnsAsync(new List<CourseContentItem>() { validLesson });
            QuizContent validQuiz = new QuizContent { NumberOfQuestions = 2, QuizId = 1 };
            QuizContent invalidQuiz = new QuizContent { NumberOfQuestions = 0, QuizId = 2 };
            mockCourseDataProvider.Setup(c => c.GetCourseQuizzesContentForPublishingAsync(courseId)).ReturnsAsync(new List<QuizContent>() { validQuiz, invalidQuiz });

            var result = await editCourseServiceInternal.PublishCourseAsync(courseId, userId, string.Empty);

            Assert.Equal(result.ErrorMessageQuiz, QuizCoursePublishStatus.NoQuestionInQuiz.ToString());
            Assert.Equal(2, result.IndexOfQuiz);
        }

        [Fact]
        public async Task PublishCourse_PublishesCIAndUpdatesLearnerCompletionStatus()
        {
            int courseId = 1;
            int userId = 2;
            int parentCourseId = 2;

            // Data setup
            var mockCourseAdminDAO = new Mock<ICourseAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(It.IsAny<DatabaseType>())).Returns(mockCourseAdminDAO.Object);
            mockCourseAdminDAO.Setup(mock => mock.CanAdminCourse(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            var validLesson = new CourseContentItem { Data = new LessonResult { Id = 1, Title = "Valid Lesson", Url = "http://validLesson.url" } };
            mockCourseDataProvider.Setup(c => c.GetCourseLessonsAsync(courseId, false, 0, It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>())).ReturnsAsync(new List<CourseContentItem>() { validLesson });

            QuizContent validQuiz = new QuizContent { NumberOfQuestions = 2, QuizId = 1 };
            mockCourseDataProvider.Setup(c => c.GetCourseQuizzesContentForPublishingAsync(courseId)).ReturnsAsync(new List<QuizContent>() { validQuiz });

            // setup DataAccess layer
            Mock<ICourse> courseDao = new Mock<ICourse>();
            Mock<ILearnerCourseActivity> lcaDao = new Mock<ILearnerCourseActivity>();

            courseDao.SetupSequence(c => c.GetAsync(courseId, It.IsAny<bool>()))
                .ReturnsAsync(new CourseDTO { NumPublishedKCs = 0, NumPublishedLessons = 0, CourseRegistrationFlow = 2, IsPublished = false, CourseID = courseId, ParentCourseId = parentCourseId })
                .ReturnsAsync(new CourseDTO { NumPublishedKCs = 0, NumPublishedLessons = 1, CourseRegistrationFlow = 2, CourseID = courseId, ParentCourseId = parentCourseId });
            mockDataAccessFactory.Setup(m => m.GetCourseInstance(It.IsAny<int?>())).Returns(courseDao.Object);
            mockDataAccessFactory.Setup(m => m.GetLearnerCourseActivityInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(lcaDao.Object);
            
            var result = await editCourseServiceInternal.PublishCourseAsync(courseId, userId, string.Empty);
            Assert.Equal(result.ErrorMessageLesson, QuizCoursePublishStatus.Content.ToString());
            Assert.Equal(result.ErrorMessageQuiz, QuizCoursePublishStatus.Content.ToString());

            mockAsyncOrchestrator.Verify(m => m.ProcessAsync(It.IsAny<CourseCompletionUpdateAsyncProcessor>(), It.IsAny<UpdateCourseCompletionMessage>(), AsyncTaskActionType.CourseCompletionUpdate, false), Times.Once);
            courseDao.Verify(c => c.GetAsync(courseId, It.IsAny<bool>()), Times.Once);
        }

        [Fact]
        public async Task PublishCourse_GeneratesNotificationForAutoEnrolledCourses()
        {
            int courseId = 1;
            int userId = 2;

            // Data setup
            var mockCourseAdminDAO = new Mock<ICourseAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(It.IsAny<DatabaseType>())).Returns(mockCourseAdminDAO.Object);
            mockCourseAdminDAO.Setup(mock => mock.CanAdminCourse(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            var validLesson = new CourseContentItem { Data = new LessonResult { Id = 1, Title = "Valid Lesson", Url = "http://validLesson.url" } };
            mockCourseDataProvider.Setup(c => c.GetCourseLessonsAsync(courseId, false, 0, It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>())).ReturnsAsync(new List<CourseContentItem>() { validLesson });

            QuizContent validQuiz = new QuizContent { NumberOfQuestions = 2, QuizId = 1 };
            mockCourseDataProvider.Setup(c => c.GetCourseQuizzesContentForPublishingAsync(courseId)).ReturnsAsync(new List<QuizContent>() { validQuiz });

            // setup DataAccess layer
            Mock<ICourse> courseDao = new Mock<ICourse>();
            Mock<IUser> userDao = new Mock<IUser>();
            List<int> userIds = new List<int>() { 2, 3, 4 };
            userDao.Setup(u => u.GetAllUserIds()).Returns(userIds);

            ManualResetEvent notificationsSent = new ManualResetEvent(false);

            courseDao.Setup(c => c.GetAsync(courseId, It.IsAny<bool>()))
                .ReturnsAsync(new CourseDTO { CourseName = "TestCourse", NumPublishedKCs = 0, NumPublishedLessons = 0, CourseRegistrationFlow = 1, IsPublished = false, CourseID = courseId, ParentCourseId = courseId });
            mockDataAccessFactory.Setup(m => m.GetCourseInstance(It.IsAny<int?>())).Returns(courseDao.Object);
            mockDataAccessFactory.Setup(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(userDao.Object);
            mockNotificationHelper.Setup(n => n.GenerateCourseNotification(It.IsAny<List<CourseInfo>>(), userId, userIds, It.IsAny<string>(), It.IsAny<byte>(), It.IsAny<int?>()))
                .Callback(() => { notificationsSent.Set(); });
            
            var result = await editCourseServiceInternal.PublishCourseAsync(courseId, userId, string.Empty);

            Assert.True(notificationsSent.WaitOne(TimeSpan.FromSeconds(10)), "notification for auto enrolled course not sent");

            mockAsyncOrchestrator.Verify(m => m.ProcessAsync(It.IsAny<CourseCompletionUpdateAsyncProcessor>(), It.IsAny<UpdateCourseCompletionMessage>(), AsyncTaskActionType.CourseCompletionUpdate, false), Times.Once);
            mockNotificationHelper.Verify(notification => notification.GenerateCourseNotification(It.IsAny<List<CourseInfo>>(), userId, userIds, GlobalResource.NotificationMessage1, (byte)1, It.IsAny<int?>()), Times.Once());
        }

        [Fact]
        public async Task AddCourseItems_ZipUploadSuccess()
        {
            int userId = 1;
            int courseId = 1;
            string localFilePath = "CourseContent.zip";
            List<string> fileNames = new List<string>();
            fileNames.Add("file1");
            List<LessonBulk> lessonBulks = new List<LessonBulk>();
            lessonBulks.Add(new LessonBulk());
            lessonBulks.Add(new LessonBulk());

            // Copy Course content to the default path
            string basepath = FileTestHelper.GetTestDataFolder(localFilePath);
            File.Copy(basepath, localFilePath, true);

            // mock data
            mockCloudStorageHelper.Setup(mock => mock.DownloadFileFromContainerToLocalDir(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(localFilePath);
            mockCloudStorageHelper.Setup(mock => mock.DeleteBlobAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(true);
            mockContentExchangeHelper.Setup(mock => mock.BulkValidateLessonFiles(It.IsAny<string>(), It.IsAny<CourseBulk>())).Returns(lessonBulks);

            await editCourseServiceInternal.AddCourseItemsAsync(courseId, userId, fileNames);

            mockCloudStorageHelper.Verify(mock => mock.DownloadFileFromContainerToLocalDir(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once());
            mockCloudStorageHelper.Verify(mock => mock.DeleteBlobAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once());
            mockContentExchangeHelper.Verify(mock => mock.BulkValidateLessonFiles(It.IsAny<string>(), It.IsAny<CourseBulk>()), Times.Once());
        }

        [Fact]
        public async Task AddCourseItems_ZipUploadException()
        {
            int userId = 1;
            int courseId = 1;
            string localFilePath = "NotPresent.zip";
            List<string> fileNames = new List<string>();
            fileNames.Add("file1");
            List<LessonBulk> lessonBulks = new List<LessonBulk>();
            lessonBulks.Add(new LessonBulk());
            lessonBulks.Add(new LessonBulk());

            // mock data
            mockCloudStorageHelper.Setup(mock => mock.DownloadFileFromContainerToLocalDir(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(localFilePath);
            mockCloudStorageHelper.Setup(mock => mock.DeleteBlobAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(true);
            mockContentExchangeHelper.Setup(mock => mock.BulkValidateLessonFiles(It.IsAny<string>(), It.IsAny<CourseBulk>())).Returns(lessonBulks);

            var ex = await Assert.ThrowsAsync<FileNotFoundException>(() => editCourseServiceInternal.AddCourseItemsAsync(courseId, userId, fileNames));
        }

        [Fact]
        public async Task RemoveCourseItem_WhenSuccessAsync()
        {
            RemoveCourseItem removeCourseItem = new RemoveCourseItem() { CourseItemId = 1, Title = "Title" };
            int courseId = 1;
            int userId = 1;
            DALEntities.Lesson lessonObjForDeletion = new DALEntities.Lesson();

            var mockCourseAdminDAO = new Mock<ICourseAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(It.IsAny<DatabaseType>())).Returns(mockCourseAdminDAO.Object);
            mockCourseAdminDAO.Setup(mock => mock.CanAdminCourse(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            mockDataAccessFactory.Setup(mock => mock.GetLessonInstance()).Returns(mockILesson.Object);
            mockILesson.Setup(mock => mock.GetLessonFromCourseItemId(It.IsAny<int>())).Returns(lessonObjForDeletion);
            mockBlobOperation.Setup(mock => mock.RemoveBlobDataAsync(It.IsAny<DALEntities.Lesson>())).Verifiable();
            mockDataAccessFactory.Setup(mock => mock.GetCourseItemInstance(It.IsAny<int?>())).Returns(mockICourseItem.Object);
            mockICourseItem.Setup(mock => mock.Delete(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Verifiable();
            
            await editCourseServiceInternal.RemoveCourseItemAsync(courseId, removeCourseItem, userId);

            mockDataAccessFactory.Verify(mock => mock.GetLessonInstance(), Times.Once());
            mockILesson.Verify(mock => mock.GetLessonFromCourseItemId(It.IsAny<int>()), Times.Once());
            mockBlobOperation.Verify(mock => mock.RemoveBlobDataAsync(It.IsAny<DALEntities.Lesson>()), Times.Once());
            mockDataAccessFactory.Verify(mock => mock.GetCourseItemInstance(It.IsAny<int?>()), Times.Once());
            mockICourseItem.Verify(mock => mock.Delete(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>()), Times.Once());
        }

        [Fact]
        public async Task RemoveCourseItem_WhenNoLesssonToDeleteAsync()
        {
            RemoveCourseItem removeCourseItem = new RemoveCourseItem() { CourseItemId = 1, Title = "Title" };
            int courseId = 1;
            int userId = 1;
            DALEntities.Lesson lessonObjForDeletion = null;

            var mockCourseAdminDAO = new Mock<ICourseAdmin>();

            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(It.IsAny<DatabaseType>())).Returns(mockCourseAdminDAO.Object);
            mockCourseAdminDAO.Setup(mock => mock.CanAdminCourse(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            mockDataAccessFactory.Setup(mock => mock.GetLessonInstance()).Returns(mockILesson.Object);
            mockILesson.Setup(mock => mock.GetLessonFromCourseItemId(It.IsAny<int>())).Returns(lessonObjForDeletion);
            mockDataAccessFactory.Setup(mock => mock.GetCourseItemInstance(It.IsAny<int?>())).Returns(mockICourseItem.Object);
            mockICourseItem.Setup(mock => mock.Delete(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Verifiable();
            
            await editCourseServiceInternal.RemoveCourseItemAsync(courseId, removeCourseItem, userId);

            mockDataAccessFactory.Verify(mock => mock.GetLessonInstance(), Times.Once());
            mockILesson.Verify(mock => mock.GetLessonFromCourseItemId(It.IsAny<int>()), Times.Once());
            mockBlobOperation.Verify(mock => mock.RemoveBlobDataAsync(It.IsAny<DALEntities.Lesson>()), Times.Never);
            mockDataAccessFactory.Verify(mock => mock.GetCourseItemInstance(It.IsAny<int?>()), Times.Once());
            mockICourseItem.Verify(mock => mock.Delete(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>()), Times.Once());
        }

        [Fact]
        public async Task RemoveCourseAdmins_ValidDataSuccess()
        {
            int courseId = 1;
            var mockCourseAdminDAO = new Mock<ICourseAdmin>();
            var mockUserDAO = new Mock<IUser>();
            List<string> contactList = new List<string>();
            contactList.Add("1012640639");
            ContactsDataHolder contactsDataHolder = new ContactsDataHolder();
            contactsDataHolder.Contacts = contactList;

            var defaultContext = new DefaultHttpContext();
            var currentLoggedInUser = new MlxUser { Id = 1, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;

            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(It.IsAny<DatabaseType>())).Returns(mockCourseAdminDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);
            mockCourseAdminDAO.Setup(mock => mock.CanAdminCourse(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            
            editCourseServiceInternal.RemoveCourseAdmins(courseId, contactsDataHolder, 1);
            mockCourseAdminDAO.Verify(m => m.RemoveCourseAdmin(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()), Times.Once());
        }

        [Fact]
        public async Task AddCourseAdmins_ValidDataSuccess()
        {
            int courseId = 1;
            var mockCourseAdminDAO = new Mock<ICourseAdmin>();
            var mockUserDAO = new Mock<IUser>();
            List<string> contactList = new List<string>();
            contactList.Add("1012640639");
            ContactsDataHolder contactsDataHolder = new ContactsDataHolder();
            contactsDataHolder.Contacts = contactList;

            var defaultContext = new DefaultHttpContext();
            var currentLoggedInUser = new MlxUser { Id = 1, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;

            var mockServiceHelper = new Mock<ServiceHelper>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(It.IsAny<DatabaseType>())).Returns(mockCourseAdminDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);
            mockCourseAdminDAO.Setup(mock => mock.CanAdminCourse(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            
            editCourseServiceInternal.AddCourseAdmins(courseId, contactsDataHolder, 1);
            mockCourseAdminDAO.Verify(m => m.AddCourseAdmin(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()), Times.Once());
        }

        [Fact]
        public async Task RemoveUsersFromCourse_ValidDataSuccess()
        {
            int courseId = 1;
            var mockCourseUserDAO = new Mock<ICourseUser>();
            var mockUserDAO = new Mock<IUser>();
            List<int> contactList = new List<int>();
            contactList.Add(1);
            UserIdDataHolder userIdDataHolder = new UserIdDataHolder();
            userIdDataHolder.Ids = contactList;

            var defaultContext = new DefaultHttpContext();
            var currentLoggedInUser = new MlxUser { Id = 1, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;

            var mockServiceHelper = new Mock<ServiceHelper>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockCourseUserDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);

            editCourseServiceInternal.RemoveUsersFromCourse(courseId, userIdDataHolder, 1);
            mockCourseUserDAO.Verify(m => m.RemoveUserFromCourse(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Once());
        }

        [Fact]
        public async Task GetChildCourses_ValidDataSuccess()
        {
            int parentCourseId = 1;
            var mockCourseDAO = new Mock<ICourse>();
            var mockUserDAO = new Mock<IUser>();
            List<string> contactList = new List<string>();

            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);

            editCourseServiceInternal.GetChildCourses(parentCourseId);
            mockCourseDAO.Verify(m => m.GetChildCourses(It.IsAny<int>()), Times.Once());
        }

        [Fact]
        public async Task RemoveTextTracksFromLesson_ValidDataSuccess()
        {
            int courseId = 1;
            int lessonId = 1;
            string langauge = "english";
            int userId = 1;
            DALEntities.Lesson lessonObj = new DALEntities.Lesson() { DownloadUrl = "https://dummydownload.blob.core.windows.net", LessonType = (int)LessonType.Video, VideoTextTracks = "{'textTracks':[{'src':'UnitTest1','label':'english','srclang':'en-us'},{'src':'UnitTest2','label':'english','srclang':'en-in'}]}" };
            var mockCourseAdminDAO = new Mock<ICourseAdmin>();
            var mockUserDAO = new Mock<IUser>();
            var mockLessonDAO = new Mock<ILesson>();
            var mockCourseLessons = new Mock<List<CourseContentItem>>();
            var defaultContext = new DefaultHttpContext();
            var currentLoggedInUser = new MlxUser { Id = 0, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;

            mockLessonDAO.Setup(mock => mock.AddUpdateTextTracksToLesson(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()));
            mockCourseDataProvider.Setup(m => m.GetCourseLessonsAsync(It.IsAny<int>(), true, It.IsAny<int>(), It.IsAny<string>(), false, It.IsAny<bool>(), It.IsAny<bool>())).Returns(Task.FromResult(mockCourseLessons.Object));
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(DatabaseType.MSSQL)).Returns(mockCourseAdminDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(DatabaseType.MSSQL).CanAdminCourse(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            mockDataAccessFactory.Setup(mock => mock.GetLessonInstance()).Returns(mockLessonDAO.Object);
            mockLessonDAO.Setup(mock => mock.GetAsync(It.IsAny<int>())).ReturnsAsync(lessonObj);
            
            var result = editCourseServiceInternal.RemoveTextTracksFromLessonAsync(courseId, lessonId, langauge, userId);
            mockLessonDAO.Verify(mock => mock.AddUpdateTextTracksToLesson(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task AddUpdateTextTracksToLesson_InvalidTextTrackFileExtensionFailure()
        {
            int courseId = 1;
            int lessonId = 1;
            string langauge = "english";
            int userId = 1;
            var mockCourseUserDAO = new Mock<ICourseUser>();

            var defaultContext = new DefaultHttpContext();
            var currentLoggedInUser = new MlxUser { Id = 1, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;
            IFormFile textTrackFile = new FormFile(new MemoryStream(Encoding.UTF8.GetBytes("This is a dummy file")), 0, 100, "Data", "dummy.srt")
            {
                Headers = new HeaderDictionary()
            };
            textTrackFile.Headers.Add("Content-Type", "text/plain");
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(DatabaseType.MSSQL).CanAdminCourse(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            HttpException ex = await Assert.ThrowsAsync<HttpException>(() => editCourseServiceInternal.AddUpdateTextTracksToLessonAsync(courseId, lessonId, langauge, textTrackFile, userId));
            Assert.Equal("This file extension is not supported", ex.Message);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
        }

        [Fact]
        public async Task GetLessonsStatus_ValidSuccess()
        {
            int userId = 1;
            int courseId = 1;

            Mock<IActiveMediaJobs> mockMediaJobs = new Mock<IActiveMediaJobs>();
            mockMediaJobs.Setup(m => m.GetJobByAssetId(It.IsAny<string>())).Returns((DALEntities.ActiveMediaJobs)null);
            mockDataAccessFactory.Setup(m => m.GetActiveMediaJobsInstance(It.IsAny<DatabaseType>())).Returns(mockMediaJobs.Object);

            var result = editCourseServiceInternal.GetLessonsStatus(courseId, userId);
            mockDataAccessFactory.Verify(mock => mock.GetActiveMediaJobsInstance(It.IsAny<DatabaseType>()), Times.Once());
        }

        [Fact]
        public async Task BootstrapLessonsAsync_ValidSuccess()
        {
            int courseId = 1;
            int userId = 1;
            int lessonId = 1;

            var courseBulk = new CourseBulk() { ParentCourseId = 0, ContentLanguage = "en-US" };
            DALEntities.Lesson lessonObjForDeletion = new DALEntities.Lesson() { DownloadUrl = "https://dummydownload.blob.core.windows.net" };

            mockDataAccessFactory.Setup(mock => mock.GetLessonInstance()).Returns(mockILesson.Object);
            mockILesson.Setup(mock => mock.AddUpdateLesson(It.IsAny<Lesson>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(lessonId);
            mockILesson.Setup(mock => mock.GetAsync(It.IsAny<int>())).ReturnsAsync(lessonObjForDeletion);
            mockBackgroundJobsHelper.Setup(mock => mock.ResumeMediaServicesJobAsync()).Verifiable();
            mockBlobOperation.Setup(mock => mock.RemoveBlobDataAsync(It.IsAny<DALEntities.Lesson>())).Verifiable();

            // mocks required for AddCourse call.
            var mockCourse = new Mock<ICourse>();
            mockCourse.Setup(k => k.AddCourse(It.IsAny<int>(), It.IsAny<int>(), courseBulk)).Returns(courseId);

            mockDataAccessFactory.Setup(k => k.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourse.Object);

            var mockContentUrls = new Mock<ContentUrls>();
            mockContentExchangeHelper.Setup(m => m.UploadGenericFileToBlobAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<SourceType>(), It.IsAny<bool>()))
                .ReturnsAsync(mockContentUrls.Object);

            var result = editCourseServiceInternal.AddUpdateLessonsAsync(courseId, userId, courseBulk);
        }

        [Fact]
        public async Task BootstrapKcAsync_ValidSuccess()
        {
            int courseId = 1;
            int userId = 1;
            int lessonId = 1;

            var courseBulk = new CourseBulk() { ParentCourseId = 0, ContentLanguage = "en-US" };
            DALEntities.Lesson lessonObjForDeletion = new DALEntities.Lesson() { DownloadUrl = "https://dummydownload.blob.core.windows.net" };

            mockDataAccessFactory.Setup(mock => mock.GetLessonInstance()).Returns(mockILesson.Object);
            mockILesson.Setup(mock => mock.AddUpdateLesson(It.IsAny<Lesson>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(lessonId);
            mockILesson.Setup(mock => mock.GetAsync(It.IsAny<int>())).ReturnsAsync(lessonObjForDeletion);
            mockBackgroundJobsHelper.Setup(mock => mock.ResumeMediaServicesJobAsync()).Verifiable();
            mockBlobOperation.Setup(mock => mock.RemoveBlobDataAsync(It.IsAny<DALEntities.Lesson>())).Verifiable();

            // mocks required for AddCourse call.
            var mockCourse = new Mock<ICourse>();
            mockCourse.Setup(k => k.AddCourse(It.IsAny<int>(), It.IsAny<int>(), courseBulk)).Returns(courseId);

            mockDataAccessFactory.Setup(k => k.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourse.Object);

            var mockContentUrls = new Mock<ContentUrls>();
            mockContentExchangeHelper.Setup(m => m.UploadGenericFileToBlobAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<SourceType>(), It.IsAny<bool>()))
                .ReturnsAsync(mockContentUrls.Object);

            _ = editCourseServiceInternal.AddUpdateKCsAsync(courseId, userId, courseBulk);
        }

        [Fact]
        public async Task GetAssetNameForTextTracksFromLesson_ValidDataSuccess()
        {
            Microsoft.Learning.Mlx.DataAccess.Entities.Lesson lesson = new Microsoft.Learning.Mlx.DataAccess.Entities.Lesson();
            lesson.AuthorId = 1;
            lesson.Url = GlobalResource.AssetIDPrefix + "testAssetName";
            lesson.VideoAsset = "Dummy VideoAsset";

            var result = editCourseServiceInternal.GetAssetNameForTextTracksFromLesson(lesson);
            Assert.Equal("testAssetName", result);
        }

        [Fact]
        public async Task GetUpdatedVideoTextTracksForLesson_ValidDataSuccess()
        {
            string langauge = "english";
            string subtitlesUrl = "TestDummySubtitlesUrl";
            Microsoft.Learning.Mlx.DataAccess.Entities.Lesson lesson = new Microsoft.Learning.Mlx.DataAccess.Entities.Lesson();
            lesson.AuthorId = 1;
            lesson.Url = GlobalResource.AssetIDPrefix + "testAssetName";
            lesson.VideoAsset = "Dummy VideoAsset";

            var result = editCourseServiceInternal.GetUpdatedVideoTextTracksForLesson(lesson, subtitlesUrl, langauge);
            Assert.Equal("english", result.TextTracks[0].Label);
            Assert.Equal("TestDummySubtitlesUrl", result.TextTracks[0].Source);
        }

        [Fact]
        public async Task GetCourseContentAsync_ValidDataSuccess()
        {
            int courseId = 1;
            int userId = 2;
            var mockCourseUserDAO = new Mock<ICourseUser>();
            Mock<ICourse> mockICourse = new Mock<ICourse>();
            var defaultContext = new DefaultHttpContext();

            var currentLoggedInUser = new MlxUser { Id = 2, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;

            var testQuestionData = TestConstants.GetTestQuestion();
            List<CourseContentItem> courseQuizzes = new List<CourseContentItem>()
            {
                new CourseContentItem()
                {
                    Data = new Quiz()
                    {
                        Questions = new List<QuestionResult>()
                        {
                            new QuestionResult()
                            {
                                Answer = testQuestionData.Answer,
                                IsCorrect = true,
                                UserAnswerExplanation = testQuestionData.Comments,
                                AnswerOptions = testQuestionData.AnswerOptions,
                                IsShuffleAnswers = true
                            }
                        },
                        QuizData = new QuizResult()
                        {
                            QuizType = QuizType.Exam.ToString(),
                            IsShuffleQuestions = true,
                            IsAnswerCorrectnessHidden = false
                        }
                    },
                    DisplayOrder = 1
                },
                new CourseContentItem()
                {
                    Data = new Quiz()
                    {
                        Questions = new List<QuestionResult>()
                        {
                            new QuestionResult()
                            {
                                Answer = testQuestionData.Answer,
                                IsCorrect = true,
                                UserAnswerExplanation = testQuestionData.Comments,
                                AnswerOptions = testQuestionData.AnswerOptions,
                                IsShuffleAnswers = true
                            }
                        },
                        QuizData = new QuizResult()
                        {
                            QuizType = QuizType.Practice.ToString(),
                            IsShuffleQuestions = true,
                            IsAnswerCorrectnessHidden = false
                        }
                    },
                    DisplayOrder = 3
                },
                new CourseContentItem()
                {
                    Data = new Quiz()
                    {
                        Questions = new List<QuestionResult>()
                        {
                            new QuestionResult()
                            {
                                Answer = testQuestionData.Answer,
                                IsCorrect = true,
                                UserAnswerExplanation = testQuestionData.Comments,
                                AnswerOptions = testQuestionData.AnswerOptions,
                                IsShuffleAnswers = true
                            }
                        },
                        QuizData = new QuizResult()
                        {
                            QuizType = QuizType.Practice.ToString(),
                            IsShuffleQuestions = true,
                            IsAnswerCorrectnessHidden = false
                        }
                    },
                    DisplayOrder = 2
                },
            };
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockICourse.Object);
            mockCourseDataProvider.Setup(m => m.GetCourseQuizzesAsync(It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(courseQuizzes));

            var validLesson = new CourseContentItem { Data = new LessonResult { Id = 1, Title = "Valid Lesson", Url = "http://validLesson.url" } };
            mockCourseDataProvider.Setup(c => c.GetCourseLessonsAsync(It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>())).ReturnsAsync(new List<CourseContentItem>() { validLesson });

            var result = await editCourseServiceInternal.GetCourseContentAsync(courseId, false, userId, string.Empty);
            Assert.Equal(4, result.Count);
        }

        private CourseMetadata GetCourseMetadata()
        {
            return new CourseMetadata
            {
                ContentLanguage = "en-US",
                ParentCourseId = 4,
                RegCode = "Registration code",
                CourseName = "Microsoft Course",
                CourseRegistrationFlow = CourseRegistrationFlow.SelfSignup,
                Authors = "changedCourse.Authors",
                Skype = "changedCourse.Skype",
                Lync = "Lync",
                EndDate = new System.DateTime(1994, 10, 09).ToString(),
                StartDate = new System.DateTime(1994, 10, 09).ToString(),
                CourseDesc = "Course description.",
                ImgUrl = "https:://CourseIconfile.microsoft.com/",
                CertificateStatus = CertificateStatus.CertificationQuiz,
                CertificateTemplateId = 1,
                LearningFlowType = LearningFlowType.LearningFlowOrderedType
            };
        }
    }
}
