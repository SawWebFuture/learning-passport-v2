// ***********************************************************************************
// <copyright file="AsyncOperationOrchestratorTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.SAL.AsyncOperationProvider
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;

    using Moq;

    using Newtonsoft.Json;

    using Xunit;

    /// <summary>
    /// Unit tests for AsyncOperationOrchestrator class.
    /// </summary>
    public class AsyncOperationOrchestratorTests
    {
        private readonly AsyncOperationOrchestrator asyncOperationOrchestrator;
        private readonly Mock<QueueServiceProvider> mockQueueServiceProvider;
        private readonly Mock<ConfigHelper> mockConfigHelper;
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        public AsyncOperationOrchestratorTests()
        {
            var mockCloudStorageHelper = TestMockFactory.GetMockCloudStorageHelper();
            mockQueueServiceProvider = new Mock<QueueServiceProvider>(mockCloudStorageHelper.Object);
            mockConfigHelper = new Mock<ConfigHelper>();
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            asyncOperationOrchestrator = new AsyncOperationOrchestrator(mockQueueServiceProvider.Object, mockConfigHelper.Object, mockDataAccessFactory.Object);
        }

        [Fact]
        public async Task Process_QueueDisabled_Valid_UserAddition_Invoke()
        {
            mockConfigHelper.Setup(mock => mock.GetAsyncDisabled()).Returns(true);
            var mockUserAdditionAsyncProcessor = new Mock<UserAdditionAsyncProcessor>(new Mock<ILogger<UserAdditionAsyncProcessor>>().Object, mockDataAccessFactory.Object);
            await asyncOperationOrchestrator.ProcessAsync(mockUserAdditionAsyncProcessor.Object, null, AsyncTaskActionType.AddUsers);
            mockUserAdditionAsyncProcessor.Verify(mock => mock.ExecuteAsync(It.IsAny<AsyncTaskExecutorMessage>()), Times.Once());
        }

        [Fact]
        public async Task Process_QueueDisabled_Valid_SmartGroupUserUpdation_Invoke()
        {
            mockConfigHelper.Setup(mock => mock.IsHubDevice()).Returns(true);
            var mockSmartGroupOperationHelper = new Mock<SmartGroupOperationHelper>(new Mock<ILogger<SmartGroupOperationHelper>>().Object, mockDataAccessFactory.Object);
            var mockSmartGroupUserUpdationAsyncProcessor = new Mock<SmartGroupUserUpdationAsyncProcessor>(new Mock<ILogger<SmartGroupUserUpdationAsyncProcessor>>().Object, mockDataAccessFactory.Object, mockSmartGroupOperationHelper.Object);
            await asyncOperationOrchestrator.ProcessAsync(mockSmartGroupUserUpdationAsyncProcessor.Object, null, AsyncTaskActionType.SmartGroupUserUpdation);
            mockSmartGroupUserUpdationAsyncProcessor.Verify(mock => mock.ExecuteAsync(It.IsAny<AsyncTaskExecutorMessage>()), Times.Once());
        }

        [Fact]
        public async Task Process_AsyncFlagDisabled_Valid_UserContentProgressDeletion_Invoke()
        {
            mockConfigHelper.Setup(mock => mock.GetAsyncDisabled()).Returns(true);
            mockConfigHelper.Setup(mock => mock.IsHubDevice()).Returns(false);
            var mockQueue = new Mock<IQueue>();
            mockQueueServiceProvider.Setup(mock => mock.GetQueueService(It.IsAny<QueueType>())).Returns(mockQueue.Object);
            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.UserContentProgressDeletion,
                Content = JsonConvert.SerializeObject(null)
            };
            var mockUserContentProgressDeletionAsyncProcessor = new Mock<UserContentProgressDeletionAsyncProcessor>(new Mock<ILogger<UserContentProgressDeletionAsyncProcessor>>().Object, mockDataAccessFactory.Object);

            var mockJobProgressDao = new Mock<IAsyncJobProgress>();
            mockDataAccessFactory.Setup(mock => mock.GetAsyncJobProgressInstance(DatabaseType.MSSQL)).Returns(mockJobProgressDao.Object);
            await asyncOperationOrchestrator.ProcessAsync(mockUserContentProgressDeletionAsyncProcessor.Object, queueMessage, AsyncTaskActionType.UserContentProgressDeletion);
            mockUserContentProgressDeletionAsyncProcessor.Verify(mock => mock.ExecuteAsync(It.IsAny<AsyncTaskExecutorMessage>()), Times.Never());
            mockJobProgressDao.Verify(mock => mock.AddJobAsync(queueMessage, Guid.NewGuid()), Times.Never());
        }

        [Fact]
        public async Task Process_AsyncFlagDisabled_Valid_SmartGroupUserUpdation_Invoke()
        {
            mockConfigHelper.Setup(mock => mock.GetAsyncDisabled()).Returns(true);
            mockConfigHelper.Setup(mock => mock.IsHubDevice()).Returns(false);
            var mockQueue = new Mock<IQueue>();
            mockQueueServiceProvider.Setup(mock => mock.GetQueueService(It.IsAny<QueueType>())).Returns(mockQueue.Object);
            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.SmartGroupUserUpdation,
                Content = JsonConvert.SerializeObject(null)
            };

            var mockSmartGroupOperationHelper = new Mock<SmartGroupOperationHelper>(new Mock<ILogger<SmartGroupOperationHelper>>().Object, mockDataAccessFactory.Object);
            var mockSmartGroupUserUpdationAsyncProcessor = new Mock<SmartGroupUserUpdationAsyncProcessor>(new Mock<ILogger<SmartGroupUserUpdationAsyncProcessor>>().Object, mockDataAccessFactory.Object, mockSmartGroupOperationHelper.Object);
            var mockJobProgressDao = new Mock<IAsyncJobProgress>();
            mockDataAccessFactory.Setup(mock => mock.GetAsyncJobProgressInstance(DatabaseType.MSSQL)).Returns(mockJobProgressDao.Object);
            await asyncOperationOrchestrator.ProcessAsync(mockSmartGroupUserUpdationAsyncProcessor.Object, queueMessage, AsyncTaskActionType.SmartGroupUserUpdation);
            mockSmartGroupUserUpdationAsyncProcessor.Verify(mock => mock.ExecuteAsync(It.IsAny<AsyncTaskExecutorMessage>()), Times.Never());
            mockJobProgressDao.Verify(mock => mock.AddJobAsync(queueMessage, Guid.NewGuid()), Times.Never());
        }

        [Fact]
        public async Task Process_QueueEnabled_Valid_SmartGroupUserUpdation_Invoke()
        {
            mockConfigHelper.Setup(mock => mock.IsHubDevice()).Returns(false);
            var mockQueue = new Mock<IQueue>();
            mockQueueServiceProvider.Setup(mock => mock.GetQueueService(It.IsAny<QueueType>())).Returns(mockQueue.Object);
            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.SmartGroupUserUpdation,
                Content = JsonConvert.SerializeObject(null)
            };

            var mockJobProgressDao = new Mock<IAsyncJobProgress>();
            mockDataAccessFactory.Setup(mock => mock.GetAsyncJobProgressInstance(DatabaseType.MSSQL)).Returns(mockJobProgressDao.Object);
            var mockSmartGroupOperationHelper = new Mock<SmartGroupOperationHelper>(new Mock<ILogger<SmartGroupOperationHelper>>().Object, mockDataAccessFactory.Object);
            var mockSmartGroupUserUpdationAsyncProcessor = new Mock<SmartGroupUserUpdationAsyncProcessor>(new Mock<ILogger<SmartGroupUserUpdationAsyncProcessor>>().Object, mockDataAccessFactory.Object, mockSmartGroupOperationHelper.Object);
            await asyncOperationOrchestrator.ProcessAsync(mockSmartGroupUserUpdationAsyncProcessor.Object, queueMessage, AsyncTaskActionType.SmartGroupUserUpdation);

            mockQueue.Verify(mock => mock.InsertIntoQueue(It.IsAny<string>(), It.IsAny<string>()), Times.Once());
            mockSmartGroupUserUpdationAsyncProcessor.Verify(mock => mock.ExecuteAsync(It.IsAny<AsyncTaskExecutorMessage>()), Times.Never());
        }

        [Fact]
        public async Task Process_QueueDisabled_Valid_GroupLearningPathAddition_Invoke()
        {
            mockConfigHelper.Setup(mock => mock.GetAsyncDisabled()).Returns(true);
            var mockGroupLearningPathAdditionAsyncProcessor = new Mock<GroupLearningPathUpdationAsyncProcessor>(new Mock<ILogger<GroupLearningPathUpdationAsyncProcessor>>().Object, mockDataAccessFactory.Object);
            await asyncOperationOrchestrator.ProcessAsync(mockGroupLearningPathAdditionAsyncProcessor.Object, null, AsyncTaskActionType.UpdateLearningPathsInGroup);
            mockGroupLearningPathAdditionAsyncProcessor.Verify(mock => mock.ExecuteAsync(It.IsAny<AsyncTaskExecutorMessage>()), Times.Once());
        }

        [Fact]
        public async Task Process_QueueDisabled_Valid_CourseDeletion_Invoke()
        {
            mockConfigHelper.Setup(mock => mock.GetAsyncDisabled()).Returns(true);
            var mockCourseDeletionAsyncProcessor = new Mock<CourseDeletionAsyncProcessor>(new Mock<ILogger<CourseDeletionAsyncProcessor>>().Object, mockDataAccessFactory.Object);
            await asyncOperationOrchestrator.ProcessAsync(mockCourseDeletionAsyncProcessor.Object, null, AsyncTaskActionType.DeleteCourse);
            mockCourseDeletionAsyncProcessor.Verify(mock => mock.ExecuteAsync(It.IsAny<AsyncTaskExecutorMessage>()), Times.Once());
        }

        [Fact]
        public async Task Process_QueueDisabled_Valid_LearningPathCourseAssignment_Invoke()
        {
            mockConfigHelper.Setup(mock => mock.GetAsyncDisabled()).Returns(true);
            var mockLearningPathCourseAssignmentAsyncProcessor = new Mock<LearningPathCourseAssignmentAsyncProcessor>(new Mock<ILogger<LearningPathCourseAssignmentAsyncProcessor>>().Object, mockDataAccessFactory.Object);
            await asyncOperationOrchestrator.ProcessAsync(mockLearningPathCourseAssignmentAsyncProcessor.Object, null, AsyncTaskActionType.LearningPathCourseAddition);
            mockLearningPathCourseAssignmentAsyncProcessor.Verify(mock => mock.ExecuteAsync(It.IsAny<AsyncTaskExecutorMessage>()), Times.Once());
        }

        [Fact]
        public async Task Process_QueueDisabled_Valid_UserDeletion_Invoke()
        {
            mockConfigHelper.Setup(mock => mock.GetAsyncDisabled()).Returns(true);
            var mockUserDeletionAsyncProcessor = new Mock<UserDeletionAsyncProcessor>(new Mock<ILogger<UserDeletionAsyncProcessor>>().Object, mockDataAccessFactory.Object);
            await asyncOperationOrchestrator.ProcessAsync(mockUserDeletionAsyncProcessor.Object, null, AsyncTaskActionType.DeleteUsers);
            mockUserDeletionAsyncProcessor.Verify(mock => mock.ExecuteAsync(It.IsAny<AsyncTaskExecutorMessage>()), Times.Once());
        }

        [Fact]
        public async Task Process_QueueDisabled_Valid_GroupCourseAddition_Invoke()
        {
            mockConfigHelper.Setup(mock => mock.GetAsyncDisabled()).Returns(true);
            var mockGroupCourseAdditionAsyncProcessor = new Mock<GroupCourseUserAdditionAsyncProcessor>(new Mock<ILogger<GroupCourseUserAdditionAsyncProcessor>>().Object, mockDataAccessFactory.Object);
            await asyncOperationOrchestrator.ProcessAsync(mockGroupCourseAdditionAsyncProcessor.Object, null, AsyncTaskActionType.AddCoursesToGroup);
            mockGroupCourseAdditionAsyncProcessor.Verify(mock => mock.ExecuteAsync(It.IsAny<AsyncTaskExecutorMessage>()), Times.Once());
        }

        [Fact]
        public async Task Process_QueueEnabled_Valid_UserDeletion_Invoke()
        {
            mockConfigHelper.Setup(mock => mock.GetAsyncDisabled()).Returns(false);
            var mockQueue = new Mock<IQueue>();
            mockQueueServiceProvider.Setup(mock => mock.GetQueueService(It.IsAny<QueueType>())).Returns(mockQueue.Object);
            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.DeleteUsers,
                Content = JsonConvert.SerializeObject(null)
            };

            var mockJobProgressDao = new Mock<IAsyncJobProgress>();
            mockDataAccessFactory.Setup(mock => mock.GetAsyncJobProgressInstance(DatabaseType.MSSQL)).Returns(mockJobProgressDao.Object);
            var mockUserDeletionAsyncProcessor = new Mock<UserDeletionAsyncProcessor>(new Mock<ILogger<UserDeletionAsyncProcessor>>().Object, mockDataAccessFactory.Object);
            await asyncOperationOrchestrator.ProcessAsync(mockUserDeletionAsyncProcessor.Object, queueMessage, AsyncTaskActionType.DeleteUsers);
            mockQueue.Verify(mock => mock.InsertIntoQueue(It.IsAny<string>(), It.IsAny<string>()), Times.Once());
        }

        [Fact]
        public async Task Process_QueueDisabled_Valid_CourseCertificateGeneration_Invoke()
        {
            mockConfigHelper.Setup(mock => mock.IsHubDevice()).Returns(true);
            var mockCertificateService = new Mock<ICertificateServiceInternal>();
            var mockCourseCertificateGenerationAsyncProcessor = new Mock<CourseCertificateGenerationAsyncProcessor>(new Mock<ILogger<CourseCertificateGenerationAsyncProcessor>>().Object, mockCertificateService.Object);
            await asyncOperationOrchestrator.ProcessAsync(mockCourseCertificateGenerationAsyncProcessor.Object, null, AsyncTaskActionType.CourseCertificateGeneration);
            mockCourseCertificateGenerationAsyncProcessor.Verify(mock => mock.ExecuteAsync(It.IsAny<AsyncTaskExecutorMessage>()), Times.Once());
        }

        [Fact]
        public async Task Process_QueueEnabled_Valid_CourseCertificateGeneration_Invoke()
        {
            mockConfigHelper.Setup(mock => mock.IsHubDevice()).Returns(false);
            var mockQueue = new Mock<IQueue>();
            mockQueueServiceProvider.Setup(mock => mock.GetQueueService(It.IsAny<QueueType>())).Returns(mockQueue.Object);
            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.DeleteUsers,
                Content = JsonConvert.SerializeObject(null)
            };

            var mockCertificateService = new Mock<ICertificateServiceInternal>();
            var mockCourseCertificateGenerationAsyncProcessor = new Mock<CourseCertificateGenerationAsyncProcessor>(new Mock<ILogger<CourseCertificateGenerationAsyncProcessor>>().Object, mockCertificateService.Object);
            var mockJobProgressDao = new Mock<IAsyncJobProgress>();
            mockDataAccessFactory.Setup(mock => mock.GetAsyncJobProgressInstance(DatabaseType.MSSQL)).Returns(mockJobProgressDao.Object);
            await asyncOperationOrchestrator.ProcessAsync(mockCourseCertificateGenerationAsyncProcessor.Object, null, AsyncTaskActionType.CourseCertificateGeneration);
            mockQueue.Verify(mock => mock.InsertIntoQueue(It.IsAny<string>(), It.IsAny<string>()), Times.Once());
        }

        [Fact]
        public async Task Process_QueueDisabled_Valid_LearningPathCertificateGeneration_Invoke()
        {
            mockConfigHelper.Setup(mock => mock.IsHubDevice()).Returns(true);
            var mockCertificateService = new Mock<ICertificateServiceInternal>();
            var mockLearningPathCertificateGenerationAsyncProcessor = new Mock<LearningPathCertificateGenerationAsyncProcessor>(new Mock<ILogger<LearningPathCertificateGenerationAsyncProcessor>>().Object, mockCertificateService.Object);
            await asyncOperationOrchestrator.ProcessAsync(mockLearningPathCertificateGenerationAsyncProcessor.Object, null, AsyncTaskActionType.LearningPathCertificateGeneration);
            mockLearningPathCertificateGenerationAsyncProcessor.Verify(mock => mock.ExecuteAsync(It.IsAny<AsyncTaskExecutorMessage>()), Times.Once());
        }

        [Fact]
        public async Task Process_QueueEnabled_Valid_LearningPathCertificateGeneration_Invoke()
        {
            mockConfigHelper.Setup(mock => mock.IsHubDevice()).Returns(false);
            var mockQueue = new Mock<IQueue>();
            mockQueueServiceProvider.Setup(mock => mock.GetQueueService(It.IsAny<QueueType>())).Returns(mockQueue.Object);
            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.LearningPathCertificateGeneration,
                Content = JsonConvert.SerializeObject(null)
            };

            var mockCertificateService = new Mock<ICertificateServiceInternal>();
            var mockLearningPathCertificateGenerationAsyncProcessor = new Mock<LearningPathCertificateGenerationAsyncProcessor>(new Mock<ILogger<LearningPathCertificateGenerationAsyncProcessor>>().Object, mockCertificateService.Object);
            var mockJobProgressDao = new Mock<IAsyncJobProgress>();
            mockDataAccessFactory.Setup(mock => mock.GetAsyncJobProgressInstance(DatabaseType.MSSQL)).Returns(mockJobProgressDao.Object);
            await asyncOperationOrchestrator.ProcessAsync(mockLearningPathCertificateGenerationAsyncProcessor.Object, null, AsyncTaskActionType.LearningPathCertificateGeneration);
            mockQueue.Verify(mock => mock.InsertIntoQueue(It.IsAny<string>(), It.IsAny<string>()), Times.Once());
        }
    }
}