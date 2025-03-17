// ***********************************************************************************
// <copyright file="LearningPathCourseUserAdditionAsyncProcessorTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.SAL.AsyncOperationProvider
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.NotificationLayer.Implementation;
    using Moq;
    using Newtonsoft.Json;
    using Xunit;

    /// <summary>
    /// Unit tests for LearningPathCourseUserAdditionAsyncProcessorTests class.
    /// </summary>
    public class LearningPathCourseUserAdditionAsyncProcessorTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;
        private readonly Mock<EditCourseHelper> mockEditCourseHelper;
        private readonly Mock<UserDataImportHelper> mockUserDataImportHelper;
        private readonly LearningPathCourseUserAdditionAsyncProcessor learningPathCourseUserAdditionAsyncProcessor;

        public LearningPathCourseUserAdditionAsyncProcessorTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            var mockConfigHelper = new Mock<ConfigHelper>();
            var mockCloudStorageHelper = TestMockFactory.GetMockCloudStorageHelper();
            var mockQueueServiceProvider = new Mock<QueueServiceProvider>(mockCloudStorageHelper.Object);
            var mockAsyncOrchestrator = TestMockFactory.GetMockAsyncOrchestrator(mockDataAccessFactory, mockQueueServiceProvider, mockConfigHelper);

            var mockManageUser = new Mock<IManageUserService>();
            var mockUserAdditionAsyncProcessor = new Mock<UserAdditionAsyncProcessor>(new Mock<ILogger<UserAdditionAsyncProcessor>>().Object, mockDataAccessFactory.Object);
            var mockSmartGroupOperationHelper = new Mock<SmartGroupOperationHelper>(new Mock<ILogger<SmartGroupOperationHelper>>().Object, mockDataAccessFactory.Object);
            var mockSmartGroupUserUpdationAsyncProcessor = new Mock<SmartGroupUserUpdationAsyncProcessor>(new Mock<ILogger<SmartGroupUserUpdationAsyncProcessor>>().Object, mockDataAccessFactory.Object, mockSmartGroupOperationHelper.Object);
            mockUserDataImportHelper = new Mock<UserDataImportHelper>(new Mock<ILogger<UserDataImportHelper>>().Object, mockDataAccessFactory.Object, mockAsyncOrchestrator.Object, mockUserAdditionAsyncProcessor.Object, mockSmartGroupUserUpdationAsyncProcessor.Object, mockManageUser.Object);
            
            Mock<NotificationProcessorFactory> mockNotificationProcessorFactory = new Mock<NotificationProcessorFactory>(new Mock<ILogger<NotificationProcessorFactory>>().Object, mockDataAccessFactory.Object, mockConfigHelper.Object);
            var mockNotificationHelper = new Mock<NotificationHelper>(mockDataAccessFactory.Object, mockNotificationProcessorFactory.Object, mockConfigHelper.Object);

            mockEditCourseHelper = new Mock<EditCourseHelper>(
                mockDataAccessFactory.Object,
                mockUserDataImportHelper.Object,
                mockNotificationHelper.Object);
            learningPathCourseUserAdditionAsyncProcessor = new LearningPathCourseUserAdditionAsyncProcessor(new Mock<ILogger<LearningPathCourseUserAdditionAsyncProcessor>>().Object, mockDataAccessFactory.Object, mockEditCourseHelper.Object);
        }

        [Fact]
        public async Task ProcessLearningPathCourseUserAddition_Valid_Method_Invoke()
        {
            var mockLearningPathUserDao = new Mock<ILearningPathUser>();
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathUserDao.Object);

            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.LearningPathCourseUserAddition,
                Content = JsonConvert.SerializeObject(new LearningPathCourseUserAdditionMessage
                {
                    CourseIds = new List<int>() { 1, 2 },
                    LearningPathId = 1,
                    Contacts = new List<string>() { TestConstants.TestEmail1 },
                    AdminUser = TestConstants.LearningPathAdmin
                })
            };

            await learningPathCourseUserAdditionAsyncProcessor.ExecuteAsync(queueMessage);

            mockLearningPathUserDao.Verify(mock => mock.AddLearningPathUsers(1, It.IsAny<List<string>>()), Times.Once());
            mockEditCourseHelper.Verify(mock => mock.AddUsersToCourse(1, It.IsAny<string>(), TestConstants.LearningPathAdmin.Id, It.IsAny<int?>()), Times.Once());
            mockEditCourseHelper.Verify(mock => mock.AddUsersToCourse(2, It.IsAny<string>(), TestConstants.LearningPathAdmin.Id, It.IsAny<int?>()), Times.Once());
        }
    }
}
