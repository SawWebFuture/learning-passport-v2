// ***********************************************************************************
// <copyright file="ContentSyncControllerTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.API
{
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.FrontEnd.API;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for <see cref="ContentSyncController"/> class.
    /// </summary>
    public class ContentSyncControllerTests
    {
        /// <summary>
        /// Instance of ContentSyncController.
        /// </summary>
        private readonly ContentSyncController contentSyncController;

        /// <summary>
        /// Mock instance of ContentSyncServiceInternal.
        /// </summary>
        private readonly Mock<IContentSyncServiceInternal> mockContentSyncService;

        private readonly Mock<AuthorizationManager> mockAuthorizationManager;

        private readonly Mock<ResourceValidator> mockResourceValidator;

        /// <summary>
        /// Initializes a new instance of the <see cref="ContentSyncControllerTests"/> class.
        /// Sets up required mocks and controller classes.
        /// </summary>
        public ContentSyncControllerTests()
        {
            mockContentSyncService = new Mock<IContentSyncServiceInternal>();
            var mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockAuthorizationManager = new Mock<AuthorizationManager>(mockDataAccessFactory.Object);
            mockResourceValidator = new Mock<ResourceValidator>(new Mock<ILogger<ResourceValidator>>().Object, mockDataAccessFactory.Object);

            contentSyncController = new ContentSyncController(new Mock<ILogger<ContentSyncController>>().Object, mockContentSyncService.Object, mockAuthorizationManager.Object, mockResourceValidator.Object)
            {
                ControllerContext = new ControllerContext(),
            };
            contentSyncController.ControllerContext.HttpContext = new DefaultHttpContext();
        }

        [Fact]
        public async Task DeleteCourseOnEdgeDevicesAsync_InvalidCourseID_Failure()
        {
            contentSyncController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await contentSyncController.DeleteCourseOnEdgeDevicesAsync(-1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value -1", ex.Message);
            mockContentSyncService.Verify(model => model.DeleteCourseOnEdgeDevicesAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task DeleteCourseOnEdgeDevicesAsync_ForbiddenCourseID_Failure()
        {
            contentSyncController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(-1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await contentSyncController.DeleteCourseOnEdgeDevicesAsync(-1));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value -1", ex.Message);
            mockContentSyncService.Verify(model => model.DeleteCourseOnEdgeDevicesAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task DeleteCourseOnEdgeDevicesAsync_Success()
        {
            contentSyncController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(-1, TestConstants.SuperAdmin.Id)).Returns(true);
            await contentSyncController.DeleteCourseOnEdgeDevicesAsync(-1);
            mockContentSyncService.Verify(model => model.DeleteCourseOnEdgeDevicesAsync(-1, 1), Times.Once);
        }
    }
}
