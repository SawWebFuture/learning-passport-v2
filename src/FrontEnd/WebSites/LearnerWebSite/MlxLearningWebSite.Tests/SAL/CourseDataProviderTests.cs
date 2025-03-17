// ***********************************************************************************
// <copyright file="CourseDataProviderTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************************

namespace MlxLearningWebSite.Tests.SAL
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Implementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.MCTMediaServices.Implementations;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Moq;
    using Newtonsoft.Json;
    using Xunit;

    public class CourseDataProviderTests
    {
        /// <summary>
        /// Instance of IDataAccessFactory
        /// </summary>
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        /// <summary>
        /// Instance of SecureAccessHelper
        /// </summary>
        private readonly Mock<SecureAccessHelper> mockSecureAccessHelper;

        /// <summary>
        /// Instance of SqlLearnerModuleProgress
        /// </summary>
        private readonly Mock<SqlLearnerModuleProgress> mockSqlLearnerModuleProgress;
        
        private CourseDataProvider courseDataProvider;

        public CourseDataProviderTests()
        {
            var mockCloudStorageHelper = TestMockFactory.GetMockCloudStorageHelper();
            var mockCacheBlobSas = new Mock<ICBlobSAS>();
            var mockMlxContainer = new MlxContainer("Data Source=(localdb)\\unittestdb");
            mockSqlLearnerModuleProgress = new Mock<SqlLearnerModuleProgress>(mockMlxContainer);
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockSecureAccessHelper = new Mock<SecureAccessHelper>(mockCloudStorageHelper.Object, mockCacheBlobSas.Object);
            courseDataProvider = new CourseDataProvider(mockSecureAccessHelper.Object, mockDataAccessFactory.Object, mockCloudStorageHelper.Object);
        }

        [Fact]
        public async Task GetCourseQuizzes_IsPublishedFilter_True_ReturnsPublishedResultsAsync()
        {
            // Creating a new MlxUser object with test data
            MlxUser mlxUser = new MlxUser { Id = 1, EmailAddress = TestConstants.TestEmail1 };
            
            // Creating new KCDTO objects and populate them with the data from the JSON
            var jsonData = FileTestHelper.LoadFile(FilePath("QuizContentKCDTO.json"));
            dynamic json = JsonConvert.DeserializeObject(jsonData);
            KCDTO kc1 = JsonConvert.DeserializeObject<KCDTO>(json.kc1.ToString());
            KCDTO kc2 = JsonConvert.DeserializeObject<KCDTO>(json.kc2.ToString());
            KCDTO kc3 = JsonConvert.DeserializeObject<KCDTO>(json.kc3.ToString());

            // Creating a list of course quizzes with test data
            List<CourseItemsDTO> courseQuizzes = new List<CourseItemsDTO>()
            {
                new CourseItemsDTO()
                {
                    CourseItemId = 1,
                    IsPublished = true,
                    KC = new List<KCDTO>() { kc1 }
                },
                new CourseItemsDTO()
                {
                    CourseItemId = 2,
                    IsPublished = false,
                    KC = new List<KCDTO>() { kc2 }
                },
                new CourseItemsDTO()
                {
                    CourseItemId = 3,
                    IsPublished = true,
                    KC = new List<KCDTO>() { kc3 }
                }
            };

            // Creating a learner course certificate with test data
            LearnerCourseCertificate learnerCourseCertificate = new LearnerCourseCertificate()
            {
                CertificateUrl = string.Empty,
                LearnerCourseCertificateStatus = 1,
                CourseCompletionStatus = (byte)CourseCompletionStatus.NotCompleted
            };

            // Creating test course with test attributes
            CourseDTO course = new CourseDTO()
            {
                CourseRegistrationFlow = 2,
                ParentCourseId = 1,
                CourseID = 1,
                FeedbackFormURL = string.Empty,
                CourseName = "Test Course",
                LearningFlowType = 1,
                CourseItems = courseQuizzes
            };

            // Setting up mock variables for dependencies
            var mockCourseDAO = new Mock<ICourse>();
            var mockLearnerModuleProgressDAO = new Mock<ILearnerModuleProgress>();
            var mockLCADAO = new Mock<ILearnerCourseActivity>();
            var mockLearnerAttemptDetails = new LearnerAttemptDetails { IsCompleted = true, Score = 21.3, UserAttempts = 2};

            // Setting up mock methods for dependencies
            mockCourseDAO.Setup(m => m.GetAsync(It.IsAny<int>(), It.IsAny<bool>())).ReturnsAsync(course);
            mockLearnerModuleProgressDAO.Setup(m => m.GetLearnerAttemptDetailsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(mockLearnerAttemptDetails);
            mockLCADAO.Setup(m => m.GetLearnerCourseCertificateAsync(1, 1)).ReturnsAsync(learnerCourseCertificate);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLCADAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearnerModuleProgressInstance(It.IsAny<DatabaseType>())).Returns(mockLearnerModuleProgressDAO.Object);

            // Testing the GetCourseQuizzes method
            var result = await courseDataProvider.GetCourseQuizzesAsync(true, 1, 1);

            // Asserting the result
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.True(result.All(r => r.CourseItemId == 1 || r.CourseItemId == 3));
        }

        [Fact]
        public async Task GetCourseQuizzes_IsPublishedFilter_False_ReturnsAllResultsAsync()
        {
            // Creating a new MlxUser object with test data
            MlxUser mlxUser = new MlxUser { Id = 1, EmailAddress = TestConstants.TestEmail1 };

            // Creating new KCDTO objects and populate them with the data from the JSON
            var jsonData = FileTestHelper.LoadFile(FilePath("QuizContentKCDTO.json"));
            dynamic json = JsonConvert.DeserializeObject(jsonData);
            KCDTO kc1 = JsonConvert.DeserializeObject<KCDTO>(json.kc1.ToString());
            KCDTO kc2 = JsonConvert.DeserializeObject<KCDTO>(json.kc2.ToString());
            KCDTO kc3 = JsonConvert.DeserializeObject<KCDTO>(json.kc3.ToString());

            // Creating a list of course quizzes with test data
            List<CourseItemsDTO> courseQuizzes = new List<CourseItemsDTO>()
            {
                new CourseItemsDTO()
                {
                    CourseItemId = 1,
                    IsPublished = true,
                    KC = new List<KCDTO>() { kc1 }
                },
                new CourseItemsDTO()
                {
                    CourseItemId = 2,
                    IsPublished = false,
                    KC = new List<KCDTO>() { kc2 }
                },
                new CourseItemsDTO()
                {
                    CourseItemId = 3,
                    IsPublished = true,
                    KC = new List<KCDTO>() { kc3 }
                }
            };

            // Creating a learner course certificate with test data
            LearnerCourseCertificate learnerCourseCertificate = new LearnerCourseCertificate()
            {
                CertificateUrl = string.Empty,
                LearnerCourseCertificateStatus = 1,
                CourseCompletionStatus = (byte)CourseCompletionStatus.NotCompleted
            };

            // Creating test course with test attributes
            CourseDTO course = new CourseDTO()
            {
                CourseRegistrationFlow = 2,
                ParentCourseId = 1,
                CourseID = 1,
                FeedbackFormURL = string.Empty,
                CourseName = "Test Course",
                LearningFlowType = 1,
                CourseItems = courseQuizzes
            };

            // Setting up mock variables for dependencies
            var mockCourseDAO = new Mock<ICourse>();
            var mockLearnerModuleProgressDAO = new Mock<ILearnerModuleProgress>();
            var mockLCADAO = new Mock<ILearnerCourseActivity>();
            var mockLearnerAttemptDetails = new LearnerAttemptDetails { IsCompleted = true, Score = 21.3, UserAttempts = 2 };

            // Setting up mock methods for dependencies
            mockCourseDAO.Setup(m => m.GetAsync(It.IsAny<int>(), It.IsAny<bool>())).ReturnsAsync(course);
            mockLearnerModuleProgressDAO.Setup(m => m.GetLearnerAttemptDetailsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(mockLearnerAttemptDetails);
            mockLCADAO.Setup(m => m.GetLearnerCourseCertificateAsync(1, 1)).ReturnsAsync(learnerCourseCertificate);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLCADAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearnerModuleProgressInstance(It.IsAny<DatabaseType>())).Returns(mockLearnerModuleProgressDAO.Object);

            // Testing the GetCourseQuizzes method
            var result = await courseDataProvider.GetCourseQuizzesAsync(false, 1, 1);

            // Asserting the result
            Assert.NotNull(result);
            Assert.Equal(3, result.Count);
            Assert.True(result.All(r => r.CourseItemId == 1 || r.CourseItemId == 2 || r.CourseItemId == 3));
        }

        [Fact]
        public async Task GetCourseQuizzes_WhenNoQuizInCourse_ReturnsEmptyArrayAsync()
        {
            // Creating a new MlxUser object with test data
            MlxUser mlxUser = new MlxUser { Id = 1, EmailAddress = TestConstants.TestEmail1 };

            // Creating a learner course certificate with test data
            LearnerCourseCertificate learnerCourseCertificate = new LearnerCourseCertificate()
            {
                CertificateUrl = string.Empty,
                LearnerCourseCertificateStatus = 1,
                CourseCompletionStatus = (byte)CourseCompletionStatus.NotCompleted
            };

            // Creating test course with test attributes
            CourseDTO course = new CourseDTO()
            {
                CourseRegistrationFlow = 2,
                ParentCourseId = 1,
                CourseID = 1,
                FeedbackFormURL = string.Empty,
                CourseName = "Test Course",
                LearningFlowType = 1,
                CourseItems = new List<CourseItemsDTO>()
            };

            // Setting up mock variables for dependencies
            var mockCourseDAO = new Mock<ICourse>();
            var mockLearnerModuleProgressDAO = new Mock<ILearnerModuleProgress>();
            var mockLCADAO = new Mock<ILearnerCourseActivity>();
            var mockLearnerAttemptDetails = new LearnerAttemptDetails { IsCompleted = true, Score = 21.3, UserAttempts = 2 };

            // Setting up mock methods for dependencies
            mockCourseDAO.Setup(m => m.GetAsync(It.IsAny<int>(), It.IsAny<bool>())).ReturnsAsync(course);
            mockLearnerModuleProgressDAO.Setup(m => m.GetLearnerAttemptDetailsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(mockLearnerAttemptDetails);
            mockLCADAO.Setup(m => m.GetLearnerCourseCertificateAsync(1, 1)).ReturnsAsync(learnerCourseCertificate);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLCADAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearnerModuleProgressInstance(It.IsAny<DatabaseType>())).Returns(mockLearnerModuleProgressDAO.Object);

            // Testing the GetCourseQuizzes method
            var result = await courseDataProvider.GetCourseQuizzesAsync(false, 1, 1);

            // Asserting the result
            Assert.Empty(result);
        }

        private string FilePath(string fileName)
        {
            return "TestData" + Path.DirectorySeparatorChar + "CourseData" + Path.DirectorySeparatorChar + fileName;
        }
    } 
}
