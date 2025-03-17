// <copyright file="QuizControllerTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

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
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Net.Http.Headers;
    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for lesson controller <see cref="QuizController"/>
    /// </summary>
    public class QuizControllerTests
    {
        private readonly QuizController quizController;
        private readonly Mock<IQuizServiceInternal> mockQuizService;
        private readonly Mock<AuthorizationManager> mockAuthorizationManager;
        private readonly Mock<ResourceValidator> mockResourceValidator;

        /// <summary>
        /// Initializes a new instance of the <see cref="QuizControllerTests"/> class.
        /// </summary>
        public QuizControllerTests()
        {
            mockQuizService = new Mock<IQuizServiceInternal>();
            var mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockAuthorizationManager = new Mock<AuthorizationManager>(mockDataAccessFactory.Object);
            mockResourceValidator = new Mock<ResourceValidator>(new Mock<ILogger<ResourceValidator>>().Object, mockDataAccessFactory.Object);
            quizController = new QuizController(
                new Mock<ILogger<QuizController>>().Object,
                mockQuizService.Object,
                mockAuthorizationManager.Object,
                mockResourceValidator.Object);
            var defaultContext = new DefaultHttpContext();
            defaultContext.Request.Headers[HeaderNames.Authorization] = string.Empty;
            quizController.ControllerContext.HttpContext = defaultContext;
        }

        /* TODO-Mayukh: Add it back once QUiz related caching changes are done
        [Fact]
        public async Task SubmitAnswersToQuizV1Async_InvalidQuizId_Failure()
        {
            quizController.ControllerContext.HttpContext.Request.Headers[HeaderNames.AcceptLanguage] = "en-Us";
            mockResourceValidator.Setup(m => m.DoesExistQuizAsync(-1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => quizController.SubmitAnswersToQuizV1Async(-1, new UserQuestionAnswerModel()));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter quizId having value -1", ex.Message);
            mockQuizService.Verify(m => m.SubmitAnswersToQuizAsync(It.IsAny<UserQuestionAnswerModel>(), It.IsAny<MlxUser>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Never);
        }*/

        [Fact]
        public async Task SubmitAnswersToQuizV1Async_Success()
        {
            quizController.ControllerContext.HttpContext.Request.Headers[HeaderNames.AcceptLanguage] = "en-Us";
            mockResourceValidator.Setup(m => m.DoesExistQuizAsync(-1)).ReturnsAsync(true);
            var result = await quizController.SubmitAnswersToQuizV1Async(-1, new UserQuestionAnswerModel());

            mockQuizService.Verify(m => m.SubmitAnswersToQuizAsync(It.IsAny<UserQuestionAnswerModel>(), It.IsAny<MlxUser>(), It.IsAny<string>(), -1, It.IsAny<bool>()), Times.Once);
        }

        [Fact]
        public async Task ImportCourseQuizProgressAsync_InvalidCourseId_Failure()
        {
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => quizController.ImportCourseQuizProgressAsync(-1, new ImportQuizProgressHolder()));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter courseId having value -1", ex.Message);
            mockQuizService.Verify(m => m.ImportQuizProgressAsync(It.IsAny<int>(), It.IsAny<ImportQuizProgressHolder>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task SubmitUserImagesV1Async_InvalidUser_Failure()
        {
            ImportQuizProgressHolder quizProgress = new ImportQuizProgressHolder()
            {
                UserContact = TestConstants.TestEmail1,
                QuizProgress = new List<QuizData>()
            };

            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestEmail1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => quizController.ImportCourseQuizProgressAsync(-1, quizProgress));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter UserContact having value "+ TestConstants.TestEmail1, ex.Message);
            mockQuizService.Verify(m => m.ImportQuizProgressAsync(It.IsAny<int>(), It.IsAny<ImportQuizProgressHolder>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task SubmitUserImagesV1Async_InvalidQuizIds_Failure()
        {
            ImportQuizProgressHolder quizProgress = new ImportQuizProgressHolder()
            {
                UserContact = TestConstants.TestEmail1,
                QuizProgress = new List<QuizData>() { new QuizData() { Id = 1, QuestionProgress = new List<QuestionData>() { new QuestionData() { Id = 1 } } } }
            };

            quizController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestEmail1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(-1, TestConstants.SuperAdmin.Id)).Returns(true);
            mockResourceValidator.Setup(m => m.AreValidAssessmentsAsync(-1, It.IsAny<List<int>>())).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => quizController.ImportCourseQuizProgressAsync(-1, quizProgress));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal("Not all Quiz id(s) present in course having identifier -1", ex.Message);
            mockQuizService.Verify(m => m.ImportQuizProgressAsync(It.IsAny<int>(), It.IsAny<ImportQuizProgressHolder>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task SubmitUserImagesV1Async_InvalidQuestionIds_Failure()
        {
            ImportQuizProgressHolder quizProgress = new ImportQuizProgressHolder()
            {
                UserContact = TestConstants.TestEmail1,
                QuizProgress = new List<QuizData>() { new QuizData() { Id = 1, QuestionProgress = new List<QuestionData>() { new QuestionData() { Id = 1 } } } }
            };

            quizController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestEmail1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(-1, TestConstants.SuperAdmin.Id)).Returns(true);
            mockResourceValidator.Setup(m => m.AreValidAssessmentsAsync(-1, It.IsAny<List<int>>())).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.AreValidQuestionsAsync(-1, 1, It.IsAny<List<int>>())).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => quizController.ImportCourseQuizProgressAsync(-1, quizProgress));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal("The questionIds attribute provided in request body is invalid or unprocessable.", ex.Message);
            mockQuizService.Verify(m => m.ImportQuizProgressAsync(It.IsAny<int>(), It.IsAny<ImportQuizProgressHolder>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task SubmitUserImagesV1Async_Success()
        {
            ImportQuizProgressHolder quizProgress = new ImportQuizProgressHolder()
            {
                UserContact = TestConstants.TestEmail1,
                QuizProgress = new List<QuizData>() { new QuizData() { Id = 1, QuestionProgress = new List<QuestionData>() { new QuestionData() { Id = 1 } } } }
            };
            var model = new QuizSubmissionStatusResponseList();

            quizController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCourseAsync(-1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestEmail1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCourseAdminOperations(-1, TestConstants.SuperAdmin.Id)).Returns(true);
            mockResourceValidator.Setup(m => m.AreValidAssessmentsAsync(-1, It.IsAny<List<int>>())).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.AreValidQuestionsAsync(-1, 1, It.IsAny<List<int>>())).ReturnsAsync(true);
            mockQuizService.Setup(m => m.ImportQuizProgressAsync(-1, quizProgress, string.Empty)).ReturnsAsync(model);

            var result = (ObjectResult)(await quizController.ImportCourseQuizProgressAsync(-1, quizProgress));

            Assert.Equal(((int)HttpStatusCode.OK).ToString(), result.StatusCode.ToString());
            Assert.Equal(model, result.Value);
        }
    }
}
