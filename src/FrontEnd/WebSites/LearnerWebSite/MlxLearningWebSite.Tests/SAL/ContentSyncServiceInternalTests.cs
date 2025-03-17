// ***********************************************************************************
// <copyright file="ContentSyncServiceInternalTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.SAL
{
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Moq;
    using System.Threading.Tasks;
    using Xunit;

    public class ContentSyncServiceInternalTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly Mock<AsyncOperationOrchestrator> mockAsyncOperationOrchestrator;

        private readonly Mock<ConfigHelper> mockConfigHelper;

        private readonly int dummyUserId = -1;

        private readonly int dummyCourseId = 1;

        private readonly Mock<OfflineContentSyncJsonHelper> mockOfflineContentSyncJsonHelper;

        private readonly Mock<CourseUpdateAsyncProcessor> mockCourseUpdateAsyncProcessor;

        private ContentSyncServiceInternal contentSyncServiceInternal;

        public ContentSyncServiceInternalTests()
        {
            var mockCloudStorageHelper = TestMockFactory.GetMockCloudStorageHelper();

            mockConfigHelper = new Mock<ConfigHelper>();
            mockConfigHelper.Setup(mock => mock.IsOfflineCloud()).Returns(true);

            var mockQueueServiceProvider = new Mock<QueueServiceProvider>(mockCloudStorageHelper.Object);

            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockAsyncOperationOrchestrator = TestMockFactory.GetMockAsyncOrchestrator(mockDataAccessFactory, mockQueueServiceProvider, mockConfigHelper);
            var mockCacheBlobSas = new Mock<ICBlobSAS>();
            var mockSecureAccessHelper = new Mock<SecureAccessHelper>(mockCloudStorageHelper.Object, mockCacheBlobSas.Object);
            var mockCourseDataProvider = new Mock<CourseDataProvider>(mockSecureAccessHelper.Object, mockDataAccessFactory.Object, mockCloudStorageHelper.Object);
            mockOfflineContentSyncJsonHelper = new Mock<OfflineContentSyncJsonHelper>(mockDataAccessFactory.Object, mockCourseDataProvider.Object, mockCloudStorageHelper.Object, mockSecureAccessHelper.Object);
            mockCourseUpdateAsyncProcessor = new Mock<CourseUpdateAsyncProcessor>(new Mock<ILogger<CourseUpdateAsyncProcessor>>().Object, mockDataAccessFactory.Object, mockOfflineContentSyncJsonHelper.Object);
            contentSyncServiceInternal = new ContentSyncServiceInternal(new Mock<ILogger<ContentSyncServiceInternal>>().Object, mockDataAccessFactory.Object, mockAsyncOperationOrchestrator.Object, mockConfigHelper.Object, mockCourseUpdateAsyncProcessor.Object);
        }

        [Fact]
        public async Task DeleteCourseOnEdgeDevices_ValidCourse()
        {
            CourseDTO dummyCourse = new CourseDTO
            {
                CourseID = 1,
                ParentCourseId = 4,
                CourseRegistrationFlow = 2,
                CourseStartDate = new System.DateTime(1994, 10, 09),
                CourseName = "MCT Course",
                IsPublished = true
            };
            
            Mock<ICourse> courseDao = new Mock<ICourse>();
            courseDao.Setup(m => m.GetAsync(It.IsAny<int>(), It.IsAny<bool>())).ReturnsAsync(dummyCourse);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(null)).Returns(courseDao.Object);

            await contentSyncServiceInternal.DeleteCourseOnEdgeDevicesAsync(dummyCourse.CourseID, dummyUserId);

            mockAsyncOperationOrchestrator.Verify(mock => mock.ProcessAsync(It.IsAny<CourseUpdateAsyncProcessor>(), It.IsAny<CourseUpdateMessage>(), AsyncTaskActionType.CourseUpdate, false), Times.Once);
        }

        [Fact]
        public async Task DeleteCourseOnEdgeDevices_CourseNotPublished()
        {
            CourseDTO dummyCourse = new CourseDTO
            {
                CourseID = 1,
                ParentCourseId = 4,
                CourseRegistrationFlow = 2,
                CourseStartDate = new System.DateTime(1994, 10, 09),
                CourseName = "MCT Course",
                IsPublished = false
            };

            Mock<ICourse> courseDao = new Mock<ICourse>();
            courseDao.Setup(m => m.GetAsync(It.IsAny<int>(), It.IsAny<bool>())).ReturnsAsync(dummyCourse);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(null)).Returns(courseDao.Object);
            
            var ex = await Assert.ThrowsAsync<HttpException>(() => contentSyncServiceInternal.DeleteCourseOnEdgeDevicesAsync(dummyCourse.CourseID, dummyUserId));
            Assert.Equal("Attmepting to delete unpublished Course with Course Id - 1. So course delete operation does not need to take place on edge devices.", ex.Message);
        }

        [Fact]
        public async Task DeleteCourseOnEdgeDevices_NotOfflineCloud()
        {
            mockConfigHelper.Setup(mock => mock.IsOfflineCloud()).Returns(false);
            
            var ex = await Assert.ThrowsAsync<HttpException>(() => contentSyncServiceInternal.DeleteCourseOnEdgeDevicesAsync(dummyCourseId, dummyUserId));
            Assert.Equal("This is invalid Operation where OfflineCloud flag isn't enabled.", ex.Message);
        }
    }
}
