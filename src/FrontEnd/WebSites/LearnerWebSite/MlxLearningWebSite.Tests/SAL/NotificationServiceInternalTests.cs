// <copyright file="NotificationServiceInternalTests.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.NotificationLayer.Implementation;
    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for LessonServiceInternalTests class.
    /// </summary>
    public class NotificationServiceInternalTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly NotificationServiceInternal notificationServiceInternal;

        private readonly Mock<NotificationProcessorFactory> mockNotificationProcessorFactory;

        public NotificationServiceInternalTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            var mockConfigHelper = new Mock<ConfigHelper>();
            mockNotificationProcessorFactory = new Mock<NotificationProcessorFactory>(new Mock<ILogger<NotificationProcessorFactory>>().Object, mockDataAccessFactory.Object, mockConfigHelper.Object);
            notificationServiceInternal = new NotificationServiceInternal(mockDataAccessFactory.Object, mockNotificationProcessorFactory.Object);
        }

        [Fact]
        public async Task GetNotificationsForUser_Success_ValidData()
        {
            var userMock = new Mock<IUser>();
            var mockNotification = new Mock<INotification>();
            var listNotificationEntity = new List<NotificationEntity>();
            
            var defaultContext = new DefaultHttpContext();
            var currentLoggedInUser = new MlxUser { Id = 2, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;

            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL)).Returns(userMock.Object);
            mockDataAccessFactory.Setup(mock => mock.GetNotificationInstance(DatabaseType.MSSQL)).Returns(mockNotification.Object);
            mockNotification.Setup(mock => mock.GetAllNotificationsForUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(listNotificationEntity);
            mockNotification.Setup(mock => mock.GetTotalUnreadNotificationsCount(It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(It.IsAny<int>());

            var res = notificationServiceInternal.GetNotificationsForUser(currentLoggedInUser.Id, null, true, 1, true);
            Assert.IsType<NotificationResponseEntity>(res);
            mockDataAccessFactory.Verify(mock => mock.GetNotificationInstance(DatabaseType.MSSQL), Times.Once());
            mockNotification.Verify(mock => mock.GetAllNotificationsForUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<bool>(), It.IsAny<bool>()), Times.Once());
            mockNotification.Verify(mock => mock.GetTotalUnreadNotificationsCount(It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<bool>()), Times.Once());
        }

        [Fact]
        public async Task UpdateNotificationStatus_Success_ValidData()
        {
            var userMock = new Mock<IUser>();
            var mockNotification = new Mock<INotification>();
            var listNotificationEntity = new List<NotificationEntity>();

            var defaultContext = new DefaultHttpContext();
            var currentLoggedInUser = new MlxUser { Id = 2, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;
            var updateNotificationEntity = new UpdateNotificationEntity();
            updateNotificationEntity.Id = 2;
            updateNotificationEntity.Status = "Unread";

            var listUpdateNotificationEntity = new List<UpdateNotificationEntity>();
            listUpdateNotificationEntity.Add(updateNotificationEntity);
            UpdateNotificationEntityList updateNotificationEntityList = new UpdateNotificationEntityList();
            updateNotificationEntityList.NotificationList = listUpdateNotificationEntity;

            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL)).Returns(userMock.Object);
            mockDataAccessFactory.Setup(mock => mock.GetNotificationInstance(DatabaseType.MSSQL)).Returns(mockNotification.Object);
            mockNotification.Setup(mock => mock.UpdateNotificationStatus(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<NotificationDataStructures.Status>())).Returns(true);
            
            var res = notificationServiceInternal.UpdateNotificationStatus(currentLoggedInUser.Id, updateNotificationEntityList);
            Assert.Equal(0, res[0].ErrorCode);
            Assert.Null(res[0].ErrorMessage);
            Assert.True(res[0].Status);
            mockDataAccessFactory.Verify(mock => mock.GetNotificationInstance(DatabaseType.MSSQL), Times.Once());
            mockNotification.Verify(mock => mock.UpdateNotificationStatus(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<NotificationDataStructures.Status>()), Times.Once());         
        }

        // Need Help
        [Fact]
        public async Task GetGroupAnnouncements_Success_ValidData()
        {
            var userMock = new Mock<IUser>();
            var mockNotification = new Mock<INotification>();
            var listNotificationEntity = new List<NotificationEntity>();
            var defaultContext = new DefaultHttpContext();
            var currentLoggedInUser = new MlxUser { Id = 2, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;

            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL)).Returns(userMock.Object);
            mockDataAccessFactory.Setup(mock => mock.GetNotificationInstance(DatabaseType.MSSQL)).Returns(mockNotification.Object);
            mockNotification.Setup(mock => mock.GetPreviousNotifications(It.IsAny<NotificationDataStructures.Entity>(), It.IsAny<NotificationDataStructures.Action>(), It.IsAny<NotificationDataStructures.NotificationType>(), It.IsAny<DateTime>())).Returns(listNotificationEntity);
        }
    }
}
