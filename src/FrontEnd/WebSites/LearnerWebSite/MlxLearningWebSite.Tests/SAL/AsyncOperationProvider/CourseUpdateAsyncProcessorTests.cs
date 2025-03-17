// <copyright file="CourseUpdateAsyncProcessorTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.SAL.AsyncOperationProvider
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Azure.Storage.Blob;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.ServiceContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.StAL;
    using Moq;
    using Newtonsoft.Json;
    using Xunit;

    /// <summary>
    /// CourseUpdateAsyncProcessor Tests
    /// </summary>
    public class CourseUpdateAsyncProcessorTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;
        private readonly Mock<SecureAccessHelper> mockSecureAccessHelper;
        private readonly Mock<CloudStorageHelper> mockCloudStorageHelper;
        private readonly Mock<CourseDataProvider> mockCourseDataProvider;
        private OfflineContentSyncJsonHelper offlineContentSyncJsonHelper;
        private CourseUpdateAsyncProcessor courseUpdateAsyncProcessor;

        public CourseUpdateAsyncProcessorTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockCloudStorageHelper = TestMockFactory.GetMockCloudStorageHelper();
            var mockCacheBlobSas = new Mock<ICBlobSAS>();

            mockSecureAccessHelper = new Mock<SecureAccessHelper>(mockCloudStorageHelper.Object, mockCacheBlobSas.Object);
            mockCourseDataProvider = new Mock<CourseDataProvider>(mockSecureAccessHelper.Object, mockDataAccessFactory.Object, mockCloudStorageHelper.Object);
            offlineContentSyncJsonHelper = new OfflineContentSyncJsonHelper(mockDataAccessFactory.Object, mockCourseDataProvider.Object, mockCloudStorageHelper.Object, mockSecureAccessHelper.Object);
            courseUpdateAsyncProcessor = new CourseUpdateAsyncProcessor(new Mock<ILogger<CourseUpdateAsyncProcessor>>().Object, mockDataAccessFactory.Object, offlineContentSyncJsonHelper);
        }

        [Fact]
        public async Task ProcessCourseUpdate_Valid_Method_Invoke()
        {
            var mockOfflineContent = new Mock<IOfflineContent>();
            mockDataAccessFactory.Setup(mock => mock.GetOfflineContentInstance(It.IsAny<DatabaseType>())).Returns(mockOfflineContent.Object);

            var validLesson = new CourseContentItem
            { 
                Data = new LessonResult 
                    { 
                        Id = 1, 
                        Title = "Valid Lesson", 
                        Url = "http://validLesson.url",
                        LessonType = "1"
                    }
            };

            mockCourseDataProvider.Setup(c => c.GetCourseLessonsAsync(123, true, -1, It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(Task.FromResult(new List<CourseContentItem>() { validLesson }));
            mockCourseDataProvider.Setup(c => c.GetCourseQuizzesAsync(true, -1, 123)).Returns(Task.FromResult(new List<CourseContentItem>()));

            AsyncTaskExecutorMessage message = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.CourseUpdate,
                MessageId = "1d0b5949-6510-42d6-97db-9fb867d97269",
                Content = JsonConvert.SerializeObject(new CourseUpdateMessage
                {
                    CourseId = 123,
                    Action = CourseAction.Created
                })
            };

            CourseDTO course = new CourseDTO
            {
                CourseID = 123,
                ParentCourseId = 4,
                CourseRegistrationFlow = 2,
                CourseStartDate = new System.DateTime(1994, 10, 09),
                CourseName = "MCT Course",
                Uuid = System.Guid.Parse("1d0b5949-6510-42d6-97db-9fb867d97269")
            };

            Offer offer = new Offer
            {
                Uuid = System.Guid.Parse("1d0b5949-6510-42d6-97db-9fb867d97269"),
                OfferName = "MCT Category"
            };

            var mockDataProvider = new Mock<ICourse>();
            mockDataProvider.Setup(mock => mock.GetAsync(123, It.IsAny<bool>())).ReturnsAsync(course);
            mockDataProvider.Setup(mock => mock.GetProduct(123)).Returns(offer);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockDataProvider.Object);

            var mockCloudBlockBlob = new Mock<CloudBlockBlob>(new Uri("http://mytest/container/blob"));
            var mockCloudBlobContainer = new Mock<CloudBlobContainer>(new Uri("http://mytest/conatiner"));
            mockCloudBlobContainer.Setup(mock => mock.GetBlockBlobReference(It.IsAny<string>())).Returns(mockCloudBlockBlob.Object);
            mockCloudStorageHelper.Setup(mock => mock.GetContainerReference("contentsync")).Returns(mockCloudBlobContainer.Object);

            await courseUpdateAsyncProcessor.ExecuteAsync(message);
            mockOfflineContent.Verify(mock => mock.AddOfflineContentAsync(It.IsAny<OfflineContent>()), Times.Once());
        }
    }
}
