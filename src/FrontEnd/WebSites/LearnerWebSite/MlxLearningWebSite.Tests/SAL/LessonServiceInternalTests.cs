// <copyright file="LessonServiceInternalTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.SAL
{
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Microsoft.ApplicationInsights;
    using Microsoft.Azure.Search;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DataAccess;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.MCTMediaServices.Implementations;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Microsoft.Learning.Mlx.SAL.NotificationLayer.Implementation;

    using Moq;
    using Xunit;

    using DALEntities = Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// Unit tests for LessonServiceInternalTests class.
    /// </summary>
    public class LessonServiceInternalTests
    {
        private const string MediaContentKey = "9Qz2aGTkyBYH5ytkNB/OQQ==";

        private const string VideoAssets = "{'ThumbnailAssetName':'output-FiouRInB8_l81bo453','InputMediaAssetName':'input-FiouRInB8_l81bo453','OutputMediaAssetName':'output-FiouRInB8_l81bo453'}";

        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly Mock<IForumsProvider> mockForumsProvider;

        private readonly LessonServiceInternal lessonServiceInternal;

        public LessonServiceInternalTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            var mockConfigHelper = new Mock<ConfigHelper>();

            Mock<NotificationProcessorFactory> mockNotificationProcessorFactory = new Mock<NotificationProcessorFactory>(new Mock<ILogger<NotificationProcessorFactory>>().Object, mockDataAccessFactory.Object, mockConfigHelper.Object);
            var mockNotificationHelper = new Mock<NotificationHelper>(mockDataAccessFactory.Object, mockNotificationProcessorFactory.Object, mockConfigHelper.Object);
            var mockCloudStorageHelper = TestMockFactory.GetMockCloudStorageHelper();
            var mockVideoCertificateRetrievalHelper = new Mock<VideoCertificateRetrievalHelper>(new Mock<ILogger<VideoCertificateRetrievalHelper>>().Object);
            var mockVideoCertificateHelper = new Mock<VideoCertificateHelper>(mockDataAccessFactory.Object, mockVideoCertificateRetrievalHelper.Object);

            mockForumsProvider = new Mock<IForumsProvider>();
            lessonServiceInternal = new LessonServiceInternal(
                new Mock<ILogger<LessonServiceInternal>>().Object,
                mockDataAccessFactory.Object,
                mockNotificationHelper.Object,
                mockForumsProvider.Object);

            AppInsightsTelemetryHelper.TelemetryConfigure(new TelemetryClient());
        }

        [Fact]
        public async Task GetLessonForums_SuccessAsync()
        {
            int userId = 1, lessonId = 1;

            DALEntities.Lesson lessonObjForDeletion = new DALEntities.Lesson();
            var userMockDao = new Mock<IUser>();
            var listForumPostEntry = new List<ForumPostEntry>();
            var profilePicList = new List<UserProfileImage>();
            var mockLessonDao = new Mock<ILesson>();

            mockLessonDao.Setup(mock => mock.GetCourseItemFromLessonAsync(1)).ReturnsAsync(new CourseItems() { CourseId = 1 });
            mockDataAccessFactory.Setup(mock => mock.GetLessonInstance()).Returns(mockLessonDao.Object);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL)).Returns(userMockDao.Object);
            userMockDao.Setup(mock => mock.GetUserProfilePic(It.IsAny<List<int>>())).Returns(profilePicList);

            mockForumsProvider.Setup(mock => mock.GetForumPosts(It.IsAny<string>(), It.IsAny<string>())).Returns(listForumPostEntry);

            var res = await lessonServiceInternal.GetLessonForumsAsync(userId, lessonId);
            Assert.Equal(listForumPostEntry.Count, res.Count);
        }
    }
}
