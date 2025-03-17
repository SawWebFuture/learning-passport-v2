// <copyright file="NotificationControllerTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.API
{
    using System.Collections.Generic;
    using System.Net;
    using System.Threading.Tasks;
    using BitMiracle.LibTiff.Classic;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.FrontEnd.API;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Net.Http.Headers;
    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for lesson controller <see cref="LessonController"/>
    /// </summary>
    public class NotificationControllerTests
    {
        private readonly NotificationController notificationController;
        private readonly Mock<INotificationServiceInternal> mockNotificationService;
        private readonly Mock<AuthorizationManager> mockAuthorizationManager;
        private readonly Mock<ResourceValidator> mockResourceValidator;
        private readonly Mock<ConfigHelper> mockConfigHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationControllerTests"/> class.
        /// </summary>
        public NotificationControllerTests()
        {
            mockNotificationService = new Mock<INotificationServiceInternal>();
            var mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockAuthorizationManager = new Mock<AuthorizationManager>(mockDataAccessFactory.Object);
            mockResourceValidator = new Mock<ResourceValidator>(new Mock<ILogger<ResourceValidator>>().Object, mockDataAccessFactory.Object);
            mockConfigHelper = new Mock<ConfigHelper>();
            notificationController = new NotificationController(
                new Mock<ILogger<NotificationController>>().Object,
                mockNotificationService.Object,
                mockAuthorizationManager.Object,
                mockResourceValidator.Object,
                mockConfigHelper.Object);
            var defaultContext = new DefaultHttpContext();
            defaultContext.Request.Headers[HeaderNames.Authorization] = string.Empty;
            notificationController.ControllerContext.HttpContext = defaultContext;
        }

        [Fact]
        public async Task GetGroupAnnouncementsV2Async_InvalidGroupId_Failure()
        {
            mockConfigHelper.Setup(m => m.IsNotificationDisabled()).Returns(false);
            mockResourceValidator.Setup(m => m.DoesExistGroupAsync(-1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => notificationController.GetGroupAnnouncementsV2Async(-1, null));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter groupId having value -1", ex.Message);
            mockNotificationService.Verify(m => m.GetGroupAnnouncements(-1, It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task GetGroupAnnouncementsV2Async_ForbiddenGroup_Failure()
        {
            notificationController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockConfigHelper.Setup(m => m.IsNotificationDisabled()).Returns(false);
            mockResourceValidator.Setup(m => m.DoesExistGroupAsync(-1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformGroupAdminOperations(TestConstants.SuperAdmin.Id, -1, new HashSet<string>())).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => notificationController.GetGroupAnnouncementsV2Async(-1, null));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on groupId having value -1", ex.Message);
            mockNotificationService.Verify(m => m.GetGroupAnnouncements(-1, It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task GetGroupAnnouncementsV2Async_Success()
        {
            notificationController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockConfigHelper.Setup(m => m.IsNotificationDisabled()).Returns(false);
            mockResourceValidator.Setup(m => m.DoesExistGroupAsync(-1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformGroupAdminOperations(TestConstants.SuperAdmin.Id, -1, new HashSet<string>())).Returns(true);
            var result = await notificationController.GetGroupAnnouncementsV2Async(-1, null);

            mockNotificationService.Verify(m => m.GetGroupAnnouncements(-1, It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task SendGroupAnnouncementV2Async_InvalidGroupId_Failure()
        {
            mockConfigHelper.Setup(m => m.IsNotificationDisabled()).Returns(false);
            mockResourceValidator.Setup(m => m.DoesExistGroupAsync(-1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => notificationController.SendGroupAnnouncementV2Async(-1, null));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter groupId having value -1", ex.Message);
            mockNotificationService.Verify(m => m.SendGroupAnnouncement(-1, It.IsAny<MlxUser>(), It.IsAny<GroupAnnouncementModel>()), Times.Never);
        }

        [Fact]
        public async Task SendGroupAnnouncementV2Async_ForbiddenGroup_Failure()
        {
            notificationController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockConfigHelper.Setup(m => m.IsNotificationDisabled()).Returns(false);
            mockResourceValidator.Setup(m => m.DoesExistGroupAsync(-1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformGroupAdminOperations(TestConstants.SuperAdmin.Id, -1, new HashSet<string>())).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => notificationController.SendGroupAnnouncementV2Async(-1, null));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on groupId having value -1", ex.Message);
            mockNotificationService.Verify(m => m.SendGroupAnnouncement(-1, It.IsAny<MlxUser>(), It.IsAny<GroupAnnouncementModel>()), Times.Never);
        }

        [Fact]
        public async Task SendGroupAnnouncementV2Async_Success()
        {
            notificationController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockConfigHelper.Setup(m => m.IsNotificationDisabled()).Returns(false);
            mockResourceValidator.Setup(m => m.DoesExistGroupAsync(-1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformGroupAdminOperations(TestConstants.SuperAdmin.Id, -1, new HashSet<string>())).Returns(true);
            var result = await notificationController.SendGroupAnnouncementV2Async(-1, null);

            mockNotificationService.Verify(m => m.SendGroupAnnouncement(-1, It.IsAny<MlxUser>(), It.IsAny<GroupAnnouncementModel>()), Times.Once);
        }

        [Fact]
        public async Task GetJobStatusesAsync_AdminNotificationDisabled_Failure()
        {
            notificationController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockConfigHelper.Setup(m => m.IsAdminNotificationDisabled()).Returns(true);
            var ex = await Assert.ThrowsAsync<HttpException>(() => notificationController.GetJobStatusesAsync(string.Empty));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal(ErrorResource.ErrorNotificationDisabled, ex.Message);
            mockNotificationService.Verify(m => m.GetAsyncJobStatusesForTrackingIdsAsync(It.IsAny<List<string>>()), Times.Never);
        }

        [Fact]
        public async Task GetJobStatusesAsync_Success()
        {
            notificationController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockConfigHelper.Setup(m => m.IsAdminNotificationDisabled()).Returns(false);
            List<AsyncJobProgressNotificationDto> expectedJobStatusList = new List<AsyncJobProgressNotificationDto>();
            mockNotificationService.Setup(m => m.GetAsyncJobStatusesForTrackingIdsAsync(new List<string>() { "1" })).ReturnsAsync(expectedJobStatusList);

            var result = (ObjectResult)(notificationController.GetJobStatusesAsync("1")).Result;
            Assert.Equal(((int)HttpStatusCode.OK).ToString(), result.StatusCode.ToString());
            Assert.Equal(expectedJobStatusList, result.Value);
        }
    }
}
