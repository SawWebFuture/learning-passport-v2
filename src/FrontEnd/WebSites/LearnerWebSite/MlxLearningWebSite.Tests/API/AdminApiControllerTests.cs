// ***********************************************************************************
// <copyright file="AdminApiControllerTests.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.FrontEnd.API;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for <see cref="AdminApiController"/> class.
    /// </summary>
    public class AdminApiControllerTests
    {
        private readonly AdminApiController adminApiController;
        private readonly Mock<IAdminServiceInternal> mockAdminServiceInternal;
        private readonly Mock<AuthorizationManager> mockAuthorizationManager;
        private readonly Mock<ResourceValidator> mockResourceValidator;
        private readonly Mock<ConfigHelper> mockConfigHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdminApiControllerTests"/> class.
        ///  sets up required mocks and controller classes.
        /// </summary>
        public AdminApiControllerTests()
        {
            mockAdminServiceInternal = new Mock<IAdminServiceInternal>();
            var mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockAuthorizationManager = new Mock<AuthorizationManager>(mockDataAccessFactory.Object);
            mockResourceValidator = new Mock<ResourceValidator>(new Mock<ILogger<ResourceValidator>>().Object, mockDataAccessFactory.Object);
            mockConfigHelper = new Mock<ConfigHelper>();

            adminApiController = new AdminApiController(
                new Mock<ILogger<AdminApiController>>().Object,
                mockAdminServiceInternal.Object,
                mockAuthorizationManager.Object,
                mockResourceValidator.Object,
                mockConfigHelper.Object);

            adminApiController.ControllerContext.HttpContext = new DefaultHttpContext();
        }

        [Fact]
        public void GetCategoriesAndCoursesForAdmin_ReturnSuccessResponse()
        {
            HomeModel homeModel = new HomeModel();

            mockAdminServiceInternal.Setup(m => m.GetCategoriesAndCoursesForAdminAsync(It.IsAny<MlxUser>(), It.IsAny<bool>())).ReturnsAsync(homeModel);
            ObjectResult result = (ObjectResult)adminApiController.GetCategoriesAndCoursesV3Async(false).Result;

            // Assert
            Assert.Equal(((int)HttpStatusCode.OK).ToString(), result.StatusCode.ToString());
            Assert.Equal(homeModel, result.Value);

            mockAdminServiceInternal.Verify(mock => mock.GetCategoriesAndCoursesForAdminAsync(It.IsAny<MlxUser>(), It.IsAny<bool>()), Times.Once);
        }

        [Fact]
        public void GetReportsV2_AllOffers_Success()
        {
            AccessibleCategoriesAndCoursesModel model = new AccessibleCategoriesAndCoursesModel();
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAdminServiceInternal.Setup(m => m.GetAccessibleOffersAndCoursesAsync(1)).ReturnsAsync(model);
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);
            var result = (ObjectResult)adminApiController.GetReportsV2Async(-1).Result;

            // Assert
            Assert.Equal(((int)HttpStatusCode.OK).ToString(), result.StatusCode.ToString());
            Assert.Equal(model, result.Value);
            mockAdminServiceInternal.Verify(mock => mock.GetAccessibleCourses(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void GetReportsV2_SingleOffer_Success()
        {
            AccessibleCoursesModel model = new AccessibleCoursesModel();
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAdminServiceInternal.Setup(m => m.GetAccessibleCourses(1)).Returns(model);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(1, 1)).Returns(true); 
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);
            var result = (ObjectResult)adminApiController.GetReportsV2Async(1).Result;

            // Assert
            Assert.Equal(((int)HttpStatusCode.OK).ToString(), result.StatusCode.ToString());
            Assert.Equal(model, result.Value);
            mockAdminServiceInternal.Verify(mock => mock.GetAccessibleOffersAndCoursesAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetReportsV2_SingleOffer_Failure_InvalidOffer()
        {
            AccessibleCoursesModel model = new AccessibleCoursesModel();
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAdminServiceInternal.Setup(m => m.GetAccessibleCourses(-2)).Returns(model);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(-2, 1)).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(-2)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => adminApiController.GetReportsV2Async(-2));

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter categoryId having value -2", ex.Message);
            mockAdminServiceInternal.Verify(mock => mock.GetAccessibleOffersAndCoursesAsync(It.IsAny<int>()), Times.Never);
            mockAdminServiceInternal.Verify(mock => mock.GetAccessibleCourses(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetReportsV2_SingleOffer_Failure_Forbidden()
        {
            AccessibleCoursesModel model = new AccessibleCoursesModel();
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAdminServiceInternal.Setup(m => m.GetAccessibleCourses(1)).Returns(model);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(1, 1)).Returns(false);
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);
            var ex = await Assert.ThrowsAsync<HttpException>(() => adminApiController.GetReportsV2Async(1));

            // Assert
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on categoryId having value 1", ex.Message);
            mockAdminServiceInternal.Verify(mock => mock.GetAccessibleOffersAndCoursesAsync(It.IsAny<int>()), Times.Never);
            mockAdminServiceInternal.Verify(mock => mock.GetAccessibleCourses(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void GetLessonAnalyticsForCourse_Success()
        {
            LessonAnalyticsModel model = new LessonAnalyticsModel();
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAdminServiceInternal.Setup(m => m.GetLessonAnalyticsForCourse(1)).Returns(model);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, 1)).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            var result = (ObjectResult)adminApiController.GetLessonAnalyticsReportForCourseAsync(1).Result;

            // Assert
            Assert.Equal(((int)HttpStatusCode.OK).ToString(), result.StatusCode.ToString());
            Assert.Equal(model, result.Value);
        }

        [Fact]
        public async Task GetLessonAnalyticsForCourse_Failure_Forbidden()
        {
            LessonAnalyticsModel model = new LessonAnalyticsModel();
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAdminServiceInternal.Setup(m => m.GetLessonAnalyticsForCourse(1)).Returns(model);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, 1)).Returns(false);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            var ex = await Assert.ThrowsAsync<HttpException>(() => adminApiController.GetLessonAnalyticsReportForCourseAsync(1));

            // Assert
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockAdminServiceInternal.Verify(mock => mock.GetLessonAnalyticsForCourse(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetLessonAnalyticsForCourse_Failure_InvalidCourseId()
        {
            LessonAnalyticsModel model = new LessonAnalyticsModel();
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAdminServiceInternal.Setup(m => m.GetLessonAnalyticsForCourse(1)).Returns(model);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(-1, 1)).Returns(false);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => adminApiController.GetLessonAnalyticsReportForCourseAsync(-1));

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value -1", ex.Message);
            mockAdminServiceInternal.Verify(mock => mock.GetLessonAnalyticsForCourse(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void GetQuizAnalyticsForCourse_Success()
        {
            QuizAnalyticsModel model = new QuizAnalyticsModel();
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAdminServiceInternal.Setup(m => m.GetQuizAnalyticsForCourse(1)).Returns(model);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, 1)).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            var result = (ObjectResult)adminApiController.GetQuizAnalyticsReportForCourseAsync(1).Result;

            // Assert
            Assert.Equal(((int)HttpStatusCode.OK).ToString(), result.StatusCode.ToString());
            Assert.Equal(model, result.Value);
        }

        [Fact]
        public async Task GetQuizAnalyticsForCourse_Failure_Forbidden()
        {
            QuizAnalyticsModel model = new QuizAnalyticsModel();
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAdminServiceInternal.Setup(m => m.GetQuizAnalyticsForCourse(1)).Returns(model);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, 1)).Returns(false);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            var ex = await Assert.ThrowsAsync<HttpException>(() => adminApiController.GetQuizAnalyticsReportForCourseAsync(1));

            // Assert
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockAdminServiceInternal.Verify(mock => mock.GetQuizAnalyticsForCourse(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetQuizAnalyticsForCourse_Failure_InvalidCourseId()
        {
            QuizAnalyticsModel model = new QuizAnalyticsModel();
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAdminServiceInternal.Setup(m => m.GetQuizAnalyticsForCourse(1)).Returns(model);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, 1)).Returns(false);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => adminApiController.GetQuizAnalyticsReportForCourseAsync(-1));

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value -1", ex.Message);
            mockAdminServiceInternal.Verify(mock => mock.GetQuizAnalyticsForCourse(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void GetGraphAnalyticsReportAndMetaForCourseAsync_Success()
        {
            CourseUserGraphAnalyticsAndMetaModel model = new CourseUserGraphAnalyticsAndMetaModel();
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAdminServiceInternal.Setup(m => m.GetCourseUsersGraphAndCourseDataAsync(1, 1)).ReturnsAsync(model);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, 1)).Returns(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(1, 1)).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);

            var result = (ObjectResult)adminApiController.GetGraphAnalyticsReportAndMetaForCourseAsync(1, 1).Result;

            // Assert
            Assert.Equal(((int)HttpStatusCode.OK).ToString(), result.StatusCode.ToString());
            Assert.Equal(model, result.Value);
        }

        [Fact]
        public async Task GetGraphAnalyticsReportAndMetaForCourseAsync_Failure_ForbiddenCourseAsync()
        {
            CourseUserGraphAnalyticsAndMetaModel model = new CourseUserGraphAnalyticsAndMetaModel();
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAdminServiceInternal.Setup(m => m.GetCourseUsersGraphAndCourseDataAsync(1, 1)).ReturnsAsync(model);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(1, 1)).Returns(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, 1)).Returns(false);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);
            var ex = await Assert.ThrowsAsync<HttpException>(() => adminApiController.GetGraphAnalyticsReportAndMetaForCourseAsync(1, 1));

            // Assert
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockAdminServiceInternal.Verify(mock => mock.GetCourseUsersGraphAndCourseDataAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetGraphAnalyticsReportAndMetaForCourseAsync_Failure_InvalidCourseIdAsync()
        {
            CourseUserGraphAnalyticsAndMetaModel model = new CourseUserGraphAnalyticsAndMetaModel();
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAdminServiceInternal.Setup(m => m.GetCourseUsersGraphAndCourseDataAsync(1, 1)).ReturnsAsync(model);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, 1)).Returns(false);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(1, 1)).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);
            var ex = await Assert.ThrowsAsync<HttpException>(() => adminApiController.GetGraphAnalyticsReportAndMetaForCourseAsync(-1, 1));

            // Assert
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value -1", ex.Message);
            mockAdminServiceInternal.Verify(mock => mock.GetCourseUsersGraphAndCourseDataAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetGraphAnalyticsReportAndMetaForCourseAsync_Failure_ForbiddenCategoryAsync()
        {
            CourseUserGraphAnalyticsAndMetaModel model = new CourseUserGraphAnalyticsAndMetaModel();
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAdminServiceInternal.Setup(m => m.GetCourseUsersGraphAndCourseDataAsync(1, 1)).ReturnsAsync(model);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(1, 1)).Returns(false);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);
            var ex = await Assert.ThrowsAsync<HttpException>(() => adminApiController.GetGraphAnalyticsReportAndMetaForCourseAsync(1, 1));

            // Assert
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on categoryId having value 1", ex.Message);
            mockAdminServiceInternal.Verify(mock => mock.GetCourseUsersGraphAndCourseDataAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetGraphAnalyticsReportAndMetaForCourseAsync_Failure_InvalidCategoryIdAsync()
        {
            CourseUserGraphAnalyticsAndMetaModel model = new CourseUserGraphAnalyticsAndMetaModel();
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAdminServiceInternal.Setup(m => m.GetCourseUsersGraphAndCourseDataAsync(1, 1)).ReturnsAsync(model);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(1, 1)).Returns(false);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(-1)).ReturnsAsync(true);
            var ex = await Assert.ThrowsAsync<HttpException>(() => adminApiController.GetGraphAnalyticsReportAndMetaForCourseAsync(1, -1));

            // Assert
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on categoryId having value -1", ex.Message);
            mockAdminServiceInternal.Verify(mock => mock.GetCourseUsersGraphAndCourseDataAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void GetLearnerAnalyticsReportForCourse_Success()
        {
            string model = string.Empty;
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAdminServiceInternal.Setup(m => m.GetLearnerAnalyticsForCourse(1, string.Empty)).Returns(model);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, 1)).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            var result = (ObjectResult)adminApiController.GetLearnerAnalyticsReportForCourseAsync(1, string.Empty).Result;

            // Assert
            Assert.Equal(((int)HttpStatusCode.OK).ToString(), result.StatusCode.ToString());
            Assert.Equal(model, result.Value);
        }

        [Fact]
        public async Task GetLearnerAnalyticsReportForCourse_Failure_Forbidden()
        {
            string model = string.Empty;
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAdminServiceInternal.Setup(m => m.GetLearnerAnalyticsForCourse(1, string.Empty)).Returns(model);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, 1)).Returns(false);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            var ex = await Assert.ThrowsAsync<HttpException>(() => adminApiController.GetLearnerAnalyticsReportForCourseAsync(1, string.Empty));

            // Assert
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockAdminServiceInternal.Verify(mock => mock.GetLearnerAnalyticsForCourse(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task GetLearnerAnalyticsReportForCourse_Failure_InvalidCourseId()
        {
            string model = string.Empty;
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAdminServiceInternal.Setup(m => m.GetLearnerAnalyticsForCourse(1, string.Empty)).Returns(model);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, 1)).Returns(false);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => adminApiController.GetLearnerAnalyticsReportForCourseAsync(-1, string.Empty));

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value -1", ex.Message);
            mockAdminServiceInternal.Verify(mock => mock.GetQuizAnalyticsForCourse(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task AddGlobalAdminsAsync_NoContact_Failure()
        {
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            ContactsDataHolder adminContacts = new ContactsDataHolder();

            var ex = await Assert.ThrowsAsync<HttpException>(() => adminApiController.AddGlobalAdminsV2Async(adminContacts));
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal("The Contacts attribute provided in request body is invalid or unprocessable.", ex.Message);

            mockAdminServiceInternal.Verify(mock => mock.AddGlobalAdminsAsync(adminContacts, TestConstants.SuperAdmin.Id), Times.Never);
        }

        [Fact]
        public async Task AddGlobalAdminsAsync_HubDevice_NotRegistered_Failure()
        {
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            ContactsDataHolder adminContacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            mockConfigHelper.Setup(m => m.IsHubDevice()).Returns(true);
            mockResourceValidator.Setup(m => m.IsUserRegisteredOnDevice(TestConstants.TestEmail1)).Returns(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => adminApiController.AddGlobalAdminsV2Async(adminContacts));
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter adminContact having value " + TestConstants.TestEmail1, ex.Message);

            mockAdminServiceInternal.Verify(mock => mock.AddGlobalAdminsAsync(adminContacts, TestConstants.SuperAdmin.Id), Times.Never);
        }

        [Fact]
        public async Task AddGlobalAdminsAsync_HubDevice_ValidUser_Success()
        {
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            ContactsDataHolder adminContacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            mockConfigHelper.Setup(m => m.IsHubDevice()).Returns(true);
            mockResourceValidator.Setup(m => m.IsUserRegisteredOnDevice(TestConstants.TestEmail1)).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestEmail1)).ReturnsAsync(true);

            var result = await adminApiController.AddGlobalAdminsV2Async(adminContacts);
            Assert.IsType<NoContentResult>(result);

            mockAdminServiceInternal.Verify(mock => mock.AddGlobalAdminsAsync(adminContacts, TestConstants.SuperAdmin.Id), Times.Once);
        }

        [Fact]
        public async Task AddGlobalAdminsAsync_NotHubDevice_ValidUser_Success()
        {
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            ContactsDataHolder adminContacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            mockConfigHelper.Setup(m => m.IsHubDevice()).Returns(false);
            mockResourceValidator.Setup(m => m.IsUserRegisteredOnDevice(TestConstants.TestEmail1)).Returns(false);
            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestEmail1)).ReturnsAsync(true);

            var result = await adminApiController.AddGlobalAdminsV2Async(adminContacts);
            Assert.IsType<NoContentResult>(result);

            mockAdminServiceInternal.Verify(mock => mock.AddGlobalAdminsAsync(adminContacts, TestConstants.SuperAdmin.Id), Times.Once);
        }

        [Fact]
        public async Task DeleteGlobalAdminsAsync_InvalidUser_Failure()
        {
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            ContactsDataHolder adminContacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestEmail1)).ReturnsAsync(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => adminApiController.DeleteGlobalAdminsV2Async(adminContacts));
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter adminContact having value " + TestConstants.TestEmail1, ex.Message);

            mockAdminServiceInternal.Verify(mock => mock.DeleteGlobalAdminsAsync(adminContacts, TestConstants.SuperAdmin.Id), Times.Never);
        }

        [Fact]
        public async Task DeleteGlobalAdminsAsync_SelfDeletion_Failure()
        {
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            ContactsDataHolder adminContacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.SuperAdmin.EmailAddress } };
            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestEmail1)).ReturnsAsync(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => adminApiController.DeleteGlobalAdminsV2Async(adminContacts));
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(ErrorResource.ErrorSelfRemovalFromAdminListNotAllowed, ex.Message);

            mockAdminServiceInternal.Verify(mock => mock.DeleteGlobalAdminsAsync(adminContacts, TestConstants.SuperAdmin.Id), Times.Never);
        }

        [Fact]
        public async Task DeleteGlobalAdminsAsync_ValidUser_Success()
        {
            adminApiController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            ContactsDataHolder adminContacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestEmail1)).ReturnsAsync(true);

            var result = await adminApiController.DeleteGlobalAdminsV2Async(adminContacts);
            Assert.IsType<NoContentResult>(result);

            mockAdminServiceInternal.Verify(mock => mock.DeleteGlobalAdminsAsync(adminContacts, TestConstants.SuperAdmin.Id), Times.Once);
        }
    }
}
