// <copyright file="ExportServiceInternalTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.SAL
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using LocResources;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Helpers.Entities;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Microsoft.Learning.Mlx.SAL.Models.BulkContent;
    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for ExportServiceInternalTests  class.
    /// </summary>
    public class ExportServiceInternalTests
    {
        private readonly Mock<SecureAccessHelper> mockSecureAccessHelper;

        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly Mock<CourseDataProvider> mockCourseDataProvider;

        private readonly ExportServiceInternal exportServiceInternal;

        public ExportServiceInternalTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            var mockCloudStorageHelper = Tests.TestMockFactory.GetMockCloudStorageHelper();
            var mockCacheBlobSas = new Mock<ICBlobSAS>();
            mockSecureAccessHelper = new Mock<SecureAccessHelper>(mockCloudStorageHelper.Object, mockCacheBlobSas.Object);
            mockCourseDataProvider = new Mock<CourseDataProvider>(mockSecureAccessHelper.Object, mockDataAccessFactory.Object, mockCloudStorageHelper.Object);
            exportServiceInternal = new ExportServiceInternal(
                mockSecureAccessHelper.Object,
                mockDataAccessFactory.Object,
                mockCourseDataProvider.Object);
        }

        [Fact]
        public async Task ExportCoursesAsync_Success()
        {
            int userId = 1;
            CourseDTO course = new CourseDTO()
            {
                CourseRegistrationFlow = 2,
                ParentCourseId = 1,
                CourseID = 1,
                FeedbackFormURL = string.Empty,
                CourseName = "Test Course",
                LearningFlowType = 1
            };
            var testQuestionData = TestConstants.GetTestQuestion();
            List<CourseContentItem> courseQuizzes = new List<CourseContentItem>()
            {
                new CourseContentItem()
                {
                    Data = new Quiz()
                    {
                        Questions = new List<QuestionResult>()
                        {
                            new QuestionResult()
                            {
                                Answer = testQuestionData.Answer,
                                IsCorrect = true,
                                UserAnswerExplanation = testQuestionData.Comments,
                                AnswerOptions = testQuestionData.AnswerOptions,
                                IsShuffleAnswers = true
                            }
                        },
                        QuizData = new QuizResult()
                        {
                            QuizType = QuizType.Exam.ToString(),
                            IsShuffleQuestions = true,
                            IsAnswerCorrectnessHidden = false
                        }
                    },
                    DisplayOrder = 1
                },
            };
            var mockCourseDAO = new Mock<ICourse>();
            var validLesson = new CourseContentItem { Data = new LessonResult { Id = 1, Title = "Valid Lesson", Url = GlobalResource.AssetIDPrefix + "assetName" } };
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockCourseDAO.Setup(m => m.GetAsync(It.IsAny<int>(), It.IsAny<bool>())).ReturnsAsync(course);
            mockCourseDataProvider.Setup(m => m.GetCourseQuizzesAsync(true, 1, 1)).Returns(Task.FromResult(courseQuizzes));
            mockCourseDataProvider.Setup(c => c.GetCourseLessonsAsync(It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>())).ReturnsAsync(new List<CourseContentItem>() { validLesson });
            CategoryBulk categoryBulk = await exportServiceInternal.ExportCoursesAsync(new List<int>() { 1 }, userId, string.Empty);
            Assert.Single(categoryBulk.Courses);
        }
    }
}
