// <copyright file="UserProgressServiceTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.SAL
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.MCTEventFramework.Interface;
    using Microsoft.Learning.Mlx.MCTEventFramework.Models.MessageBody;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Moq;
    using Xunit;

    public class UserProgressServiceTests
    {
        private readonly Mock<AsyncOperationOrchestrator> mockAsyncOperationOrchestrator;
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;
        private readonly Mock<SecureAccessHelper> mockSecureAccessHelper;
        private readonly Mock<IEventProcessorClient> mockEventProcessorClient;
        private readonly Mock<ConfigHelper> mockConfigHelper;
        private readonly Mock<CourseCertificateGenerationAsyncProcessor> mockCourseCertificateGenerationAsyncProcessor;
        private readonly Mock<LearningPathCompletionUpdateAsyncProcessor> mockUpdateLearningPathCompletionAsyncProcessor;

        private readonly UserProgressService userProgressService;

        public UserProgressServiceTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockEventProcessorClient = new Mock<IEventProcessorClient>();
            mockConfigHelper = new Mock<ConfigHelper>();
            var cloudStorageHelperMock = TestMockFactory.GetMockCloudStorageHelper();
            var mockCacheBlobSas = new Mock<ICBlobSAS>();
            mockSecureAccessHelper = new Mock<SecureAccessHelper>(cloudStorageHelperMock.Object, mockCacheBlobSas.Object);
            var mockQueueServiceProvider = new Mock<QueueServiceProvider>(cloudStorageHelperMock.Object);
            mockAsyncOperationOrchestrator = TestMockFactory.GetMockAsyncOrchestrator(mockDataAccessFactory, mockQueueServiceProvider, new Mock<ConfigHelper>());
            var mockCertificateService = new Mock<ICertificateServiceInternal>();
            var mockLearningPathLearnerService = new Mock<ILearningPathLearnerServiceInternal>();
            mockCourseCertificateGenerationAsyncProcessor = new Mock<CourseCertificateGenerationAsyncProcessor>(new Mock<ILogger<CourseCertificateGenerationAsyncProcessor>>().Object, mockCertificateService.Object);
            mockUpdateLearningPathCompletionAsyncProcessor = new Mock<LearningPathCompletionUpdateAsyncProcessor>(new Mock<ILogger<LearningPathCompletionUpdateAsyncProcessor>>().Object, mockDataAccessFactory.Object, mockLearningPathLearnerService.Object);

            userProgressService = new UserProgressService(
                mockDataAccessFactory.Object,
                mockAsyncOperationOrchestrator.Object,
                mockSecureAccessHelper.Object,
                mockConfigHelper.Object,
                mockEventProcessorClient.Object,
                mockUpdateLearningPathCompletionAsyncProcessor.Object,
                mockCourseCertificateGenerationAsyncProcessor.Object);
        }

        [Fact]
        public async Task EnsureCompletionAndGetCertificateIfApplicable_Success_CourseComplete_NoExam_SendEventAsync()
        {
            var mockCourseDAO = new Mock<ICourse>();
            var mockLCADAO = new Mock<ILearnerCourseActivity>();
            CourseDTO course = new CourseDTO()
            {
                CourseID = 1,
                CourseRegistrationFlow = 2,
                ParentCourseId = 1,
                CourseName = "Test Course",
                CertificateStatus = (byte)CertificateStatus.CompletionStatus
            };
            mockCourseDAO.Setup(m => m.Get(1)).Returns(course);
            mockCourseDAO.Setup(m => m.GetAsync(1, It.IsAny<bool>())).ReturnsAsync(course);

            LearnerCourseCertificate learnerCourseCertificate = new LearnerCourseCertificate()
            {
                CertificateUrl = string.Empty,
                LearnerCourseCertificateStatus = 1,
                CourseCompletionStatus = (byte)CourseCompletionStatus.Completed
            };
            mockLCADAO.Setup(m => m.GetLearnerCourseCertificateAsync(1, 1)).ReturnsAsync(learnerCourseCertificate);
            LearnerCourseActivity dummyLearnerCourseProgress = new LearnerCourseActivity()
            {
                ChangeDatetime = DateTime.UtcNow,
                CertificateUrl = string.Empty
            };

            mockLCADAO.Setup(m => m.GetLearnerCourseActivity(1, 1)).Returns(dummyLearnerCourseProgress);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLCADAO.Object);
            var lmpMock = new Mock<ILearnerModuleProgress>();
            lmpMock.Setup(mock => mock.GetExamProgressForUserAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(new List<double>() { 100, 80 });

            mockDataAccessFactory.Setup(mock => mock.GetLearnerModuleProgressInstance(DatabaseType.MSSQL)).Returns(lmpMock.Object);
            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = TestMockFactory.GetMockLearnerModel();
            mockConfigHelper.Setup(mock => mock.ShouldSendModuleCompletionEvent()).Returns(true);
            mockConfigHelper.Setup(mock => mock.ShouldSendCourseCompletionEvent()).Returns(true);

            var eventParams = new Dictionary<string, object>()
            {
                { Constants.CourseItemId, new List<int>() { 1 } }
            };

            await userProgressService.EnsureCompletionAndGetCertificateIfApplicableAsync(TestMockFactory.GetMockLearnerModel(), 1, It.IsAny<string>(), true, false, eventParams, true);

            mockAsyncOperationOrchestrator.Verify(m => m.ProcessAsync(It.IsAny<CourseCertificateGenerationAsyncProcessor>(), It.IsAny<CourseCertificateGenerationMessage>(), AsyncTaskActionType.CourseCertificateGeneration, false), Times.Once);
            mockAsyncOperationOrchestrator.Verify(m => m.ProcessAsync(It.IsAny<LearningPathCompletionUpdateAsyncProcessor>(), It.IsAny<UpdateLearningPathCompletionMessage>(), AsyncTaskActionType.LearningPathCompletion, false), Times.Once);
            mockEventProcessorClient.Verify(mock => mock.SendModuleCompletionEvent(It.IsAny<ModuleCompletionEvent>()), Times.Once);
            mockEventProcessorClient.Verify(mock => mock.SendCourseCompletionEvent(It.IsAny<CourseCompletionEvent>()), Times.Once);
        }

        [Fact]
        public async Task EnsureCompletionAndGetCertificateIfApplicable_Success_CourseComplete_NoExam_DontSendEventAsync()
        {
            var mockCourseDAO = new Mock<ICourse>();
            var mockLCADAO = new Mock<ILearnerCourseActivity>();
            CourseDTO course = new CourseDTO()
            {
                CourseID = 1,
                CourseRegistrationFlow = 2,
                ParentCourseId = 1,
                CourseName = "Test Course",
                CertificateStatus = (byte)CertificateStatus.CompletionStatus
            };
            mockCourseDAO.Setup(m => m.GetAsync(1, It.IsAny<bool>())).ReturnsAsync(course);

            LearnerCourseCertificate learnerCourseCertificate = new LearnerCourseCertificate()
            {
                CertificateUrl = string.Empty,
                LearnerCourseCertificateStatus = 1,
                CourseCompletionStatus = (byte)CourseCompletionStatus.Completed
            };
            mockLCADAO.Setup(m => m.GetLearnerCourseCertificateAsync(1, 1)).ReturnsAsync(learnerCourseCertificate);
            LearnerCourseActivity dummyLearnerCourseProgress = new LearnerCourseActivity()
            {
                ChangeDatetime = DateTime.UtcNow,
                CertificateUrl = string.Empty
            };

            mockLCADAO.Setup(m => m.GetLearnerCourseActivity(1, 1)).Returns(dummyLearnerCourseProgress);

            var lmpMock = new Mock<ILearnerModuleProgress>();
            lmpMock.Setup(mock => mock.GetExamProgressForUserAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(new List<double>() { 100, 80 });

            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLCADAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearnerModuleProgressInstance(DatabaseType.MSSQL)).Returns(lmpMock.Object);

            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = TestMockFactory.GetMockLearnerModel();
            mockConfigHelper.Setup(mock => mock.ShouldSendModuleCompletionEvent()).Returns(true);
            mockConfigHelper.Setup(mock => mock.ShouldSendCourseCompletionEvent()).Returns(true);

            var eventParams = new Dictionary<string, object>()
            {
                { Constants.CourseItemId, new List<int>() { 1 } }
            };

            await userProgressService.EnsureCompletionAndGetCertificateIfApplicableAsync(TestMockFactory.GetMockLearnerModel(), 1, It.IsAny<string>(), true, false, eventParams, false);

            mockAsyncOperationOrchestrator.Verify(m => m.ProcessAsync(It.IsAny<CourseCertificateGenerationAsyncProcessor>(), It.IsAny<CourseCertificateGenerationMessage>(), AsyncTaskActionType.CourseCertificateGeneration, false), Times.Once);
            mockAsyncOperationOrchestrator.Verify(m => m.ProcessAsync(It.IsAny<LearningPathCompletionUpdateAsyncProcessor>(), It.IsAny<UpdateLearningPathCompletionMessage>(), AsyncTaskActionType.LearningPathCompletion, false), Times.Once);
            mockEventProcessorClient.Verify(mock => mock.SendModuleCompletionEvent(It.IsAny<ModuleCompletionEvent>()), Times.Never);
            mockEventProcessorClient.Verify(mock => mock.SendCourseCompletionEvent(It.IsAny<CourseCompletionEvent>()), Times.Never);
        }

        [Fact]
        public async Task EnsureCompletionAndGetCertificateIfApplicable_Success_CourseComplete_ExamPass_SendEventAsync()
        {
            var mockCourseDAO = new Mock<ICourse>();
            var mockLCADAO = new Mock<ILearnerCourseActivity>();
            CourseDTO course = new CourseDTO()
            {
                CourseID = 1,
                CourseRegistrationFlow = 2,
                ParentCourseId = 1,
                CourseName = "Test Course",
                CertificateStatus = (byte)CertificateStatus.CertificationQuiz
            };
            mockCourseDAO.Setup(m => m.Get(1)).Returns(course);
            mockCourseDAO.Setup(m => m.GetAsync(1, It.IsAny<bool>())).ReturnsAsync(course);

            LearnerCourseCertificate learnerCourseCertificate = new LearnerCourseCertificate()
            {
                CertificateUrl = string.Empty,
                LearnerCourseCertificateStatus = 1,
                CourseCompletionStatus = (byte)CourseCompletionStatus.Completed,
                ExamScore = 100
            };
            mockLCADAO.Setup(m => m.GetLearnerCourseCertificateAsync(1, 1)).ReturnsAsync(learnerCourseCertificate);
            LearnerCourseActivity dummyLearnerCourseProgress = new LearnerCourseActivity()
            {
                ChangeDatetime = DateTime.UtcNow,
                CertificateUrl = string.Empty
            };

            mockLCADAO.Setup(m => m.GetLearnerCourseActivity(1, 1)).Returns(dummyLearnerCourseProgress);
            var lmpMock = new Mock<ILearnerModuleProgress>();
            lmpMock.Setup(mock => mock.GetExamProgressForUserAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(new List<double>() { 100, 80 });
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLCADAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearnerModuleProgressInstance(DatabaseType.MSSQL)).Returns(lmpMock.Object);

            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = TestMockFactory.GetMockLearnerModel();
            mockConfigHelper.Setup(mock => mock.ShouldSendModuleCompletionEvent()).Returns(true);
            mockConfigHelper.Setup(mock => mock.ShouldSendCourseCompletionEvent()).Returns(true);

            var eventParams = new Dictionary<string, object>()
            {
                { Constants.CourseItemId, new List<int>() { 1 } }
            };

            await userProgressService.EnsureCompletionAndGetCertificateIfApplicableAsync(TestMockFactory.GetMockLearnerModel(), 1, It.IsAny<string>(), true, false, eventParams, true);
            mockAsyncOperationOrchestrator.Verify(m => m.ProcessAsync(It.IsAny<CourseCertificateGenerationAsyncProcessor>(), It.IsAny<CourseCertificateGenerationMessage>(), AsyncTaskActionType.CourseCertificateGeneration, false), Times.Once);
            mockAsyncOperationOrchestrator.Verify(m => m.ProcessAsync(It.IsAny<LearningPathCompletionUpdateAsyncProcessor>(), It.IsAny<UpdateLearningPathCompletionMessage>(), AsyncTaskActionType.LearningPathCompletion, false), Times.Once);
            mockEventProcessorClient.Verify(mock => mock.SendModuleCompletionEvent(It.IsAny<ModuleCompletionEvent>()), Times.Once);
            mockEventProcessorClient.Verify(mock => mock.SendCourseCompletionEvent(It.IsAny<CourseCompletionEvent>()), Times.Once);
        }

        [Fact]
        public async Task EnsureCompletionAndGetCertificateIfApplicable_Success_CourseComplete_ExamPass_DontSendEventAsync()
        {
            var mockCourseDAO = new Mock<ICourse>();
            var mockLCADAO = new Mock<ILearnerCourseActivity>();
            CourseDTO course = new CourseDTO()
            {
                CourseID = 1,
                CourseRegistrationFlow = 2,
                ParentCourseId = 1,
                CourseName = "Test Course",
                CertificateStatus = (byte)CertificateStatus.CertificationQuiz
            };
            mockCourseDAO.Setup(m => m.GetAsync(1, It.IsAny<bool>())).ReturnsAsync(course);

            LearnerCourseCertificate learnerCourseCertificate = new LearnerCourseCertificate()
            {
                CertificateUrl = string.Empty,
                LearnerCourseCertificateStatus = 1,
                CourseCompletionStatus = (byte)CourseCompletionStatus.Completed,
                ExamScore = 100
            };
            mockLCADAO.Setup(m => m.GetLearnerCourseCertificateAsync(1, 1)).ReturnsAsync(learnerCourseCertificate);

            LearnerCourseActivity dummyLearnerCourseProgress = new LearnerCourseActivity()
            {
                ChangeDatetime = DateTime.UtcNow,
                CertificateUrl = string.Empty
            };

            mockLCADAO.Setup(m => m.GetLearnerCourseActivity(1, 1)).Returns(dummyLearnerCourseProgress);
            var lmpMock = new Mock<ILearnerModuleProgress>();
            lmpMock.Setup(mock => mock.GetExamProgressForUserAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(new List<double>() { 100, 80 });

            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLCADAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearnerModuleProgressInstance(DatabaseType.MSSQL)).Returns(lmpMock.Object);

            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = TestMockFactory.GetMockLearnerModel();
            mockConfigHelper.Setup(mock => mock.ShouldSendModuleCompletionEvent()).Returns(true);
            mockConfigHelper.Setup(mock => mock.ShouldSendCourseCompletionEvent()).Returns(true);

            var eventParams = new Dictionary<string, object>()
            {
                { Constants.CourseItemId, new List<int>() { 1 } }
            };

            await userProgressService.EnsureCompletionAndGetCertificateIfApplicableAsync(TestMockFactory.GetMockLearnerModel(), 1, It.IsAny<string>(), true, true, eventParams, false);

            mockAsyncOperationOrchestrator.Verify(m => m.ProcessAsync(It.IsAny<CourseCertificateGenerationAsyncProcessor>(), It.IsAny<CourseCertificateGenerationMessage>(), AsyncTaskActionType.CourseCertificateGeneration, false), Times.Once);
            mockAsyncOperationOrchestrator.Verify(m => m.ProcessAsync(It.IsAny<LearningPathCompletionUpdateAsyncProcessor>(), It.IsAny<UpdateLearningPathCompletionMessage>(), AsyncTaskActionType.LearningPathCompletion, false), Times.Once);
            mockEventProcessorClient.Verify(mock => mock.SendModuleCompletionEvent(It.IsAny<ModuleCompletionEvent>()), Times.Never);
            mockEventProcessorClient.Verify(mock => mock.SendCourseCompletionEvent(It.IsAny<CourseCompletionEvent>()), Times.Never);
        }

        [Fact]
        public async Task EnsureCompletionAndGetCertificateIfApplicable_Success_CourseInComplete_NoExam_SendEventAsync()
        {
            var mockCourseDAO = new Mock<ICourse>();
            var mockLCADAO = new Mock<ILearnerCourseActivity>();
            CourseDTO course = new CourseDTO()
            {
                CourseID = 1,
                CourseRegistrationFlow = 2,
                ParentCourseId = 1,
                CourseName = "Test Course",
                CertificateStatus = (byte)CertificateStatus.CompletionStatus
            };
            mockCourseDAO.Setup(m => m.Get(1)).Returns(course);
            mockCourseDAO.Setup(m => m.GetAsync(1, It.IsAny<bool>())).ReturnsAsync(course);

            LearnerCourseCertificate learnerCourseCertificate = new LearnerCourseCertificate()
            {
                CertificateUrl = string.Empty,
                LearnerCourseCertificateStatus = 1,
                CourseCompletionStatus = (byte)CourseCompletionStatus.NotCompleted
            };
            mockLCADAO.Setup(m => m.GetLearnerCourseCertificateAsync(1, 1)).ReturnsAsync(learnerCourseCertificate);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLCADAO.Object);

            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = TestMockFactory.GetMockLearnerModel();
            mockConfigHelper.Setup(mock => mock.ShouldSendModuleCompletionEvent()).Returns(true);
            mockConfigHelper.Setup(mock => mock.ShouldSendCourseCompletionEvent()).Returns(true);

            var eventParams = new Dictionary<string, object>()
            {
                { Constants.CourseItemId, new List<int>() { 1 } }
            };

            await userProgressService.EnsureCompletionAndGetCertificateIfApplicableAsync(TestMockFactory.GetMockLearnerModel(), 1, It.IsAny<string>(), true, false, eventParams, true);

            mockAsyncOperationOrchestrator.Verify(m => m.ProcessAsync(It.IsAny<CourseCertificateGenerationAsyncProcessor>(), It.IsAny<CourseCertificateGenerationMessage>(), AsyncTaskActionType.CourseCertificateGeneration, false), Times.Never);
            mockAsyncOperationOrchestrator.Verify(m => m.ProcessAsync(It.IsAny<LearningPathCompletionUpdateAsyncProcessor>(), It.IsAny<UpdateLearningPathCompletionMessage>(), AsyncTaskActionType.LearningPathCompletion, false), Times.Never);
            mockEventProcessorClient.Verify(mock => mock.SendModuleCompletionEvent(It.IsAny<ModuleCompletionEvent>()), Times.Once);
            mockEventProcessorClient.Verify(mock => mock.SendCourseCompletionEvent(It.IsAny<CourseCompletionEvent>()), Times.Never);
        }

        [Fact]
        public async Task EnsureCompletionAndGetCertificateIfApplicable_Success_CourseComplete_NoExam_SendEvent_NoCourseCompletionLogAsync()
        {
            var mockCourseDAO = new Mock<ICourse>();
            var mockLCADAO = new Mock<ILearnerCourseActivity>();
            CourseDTO course = new CourseDTO()
            {
                CourseID = 1,
                CourseRegistrationFlow = 2,
                ParentCourseId = 1,
                CourseName = "Test Course",
                CertificateStatus = (byte)CertificateStatus.CompletionStatus
            };
            mockCourseDAO.Setup(m => m.GetAsync(It.IsAny<int>(), It.IsAny<bool>())).ReturnsAsync(course);

            LearnerCourseCertificate learnerCourseCertificate = new LearnerCourseCertificate()
            {
                CertificateUrl = string.Empty,
                LearnerCourseCertificateStatus = 1,
                CourseCompletionStatus = (byte)CourseCompletionStatus.Completed
            };
            mockLCADAO.Setup(m => m.GetLearnerCourseCertificateAsync(1, 1)).ReturnsAsync(learnerCourseCertificate);

            LearnerCourseActivity dummyLearnerCourseProgress = new LearnerCourseActivity()
            {
                ChangeDatetime = DateTime.UtcNow,
                CertificateUrl = string.Empty
            };

            mockLCADAO.Setup(m => m.GetLearnerCourseActivity(1, 1)).Returns(dummyLearnerCourseProgress);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLCADAO.Object);
            var lmpMock = new Mock<ILearnerModuleProgress>();
            lmpMock.Setup(mock => mock.GetExamProgressForUserAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(new List<double>() { 100, 80 });

            mockDataAccessFactory.Setup(mock => mock.GetLearnerModuleProgressInstance(DatabaseType.MSSQL)).Returns(lmpMock.Object);
            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = TestMockFactory.GetMockLearnerModel();
            mockConfigHelper.Setup(mock => mock.ShouldSendModuleCompletionEvent()).Returns(true);
            mockConfigHelper.Setup(mock => mock.ShouldSendCourseCompletionEvent()).Returns(true);

            var eventParams = new Dictionary<string, object>()
            {
                { Constants.CourseItemId, new List<int>() { 1 } }
            };

            await userProgressService.EnsureCompletionAndGetCertificateIfApplicableAsync(TestMockFactory.GetMockLearnerModel(), 1, It.IsAny<string>(), false, false, eventParams, true);
            mockAsyncOperationOrchestrator.Verify(m => m.ProcessAsync(It.IsAny<CourseCertificateGenerationAsyncProcessor>(), It.IsAny<CourseCertificateGenerationMessage>(), AsyncTaskActionType.CourseCertificateGeneration, false), Times.Once);
            mockAsyncOperationOrchestrator.Verify(m => m.ProcessAsync(It.IsAny<LearningPathCompletionUpdateAsyncProcessor>(), It.IsAny<UpdateLearningPathCompletionMessage>(), AsyncTaskActionType.LearningPathCompletion, false), Times.Never);
            mockEventProcessorClient.Verify(mock => mock.SendModuleCompletionEvent(It.IsAny<ModuleCompletionEvent>()), Times.Never);
            mockEventProcessorClient.Verify(mock => mock.SendCourseCompletionEvent(It.IsAny<CourseCompletionEvent>()), Times.Never);
        }


        [Fact]
        public async Task GetCurrentLearnerCourseProgress_AverageAndMaximumScoreCalculation()
        {
            var mockLCADAO = new Mock<ILearnerCourseActivity>();
            var mockLMPDAO = new Mock<ILearnerModuleProgress>();

            LearnerCourseActivity dummyLearnerCourseProgress = new LearnerCourseActivity()
            {
                ChangeDatetime = DateTime.UtcNow,
                CertificateUrl = string.Empty
            };
            mockLCADAO.Setup(m => m.GetLearnerCourseActivity(1, 1)).Returns(dummyLearnerCourseProgress);
            mockLMPDAO.Setup(mock => mock.GetExamProgressForUserAsync(1, 1)).ReturnsAsync(new List<double>() { 100, 80 });
            mockDataAccessFactory.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLCADAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearnerModuleProgressInstance(DatabaseType.MSSQL)).Returns(mockLMPDAO.Object);

            LearnerCourseCertificateProgress learnerCourseProgress = await userProgressService.GetCurrentLearnerCourseProgressAsync(1, 1);
            Assert.Equal(90, learnerCourseProgress.AverageExamScore);
            Assert.Equal(100, learnerCourseProgress.MaximumExamScore);
        }

        [Fact]
        public async Task SendCourseCompletionEvent_Success()
        {
            int courseId = 2;
            var mockConfigHelper = new Mock<ConfigHelper>();
            var mockCourse = new Mock<ICourse>();
            var mockCourseDTO = new Mock<CourseDTO>();

            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourse.Object);
            mockCourse.Setup(mock => mock.Get(It.IsAny<int>())).Returns(mockCourseDTO.Object);
            mockConfigHelper.Setup(mock => mock.ShouldSendCourseCompletionEvent()).Returns(true);

            userProgressService.SendCourseCompletionEvent(TestConstants.SuperAdmin, courseId, null, false);
        }
    }
}
