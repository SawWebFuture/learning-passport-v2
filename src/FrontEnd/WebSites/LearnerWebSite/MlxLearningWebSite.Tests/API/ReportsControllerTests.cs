// ***********************************************************************************
// <copyright file="ReportsControllerTests.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.FrontEnd.API;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for <see cref="ReportsController"/> class.
    /// </summary>
    public class ReportsControllerTests
    {
        private readonly ReportsController reportsController;

        private readonly Mock<IReportsServiceInternal> mockReportsService;

        private readonly Mock<AuthorizationManager> mockAuthorizationManager;

        private readonly Mock<ResourceValidator> mockResourceValidator;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportsControllerTests"/> class.
        /// Sets up required mocks and controller classes.
        /// </summary>
        public ReportsControllerTests()
        {
            mockReportsService = new Mock<IReportsServiceInternal>();
            var mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockAuthorizationManager = new Mock<AuthorizationManager>(mockDataAccessFactory.Object);
            mockResourceValidator = new Mock<ResourceValidator>(new Mock<ILogger<ResourceValidator>>().Object, mockDataAccessFactory.Object);

            reportsController = new ReportsController(new Mock<ILogger<ReportsController>>().Object, mockReportsService.Object, mockAuthorizationManager.Object, mockResourceValidator.Object)
            {
                ControllerContext = new ControllerContext(),
            };
            reportsController.ControllerContext.HttpContext = new DefaultHttpContext();
        }

        [Fact]
        public async Task DownloadCoursesInCategoryAnalyticsAsync_InvalidCategoryID_Failure()
        {
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(-1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await reportsController.DownloadCoursesInCategoryAnalyticsAsync(-1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter categoryId having value -1", ex.Message);
            mockReportsService.Verify(m => m.DownloadCoursesInCategoryAnalytics(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task DownloadCoursesInCategoryAnalyticsAsync_ForbiddenCategoryID_Failure()
        {
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(-1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(-1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await reportsController.DownloadCoursesInCategoryAnalyticsAsync(-1));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on categoryId having value -1", ex.Message);
            mockReportsService.Verify(m => m.DownloadCoursesInCategoryAnalytics(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task DownloadCoursesInCategoryAnalyticsAsync_Success()
        {
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(-1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(-1, TestConstants.SuperAdmin.Id)).Returns(true);
            await reportsController.DownloadCoursesInCategoryAnalyticsAsync(-1);
            mockReportsService.Verify(m => m.DownloadCoursesInCategoryAnalytics(-1, 1), Times.Once);
        }

        [Fact]
        public async Task DownloadLessonsInCourseAnalyticsAsync_InvalidCourseID_Failure()
        {
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await reportsController.DownloadLessonsInCourseAnalyticsAsync(-1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value -1", ex.Message);
            mockReportsService.Verify(m => m.DownloadLessonsInCourseAnalytics(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task DownloadLessonsInCourseAnalyticsAsync_ForbiddenCourseID_Failure()
        {
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(-1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await reportsController.DownloadLessonsInCourseAnalyticsAsync(-1));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value -1", ex.Message);
            mockReportsService.Verify(m => m.DownloadLessonsInCourseAnalytics(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task DownloadLessonsInCourseAnalyticsAsync_Success()
        {
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(-1, TestConstants.SuperAdmin.Id)).Returns(true);
            await reportsController.DownloadLessonsInCourseAnalyticsAsync(-1);
            mockReportsService.Verify(m => m.DownloadLessonsInCourseAnalytics(-1, 1), Times.Once);
        }

        [Fact]
        public async Task DownloadQuizzesInCourseAnalyticsAsync_InvalidCourseID_Failure()
        {
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await reportsController.DownloadQuizzesInCourseAnalyticsAsync(-1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value -1", ex.Message);
            mockReportsService.Verify(m => m.DownloadQuizzesInCourseAnalytics(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task DownloadQuizzesInCourseAnalyticsAsync_ForbiddenCourseID_Failure()
        {
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(-1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await reportsController.DownloadQuizzesInCourseAnalyticsAsync(-1));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value -1", ex.Message);
            mockReportsService.Verify(m => m.DownloadQuizzesInCourseAnalytics(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task DownloadQuizzesInCourseAnalyticsAsync_Success()
        {
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(-1, TestConstants.SuperAdmin.Id)).Returns(true);
            await reportsController.DownloadQuizzesInCourseAnalyticsAsync(-1);
            mockReportsService.Verify(m => m.DownloadQuizzesInCourseAnalytics(-1, 1), Times.Once);
        }

        [Fact]
        public async Task DownloadLearnersInCourseAnalyticsAsync_InvalidCourseID_Failure()
        {
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await reportsController.DownloadLearnersInCourseAnalyticsAsync(-1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value -1", ex.Message);
            mockReportsService.Verify(m => m.DownloadLearnersInCourseAnalytics(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task DownloadLearnersInCourseAnalyticsAsync_ForbiddenCourseID_Failure()
        {
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(-1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await reportsController.DownloadLearnersInCourseAnalyticsAsync(-1));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value -1", ex.Message);
            mockReportsService.Verify(m => m.DownloadLearnersInCourseAnalytics(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task DownloadLearnersInCourseAnalyticsAsync_Success()
        {
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(-1, TestConstants.SuperAdmin.Id)).Returns(true);
            await reportsController.DownloadLearnersInCourseAnalyticsAsync(-1);
            mockReportsService.Verify(m => m.DownloadLearnersInCourseAnalytics(-1, 1), Times.Once);
        }

        [Fact]
        public async Task DownloadLearnerReportCardDataAsync_InvalidUserID_Failure()
        {
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUser(-1)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await reportsController.DownloadLearnerReportCardDataAsync(-1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter userId having value -1", ex.Message);
            mockReportsService.Verify(m => m.DownloadLearnerReportCardDataAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task DownloadLearnerReportCardDataAsync_Success()
        {
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUser(-1)).Returns(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(-1, TestConstants.SuperAdmin.Id)).Returns(true);
            await reportsController.DownloadLearnerReportCardDataAsync(-1);
            mockReportsService.Verify(m => m.DownloadLearnerReportCardDataAsync(-1), Times.Once);
        }

        [Fact]
        public async Task DownloadOrganizationUsersAsync_InvalidOrganizationID_Failure()
        {
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistOrganization(-1)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await reportsController.DownloadOrganizationUsersAsync(-1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter orgId having value -1", ex.Message);
            mockReportsService.Verify(m => m.GetOrganizationUsersCsvAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task DownloadOrganizationUsersAsync_ForbiddenOrganizationID_Failure()
        {
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistOrganization(-1)).Returns(true);
            mockAuthorizationManager.Setup(m => m.CanPerformOrganizationAdminOperationsAsync(-1, TestConstants.SuperAdmin.EmailAddress, new HashSet<string>())).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await reportsController.DownloadOrganizationUsersAsync(-1));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on orgId having value -1", ex.Message);
            mockReportsService.Verify(m => m.GetOrganizationUsersCsvAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task DownloadGroupUsersAsync_InvalidGroupID_Failure()
        {
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistGroupAsync(-1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await reportsController.DownloadGroupUsersAsync(-1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter groupId having value -1", ex.Message);
            mockReportsService.Verify(m => m.GetGroupUsersCsvAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task DownloadGroupUsersAsync_ForbiddenGroupID_Failure()
        {
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistGroupAsync(-1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformGroupAdminOperations(TestConstants.SuperAdmin.Id, -1, new HashSet<string>())).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await reportsController.DownloadGroupUsersAsync(-1));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on groupId having value -1", ex.Message);
            mockReportsService.Verify(m => m.GetGroupUsersCsvAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task DownloadCourseUsersAsync_InvalidCourseID_Failure()
        {
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await reportsController.DownloadCourseUsersAsync(-1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value -1", ex.Message);
            mockReportsService.Verify(m => m.GetCourseUsersCsvAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task DownloadCourseUsersAsync_ForbiddenCourseID_Failure()
        {
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(-1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await reportsController.DownloadCourseUsersAsync(-1));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value -1", ex.Message);
            mockReportsService.Verify(m => m.GetCourseUsersCsvAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task DownloadSelectedUsersAsync_InvalidContacts_Failure()
        {
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await reportsController.DownloadSelectedUsersAsync(-1, new List<string>()));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal("Invalid query parameter value provided for contacts", ex.Message);
            mockReportsService.Verify(m => m.GetOrganizationSelectedUsersCsvAsync(It.IsAny<int>(), It.IsAny<List<string>>()), Times.Never);
            mockReportsService.Verify(m => m.GetSelectedUsersCsvAsync(It.IsAny<List<string>>()), Times.Never);
        }

        [Fact]
        public async Task DownloadSelectedUsersAsync_InvalidOrganizationID_Failure()
        {
            List<string> contacts = new List<string>() { TestConstants.TestEmail1 };
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistOrganization(1)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await reportsController.DownloadSelectedUsersAsync(1, contacts));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter orgId having value 1", ex.Message);
            mockReportsService.Verify(m => m.GetOrganizationSelectedUsersCsvAsync(It.IsAny<int>(), It.IsAny<List<string>>()), Times.Never);
            mockReportsService.Verify(m => m.GetSelectedUsersCsvAsync(It.IsAny<List<string>>()), Times.Never);
        }

        [Fact]
        public async Task DownloadSelectedUsersAsync_OrgAdmin_ForbiddenCourseID_Failure()
        {
            List<string> contacts = new List<string>() { TestConstants.TestEmail1 };
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistOrganization(1)).Returns(true);
            mockAuthorizationManager.Setup(m => m.CanPerformOrganizationAdminOperationsAsync(1, TestConstants.SuperAdmin.EmailAddress, new HashSet<string>())).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await reportsController.DownloadSelectedUsersAsync(1, contacts));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on orgId having value 1", ex.Message);
            mockReportsService.Verify(m => m.GetOrganizationSelectedUsersCsvAsync(It.IsAny<int>(), It.IsAny<List<string>>()), Times.Never);
            mockReportsService.Verify(m => m.GetSelectedUsersCsvAsync(It.IsAny<List<string>>()), Times.Never);
        }

        [Fact]
        public async Task DownloadSelectedUsersAsync_OrgAdmin_NoOrgParam_Failure()
        {
            List<string> contacts = new List<string>() { TestConstants.TestEmail1 };
            reportsController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.TestOrganizationAdmin;
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await reportsController.DownloadSelectedUsersAsync(null, contacts));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("User does not have permission for this operation", ex.Message);
            mockReportsService.Verify(m => m.GetOrganizationSelectedUsersCsvAsync(It.IsAny<int>(), It.IsAny<List<string>>()), Times.Never);
            mockReportsService.Verify(m => m.GetSelectedUsersCsvAsync(It.IsAny<List<string>>()), Times.Never);
        }
    }
}
