// ***********************************************************************************
// <copyright file="AnalyticsControllerTests.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.FrontEnd.API;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for <see cref="AnalyticsController"/> class.
    /// </summary>
    public class AnalyticsControllerTests
    {
        /// <summary>
        /// Instance of AnalyticsController.
        /// </summary>
        private readonly AnalyticsController analyticsController;

        private readonly Mock<IAnalyticsServiceInternal> mockAnalyticsService;

        private readonly Mock<AuthorizationManager> mockAuthorizationManager;

        private readonly Mock<ResourceValidator> mockResourceValidator;

        /// <summary>
        /// Initializes a new instance of the <see cref="AnalyticsControllerTests"/> class.
        /// Sets up required mocks and controller classes.
        /// </summary>
        public AnalyticsControllerTests()
        {
            mockAnalyticsService = new Mock<IAnalyticsServiceInternal>();
            var mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockAuthorizationManager = new Mock<AuthorizationManager>(mockDataAccessFactory.Object);
            mockResourceValidator = new Mock<ResourceValidator>(new Mock<ILogger<ResourceValidator>>().Object, mockDataAccessFactory.Object);

            analyticsController = new AnalyticsController(new Mock<ILogger<AnalyticsController>>().Object, mockAnalyticsService.Object, mockAuthorizationManager.Object, mockResourceValidator.Object)
            {
                ControllerContext = new ControllerContext(),
            };
            analyticsController.ControllerContext.HttpContext = new DefaultHttpContext();
        }

        [Fact]
        public async Task GetLearnerCourseProgressDetailsAsync_InvalidUserID_Failure()
        {
            analyticsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUser(-1)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await analyticsController.GetLearnerCourseProgressDetailsAsync(1, -1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter userId having value -1", ex.Message);
            mockAnalyticsService.Verify(model => model.GetLearnerCourseProgressDetails(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetLearnerCourseProgressDetailsAsync_InvalidCourseID_Failure()
        {
            analyticsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUser(-1)).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await analyticsController.GetLearnerCourseProgressDetailsAsync(-1, -1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value -1", ex.Message);
            mockAnalyticsService.Verify(model => model.GetLearnerCourseProgressDetails(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetLearnerCourseProgressDetailsAsync_ForbiddenCourseID_Failure()
        {
            analyticsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUser(-1)).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(-1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await analyticsController.GetLearnerCourseProgressDetailsAsync(-1, -1));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value -1", ex.Message);
            mockAnalyticsService.Verify(model => model.GetLearnerCourseProgressDetails(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetLearnerCourseProgressDetailsAsync_Success()
        {
            var models = new List<LearnerModulesProgressDetail>();
            analyticsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUser(-1)).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(-1, TestConstants.SuperAdmin.Id)).Returns(true);
            mockAnalyticsService.Setup(m => m.GetLearnerCourseProgressDetails(-1, -1)).Returns(models);
            var result = (ObjectResult)(await analyticsController.GetLearnerCourseProgressDetailsAsync(-1, -1));

            Assert.Equal(((int)HttpStatusCode.OK).ToString(), result.StatusCode.ToString());
            Assert.Equal(models, result.Value);
        }

        [Fact]
        public async Task GetLearnerQuizProgressDetailsAsync_InvalidUserID_Failure()
        {
            analyticsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUser(-1)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await analyticsController.GetLearnerQuizProgressDetailsAsync(-1, -1, -1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter userId having value -1", ex.Message);
            mockAnalyticsService.Verify(model => model.GetLearnerQuizProgressDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetLearnerQuizProgressDetailsAsync_InvalidCourseID_Failure()
        {
            analyticsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUser(-1)).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await analyticsController.GetLearnerQuizProgressDetailsAsync(-1, -1, -1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value -1", ex.Message);
            mockAnalyticsService.Verify(model => model.GetLearnerQuizProgressDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetLearnerQuizProgressDetailsAsync_InvalidQuizID_Failure()
        {
            analyticsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUser(-1)).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistQuizAsync(-1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await analyticsController.GetLearnerQuizProgressDetailsAsync(-1, -1, -1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter quizId having value -1", ex.Message);
            mockAnalyticsService.Verify(model => model.GetLearnerQuizProgressDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetLearnerQuizProgressDetailsAsync_ForbiddenCourseID_Failure()
        {
            analyticsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUser(-1)).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistQuizAsync(-1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(-1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await analyticsController.GetLearnerQuizProgressDetailsAsync(-1, -1, -1));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value -1", ex.Message);
            mockAnalyticsService.Verify(model => model.GetLearnerQuizProgressDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetLearnerQuizProgressDetailsAsync_Success()
        {
            var model = new UserQuizProgressDetails();
            analyticsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUser(-1)).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistQuizAsync(-1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(-1, TestConstants.SuperAdmin.Id)).Returns(true);
            mockAnalyticsService.Setup(m => m.GetLearnerQuizProgressDetails(-1, -1, -1)).Returns(model);
            var result = (ObjectResult)(await analyticsController.GetLearnerQuizProgressDetailsAsync(-1, -1, -1));

            Assert.Equal(((int)HttpStatusCode.OK).ToString(), result.StatusCode.ToString());
            Assert.Equal(model, result.Value);
        }

        [Fact]
        public async Task GetLearnerReportCardAsync_InvalidUserID_Failure()
        {
            analyticsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUser(-1)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await analyticsController.GetLearnerReportCardAsync(-1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter userId having value -1", ex.Message);
            mockAnalyticsService.Verify(model => model.GetLearnerReportCardAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetLearnerReportCardAsync_Success()
        {
            var model = new LearnerReportCard();
            analyticsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUser(-1)).Returns(true);
            mockAnalyticsService.Setup(m => m.GetLearnerReportCardAsync(-1, TestConstants.SuperAdmin.Id)).ReturnsAsync(model);
            var result = (ObjectResult)(await analyticsController.GetLearnerReportCardAsync(-1));

            Assert.Equal(((int)HttpStatusCode.OK).ToString(), result.StatusCode.ToString());
            Assert.Equal(model, result.Value);
        }
    }
}
