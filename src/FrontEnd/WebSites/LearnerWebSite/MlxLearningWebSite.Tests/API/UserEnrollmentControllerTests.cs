// ***********************************************************************************
// <copyright file="UserEnrollmentControllerTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.API
{
    using System.Collections.Generic;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.FrontEnd.ApiControllers;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for <see cref="UserEnrollmentController"/> class.
    /// </summary>
    public class UserEnrollmentControllerTests
    {
        /// <summary>
        /// Instance of UserEnrollmentController.
        /// </summary>
        private readonly UserEnrollmentController userEnrollmentController;

        /// <summary>
        /// Mock instance of UserEnrollmentsService.
        /// </summary>
        private readonly Mock<IUserEnrollmentsService> mockUserEnrollmentService;

        private readonly Mock<AuthorizationManager> mockAuthorizationManager;

        private readonly Mock<ResourceValidator> mockResourceValidator;

        /// <summary>
        /// Initializes a new instance of the <see cref="ContentSyncControllerTests"/> class.
        /// Sets up required mocks and controller classes.
        /// </summary>
        public UserEnrollmentControllerTests()
        {
            mockUserEnrollmentService = new Mock<IUserEnrollmentsService>();
            var mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockAuthorizationManager = new Mock<AuthorizationManager>(mockDataAccessFactory.Object);
            mockResourceValidator = new Mock<ResourceValidator>(new Mock<ILogger<ResourceValidator>>().Object, mockDataAccessFactory.Object);

            userEnrollmentController = new UserEnrollmentController(new Mock<ILogger<UserEnrollmentController>>().Object, mockUserEnrollmentService.Object, mockAuthorizationManager.Object, mockResourceValidator.Object)
            {
                ControllerContext = new ControllerContext(),
            };
            userEnrollmentController.ControllerContext.HttpContext = new DefaultHttpContext();
        }

        [Fact]
        public async Task SelfEnrollToCourseAsync_InvalidCourseID_Failure()
        {
            userEnrollmentController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await userEnrollmentController.SelfEnrollToCourseAsync(-1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value -1", ex.Message);
            mockUserEnrollmentService.Verify(model => model.SelfEnrollmentToCourseAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task SelfEnrollToCourseAsync_Success()
        {
            userEnrollmentController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(true);
            await userEnrollmentController.SelfEnrollToCourseAsync(-1);
            mockUserEnrollmentService.Verify(model => model.SelfEnrollmentToCourseAsync(1, -1), Times.Once);
        }

        [Fact]
        public async Task RemoveUserLearningPathEnrollmentAsync_InvalidUserId_Failure()
        {
            userEnrollmentController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUser(-1)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await userEnrollmentController.RemoveUserLearningPathEnrollmentAsync(-1, -1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter userId having value -1", ex.Message);
            mockUserEnrollmentService.Verify(model => model.RemoveUserLearningPathEnrollmentAsync(-1, -1, 1), Times.Never);
        }

        [Fact]
        public async Task RemoveUserLearningPathEnrollmentAsync_InvalidLearningPathId_Failure()
        {
            userEnrollmentController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUser(-1)).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistLearningPath(-1)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await userEnrollmentController.RemoveUserLearningPathEnrollmentAsync(-1, -1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter learningPathId having value -1", ex.Message);
            mockUserEnrollmentService.Verify(model => model.RemoveUserLearningPathEnrollmentAsync(-1, -1, 1), Times.Never);
        }

        [Fact]
        public async Task RemoveUserLearningPathEnrollmentAsync_ForbiddenLearningPathId_Failure()
        {
            userEnrollmentController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUser(-1)).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistLearningPath(-1)).Returns(true);
            mockAuthorizationManager.Setup(m => m.CanPerformLearningPathAdminOperations(-1, TestConstants.SuperAdmin.Id, new HashSet<string>())).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await userEnrollmentController.RemoveUserLearningPathEnrollmentAsync(-1, -1));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on learningPathId having value -1", ex.Message);
            mockUserEnrollmentService.Verify(model => model.RemoveUserLearningPathEnrollmentAsync(-1, -1, 1), Times.Never);
        }

        [Fact]
        public async Task RemoveUserLearningPathEnrollmentAsync_Success()
        {
            userEnrollmentController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUser(-1)).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistLearningPath(-1)).Returns(true);
            mockAuthorizationManager.Setup(m => m.CanPerformLearningPathAdminOperations(-1, TestConstants.SuperAdmin.Id, new HashSet<string>())).Returns(true);
            var result = await userEnrollmentController.RemoveUserLearningPathEnrollmentAsync(-1, -1);

            Assert.IsType<NoContentResult>(result);
            mockUserEnrollmentService.Verify(model => model.RemoveUserLearningPathEnrollmentAsync(-1, -1, 1), Times.Once);
        }

        [Fact]
        public async Task RemoveUserCourseEnrollmentAsync_InvalidUserId_Failure()
        {
            userEnrollmentController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUser(-1)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await userEnrollmentController.RemoveUserCourseEnrollmentAsync(-1, -1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter userId having value -1", ex.Message);
            mockUserEnrollmentService.Verify(model => model.RemoveUserCourseEnrollmentAsync(-1, -1, 1), Times.Never);
        }

        [Fact]
        public async Task RemoveUserCourseEnrollmentAsync_InvalidCourseId_Failure()
        {
            userEnrollmentController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUser(-1)).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await userEnrollmentController.RemoveUserCourseEnrollmentAsync(-1, -1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value -1", ex.Message);
            mockUserEnrollmentService.Verify(model => model.RemoveUserCourseEnrollmentAsync(-1, -1, 1), Times.Never);
        }

        [Fact]
        public async Task RemoveUserCourseEnrollmentAsync_ForbiddenCourseId_Failure()
        {
            userEnrollmentController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUser(-1)).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(-1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await userEnrollmentController.RemoveUserCourseEnrollmentAsync(-1, -1));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value -1", ex.Message);
            mockUserEnrollmentService.Verify(model => model.RemoveUserCourseEnrollmentAsync(-1, -1, 1), Times.Never);
        }

        [Fact]
        public async Task RemoveUserCourseEnrollmentAsync_Success()
        {
            userEnrollmentController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUser(-1)).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(-1, TestConstants.SuperAdmin.Id)).Returns(true);
            var result = await userEnrollmentController.RemoveUserCourseEnrollmentAsync(-1, -1);

            Assert.IsType<NoContentResult>(result);
            mockUserEnrollmentService.Verify(model => model.RemoveUserCourseEnrollmentAsync(-1, -1, 1), Times.Once);
        }
    }
}
