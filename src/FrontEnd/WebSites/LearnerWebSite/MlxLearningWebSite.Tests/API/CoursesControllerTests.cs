// ***********************************************************************************
// <copyright file="CoursesControllerTests.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.FrontEnd.API;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Helpers.Entities;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using Moq;
    using Xunit;
    using User = Microsoft.Learning.Mlx.Models.User;

    /// <summary>
    /// Unit tests for <see cref="CoursesControllerTests"/> class.
    /// </summary>
    public class CoursesControllerTests
    {
        private readonly CoursesController coursesController;

        private readonly Mock<ICourseServiceInternal> mockCourseServiceInternal;

        private readonly Mock<IUserProgressService> mockUserProgressService;

        private readonly Mock<AuthorizationManager> mockAuthorizationManager;

        private readonly Mock<ResourceValidator> mockResourceValidator;

        /// <summary>
        /// Initializes a new instance of the <see cref="CategoryControllerTests"/> class.
        ///  sets up required mocks and controller classes.
        /// </summary>
        public CoursesControllerTests()
        {
            mockCourseServiceInternal = new Mock<ICourseServiceInternal>();
            mockUserProgressService = new Mock<IUserProgressService>();
            var mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockAuthorizationManager = new Mock<AuthorizationManager>(mockDataAccessFactory.Object);
            mockResourceValidator = new Mock<ResourceValidator>(new Mock<ILogger<ResourceValidator>>().Object, mockDataAccessFactory.Object);
            coursesController = new CoursesController(new Mock<ILogger<CoursesController>>().Object, mockCourseServiceInternal.Object, mockAuthorizationManager.Object, mockResourceValidator.Object, mockUserProgressService.Object);
            coursesController.ControllerContext.HttpContext = new DefaultHttpContext();
        }

        [Fact]
        public async Task GetMyCourses_VerifyGetMyCoursesCall_GivenValidRequestAsync()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            string registrationStatus = TestConstants.Registered;
            var result = await coursesController.GetMyCoursesV3Async(registrationStatus);

            mockCourseServiceInternal.Verify(c => c.ListRegisteredCoursesAsync(TestConstants.SuperAdmin.Id, string.Empty), Times.Once);
        }

        [Fact]
        public async Task GetMyCourses_VerifyGetMyCoursesCall_EmptyRegistrationStatus()
        {
            string registrationStatus = "abcd";
            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.GetMyCoursesV2Async(registrationStatus));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(registrationStatus)), ex.Message);
            mockCourseServiceInternal.Verify(c => c.GetMyCoursesAsync(0, registrationStatus, string.Empty), Times.Never);
        }

        [Fact]
        public async Task GetMyCourses_VerifyGetAllCoursesCall_GivenValidRequestAsync()
        {
            string registrationStatus = string.Empty;
            var result = await coursesController.GetMyCoursesV2Async(registrationStatus);

            mockCourseServiceInternal.Verify(c => c.GetAllCoursesAsync(0, string.Empty, 0), Times.Once);
        }

        [Fact]
        public async Task GetCourseGroups_VerifyGetAllCourseGroups_Success()
        {
            int courseId = 1;
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var expected = new List<CourseGroupInfo> { new CourseGroupInfo { GroupId = 1 } };
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            this.mockCourseServiceInternal.Setup(service => service.GetCourseGroupsAsync(It.IsAny<int>())).ReturnsAsync(expected);

            var actual = await coursesController.GetCourseGroupsAsync(courseId);
            ObjectResult res = (ObjectResult)actual;

            Assert.True(res.StatusCode.Equals(200));
            Assert.IsType<List<CourseGroupInfo>>(res.Value);
            mockCourseServiceInternal.Verify(c => c.GetCourseGroupsAsync(courseId), Times.Once);
        }

        [Fact]
        public async Task GetCourseGroupsAsync_CourseDoesntExist_Failure()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.GetCourseGroupsAsync(courseId));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId), ex.Message);
            mockCourseServiceInternal.Verify(c => c.GetCourseGroupsAsync(courseId), Times.Never);
        }

        [Fact]
        public async Task GetCourseGroupsAsync_CourseForbidden_Failure()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.GetCourseGroupsAsync(courseId));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId), ex.Message);
            mockCourseServiceInternal.Verify(c => c.GetCourseGroupsAsync(courseId), Times.Never);
        }

        [Fact]
        public async Task SearchUsersAsync_ShortSearchQuery_Failure()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            var searchTerm = "ab";

            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.SearchUsersAsync(searchTerm, courseId));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal(ErrorResource.ErrorInvalidUserSearch, ex.Message);
            mockCourseServiceInternal.Verify(c => c.SearchUsers(searchTerm, courseId), Times.Never);
        }

        [Fact]
        public async Task SearchUsersAsync_LargeSearchQuery_Failure()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            var searchTerm = CommonHelper.GenerateRandomString(101);

            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.SearchUsersAsync(searchTerm, courseId));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal(ErrorResource.ErrorInvalidUserSearch, ex.Message);
            mockCourseServiceInternal.Verify(c => c.SearchUsers(searchTerm, courseId), Times.Never);
        }

        [Fact]
        public async Task SearchUsersAsync_CourseDoesntExist_Failure()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            var searchTerm = CommonHelper.GenerateRandomString(10);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.SearchUsersAsync(searchTerm, courseId));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId), ex.Message);
            mockCourseServiceInternal.Verify(c => c.SearchUsers(searchTerm, courseId), Times.Never);
        }

        [Fact]
        public async Task SearchUsersAsync_CourseForbidden_Failure()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            var searchTerm = CommonHelper.GenerateRandomString(10);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(courseId, TestConstants.SuperAdmin.Id)).Returns(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.SearchUsersAsync(searchTerm, courseId));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId), ex.Message);
            mockCourseServiceInternal.Verify(c => c.SearchUsers(searchTerm, courseId), Times.Never);
        }

        [Fact]
        public async Task SearchUsersAsync_Success()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var expected = new List<User>() { new User() { Id = 1 } };
            var courseId = 1;
            var searchTerm = CommonHelper.GenerateRandomString(10);
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(courseId, TestConstants.SuperAdmin.Id)).Returns(true);
            mockCourseServiceInternal.Setup(c => c.SearchUsers(searchTerm, courseId)).Returns(expected);

            var res = (ObjectResult)await coursesController.SearchUsersAsync(searchTerm, courseId);

            Assert.Equal(expected, res.Value);
        }

        [Fact]
        public async Task UpdateCourseModuleStatusV1Async_Forbidden_Failure()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            ModulesList modulesList = new ModulesList() { CourseModules = new List<CourseModule>() { new CourseModule() { Id = 1 } } };
            mockAuthorizationManager.Setup(m => m.CanPerformCourseItemLearnerOperationsAsync(1, false, TestConstants.SuperAdmin.Id)).ReturnsAsync(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.UpdateCourseModuleStatusV1Async(modulesList));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, "Id", 1), ex.Message);
            mockCourseServiceInternal.Verify(c => c.UpdateCourseModuleStatusAsync(modulesList, TestConstants.SuperAdmin, string.Empty), Times.Never);
        }

        [Fact]
        public async Task UpdateCourseModuleStatusV1Async_Success()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            ModulesList modulesList = new ModulesList() { CourseModules = new List<CourseModule>() { new CourseModule() { Id = 1 } } };
            mockAuthorizationManager.Setup(m => m.CanPerformCourseItemLearnerOperationsAsync(1, false, TestConstants.SuperAdmin.Id)).ReturnsAsync(true);
            CourseModuleResponseList expected = new CourseModuleResponseList() { CourseModuleResponseItemList = new List<CourseModuleResponse>() };
            mockCourseServiceInternal.Setup(m => m.UpdateCourseModuleStatusAsync(modulesList, TestConstants.SuperAdmin, string.Empty)).ReturnsAsync(expected);

            var res = (ObjectResult)await coursesController.UpdateCourseModuleStatusV1Async(modulesList);

            Assert.Equal(expected, res.Value);
        }

        [Fact]
        public async Task GetCourseLessonUrlsV1Async_CourseDoesntExist_Failure()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.GetCourseLessonUrlsV1Async(courseId));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId), ex.Message);
            mockCourseServiceInternal.Verify(c => c.GetCourseValidLessonUrlsAsync(TestConstants.SuperAdmin.Id, courseId, It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task GetCourseLessonUrlsV1Async_CourseForbidden_Failure()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseLearnerOperationsAsync(1, TestConstants.SuperAdmin.Id)).ReturnsAsync(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.GetCourseLessonUrlsV1Async(courseId));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId), ex.Message);
            mockCourseServiceInternal.Verify(c => c.GetCourseValidLessonUrlsAsync(TestConstants.SuperAdmin.Id, courseId, It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task GetCourseLessonUrlsV1Async_Success()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            var expected = new List<SecureLessonEntity>() { new SecureLessonEntity(1, string.Empty) };
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseLearnerOperationsAsync(1, TestConstants.SuperAdmin.Id)).ReturnsAsync(true);
            mockCourseServiceInternal.Setup(c => c.GetCourseValidLessonUrlsAsync(TestConstants.SuperAdmin.Id, courseId, It.IsAny<string>())).ReturnsAsync(expected);

            var res = (ObjectResult)await coursesController.GetCourseLessonUrlsV1Async(courseId);

            Assert.Equal(expected, res.Value);
        }

        [Fact]
        public async Task GetContentV4Async_CourseDoesntExist_Failure()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.GetContentV4Async(courseId));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId), ex.Message);
            mockCourseServiceInternal.Verify(c => c.GetCourseContentAsync(TestConstants.SuperAdmin, courseId, It.IsAny<string>(), It.IsAny<string>(), false, 4), Times.Never);
        }

        [Fact]
        public async Task GetContentV4Async_CourseForbidden_Failure()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseLearnerOperationsAsync(1, TestConstants.SuperAdmin.Id)).ReturnsAsync(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.GetContentV4Async(courseId));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId), ex.Message);
            mockCourseServiceInternal.Verify(c => c.GetCourseContentAsync(TestConstants.SuperAdmin, courseId, It.IsAny<string>(), It.IsAny<string>(), false, 4), Times.Never);
        }

        [Fact]
        public async Task GetContentV4Async_Success()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseLearnerOperationsAsync(1, TestConstants.SuperAdmin.Id)).ReturnsAsync(true);
            var expected = new CourseContent() { ContentLanguage = "en-US" };
            mockCourseServiceInternal.Setup(c => c.GetCourseContentAsync(TestConstants.SuperAdmin, courseId, It.IsAny<string>(), It.IsAny<string>(), false, 4)).ReturnsAsync(expected);
            var res = (ObjectResult)await coursesController.GetContentV4Async(courseId);

            Assert.Equal(expected, res.Value);
        }

        [Fact]
        public async Task GenerateTokenAsync_CourseDoesntExist_Failure()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.GenerateTokenAsync(courseId));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId), ex.Message);
            mockCourseServiceInternal.Verify(c => c.CreateTokenAsync(TestConstants.SuperAdmin.Id, courseId, It.IsAny<ContentLanguage>()), Times.Never);
        }

        [Fact]
        public async Task GenerateTokenAsync_CourseForbidden_Failure()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseLearnerOperationsAsync(1, TestConstants.SuperAdmin.Id)).ReturnsAsync(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.GenerateTokenAsync(courseId));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId), ex.Message);
            mockCourseServiceInternal.Verify(c => c.CreateTokenAsync(TestConstants.SuperAdmin.Id, courseId, It.IsAny<ContentLanguage>()), Times.Never);
        }

        [Fact]
        public async Task GenerateTokenAsync_Success()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseLearnerOperationsAsync(1, TestConstants.SuperAdmin.Id)).ReturnsAsync(true);
            var expected = new MediaServicesToken() { Token = string.Empty };
            mockCourseServiceInternal.Setup(c => c.CreateTokenAsync(TestConstants.SuperAdmin.Id, courseId, It.IsAny<ContentLanguage>())).ReturnsAsync(expected);
            var res = (ObjectResult)await coursesController.GenerateTokenAsync(courseId);

            Assert.Equal(expected, res.Value);
        }

        [Fact]
        public async Task GetCourseMetadataAsync_CourseDoesntExist_Failure()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.GetCourseMetadataAsync(courseId));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId), ex.Message);
            mockCourseServiceInternal.Verify(c => c.GetCourseMetaData(courseId), Times.Never);
        }

        [Fact]
        public async Task GetCourseMetadataAsync_Success()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            var expected = new CourseOutlineModel() { ProductId = 1 };
            mockCourseServiceInternal.Setup(c => c.GetCourseMetaData(courseId)).Returns(expected);
            var res = (ObjectResult)await coursesController.GetCourseMetadataAsync(courseId);

            Assert.Equal(expected, res.Value);
        }

        [Fact]
        public async Task GetCourseAdminsV2Async_CourseDoesntExist_Failure()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.GetCourseAdminsV2Async(courseId));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId), ex.Message);
            mockCourseServiceInternal.Verify(c => c.GetCourseAdmins(courseId, 0, 1000, TestConstants.SuperAdmin.RoleBitmask), Times.Never);
        }

        [Fact]
        public async Task GetCourseAdminsV2Async_CourseForbidden_Failure()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.GetCourseAdminsV2Async(courseId));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId), ex.Message);
            mockCourseServiceInternal.Verify(c => c.GetCourseAdmins(courseId, 0, 1000, TestConstants.SuperAdmin.RoleBitmask), Times.Never);
        }

        [Fact]
        public async Task GetCourseAdminsV2Async_Success()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            var expected = new CourseOfferEntity() { AdminModel = new CourseUsersModel() };
            mockCourseServiceInternal.Setup(c => c.GetCourseAdmins(courseId, 0, 1000, TestConstants.SuperAdmin.RoleBitmask)).Returns(expected);
            var res = (ObjectResult)await coursesController.GetCourseAdminsV2Async(courseId);

            Assert.Equal(expected, res.Value);
        }

        [Fact]
        public async Task DeleteCourseUserProgressV2Async_CourseDoesntExist_Failure()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.DeleteCourseUserProgressV2Async(courseId, TestConstants.TestEmail1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId), ex.Message);
            mockCourseServiceInternal.Verify(c => c.DeleteCourseUserProgressAsync(TestConstants.SuperAdmin.Id, courseId, TestConstants.TestEmail1), Times.Never);
        }

        [Fact]
        public async Task DeleteCourseUserProgressV2Async_Success()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            var expected = new CourseOutlineModel() { ProductId = 1 };
            mockCourseServiceInternal.Setup(c => c.DeleteCourseUserProgressAsync(TestConstants.SuperAdmin.Id, courseId, TestConstants.TestEmail1)).Returns(Task.CompletedTask);
            await coursesController.DeleteCourseUserProgressV2Async(courseId, TestConstants.TestEmail1);
        }

        [Fact]
        public async Task CompleteUsersProgressAsync_CourseDoesntExist_Failure()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            var reqContacts = new UserContactsDataHolder() { UserContacts = new List<string>() };
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.CompleteUsersProgressAsync(courseId, reqContacts));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId), ex.Message);
            mockCourseServiceInternal.Verify(c => c.CompleteUsersProgressAsync(courseId, TestConstants.SuperAdmin.Id, reqContacts, It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task CompleteUsersProgressAsync_Success()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            var reqContacts = new UserContactsDataHolder() { UserContacts = new List<string>() };
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            var expected = new CourseOutlineModel() { ProductId = 1 };
            mockCourseServiceInternal.Setup(c => c.CompleteUsersProgressAsync(courseId, TestConstants.SuperAdmin.Id, reqContacts, It.IsAny<string>())).ReturnsAsync(new List<string>());
            await coursesController.CompleteUsersProgressAsync(courseId, reqContacts);
        }

        [Fact]
        public async Task CompleteUsersProgressAsync_Learner_CourseDoesntExist_Failure()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.CompleteUsersProgressAsync(courseId));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId), ex.Message);
            mockCourseServiceInternal.Verify(c => c.CompleteCourseForUserAsync(courseId, TestConstants.SuperAdmin, It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task CompleteUsersProgressAsync_Learner_CourseForbidden_Failure()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseLearnerOperationsAsync(1, TestConstants.SuperAdmin.Id)).ReturnsAsync(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.CompleteUsersProgressAsync(courseId));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId), ex.Message);
            mockCourseServiceInternal.Verify(c => c.CompleteCourseForUserAsync(courseId, TestConstants.SuperAdmin, It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task CompleteUsersProgressAsync_Learner_Success()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseLearnerOperationsAsync(1, TestConstants.SuperAdmin.Id)).ReturnsAsync(true);
            mockCourseServiceInternal.Setup(c => c.CompleteCourseForUserAsync(courseId, TestConstants.SuperAdmin, It.IsAny<string>(), It.IsAny<string>())).Returns(Task.CompletedTask);
            await coursesController.CompleteUsersProgressAsync(courseId);
        }

        [Fact]
        public async Task ImportCourseLessonsProgressAsync_CourseDoesntExist_Failure()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            var reqProgressData = new ImportLessonProgressHolder() { LessonProgress = new List<CourseModule>() };
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.ImportCourseLessonsProgressAsync(courseId, reqProgressData));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId), ex.Message);
            mockCourseServiceInternal.Verify(c => c.ImportLessonProgressAsync(courseId, reqProgressData, It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task ImportCourseLessonsProgressAsync_LessonDoesntExist_Failure()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            var reqProgressData = new ImportLessonProgressHolder() { LessonProgress = new List<CourseModule>() { new CourseModule() { Id = 1 } } };
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.AreValidLessonsAsync(1, new List<int>() { 1 })).ReturnsAsync(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => coursesController.ImportCourseLessonsProgressAsync(courseId, reqProgressData));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorAbsentLessons, courseId), ex.Message);
            mockCourseServiceInternal.Verify(c => c.ImportLessonProgressAsync(courseId, reqProgressData, It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task ImportCourseLessonsProgressAsync_Success()
        {
            coursesController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var courseId = 1;
            var reqProgressData = new ImportLessonProgressHolder() { LessonProgress = new List<CourseModule>() { new CourseModule() { Id = 1 } } };
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.AreValidLessonsAsync(1, new List<int>() { 1 })).ReturnsAsync(true);

            var expected = new CourseModuleResponseList() { CourseModuleResponseItemList = new List<CourseModuleResponse>() };
            mockCourseServiceInternal.Setup(c => c.ImportLessonProgressAsync(courseId, reqProgressData, It.IsAny<string>())).ReturnsAsync(expected);
            var res = (ObjectResult)await coursesController.ImportCourseLessonsProgressAsync(courseId, reqProgressData);

            Assert.Equal(expected, res.Value);
        }
    }
}
