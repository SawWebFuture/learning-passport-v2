// ***********************************************************************************
// <copyright file="EditCourseControllerTests.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.FrontEnd.Models.Courses.V1;
    using Microsoft.Learning.Mlx.FrontEnd.Models.Utils;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Users;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for <see cref="EditCourseController"/> class.
    /// </summary>
    public class EditCourseControllerTests
    {
        private readonly EditCourseController editCourseController;
        
        private readonly Mock<IEditCourseServiceInternal> mockEditCourseService;

        private readonly Mock<AssignCourseToUserMapper> mockAssignCourseToUserMapper;

        private readonly Mock<AuthorizationManager> mockAuthorizationManager;

        private readonly Mock<ResourceValidator> mockResourceValidator;

        private readonly Mock<ConfigHelper> mockConfigHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="EditCourseControllerTests"/> class.
        /// Sets up required mocks and controller classes.
        /// </summary>
        public EditCourseControllerTests()
        {
            mockEditCourseService = new Mock<IEditCourseServiceInternal>();
            var mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockAuthorizationManager = new Mock<AuthorizationManager>(mockDataAccessFactory.Object);
            mockResourceValidator = new Mock<ResourceValidator>(new Mock<ILogger<ResourceValidator>>().Object, mockDataAccessFactory.Object);
            mockConfigHelper = new Mock<ConfigHelper>();

            var mockIdentityValidator = new Mock<IdentityValidator>();
            var mockAssignCourseToUserCsvMapper = new Mock<AssignCourseToUserCsvMapper>();
            var mockAssignCourseToUserJsonMapper = new Mock<AssignCourseToUserJsonMapper>();
            mockAssignCourseToUserMapper = new Mock<AssignCourseToUserMapper>(mockIdentityValidator.Object, mockAssignCourseToUserCsvMapper.Object, mockAssignCourseToUserJsonMapper.Object);

            editCourseController = new EditCourseController(new Mock<ILogger<EditCourseController>>().Object, mockEditCourseService.Object, mockAssignCourseToUserMapper.Object, mockAuthorizationManager.Object, mockResourceValidator.Object, mockConfigHelper.Object)
            {
                ControllerContext = new ControllerContext(),
            };
            editCourseController.ControllerContext.HttpContext = new DefaultHttpContext();
        }

        [Fact]
        public async Task GetLessonsStatusAsync_InvalidCourseID_Failure()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.GetLessonsStatusAsync(1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.GetLessonsStatus(1, 1), Times.Never);
        }

        [Fact]
        public async Task GetLessonsStatusAsync_ForbiddenCourseID_Failure()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.GetLessonsStatusAsync(1));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.GetLessonsStatus(1, 1), Times.Never);
        }

        [Fact]
        public async Task GetLessonsStatusAsync_Success()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            await editCourseController.GetLessonsStatusAsync(1);
            mockEditCourseService.Verify(m => m.GetLessonsStatus(1, 1), Times.Once);
        }

        [Fact]
        public async Task AddUpdateLessonAsync_InvalidCourseID_Failure()
        {
            var lessonContent = new Lesson() { Id = "1" };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.AddUpdateLessonAsync(1, lessonContent));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.AddUpdateLessonAsync(1, lessonContent, 1, null), Times.Never);
        }

        [Fact]
        public async Task AddUpdateLessonAsync_ForbiddenCourseID_Failure()
        {
            var lessonContent = new Lesson() { Id = "1" };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.AddUpdateLessonAsync(1, lessonContent));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.AddUpdateLessonAsync(1, lessonContent, 1, null), Times.Never);
        }

        [Fact]
        public async Task AddUpdateLessonAsync_Success()
        {
            var lessonContent = new Lesson() { Id = "1" };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            await editCourseController.AddUpdateLessonAsync(1, lessonContent);
            mockEditCourseService.Verify(m => m.AddUpdateLessonAsync(1, lessonContent, 1, null), Times.Once);
        }

        [Fact]
        public async Task AddCourseItemsAsync_InvalidCourseID_Failure()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.AddCourseItemsAsync(1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.AddCourseItemsAsync(1, 1, It.IsAny<List<string>>()), Times.Never);
        }

        [Fact]
        public async Task AddCourseItemsAsync_ForbiddenCourseID_Failure()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.AddCourseItemsAsync(1));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.AddCourseItemsAsync(1, 1, It.IsAny<List<string>>()), Times.Never);
        }

        [Fact]
        public async Task AddUpdateKCAsync_InvalidCourseID_Failure()
        {
            var quizContent = new KC() { Id = "1" };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.AddUpdateKCAsync(1, quizContent));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.AddUpdateKC(1, quizContent, 1, null), Times.Never);
        }

        [Fact]
        public async Task AddUpdateKCAsync_ForbiddenCourseID_Failure()
        {
            var quizContent = new KC() { Id = "1" };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.AddUpdateKCAsync(1, quizContent));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.AddUpdateKC(1, quizContent, 1, null), Times.Never);
        }

        [Fact]
        public async Task AddUpdateKCAsync_Success()
        {
            var quizContent = new KC() { Id = "1" };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            await editCourseController.AddUpdateKCAsync(1, quizContent);
            mockEditCourseService.Verify(m => m.AddUpdateKC(1, quizContent, 1, null), Times.Once);
        }

        [Fact]
        public async Task RemoveCourseItemAsync_InvalidCourseID_Failure()
        {
            var itemsToRemove = new RemoveCourseItem() { CourseItemId = 1 };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.RemoveCourseItemAsync(1, itemsToRemove));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.RemoveCourseItemAsync(1, itemsToRemove, 1), Times.Never);
        }

        [Fact]
        public async Task RemoveCourseItemAsync_ForbiddenCourseID_Failure()
        {
            var itemsToRemove = new RemoveCourseItem() { CourseItemId = 1 };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.RemoveCourseItemAsync(1, itemsToRemove));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.RemoveCourseItemAsync(1, itemsToRemove, 1), Times.Never);
        }

        [Fact]
        public async Task RemoveCourseItemAsync_Success()
        {
            var itemsToRemove = new RemoveCourseItem() { CourseItemId = 1 };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            await editCourseController.RemoveCourseItemAsync(1, itemsToRemove);
            mockEditCourseService.Verify(m => m.RemoveCourseItemAsync(1, itemsToRemove, 1), Times.Once);
        }

        [Fact]
        public async Task AddUpdateTextTracksToLessonAsync_InvalidCourseID_Failure()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.AddUpdateTextTracksToLessonAsync(1, 1, "en-US"));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.AddUpdateTextTracksToLessonAsync(1, 1, "en-US", It.IsAny<IFormFile>(), 1), Times.Never);
        }

        [Fact]
        public async Task AddUpdateTextTracksToLessonAsync_InvalidLessonID_Failure()
        {
            var itemsToRemove = new RemoveCourseItem() { CourseItemId = 1 };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistLessonAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.AddUpdateTextTracksToLessonAsync(1, 1, "en-US"));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter lessonId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.AddUpdateTextTracksToLessonAsync(1, 1, "en-US", It.IsAny<IFormFile>(), 1), Times.Never);
        }

        [Fact]
        public async Task AddUpdateTextTracksToLessonAsync_ForbiddenCourseID_Failure()
        {
            var itemsToRemove = new RemoveCourseItem() { CourseItemId = 1 };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistLessonAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.AddUpdateTextTracksToLessonAsync(1, 1, "en-US"));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.AddUpdateTextTracksToLessonAsync(1, 1, "en-US", It.IsAny<IFormFile>(), 1), Times.Never);
        }

        [Fact]
        public async Task RemoveTextTracksFromLessonAsync_InvalidCourseID_Failure()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.RemoveTextTracksFromLessonAsync(1, 1, "en-US"));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.RemoveTextTracksFromLessonAsync(1, 1, "en-US", 1), Times.Never);
        }

        [Fact]
        public async Task RemoveTextTracksFromLessonAsync_InvalidLessonID_Failure()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistLessonAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.RemoveTextTracksFromLessonAsync(1, 1, "en-US"));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter lessonId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.RemoveTextTracksFromLessonAsync(1, 1, "en-US", 1), Times.Never);
        }

        [Fact]
        public async Task RemoveTextTracksFromLessonAsync_ForbiddenCourseID_Failure()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistLessonAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.RemoveTextTracksFromLessonAsync(1, 1, "en-US"));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.RemoveTextTracksFromLessonAsync(1, 1, "en-US", 1), Times.Never);
        }

        [Fact]
        public async Task RemoveTextTracksFromLessonAsync_Success()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistLessonAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            await editCourseController.RemoveTextTracksFromLessonAsync(1, 1, "en-US");
            mockEditCourseService.Verify(m => m.RemoveTextTracksFromLessonAsync(1, 1, "en-US", 1), Times.Once);
        }

        [Fact]
        public async Task AddQuestionsToKCAsync_InvalidCourseID_Failure()
        {
            var questions = new AddKCQuestions() { QuestionsIdsString = string.Empty };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.AddQuestionsToKCAsync(1, 1, questions));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.AddQuestionsToKC(1, 1, questions, 1), Times.Never);
        }

        [Fact]
        public async Task AddQuestionsToKCAsync_InvalidquizID_Failure()
        {
            var questions = new AddKCQuestions() { QuestionsIdsString = string.Empty };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistQuizAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.AddQuestionsToKCAsync(1, 1, questions));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter knowledgeCheckId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.AddQuestionsToKC(1, 1, questions, 1), Times.Never);
        }

        [Fact]
        public async Task AddQuestionsToKCAsync_ForbiddenCourseID_Failure()
        {
            var questions = new AddKCQuestions() { QuestionsIdsString = string.Empty };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistQuizAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.AddQuestionsToKCAsync(1, 1, questions));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.AddQuestionsToKC(1, 1, questions, 1), Times.Never);
        }

        [Fact]
        public async Task AddQuestionsToKCAsync_Success()
        {
            var questions = new AddKCQuestions() { QuestionsIdsString = string.Empty };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistQuizAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            await editCourseController.AddQuestionsToKCAsync(1, 1, questions);
            mockEditCourseService.Verify(model => model.AddQuestionsToKC(1, 1, questions, 1), Times.Once);
        }

        [Fact]
        public async Task AddUpdateQuestionAsync_InvalidCourseID_Failure()
        {
            var questions = new AddUpdateQuestion() { Content = string.Empty };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.AddUpdateQuestionAsync(1, 1, questions));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.AddUpdateQuestion(1, 1, questions, 1), Times.Never);
        }

        [Fact]
        public async Task AddUpdateQuestionAsync_ForbiddenCourseID_Failure()
        {
            var questions = new AddUpdateQuestion() { Content = string.Empty };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.AddUpdateQuestionAsync(1, 1, questions));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.AddUpdateQuestion(1, 1, questions, 1), Times.Never);
        }

        [Fact]
        public async Task AddUpdateQuestionAsync_Success()
        {
            var questions = new AddUpdateQuestion() { Content = string.Empty };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            await editCourseController.AddUpdateQuestionAsync(1, 1, questions);
            mockEditCourseService.Verify(m => m.AddUpdateQuestion(1, 1, questions, 1), Times.Once);
        }

        [Fact]
        public void ImportQuestionsFromCsv_NonMultipart_Failure()
        {
            var ex = Assert.Throws<HttpException>(() => editCourseController.ImportQuestionsFromCsv(string.Empty));

            Assert.Equal(HttpStatusCode.UnsupportedMediaType, ex.HttpStatus);
            Assert.Equal(ErrorResource.ErrorInvalidFile, ex.Message);
        }

        [Fact]
        public async Task PublishCourseAsync_InvalidCourseID_Failure()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.PublishCourseAsync(1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.PublishCourseAsync(1, 1, It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task PublishCourseAsync_ForbiddenCourseID_Failure()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.PublishCourseAsync(1));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.PublishCourseAsync(1, 1, It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task PublishCourseAsync_Success()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            await editCourseController.PublishCourseAsync(1);
            mockEditCourseService.Verify(m => m.PublishCourseAsync(1, 1, It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task GetCourseContentAsync_InvalidCourseID_Failure()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.GetCourseContentAsync(1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.GetCourseContentAsync(1, 1, It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task GetCourseContentAsync_ForbiddenCourseID_Failure()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.GetCourseContentAsync(1));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.GetCourseContentAsync(1, 1, It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task GetCourseContentAsync_Success()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            var expected = new List<CourseContentItem>() { new CourseContentItem() { CourseItemId = 1 } };
            mockEditCourseService.Setup(m => m.GetCourseContentAsync(1, 1, It.IsAny<string>())).ReturnsAsync(expected);

            var res = (ObjectResult)await editCourseController.GetCourseContentAsync(1);

            Assert.Equal(expected, res.Value);
        }

        [Fact]
        public async Task UpdateItemsOrderAsync_InvalidCourseID_Failure()
        {
            var itemsOrder = new UpdateItemsOrder() { CourseItemIdsCsv = string.Empty };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.UpdateItemsOrderAsync(1, itemsOrder));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.UpdateItemsOrder(1, itemsOrder, 1), Times.Never);
        }

        [Fact]
        public async Task UpdateItemsOrderAsync_ForbiddenCourseID_Failure()
        {
            var itemsOrder = new UpdateItemsOrder() { CourseItemIdsCsv = string.Empty };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.UpdateItemsOrderAsync(1, itemsOrder));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.UpdateItemsOrder(1, itemsOrder, 1), Times.Never);
        }

        [Fact]
        public async Task UpdateItemsOrderAsync_Success()
        {
            var itemsOrder = new UpdateItemsOrder() { CourseItemIdsCsv = string.Empty };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            var expected = new List<CourseContentItem>() { new CourseContentItem() { CourseItemId = 1 } };
            await editCourseController.UpdateItemsOrderAsync(1, itemsOrder);

            mockEditCourseService.Verify(m => m.UpdateItemsOrder(1, itemsOrder, 1), Times.Once);
        }

        [Fact]
        public async Task UploadCourseMetadataAsync_InvalidCourseID_Failure()
        {
            var courseData = new CourseMetadata() { CourseName = "abc" };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.UploadCourseMetadataAsync(1, courseData));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.UploadCourseMetadataAsync(1, courseData, 1), Times.Never);
        }

        [Fact]
        public async Task UploadCourseMetadataAsync_ForbiddenCourseID_Failure()
        {
            var courseData = new CourseMetadata() { CourseName = "abc" };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.UploadCourseMetadataAsync(1, courseData));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.UploadCourseMetadataAsync(1, courseData, 1), Times.Never);
        }

        [Fact]
        public async Task UploadCourseMetadataAsync_InvalidLanguage_Failure()
        {
            var courseData = new CourseMetadata() { CourseName = "abc", ContentLanguage = "a_a" };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.UploadCourseMetadataAsync(1, courseData));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorInvalidParameterValue, "contentLanguage"), ex.Message);
            mockEditCourseService.Verify(m => m.UploadCourseMetadataAsync(1, courseData, 1), Times.Never);
        }

        [Fact]
        public async Task UploadCourseMetadataAsync_Success()
        {
            var courseData = new CourseMetadata() { CourseName = "abc", ContentLanguage = "en_US" };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            var expected = new List<CourseContentItem>() { new CourseContentItem() { CourseItemId = 1 } };
            await editCourseController.UploadCourseMetadataAsync(1, courseData);

            mockEditCourseService.Verify(m => m.UploadCourseMetadataAsync(1, courseData, 1), Times.Once);
        }

        [Fact]
        public async Task GetChildCoursesAsync_InvalidCourseID_Failure()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.GetChildCoursesAsync(1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.GetChildCourses(1), Times.Never);
        }

        [Fact]
        public async Task GetChildCoursesAsync_ForbiddenCourseID_Failure()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.GetChildCoursesAsync(1));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.GetChildCourses(1), Times.Never);
        }

        [Fact]
        public async Task GetChildCoursesAsync_Success()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            var expected = new List<CourseCategoryInfo>() { new CourseCategoryInfo() { Id = 1 } };
            mockEditCourseService.Setup(m => m.GetChildCourses(1)).Returns(expected);

            var res = (ObjectResult)await editCourseController.GetChildCoursesAsync(1);

            Assert.Equal(expected, res.Value);
        }

        [Fact]
        public async Task DeleteCourseAsync_InvalidCourseID_Failure()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.DeleteCourseAsync(1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.DeleteCourseAsync(1, 1), Times.Never);
        }

        [Fact]
        public async Task DeleteCourseAsync_ForbiddenCourseID_Failure()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.DeleteCourseAsync(1));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.DeleteCourseAsync(1, 1), Times.Never);
        }

        [Fact]
        public async Task DeleteCourseAsync_Success()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            var expected = new List<CourseContentItem>() { new CourseContentItem() { CourseItemId = 1 } };
            await editCourseController.DeleteCourseAsync(1);

            mockEditCourseService.Verify(m => m.DeleteCourseAsync(1, 1), Times.Once);
        }

        [Fact]
        public async Task RemoveUsersFromCourseAsync_InvalidCourseID_Failure()
        {
            var userIdsToRemove = new UserIdDataHolder() { Ids = new List<int>() { 1 } };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.RemoveUsersFromCourseAsync(1, userIdsToRemove));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.RemoveUsersFromCourse(1, userIdsToRemove, 1), Times.Never);
        }

        [Fact]
        public async Task RemoveUsersFromCourseAsync_ForbiddenCourseID_Failure()
        {
            var userIdsToRemove = new UserIdDataHolder() { Ids = new List<int>() { 1 } };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.RemoveUsersFromCourseAsync(1, userIdsToRemove));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.RemoveUsersFromCourse(1, userIdsToRemove, 1), Times.Never);
        }

        [Fact]
        public async Task RemoveUsersFromCourseAsync_Success()
        {
            var userIdsToRemove = new UserIdDataHolder() { Ids = new List<int>() { 1 } };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            var expected = new List<CourseContentItem>() { new CourseContentItem() { CourseItemId = 1 } };
            await editCourseController.RemoveUsersFromCourseAsync(1, userIdsToRemove);

            mockEditCourseService.Verify(m => m.RemoveUsersFromCourse(1, userIdsToRemove, 1), Times.Once);
        }

        [Fact]
        public async Task RemoveCourseAdminAsync_InvalidCourseID_Failure()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.RemoveCourseAdminAsync(1, 1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.RemoveCourseAdmin(1, 1, 1), Times.Never);
        }

        [Fact]
        public async Task RemoveCourseAdminAsync_ForbiddenCourseID_Failure()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.RemoveCourseAdminAsync(1, 1));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.RemoveCourseAdmin(1, 1, 1), Times.Never);
        }

        [Fact]
        public async Task RemoveCourseAdminAsync_Success()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            var expected = new List<CourseContentItem>() { new CourseContentItem() { CourseItemId = 1 } };
            await editCourseController.RemoveCourseAdminAsync(1, 1);

            mockEditCourseService.Verify(m => m.RemoveCourseAdmin(1, 1, 1), Times.Once);
        }

        [Fact]
        public async Task AddUsersToCourseAsync_InvalidCourseID_Failure()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.AddUsersToCourseAsync(1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.AssignCourseToUsersAsync(1, It.IsAny<List<UserDto>>(), 1, true, 10), Times.Never);
        }

        [Fact]
        public async Task AddUsersToCourseAsync_ForbiddenCourseID_Failure()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.AddUsersToCourseAsync(1));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.AssignCourseToUsersAsync(1, It.IsAny<List<UserDto>>(), 1, true, 10), Times.Never);
        }

        [Fact]
        public async Task AddUsersToCourseAsync_InvalidContentType_Failure()
        {
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.AddUsersToCourseAsync(1));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal(ErrorResource.ErrorContentHeaderRequired, ex.Message);
            mockEditCourseService.Verify(m => m.AssignCourseToUsersAsync(1, It.IsAny<List<UserDto>>(), 1, true, 10), Times.Never);
        }

        [Fact]
        public async Task AddCourseAdminsAsync_InvalidCourseID_Failure()
        {
            var adminContacts = new ContactsDataHolder() { Contacts = new List<string>() };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.AddCourseAdminsAsync(1, adminContacts));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.AddCourseAdmins(1, adminContacts, 1), Times.Never);
        }

        [Fact]
        public async Task AddCourseAdminsAsync_ForbiddenCourseID_Failure()
        {
            var adminContacts = new ContactsDataHolder() { Contacts = new List<string>() };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.AddCourseAdminsAsync(1, adminContacts));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on courseId having value 1", ex.Message);
            mockEditCourseService.Verify(m => m.AddCourseAdmins(1, adminContacts, 1), Times.Never);
        }

        [Fact]
        public async Task AddCourseAdminsAsync_InvalidOfflineUser_Failure()
        {
            var adminContacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            mockConfigHelper.Setup(m => m.IsHubDevice()).Returns(true);
            mockResourceValidator.Setup(m => m.IsUserRegisteredOnDevice(TestConstants.TestEmail1)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await editCourseController.AddCourseAdminsAsync(1, adminContacts));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, "adminContact", TestConstants.TestEmail1), ex.Message);
            mockEditCourseService.Verify(m => m.AddCourseAdmins(1, adminContacts, 1), Times.Never);
        }

        [Fact]
        public async Task AddCourseAdminsAsync_Success()
        {
            var adminContacts = new ContactsDataHolder() { Contacts = new List<string>() };
            editCourseController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            mockConfigHelper.Setup(m => m.IsHubDevice()).Returns(false);
            var expected = new List<CourseContentItem>() { new CourseContentItem() { CourseItemId = 1 } };
            await editCourseController.AddCourseAdminsAsync(1, adminContacts);

            mockEditCourseService.Verify(m => m.AddCourseAdmins(1, adminContacts, 1), Times.Once);
        }
    }
}
