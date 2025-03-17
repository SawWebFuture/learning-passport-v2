// ***********************************************************************************
// <copyright file="CourseServiceInternalTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
//
namespace MlxLearningWebSite.Tests.SAL
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using LocResources;

    using Microsoft.ApplicationInsights;
    using Microsoft.ApplicationInsights.Extensibility;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.MCTEventFramework.Interface;
    using Microsoft.Learning.Mlx.MCTEventFramework.Models.MessageBody;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Helpers.Entities;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using Moq;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Xunit;

    /// <summary>
    /// Course Service Internal Test Class.
    /// </summary>
    public class CourseServiceInternalTests
    {
        /// <summary>
        /// Instance of CourseServiceInternal.
        /// </summary>
        private readonly CourseServiceInternal courseServiceInternal;

        /// <summary>
        /// Instance of IDataAccessFactory.
        /// </summary>
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        /// <summary>
        /// Instance of CourseDataProvider class.
        /// </summary>
        private readonly Mock<CourseDataProvider> mockCourseDataProvider;

        /// <summary>
        /// Instance of IEventProcessorClient.
        /// </summary>
        private readonly Mock<IEventProcessorClient> mockEventProcessorClient;

        /// <summary>
        /// Instance of ConfigHelper.
        /// </summary>
        private readonly Mock<ConfigHelper> mockConfigHelper;

        /// <summary>
        /// Instance of StandardisedTokenHelper.
        /// </summary>
        private readonly Mock<StandardisedTokenHelper> mockTokenHelper;

        /// <summary>
        /// Instance of AsyncOperationOrchestrator
        /// </summary>
        private readonly Mock<AsyncOperationOrchestrator> mockAsyncOperationOrchestrator;

        /// <summary>
        /// Instance of SecureAccessHelper
        /// </summary>
        private readonly Mock<SecureAccessHelper> mockSecureAccessHelper;

        /// <summary>
        /// Private mock videoCertificate helper class
        /// </summary>
        private readonly Mock<VideoCertificateHelper> videoCertificateHelper;

        private readonly Mock<MaskingHelper> mockMaskingHelper;

        private readonly Mock<ILogger<CourseServiceInternal>> mockLogger;
        private readonly Mock<UserContentProgressDeletionAsyncProcessor> mockUserContentProgressDeletionAsyncProcessor;

        private readonly Mock<IUserProgressService> mockUserProgressService;

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseServiceInternalTests"/> class.
        /// </summary>
        public CourseServiceInternalTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockEventProcessorClient = new Mock<IEventProcessorClient>();
            mockLogger = new Mock<ILogger<CourseServiceInternal>>();

            mockConfigHelper = new Mock<ConfigHelper>();

            var mockCloudStorageHelper = Tests.TestMockFactory.GetMockCloudStorageHelper();
            var mockCacheBlobSas = new Mock<ICBlobSAS>();
            mockSecureAccessHelper = new Mock<SecureAccessHelper>(mockCloudStorageHelper.Object, mockCacheBlobSas.Object);
            var mockQueueServiceProvider = new Mock<QueueServiceProvider>(mockCloudStorageHelper.Object);
            mockAsyncOperationOrchestrator = TestMockFactory.GetMockAsyncOrchestrator(mockDataAccessFactory, mockQueueServiceProvider, new Mock<ConfigHelper>());
            
            mockCourseDataProvider = new Mock<CourseDataProvider>(mockSecureAccessHelper.Object, mockDataAccessFactory.Object, mockCloudStorageHelper.Object);
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            var mockVideoCertificateRetrievalHelper = new Mock<VideoCertificateRetrievalHelper>(new Mock<ILogger<VideoCertificateRetrievalHelper>>().Object);
            videoCertificateHelper = new Mock<VideoCertificateHelper>(mockDataAccessFactory.Object, mockVideoCertificateRetrievalHelper.Object);

            mockTokenHelper = new Mock<StandardisedTokenHelper>(new Mock<ILogger<StandardisedTokenHelper>>().Object, videoCertificateHelper.Object);

            mockMaskingHelper = new Mock<MaskingHelper>(mockConfigHelper.Object);
            var mockCertificateService = new Mock<ICertificateServiceInternal>();
            var mockQuizService = new Mock<IQuizServiceInternal>();
            mockUserProgressService = new Mock<IUserProgressService>();
            var mockLearningPathLearnerService = new Mock<ILearningPathLearnerServiceInternal>();
            mockUserContentProgressDeletionAsyncProcessor = new Mock<UserContentProgressDeletionAsyncProcessor>(new Mock<ILogger<UserContentProgressDeletionAsyncProcessor>>().Object, mockDataAccessFactory.Object);

            var telemetryConfiguration = new TelemetryConfiguration
            {
                InstrumentationKey = Guid.NewGuid().ToString()
            };

            var telemtryClient = new TelemetryClient(telemetryConfiguration);

            courseServiceInternal = new CourseServiceInternal(
                mockDataAccessFactory.Object,
                mockCourseDataProvider.Object,
                mockEventProcessorClient.Object,
                mockTokenHelper.Object,
                mockAsyncOperationOrchestrator.Object,
                mockSecureAccessHelper.Object,
                mockConfigHelper.Object,
                mockMaskingHelper.Object,
                mockUserContentProgressDeletionAsyncProcessor.Object,
                telemtryClient,
                mockLogger.Object,
                mockCertificateService.Object,
                mockQuizService.Object,
                mockUserProgressService.Object);
        }

        [Theory]
        [InlineData(1)]
        public async Task DeleteUserProgress_Success_ValidUserContactBody(int courseId)
        {
            ContactsDataHolder user = new ContactsDataHolder() { Contacts = new List<string>() { "test@gmail.com" } };
            mockAsyncOperationOrchestrator.Setup(m => m.ProcessAsync(It.IsAny<UserContentProgressDeletionAsyncProcessor>(), It.IsAny<UserContentProgressDeletionMessage>(), AsyncTaskActionType.UserContentProgressDeletion, It.IsAny<bool>())).Callback(() =>
            {
            });
            await courseServiceInternal.DeleteCourseUserProgressAsync(TestConstants.SuperAdmin.Id, courseId, user.Contacts.FirstOrDefault());
            mockAsyncOperationOrchestrator.Verify(m => m.ProcessAsync(It.IsAny<UserContentProgressDeletionAsyncProcessor>(), It.IsAny<UserContentProgressDeletionMessage>(), AsyncTaskActionType.UserContentProgressDeletion, false), Times.Once);
        }

        /// <summary>
        /// Validates the list of courses with child courses and the values of their attributes returned by GetMyCourses for a registered user in case of success.
        /// </summary>
        [Fact]
        public async Task GetMyCourses_Success_ValidCourseCategoryProcessingChildCourses()
        {
            //// Dummy Data for testing
            int userId = 1;
            string registrationStatus = TestConstants.Registered;

            //// Create dummy data consisting of 10 courses and 10 categories with consecutively increasing course ids from 1 to 10
            //// and consecutively increasing category ids from 1 to 10 where each course belongs to the category such that the course
            //// id and category id are equal. The dummy data has been created in such a way for ease of creation of data.
            List<spGetRegisteredCourses_Result> testCourseList = new List<spGetRegisteredCourses_Result>();
            int offerCount = 1;
            int courseCount = 1;
            while (courseCount < 11)
            {
                spGetRegisteredCourses_Result course = new spGetRegisteredCourses_Result();
                ClassPropertyHelper.CopyProperties(TestConstants.Course1, course.GetType(), course, true);
                course.ParentCourseId = courseCount;
                course.ContentLanguage = 1078;
                course.CourseID = courseCount;
                course.OfferID = offerCount;
                testCourseList.Add(course);
                courseCount++;
                offerCount++;
            }

            testCourseList[0].ParentCourseId = 3;
            testCourseList[0].ContentLanguage = 1033;

            //// mock setup
            var mockCourse = new Mock<ICourse>();
            var mockGroup = new Mock<IGroup>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourse.Object);
            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroup.Object);
            mockCourse.Setup(mock => mock.GetRegisteredLearningPathCoursesForUserAsync(userId)).ReturnsAsync(new List<LearningPathCourseWrapper>());
            mockCourse.Setup(mock => mock.GetRegisteredCoursesForUserAsync(userId, 1033)).ReturnsAsync(testCourseList);
            mockGroup.Setup(mock => mock.GetCoursePrioritiesForUserAsync(userId)).ReturnsAsync(new Dictionary<int, int>());

            var result = await courseServiceInternal.GetMyCoursesAsync(userId, registrationStatus, "en-US");

            //// assert/ verify
            Assert.IsType<ContentEntity>(result);
            Assert.All(result.CategoryEntityList, item => Assert.All(item.Courses, elem => Assert.Equal(TestConstants.HundredPercentCompletion, elem.CompletionPercentage)));
            Assert.All(result.CategoryEntityList, item => Assert.All(item.Courses, elem => Assert.Equal(true, elem.IsCertificateEnabled)));
            Assert.All(result.CategoryEntityList, item => Assert.All(item.Courses, elem => Assert.Equal(TestConstants.CourseCompletionDate, elem.CourseCompletionDate)));

            // Even if child course is being served, parent course Id should be passed in result.
            Assert.All(result.CategoryEntityList, item => Assert.All(item.Courses, elem => Assert.NotEqual(1, elem.ProductId)));

            Assert.Equal(2, result.CategoryEntityList[0].Courses[0].ParentCourseId);
            Assert.Equal(3, result.CategoryEntityList[1].Courses[0].ParentCourseId);
        }

        /// <summary>
        /// Validates the list of courses when content type is not valid, result should contain parent courses only.
        /// </summary>
        [Fact]
        public async Task GetMyCourses_InvalidContentType_ResultAllParentCourses()
        {
            //// Dummy Data for testing
            int userId = 1;
            string registrationStatus = TestConstants.Registered;

            //// Create dummy data consisting of 10 courses and 10 categories with consecutively increasing course ids from 1 to 10
            //// and consecutively increasing category ids from 1 to 10 where each course belongs to the category such that the course
            //// id and category id are equal. The dummy data has been created in such a way for ease of creation of data.
            List<spGetRegisteredCourses_Result> testCourseList = new List<spGetRegisteredCourses_Result>();
            int offerCount = 1;
            int courseCount = 1;
            while (courseCount < 11)
            {
                spGetRegisteredCourses_Result course = new spGetRegisteredCourses_Result();
                ClassPropertyHelper.CopyProperties(TestConstants.Course1, course.GetType(), course, true);
                course.ParentCourseId = courseCount;
                course.ContentLanguage = 1078;
                course.CourseID = courseCount;
                course.OfferID = offerCount;
                testCourseList.Add(course);
                courseCount++;
                offerCount++;
            }

            //// mock setup
            var mockCourse = new Mock<ICourse>();
            var mockGroup = new Mock<IGroup>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourse.Object);
            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroup.Object);
            mockCourse.Setup(mock => mock.GetRegisteredLearningPathCoursesForUserAsync(userId)).ReturnsAsync(new List<LearningPathCourseWrapper>());
            mockCourse.Setup(mock => mock.GetRegisteredCoursesForUserAsync(userId, 0)).ReturnsAsync(testCourseList);
            mockGroup.Setup(mock => mock.GetCoursePrioritiesForUserAsync(userId)).ReturnsAsync(new Dictionary<int, int>());

            var result = await courseServiceInternal.GetMyCoursesAsync(userId, registrationStatus, "en-US1");

            //// assert/ verify
            Assert.IsType<ContentEntity>(result);
            Assert.All(result.CategoryEntityList, item => Assert.All(item.Courses, elem => Assert.Equal(TestConstants.CourseCompletionDate, elem.CourseCompletionDate)));
            Assert.All(result.CategoryEntityList, item => Assert.All(item.Courses, elem => Assert.Equal(elem.ParentCourseId, elem.ProductId)));
        }

        /// <summary>
        /// Validates the list of courses and the values of their attributes returned by GetMyCourses for a registered user in case of success.
        /// </summary>
        [Fact]
        public async Task GetMyCourses_Success_ValidCourseCategoryProcessing()
        {
            //// Dummy Data for testing
            int userId = 1;
            string registrationStatus = TestConstants.Registered;

            //// Create dummy data consisting of 10 courses and 10 categories with consecutively increasing course ids from 1 to 10
            //// and consecutively increasing category ids from 1 to 10 where each course belongs to the category such that the course
            //// id and category id are equal. The dummy data has been created in such a way for ease of creation of data.
            List<spGetRegisteredCourses_Result> testCourseList = new List<spGetRegisteredCourses_Result>();
            int offerCount = 1;
            int courseCount = 1;
            while (courseCount < 11)
            {
                spGetRegisteredCourses_Result course = new spGetRegisteredCourses_Result();
                ClassPropertyHelper.CopyProperties(TestConstants.Course1, course.GetType(), course, true);
                course.ParentCourseId = courseCount;
                course.ContentLanguage = 1033;
                course.CourseID = courseCount;
                course.OfferID = offerCount;
                testCourseList.Add(course);
                courseCount++;
                offerCount++;
            }

            //// mock setup
            var mockCourse = new Mock<ICourse>();
            var mockGroup = new Mock<IGroup>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourse.Object);
            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroup.Object);
            mockCourse.Setup(mock => mock.GetRegisteredLearningPathCoursesForUserAsync(userId)).ReturnsAsync(new List<LearningPathCourseWrapper>());
            mockCourse.Setup(mock => mock.GetRegisteredCoursesForUserAsync(userId, 1033)).ReturnsAsync(testCourseList);
            mockGroup.Setup(mock => mock.GetCoursePrioritiesForUserAsync(userId)).ReturnsAsync(new Dictionary<int, int>());

            var result = await courseServiceInternal.GetMyCoursesAsync(userId, registrationStatus, "en-us");

            //// assert/ verify
            Assert.IsType<ContentEntity>(result);
            Assert.All(result.CategoryEntityList, item => Assert.All(item.Courses, elem => Assert.Equal(TestConstants.HundredPercentCompletion, elem.CompletionPercentage)));
            Assert.All(result.CategoryEntityList, item => Assert.All(item.Courses, elem => Assert.Equal(true, elem.IsCertificateEnabled)));
            Assert.All(result.CategoryEntityList, item => Assert.All(item.Courses, elem => Assert.Equal(TestConstants.CourseCompletionDate, elem.CourseCompletionDate)));
            for (int iter = 1; iter <= 10; iter++)
            {
                Assert.Contains(result.CategoryEntityList, item => item.CategoryId == iter && item.Courses.Count == 1 && item.Courses[0].ProductId == iter);
            }
        }

        /// <summary>
        /// Validates the list of learning paths and values of their attributes returned by GetMyCourses for a registered user in case of success.
        /// </summary>
        [Fact]
        public async Task GetMyCourses_Success_ValidLearningPathProcessing()
        {
            //// Dummy Data for testing
            int userId = 1;
            string registrationStatus = TestConstants.Registered;

            //// Create dummy data consisting of 7 courses and 7 categories with consecutively increasing course ids from 1 to 7
            //// and consecutively increasing category ids from 1 to 7 where each course belongs to the category such that the course
            //// id and category id are equal. The dummy data has been created in such a way for ease of creation of data.
            List<spGetRegisteredCourses_Result> testCourseList = new List<spGetRegisteredCourses_Result>();

            // Mock course priorities assigned to the user
            Dictionary<int, int> testMaxCourseUserPriorities = new Dictionary<int, int>
            {
                { 1, (int)CoursePriority.Required },
                { 2, (int)CoursePriority.Required }
            };

            int offerCount = 1;
            int courseCount = 1;
            while (courseCount < 8)
            {
                spGetRegisteredCourses_Result course = new spGetRegisteredCourses_Result();
                ClassPropertyHelper.CopyProperties(TestConstants.Course1, course.GetType(), course, true);
                course.ParentCourseId = courseCount;
                course.ContentLanguage = 1033;
                course.CourseID = courseCount;
                course.OfferID = offerCount;

                // Add few Admin Enrolled Courses, only admin enrolled course identifiers can be present in learning paths
                if (courseCount < 3)
                {
                    course.CourseRegistrationFlow = (int)CourseRegistrationFlow.AdminManaged;
                    course.CompletionPercentage = 100;
                }
                else
                {
                    course.CompletionPercentage = 0;
                }

                testCourseList.Add(course);
                courseCount++;
                offerCount++;
            }

            string name = "Learning Path Name";
            LocalizedData lpName = new LocalizedData
            {
                LanguageCode = "en-US",
                Value = name
            };
            List<LocalizedData> lpNames = new List<LocalizedData>();
            lpNames.Add(lpName);
            string localizedNames = JsonConvert.SerializeObject(lpNames);
            string defaultLanguageCode = "en-US";

            // Mock Learning path courses
            List<LearningPathCourseWrapper> learningPathCourses = new List<LearningPathCourseWrapper>
            {
                new LearningPathCourseWrapper
                {
                    CourseId = 1,
                    LearningPathId = 1,
                    DisplayOrder = 1,
                    LearningPathLocalizedNames = localizedNames,
                    LearningPathName = name,
                    LearningPathDefaultLanguageCode = defaultLanguageCode
                },
                new LearningPathCourseWrapper
                {
                    CourseId = 2,
                    LearningPathId = 1,
                    DisplayOrder = 2,
                    LearningPathLocalizedNames = localizedNames,
                    LearningPathName = name,
                    LearningPathDefaultLanguageCode = defaultLanguageCode
                },
                new LearningPathCourseWrapper
                {
                    CourseId = 5,
                    LearningPathId = 1,
                    DisplayOrder = 3,
                    LearningPathLocalizedNames = localizedNames,
                    LearningPathName = name,
                    LearningPathDefaultLanguageCode = defaultLanguageCode
                },
                new LearningPathCourseWrapper
                {
                    CourseId = 7,
                    LearningPathId = 1,
                    DisplayOrder = 4,
                    LearningPathLocalizedNames = localizedNames,
                    LearningPathName = name,
                    LearningPathDefaultLanguageCode = defaultLanguageCode
                },
            };

            //// mock setup
            var mockCourse = new Mock<ICourse>();
            var mockGroup = new Mock<IGroup>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourse.Object);
            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroup.Object);
            mockCourse.Setup(mock => mock.GetRegisteredLearningPathCoursesForUserAsync(userId)).ReturnsAsync(learningPathCourses);
            mockCourse.Setup(mock => mock.GetRegisteredCoursesForUserAsync(userId, 1033)).ReturnsAsync(testCourseList);
            mockGroup.Setup(mock => mock.GetCoursePrioritiesForUserAsync(userId)).ReturnsAsync(testMaxCourseUserPriorities);

            var result = await courseServiceInternal.GetMyCoursesAsync(userId, registrationStatus, "en-us");

            //// assert/ verify the data type and number of learning paths
            Assert.IsType<ContentEntity>(result);
            Assert.Single(result.LearningPaths);

            // Check for Learning path completion percentage
            Assert.Equal(TestConstants.LearningPathCompletionPercentage, result.LearningPaths[0].CompletionPercentage);

            // Check for learning path's priority
            Assert.Equal(TestConstants.LearningPathPriority, result.LearningPaths[0].Priority);

            Assert.Equal("Learning Path Name", result.LearningPaths[0].Name);

            // Check for Learning path's admin enrolled course identifiers AdminEnrolledCourseIdsForLearningPath
            Assert.Equal(2, result.LearningPaths[0].AdminEnrolledCourseIds.Count);
            for (int iteration = 1; iteration <= 2; iteration++)
            {
                Assert.Contains(result.LearningPaths[0].AdminEnrolledCourseIds, item => item == iteration);
            }
        }

        [Fact]
        public async Task GetMyCourses_Success_ValidPriorityProcessing()
        {
            //// Dummy Data for testing
            int userId = 1;
            string registrationStatus = TestConstants.Registered;

            List<spGetRegisteredCourses_Result> testCourseList = new List<spGetRegisteredCourses_Result>();
            int courseCount = 1;
            Dictionary<int, int> testMaxCoursePriorities = new Dictionary<int, int>()
            {
                { 1, (int)CoursePriority.Recommended },
                { 2, (int)CoursePriority.Optional },
                { 3, (int)CoursePriority.Required },
                { 5, (int)CoursePriority.Optional },
                { 6, (int)CoursePriority.Recommended }
            };

            while (courseCount < 7)
            {
                spGetRegisteredCourses_Result course = new spGetRegisteredCourses_Result();
                ClassPropertyHelper.CopyProperties(TestConstants.Course1, course.GetType(), course, true);
                course.CourseID = courseCount;
                course.OfferID = 1;
                course.ParentCourseId = courseCount;
                course.ContentLanguage = 1033;

                // Add few Admin Enrolled Courses, only admin enrolled course identifiers can be present in learning paths
                if (courseCount < 3)
                {
                    course.CourseRegistrationFlow = (int)CourseRegistrationFlow.AdminManaged;
                    course.CompletionPercentage = 100;
                }
                else
                {
                    course.CompletionPercentage = 0;
                }

                testCourseList.Add(course);
                courseCount++;
            }

            var mockCourse = new Mock<ICourse>();
            var mockGroup = new Mock<IGroup>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourse.Object);
            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroup.Object);
            mockCourse.Setup(mock => mock.GetRegisteredLearningPathCoursesForUserAsync(userId)).ReturnsAsync(new List<LearningPathCourseWrapper>());
            mockCourse.Setup(mock => mock.GetRegisteredCoursesForUserAsync(userId, 1033)).ReturnsAsync(testCourseList);
            mockGroup.Setup(mock => mock.GetCoursePrioritiesForUserAsync(userId)).ReturnsAsync(testMaxCoursePriorities);

            var result = await courseServiceInternal.GetMyCoursesAsync(userId, registrationStatus, "en-us");

            Assert.IsType<ContentEntity>(result);
            Assert.Equal(result.CategoryEntityList[0].Courses[0].Priority, CoursePriority.Recommended.ToString());
            Assert.Equal(result.CategoryEntityList[0].Courses[2].Priority, CoursePriority.Required.ToString());
        }

        [Fact]
        public async Task GetMyCourses_Success_ValidBlockingLowerPriorityCoursesProcessing()
        {
            //// Dummy Data for testing
            int userId = 1;
            string registrationStatus = TestConstants.Registered;

            List<spGetRegisteredCourses_Result> testCourseList = new List<spGetRegisteredCourses_Result>();
            int courseCount = 1;
            Dictionary<int, int> testMaxCoursePriorities = new Dictionary<int, int>
            {
                { 1, (int)CoursePriority.Recommended },
                { 2, (int)CoursePriority.Optional },
                { 3, (int)CoursePriority.Required },
                { 5, (int)CoursePriority.Optional },
                { 6, (int)CoursePriority.Recommended }
            };

            while (courseCount < 7)
            {
                spGetRegisteredCourses_Result course = new spGetRegisteredCourses_Result();
                ClassPropertyHelper.CopyProperties(TestConstants.Course1, course.GetType(), course, true);
                course.CourseID = courseCount;
                course.OfferID = 1;
                course.ParentCourseId = courseCount;
                course.ContentLanguage = 1033;

                // Add few Admin Enrolled Courses, only admin enrolled course identifiers can be present in learning paths
                if (courseCount < 3)
                {
                    course.CourseRegistrationFlow = (int)CourseRegistrationFlow.AdminManaged;
                }
                else
                {
                    course.CompletionPercentage = 0;
                }

                testCourseList.Add(course);
                courseCount++;
            }

            var mockCourse = new Mock<ICourse>();
            var mockGroup = new Mock<IGroup>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourse.Object);
            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroup.Object);
            mockCourse.Setup(mock => mock.GetRegisteredLearningPathCoursesForUserAsync(userId)).ReturnsAsync(new List<LearningPathCourseWrapper>());
            mockCourse.Setup(mock => mock.GetRegisteredCoursesForUserAsync(userId, 1033)).ReturnsAsync(testCourseList);
            mockGroup.Setup(mock => mock.GetCoursePrioritiesForUserAsync(userId)).ReturnsAsync(testMaxCoursePriorities);
            mockConfigHelper.Setup(mock => mock.GetLowerPriorityCourseViewBlockedForLearner()).Returns(true);

            var result = await courseServiceInternal.GetMyCoursesAsync(userId, registrationStatus, "en-us");

            Assert.IsType<ContentEntity>(result);
            Assert.Single(result.CategoryEntityList[0].Courses);
            Assert.Equal(result.CategoryEntityList[0].Courses[0].Priority, CoursePriority.Required.ToString());
        }

        /// <summary>
        /// Validates the list of courses when content type is valid, result should contain parent courses only as language is matching with parent courses.
        /// </summary>
        [Fact]
        public async Task GeAllCourses_Success_HappyFlowAsync()
        {
            int userId = 1;
            string contentLanguage = "en-US";
            int orgId = 1;

            Mock<ICourse> mockCourseDAO = new Mock<ICourse>();
            mockCourseDAO.Setup(mock => mock.GetAllSelfAndAutoEnrolledCourses(userId, 1033, orgId)).Returns(GetListCommonModel);
            mockCourseDAO.Setup(mock => mock.GetRegisteredLearningPathCoursesForUserAsync(userId)).ReturnsAsync(new List<LearningPathCourseWrapper>());
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);

            var result = await courseServiceInternal.GetAllCoursesAsync(userId, contentLanguage, orgId);

            Assert.IsType<ContentEntity>(result);
            Assert.Single(result.CategoryEntityList);
            Assert.Equal(2, result.CategoryEntityList[0].Courses.Count);
        }

        /// <summary>
        /// Validates the list of courses when content type is valid, result should contain parent and matching child courses.
        /// </summary>
        [Fact]
        public async Task GetAllCourses_Success_ChildCourseProcessingValidation()
        {
            int userId = 1;
            string contentLanguage = "En-IN";
            int orgId = 1;

            Mock<ICourse> mockCourseDAO = new Mock<ICourse>();
            mockCourseDAO.Setup(mock => mock.GetAllSelfAndAutoEnrolledCourses(userId, 16393, orgId)).Returns(GetListCommonModel());
            mockCourseDAO.Setup(mock => mock.GetRegisteredLearningPathCoursesForUserAsync(userId)).ReturnsAsync(new List<LearningPathCourseWrapper>());
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);

            var result = await courseServiceInternal.GetAllCoursesAsync(userId, contentLanguage, orgId);

            Assert.IsType<ContentEntity>(result);
            Assert.Single(result.CategoryEntityList);
            Assert.Equal(2, result.CategoryEntityList[0].Courses.Count);
            Assert.Equal("en-US", result.CategoryEntityList[0].Courses[0].ContentLanguage);
            Assert.Equal("en-IN", result.CategoryEntityList[0].Courses[1].ContentLanguage);
        }

        /// <summary>
        /// Validates the list of courses when content type is not valid, result should contain parent courses.
        /// </summary>
        [Fact]
        public async Task GetAllCourses_Success_ContentLanguageInvalid()
        {
            int userId = 1;
            string contentLanguage = "hi-IN11"; // Invalid value
            int orgId = 1;

            Mock<ICourse> mockCourseDAO = new Mock<ICourse>();
            mockCourseDAO.Setup(mock => mock.GetAllSelfAndAutoEnrolledCourses(userId, 0, orgId)).Returns(GetListCommonModel);
            mockCourseDAO.Setup(mock => mock.GetRegisteredLearningPathCoursesForUserAsync(userId)).ReturnsAsync(new List<LearningPathCourseWrapper>());
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);

            var result = await courseServiceInternal.GetAllCoursesAsync(userId, contentLanguage, orgId);

            Assert.IsType<ContentEntity>(result);
            Assert.Single(result.CategoryEntityList);
            Assert.Equal(2, result.CategoryEntityList[0].Courses.Count);
            Assert.Equal("en-US", result.CategoryEntityList[0].Courses[0].ContentLanguage);
        }

        [Fact]
        public async Task GetCourseContent_Success_ParentCourse_WithExam_Complete_SendEventAsync()
        {
            MlxUser mlxUser = new MlxUser { Id = 1, EmailAddress = TestConstants.TestEmail1 };
            var mockCourseDAO = new Mock<ICourse>();
            CourseDTO course = new CourseDTO()
            {
                CourseRegistrationFlow = 2,
                ParentCourseId = 1,
                CourseID = 1,
                FeedbackFormURL = string.Empty,
                CourseName = "Test Course",
                LearningFlowType = 1
            };
            mockCourseDAO.Setup(m => m.GetAsync(It.IsAny<int>(), It.IsAny<bool>())).ReturnsAsync(course);
            var mockLCADAO = new Mock<ILearnerCourseActivity>();
            LearnerCourseCertificate learnerCourseCertificate = new LearnerCourseCertificate()
            {
                CertificateUrl = string.Empty,
                LearnerCourseCertificateStatus = 1,
                CourseCompletionStatus = (byte)CourseCompletionStatus.Completed
            };
            mockLCADAO.Setup(m => m.GetLearnerCourseCertificateAsync(1, 1)).ReturnsAsync(learnerCourseCertificate);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLCADAO.Object);
            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = TestMockFactory.GetMockLearnerModel();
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
                            QuizType = QuizType.Practice.ToString(),
                            IsShuffleQuestions = true,
                            IsAnswerCorrectnessHidden = false
                        }
                    },
                    DisplayOrder = 3
                },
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
                            QuizType = QuizType.Practice.ToString(),
                            IsShuffleQuestions = true,
                            IsAnswerCorrectnessHidden = false
                        }
                    },
                    DisplayOrder = 2
                },
            };
            mockCourseDataProvider.Setup(m => m.GetCourseQuizzesAsync(true, 1, 1)).Returns(Task.FromResult(courseQuizzes));
            List<CourseContentItem> courseLessons = new List<CourseContentItem>();
            mockCourseDataProvider.Setup(m => m.GetCourseLessonsAsync(1, true, 1, string.Empty, false, true, It.IsAny<bool>())).Returns(Task.FromResult(courseLessons));
            mockConfigHelper.Setup(mock => mock.ShouldSendCourseStartEvent()).Returns(true);
            List<OptionsDetails> answerOptions = JObject.Parse(testQuestionData.AnswerOptions)[Constants.AnswerOptions].Select((x, index) => new OptionsDetails { OptionId = index + 1, OptionName = x.ToString() }).ToList();
            string[] answerExplanations = JObject.Parse(testQuestionData.Comments)[Constants.AnswerExplanations].Select(x => x.ToString()).ToArray();
            List<int> correctAnswers = !string.IsNullOrEmpty(testQuestionData.Answer) ? JObject.Parse(testQuestionData.Answer)[Constants.CorrectAnswers].Select(x => Convert.ToInt32(x)).ToList() : null;
            int shuffledOption = 0;
            mockUserProgressService.Setup(mock => mock.EnsureCompletionAndGetCertificateIfApplicableAsync(mlxUser, 1, "en-US", false, false, null, true)).ReturnsAsync(learnerCourseCertificate);

            CourseContent courseContent = await courseServiceInternal.GetCourseContentAsync(mlxUser, 1, "en-US", string.Empty, false);
            Assert.Equal("Test Course", courseContent.CourseName);
            Assert.True(courseContent.LearningFlowType);

            List<CourseContentItem> courseItems = courseContent.CourseItems as List<CourseContentItem>;
            Quiz lastQuiz = courseItems[courseItems.Count - 4].Data as Quiz;
            Assert.Equal(QuizType.Exam.ToString(), lastQuiz.QuizData.QuizType);
            Assert.Equal(4, courseItems.Count);
            Assert.NotNull(lastQuiz.Questions[0].IsCorrect);
            Assert.NotNull(lastQuiz.Questions[0].Answer);
            Assert.True(lastQuiz.Questions[0].IsShuffleAnswers);

            //// The ShuffleOptions method uses a random number generator in order to shuffle the options.
            //// Random number generator does not ensure that the options are shuffled every time
            //// So we ensure that the options are shuffled at least 5 out of 10 times
            for (int i = 0; i < 10; i++)
            {
                List<OptionsDetails> optionsDetails = courseServiceInternal.ShuffleOptions(answerOptions, answerExplanations, ref correctAnswers);
                var answerOptionObject = new { answerOptions = answerOptions };
                var answerExplanationObject = new { answerExplanations = answerExplanations };
                string shuffledOptions = JsonConvert.SerializeObject(answerOptionObject);
                string shuffledExplanations = JsonConvert.SerializeObject(answerExplanationObject);
                if (testQuestionData.AnswerOptions != shuffledOptions && testQuestionData.Comments != shuffledExplanations)
                {
                    shuffledOption++;
                }
            }

            Assert.True(shuffledOption > 1);
            mockEventProcessorClient.Verify(mock => mock.SendCourseStartEvent(It.IsAny<CourseStartEvent>()), Times.Once);
        }

        [Fact]
        public async Task GetCourseContent_Success_ParentCourse_WithExam_InComplete_SendEventAsync()
        {
            MlxUser mlxUser = new MlxUser { Id = 1, EmailAddress = TestConstants.TestEmail1 };
            var mockCourseDAO = new Mock<ICourse>();
            CourseDTO course = new CourseDTO()
            {
                CourseRegistrationFlow = 2,
                ParentCourseId = 1,
                CourseID = 1,
                FeedbackFormURL = string.Empty,
                CourseName = "Test Course",
                LearningFlowType = 1
            };
            mockCourseDAO.Setup(m => m.GetAsync(It.IsAny<int>(), It.IsAny<bool>())).ReturnsAsync(course);
            var mockLCADAO = new Mock<ILearnerCourseActivity>();
            LearnerCourseCertificate learnerCourseCertificate = new LearnerCourseCertificate()
            {
                CertificateUrl = string.Empty,
                LearnerCourseCertificateStatus = 1,
                CourseCompletionStatus = (byte)CourseCompletionStatus.NotCompleted
            };
            mockLCADAO.Setup(m => m.GetLearnerCourseCertificateAsync(1, 1)).ReturnsAsync(learnerCourseCertificate);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLCADAO.Object);
            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = TestMockFactory.GetMockLearnerModel();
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
                            QuizType = QuizType.Practice.ToString(),
                            IsShuffleQuestions = true,
                            IsAnswerCorrectnessHidden = false
                        }
                    },
                    DisplayOrder = 1
                },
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
                            QuizType = QuizType.Practice.ToString(),
                            IsShuffleQuestions = true,
                            IsAnswerCorrectnessHidden = false
                        }
                    },
                    DisplayOrder = 2
                },
            };
            mockCourseDataProvider.Setup(m => m.GetCourseQuizzesAsync(true, 1, 1)).Returns(Task.FromResult(courseQuizzes));
            List<CourseContentItem> courseLessons = new List<CourseContentItem>();
            mockCourseDataProvider.Setup(m => m.GetCourseLessonsAsync(1, true, 1, string.Empty, false, true, It.IsAny<bool>())).Returns(Task.FromResult(courseLessons));
            mockConfigHelper.Setup(mock => mock.ShouldSendCourseStartEvent()).Returns(true);
            mockUserProgressService.Setup(mock => mock.EnsureCompletionAndGetCertificateIfApplicableAsync(mlxUser, 1, "en-US", false, false, null, true)).ReturnsAsync(learnerCourseCertificate);

            CourseContent courseContent = await courseServiceInternal.GetCourseContentAsync(mlxUser, 1, "en-US", string.Empty, false);
            Assert.Equal("Test Course", courseContent.CourseName);
            Assert.True(courseContent.LearningFlowType);

            List<CourseContentItem> courseItems = courseContent.CourseItems as List<CourseContentItem>;
            Quiz lastQuiz = courseItems[courseItems.Count - 2].Data as Quiz;
            Assert.Equal(QuizType.Practice.ToString(), lastQuiz.QuizData.QuizType);
            Assert.Equal(testQuestionData.Comments, lastQuiz.Questions[0].UserAnswerExplanation);
            Assert.Equal(3, courseItems.Count);
            Assert.NotNull(lastQuiz.Questions[0].IsCorrect);
            Assert.NotNull(lastQuiz.Questions[0].Answer);
            mockEventProcessorClient.Verify(mock => mock.SendCourseStartEvent(It.IsAny<CourseStartEvent>()), Times.Once);
        }

        [Fact]
        public async Task GetCourseContent_Success_ParentCourse_WithExam_Complete_DontSendEventAsync()
        {
            MlxUser mlxUser = new MlxUser { Id = 1, EmailAddress = TestConstants.TestEmail1 };
            var mockCourseDAO = new Mock<ICourse>();
            CourseDTO course = new CourseDTO()
            {
                CourseRegistrationFlow = 2,
                ParentCourseId = 1,
                CourseID = 1,
                FeedbackFormURL = string.Empty,
                CourseName = "Test Course",
                LearningFlowType = 1
            };
            mockCourseDAO.Setup(m => m.GetAsync(It.IsAny<int>(), It.IsAny<bool>())).ReturnsAsync(course);
            var mockLCADAO = new Mock<ILearnerCourseActivity>();
            LearnerCourseCertificate learnerCourseCertificate = new LearnerCourseCertificate()
            {
                CertificateUrl = string.Empty,
                LearnerCourseCertificateStatus = 1,
                CourseCompletionStatus = (byte)CourseCompletionStatus.Completed
            };
            mockLCADAO.Setup(m => m.GetLearnerCourseCertificateAsync(1, 1)).ReturnsAsync(learnerCourseCertificate);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLCADAO.Object);
            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = TestMockFactory.GetMockLearnerModel();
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
                                IsShuffleAnswers = true,
                                QuestionTypeId = testQuestionData.Type
                            }
                        },
                        QuizData = new QuizResult()
                        {
                            QuizType = QuizType.Exam.ToString(),
                            IsShuffleQuestions = true,
                            IsAnswerCorrectnessHidden = true
                        }
                    },
                    DisplayOrder = 1
                },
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
                                IsShuffleAnswers = true,
                                QuestionTypeId = testQuestionData.Type
                            }
                        },
                        QuizData = new QuizResult()
                        {
                            QuizType = QuizType.Practice.ToString(),
                            IsShuffleQuestions = true,
                            IsAnswerCorrectnessHidden = false
                        }
                    },
                    DisplayOrder = 3
                },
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
                                QuestionTypeId = testQuestionData.Type
                            }
                        },
                        QuizData = new QuizResult()
                        {
                            QuizType = QuizType.Practice.ToString(),
                            IsShuffleQuestions = true,
                            IsAnswerCorrectnessHidden = false
                        }
                    },
                    DisplayOrder = 2
                },
            };
            mockCourseDataProvider.Setup(m => m.GetCourseQuizzesAsync(true, 1, 1)).Returns(Task.FromResult(courseQuizzes));
            List<CourseContentItem> courseLessons = new List<CourseContentItem>();
            mockCourseDataProvider.Setup(m => m.GetCourseLessonsAsync(1, true, 1, string.Empty, false, true, It.IsAny<bool>())).Returns(Task.FromResult(courseLessons));
            mockConfigHelper.Setup(mock => mock.ShouldSendCourseStartEvent()).Returns(false);
            List<OptionsDetails> answerOptions = JObject.Parse(testQuestionData.AnswerOptions)[Constants.AnswerOptions].Select((x, index) => new OptionsDetails { OptionId = index + 1, OptionName = x.ToString() }).ToList();
            string[] answerExplanations = JObject.Parse(testQuestionData.Comments)[Constants.AnswerExplanations].Select(x => x.ToString()).ToArray();
            List<int> correctAnswers = !string.IsNullOrEmpty(testQuestionData.Answer) ? JObject.Parse(testQuestionData.Answer)[Constants.CorrectAnswers].Select(x => Convert.ToInt32(x)).ToList() : null;
            int shuffledOption = 0;
            mockUserProgressService.Setup(mock => mock.EnsureCompletionAndGetCertificateIfApplicableAsync(mlxUser, 1, "en-US", false, false, null, true)).ReturnsAsync(learnerCourseCertificate);

            CourseContent courseContent = await courseServiceInternal.GetCourseContentAsync(mlxUser, 1, "en-US", string.Empty, false);
            Assert.Equal("Test Course", courseContent.CourseName);
            Assert.True(courseContent.LearningFlowType);

            List<CourseContentItem> courseItems = courseContent.CourseItems as List<CourseContentItem>;
            Quiz lastQuiz = courseItems[courseItems.Count - 4].Data as Quiz;
            Assert.Equal(QuizType.Exam.ToString(), lastQuiz.QuizData.QuizType);
            Assert.Equal(4, courseItems.Count);
            Assert.Null(lastQuiz.Questions[0].IsCorrect);
            Assert.Null(lastQuiz.Questions[0].Answer);
            Assert.NotEqual(testQuestionData.AnswerOptions, lastQuiz.Questions[0].AnswerOptions);
            Assert.True(lastQuiz.Questions[0].IsShuffleAnswers);

            //// The ShuffleOptions method uses a random number generator in order to shuffle the options.
            //// Random number generator does not ensure that the options are shuffled every time
            //// So we ensure that the options are shuffled at least 5 out of 10 times
            for (int i = 0; i < 10; i++)
            {
                List<OptionsDetails> optionsDetails = courseServiceInternal.ShuffleOptions(answerOptions, answerExplanations, ref correctAnswers);
                var answerOptionObject = new { answerOptions = answerOptions };
                var answerExplanationObject = new { answerExplanations = answerExplanations };
                string shuffledOptions = JsonConvert.SerializeObject(answerOptionObject);
                string shuffledExplanations = JsonConvert.SerializeObject(answerExplanationObject);
                if (testQuestionData.AnswerOptions != shuffledOptions && testQuestionData.Comments != shuffledExplanations)
                {
                    shuffledOption++;
                }
            }

            Assert.True(shuffledOption > 1);
            mockEventProcessorClient.Verify(mock => mock.SendCourseStartEvent(It.IsAny<CourseStartEvent>()), Times.Never);
        }

        [Fact]
        public async Task GetCourseContent_Success_ParentCourse_WithoutExam_Complete_sendEventAsync()
        {
            MlxUser mlxUser = new MlxUser { Id = 1, EmailAddress = TestConstants.TestEmail1 };
            var mockCourseDAO = new Mock<ICourse>();
            CourseDTO course = new CourseDTO()
            {
                CourseRegistrationFlow = 2,
                ParentCourseId = 1,
                CourseID = 1,
                FeedbackFormURL = string.Empty,
                CourseName = "Test Course",
                LearningFlowType = 1
            };
            mockCourseDAO.Setup(m => m.GetAsync(It.IsAny<int>(), It.IsAny<bool>())).ReturnsAsync(course);
            var mockLCADAO = new Mock<ILearnerCourseActivity>();
            LearnerCourseCertificate learnerCourseCertificate = new LearnerCourseCertificate()
            {
                CertificateUrl = string.Empty,
                LearnerCourseCertificateStatus = 1,
                CourseCompletionStatus = (byte)CourseCompletionStatus.Completed
            };
            mockLCADAO.Setup(m => m.GetLearnerCourseCertificateAsync(1, 1)).ReturnsAsync(learnerCourseCertificate);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLCADAO.Object);
            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = TestMockFactory.GetMockLearnerModel();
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
                                IsShuffleAnswers = true,
                                QuestionTypeId = testQuestionData.Type
                            }
                        },
                        QuizData = new QuizResult()
                        {
                            QuizType = QuizType.Practice.ToString(),
                            IsShuffleQuestions = true,
                            IsAnswerCorrectnessHidden = false
                        }
                    },
                    DisplayOrder = 1
                },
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
                                IsShuffleAnswers = true,
                                QuestionTypeId = testQuestionData.Type
                            }
                        },
                        QuizData = new QuizResult()
                        {
                            QuizType = QuizType.Practice.ToString(),
                            IsShuffleQuestions = true,
                            IsAnswerCorrectnessHidden = false
                        }
                    },
                    DisplayOrder = 2
                },
            };
            mockCourseDataProvider.Setup(m => m.GetCourseQuizzesAsync(true, 1, 1)).Returns(Task.FromResult(courseQuizzes));
            List<CourseContentItem> courseLessons = new List<CourseContentItem>();
            mockCourseDataProvider.Setup(m => m.GetCourseLessonsAsync(1, true, 1, string.Empty, false, true, It.IsAny<bool>())).Returns(Task.FromResult(courseLessons));
            mockConfigHelper.Setup(mock => mock.ShouldSendCourseStartEvent()).Returns(true);
            mockUserProgressService.Setup(mock => mock.EnsureCompletionAndGetCertificateIfApplicableAsync(mlxUser, 1, "en-US", false, false, null, true)).ReturnsAsync(learnerCourseCertificate);

            CourseContent courseContent = await courseServiceInternal.GetCourseContentAsync(mlxUser, 1, "en-US", string.Empty, false);
            Assert.Equal("Test Course", courseContent.CourseName);
            Assert.True(courseContent.LearningFlowType);

            List<CourseContentItem> courseItems = courseContent.CourseItems as List<CourseContentItem>;
            Quiz lastQuiz = courseItems[courseItems.Count - 2].Data as Quiz;
            Assert.Equal(QuizType.Practice.ToString(), lastQuiz.QuizData.QuizType);
            Assert.Equal(3, courseItems.Count);
            Assert.NotNull(lastQuiz.Questions[0].IsCorrect);
            Assert.NotNull(lastQuiz.Questions[0].Answer);
            Assert.NotEqual(testQuestionData.AnswerOptions, lastQuiz.Questions[0].AnswerOptions);
            Assert.Equal(testQuestionData.Comments, lastQuiz.Questions[0].UserAnswerExplanation);
            mockEventProcessorClient.Verify(mock => mock.SendCourseStartEvent(It.IsAny<CourseStartEvent>()), Times.Once);
        }

        [Fact]
        public void GetCourseMetaData_Success_ValidateObjectTransformation()
        {
            var mockCourseDAO = new Mock<ICourse>();
            CourseDTO courseObj = new CourseDTO()
            {
                CourseName = "Test Course Name",
                Description = "Test Course Description",
                CourseID = 1,
                CourseIconFileURL = string.Empty,
                CourseItems = new HashSet<CourseItemsDTO>()
                {
                    new CourseItemsDTO()
                    {
                        DisplayOrder = 2,
                        Lesson = new HashSet<LessonDTO>()
                        {
                            new LessonDTO()
                            {
                                Title = "Test Lesson 2"
                            }
                        }
                    },
                    new CourseItemsDTO()
                    {
                        DisplayOrder = 1,
                        Lesson = new HashSet<LessonDTO>()
                        {
                            new LessonDTO()
                            {
                                Title = "Test Lesson 1"
                            }
                        }
                    }
                }
            };
            mockCourseDAO.Setup(m => m.Get(It.IsAny<int>())).Returns(courseObj);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);

            CourseOutlineModel result = courseServiceInternal.GetCourseMetaData(1);
            Assert.Equal("Test Course Name", result.CourseName);
            Assert.Equal("Test Course Description", result.CourseDescription);
            Assert.Equal(2, result.CourseItems.Count);
            Assert.Equal("Test Lesson 1", result.CourseItems[0]);
            Assert.Equal("Test Lesson 2", result.CourseItems[1]);
        }

        [Fact]
        public async Task GetCourseContent_Success_ChildCourseAsync()
        {
            MlxUser mlxUser = new MlxUser { Id = 1, EmailAddress = TestConstants.TestEmail1 };
            var mockCourseDAO = new Mock<ICourse>();
            CourseDTO course = new CourseDTO()
            {
                CourseRegistrationFlow = 2,
                ParentCourseId = 1,
                CourseID = 1,
                FeedbackFormURL = string.Empty,
                CourseName = "Test Course",
                LearningFlowType = 1,
                ContentLanguage = 1033
            };
            CourseDTO childCourse = new CourseDTO();
            ClassPropertyHelper.CopyProperties(course, course.GetType(), childCourse, false);
            childCourse.CourseID = 2;
            childCourse.CourseName = "Test Course Hindi";
            childCourse.ContentLanguage = 1081;

            mockCourseDAO.Setup(m => m.GetAsync(It.IsAny<int>(), It.IsAny<bool>())).ReturnsAsync(course);
            mockCourseDAO.Setup(m => m.GetChildCourseByLanguage(It.IsAny<int>(), It.IsAny<int>())).Returns(childCourse);
            var mockLCADAO = new Mock<ILearnerCourseActivity>();
            LearnerCourseCertificate learnerCourseCertificate = new LearnerCourseCertificate()
            {
                CertificateUrl = string.Empty,
                LearnerCourseCertificateStatus = 1,
                CourseCompletionStatus = (byte)CourseCompletionStatus.Completed
            };
            mockLCADAO.Setup(m => m.GetLearnerCourseCertificateAsync(1, 2)).ReturnsAsync(learnerCourseCertificate);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLCADAO.Object);
            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = TestMockFactory.GetMockLearnerModel();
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
                                IsShuffleAnswers = true,
                                QuestionTypeId = testQuestionData.Type
                            }
                        },
                        QuizData = new QuizResult()
                        {
                            QuizType = QuizType.Practice.ToString(),
                            IsShuffleQuestions = true,
                            IsAnswerCorrectnessHidden = false
                        }
                    },
                    DisplayOrder = 1
                },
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
                                IsShuffleAnswers = true,
                                QuestionTypeId = testQuestionData.Type
                            }
                        },
                        QuizData = new QuizResult()
                        {
                            QuizType = QuizType.Practice.ToString(),
                            IsShuffleQuestions = true,
                            IsAnswerCorrectnessHidden = false
                        }
                    },
                    DisplayOrder = 2
                },
            };
            mockCourseDataProvider.Setup(m => m.GetCourseQuizzesAsync(true, 1, It.IsAny<int>())).Returns(Task.FromResult(courseQuizzes));
            List<CourseContentItem> courseLessons = new List<CourseContentItem>();
            mockCourseDataProvider.Setup(m => m.GetCourseLessonsAsync(2, true, 1, string.Empty, false, true, It.IsAny<bool>())).Returns(Task.FromResult(courseLessons));
            mockConfigHelper.Setup(mock => mock.ShouldSendCourseStartEvent()).Returns(true);
            mockUserProgressService.Setup(mock => mock.EnsureCompletionAndGetCertificateIfApplicableAsync(mlxUser, 2, "HI-IN", false, false, null, true)).ReturnsAsync(learnerCourseCertificate);

            CourseContent courseContent = await courseServiceInternal.GetCourseContentAsync(mlxUser, 2, "HI-IN", string.Empty, false);
            Assert.Equal("Test Course Hindi", courseContent.CourseName);
            List<CourseContentItem> courseItems = courseContent.CourseItems as List<CourseContentItem>;
            Assert.Equal(3, courseItems.Count);
            Quiz lastQuiz = courseItems[courseItems.Count - 2].Data as Quiz;
            Assert.NotNull(lastQuiz.Questions[0].IsCorrect);
            Assert.NotNull(lastQuiz.Questions[0].Answer);
            Assert.NotEqual(testQuestionData.AnswerOptions, lastQuiz.Questions[0].AnswerOptions);
            Assert.Equal(testQuestionData.Comments, lastQuiz.Questions[0].UserAnswerExplanation);
            mockEventProcessorClient.Verify(mock => mock.SendCourseStartEvent(It.IsAny<CourseStartEvent>()), Times.Once);
        }

        [Fact]
        public async Task GetCourseContent_Success_ForApiVersion2Async()
        {
            MlxUser mlxUser = new MlxUser { Id = 1, EmailAddress = TestConstants.TestEmail1 };
            var mockCourseDAO = new Mock<ICourse>();
            CourseDTO courseObj = new CourseDTO()
            {
                CourseRegistrationFlow = 2,
                ParentCourseId = 1,
                CourseID = 1,
                FeedbackFormURL = string.Empty,
                CourseName = "Test Course",
                LearningFlowType = 1,
                ContentLanguage = 1033
            };
            CourseDTO childCourse = new CourseDTO();
            ClassPropertyHelper.CopyProperties(courseObj, courseObj.GetType(), childCourse, false);
            childCourse.CourseID = 2;
            childCourse.CourseName = "Test Course Hindi";
            childCourse.ContentLanguage = 1081;

            mockCourseDAO.Setup(m => m.GetAsync(It.IsAny<int>(), It.IsAny<bool>())).ReturnsAsync(courseObj);
            mockCourseDAO.Setup(m => m.GetChildCourseByLanguage(It.IsAny<int>(), It.IsAny<int>())).Returns(childCourse);
            var mockLCADAO = new Mock<ILearnerCourseActivity>();
            LearnerCourseCertificate learnerCourseCertificate = new LearnerCourseCertificate()
            {
                CertificateUrl = string.Empty,
                LearnerCourseCertificateStatus = 1,
                CourseCompletionStatus = (byte)CourseCompletionStatus.Completed
            };
            mockLCADAO.Setup(m => m.GetLearnerCourseCertificateAsync(1, 2)).ReturnsAsync(learnerCourseCertificate);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLCADAO.Object);
            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = TestMockFactory.GetMockLearnerModel();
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
                                Answer = string.Empty,
                                IsCorrect = true,
                                UserAnswerExplanation = testQuestionData.Comments,
                                QuestionTypeId = testQuestionData.Type
                            }
                        },
                        QuizData = new QuizResult()
                        {
                            QuizType = QuizType.Practice.ToString(),
                            IsShuffleQuestions = true,
                            IsAnswerCorrectnessHidden = false
                        }
                    },
                    DisplayOrder = 1
                },
                new CourseContentItem()
                {
                    Data = new Quiz()
                    {
                        Questions = new List<QuestionResult>()
                        {
                            new QuestionResult()
                            {
                                Answer = string.Empty,
                                IsCorrect = true,
                                UserAnswerExplanation = testQuestionData.Comments,
                                QuestionTypeId = testQuestionData.Type
                            }
                        },
                        QuizData = new QuizResult()
                        {
                            QuizType = QuizType.Practice.ToString(),
                            IsShuffleQuestions = true,
                            IsAnswerCorrectnessHidden = false
                        }
                    },
                    DisplayOrder = 2
                },
            };
            mockCourseDataProvider.Setup(m => m.GetCourseQuizzesAsync(true, 1, It.IsAny<int>())).Returns(Task.FromResult(courseQuizzes));
            List<CourseContentItem> courseLessons = new List<CourseContentItem>();
            mockCourseDataProvider.Setup(m => m.GetCourseLessonsAsync(2, true, 1, string.Empty, false, true, It.IsAny<bool>())).Returns(Task.FromResult(courseLessons));
            mockConfigHelper.Setup(mock => mock.ShouldSendCourseStartEvent()).Returns(true);
            mockUserProgressService.Setup(mock => mock.EnsureCompletionAndGetCertificateIfApplicableAsync(mlxUser, 2, "hi-IN", false, false, null, true)).ReturnsAsync(learnerCourseCertificate);

            CourseContent courseContent = await courseServiceInternal.GetCourseContentAsync(mlxUser, 1, "hi-IN", string.Empty, false, 2);
            Assert.Equal("Test Course Hindi", courseContent.CourseName);
            List<CourseContentItem> courseItems = courseContent.CourseItems as List<CourseContentItem>;
            Assert.Equal(3, courseItems.Count);
            Quiz lastQuiz = courseItems[courseItems.Count - 2].Data as Quiz;
            Assert.Equal(testQuestionData.Comments, lastQuiz.Questions[0].UserAnswerExplanation);
            Assert.NotNull(lastQuiz.Questions[0].IsCorrect);
            Assert.NotNull(lastQuiz.Questions[0].Answer);
            mockEventProcessorClient.Verify(mock => mock.SendCourseStartEvent(It.IsAny<CourseStartEvent>()), Times.Once);
        }

        [Fact]
        public async Task CompleteCourseForUser_Failure_InvalidCourseIdAsync()
        {
            var mockCourseDAO = new Mock<ICourse>();
            mockCourseDAO.Setup(m => m.Get(It.IsAny<int>())).Returns((CourseDTO)null);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);

            var currentLoggedInUser = new MlxUser { Id = 1, EmailAddress = "+91 1012640639" };
            var ex = await Assert.ThrowsAsync<HttpException>(() => courseServiceInternal.CompleteCourseForUserAsync(1, currentLoggedInUser, string.Empty, string.Empty));

            Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.HttpStatus);
            mockDataAccessFactory.Verify(mock => mock.GetLessonInstance(), Times.Never);
        }

        [Fact]
        public async Task CompleteCourseForUser_Failure_InvalidCourseNotMsLearnCourseAsync()
        {
            CourseDTO courseObj = new CourseDTO()
            {
                CourseName = "Test Course Name",
                Description = "Test Course Description",
                CourseID = 1,
                CourseIconFileURL = string.Empty,
                CourseItems = new HashSet<CourseItemsDTO>()
                {
                    new CourseItemsDTO()
                    {
                        DisplayOrder = 2,
                        Lesson = new HashSet<LessonDTO>()
                        {
                            new LessonDTO()
                            {
                                Title = "Test Lesson 2"
                            }
                        }
                    }
                },
                ImportContentType = (int)ImportContentType.UploadCoursesByFile
            };

            List<CourseContentItem> courseLessons = new List<CourseContentItem>();

            var mockCourseDAO = new Mock<ICourse>();
            mockCourseDAO.Setup(m => m.GetAsync(It.IsAny<int>(), It.IsAny<bool>())).ReturnsAsync(courseObj);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockCourseDataProvider.Setup(m => m.GetCourseLessonsAsync(1, true, 1, string.Empty, false, true, It.IsAny<bool>())).Returns(Task.FromResult(courseLessons));

            var currentLoggedInUser = new MlxUser { Id = 1, EmailAddress = "+91 1012640639" };
            var ex = await Assert.ThrowsAsync<HttpException>(() => courseServiceInternal.CompleteCourseForUserAsync(1, currentLoggedInUser, string.Empty, string.Empty));

            Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.HttpStatus);
            mockDataAccessFactory.Verify(mock => mock.GetCourseInstance(It.IsAny<int?>()), Times.Once);
            mockCourseDataProvider.Verify(mock => mock.GetCourseLessonsAsync(1, true, 1, string.Empty, false, true, It.IsAny<bool>()), Times.Once);
        }

        [Fact]
        public async Task CompleteCourseForUser_Failure_InvalidCourseLessonNotFoundAsync()
        {
            CourseDTO courseObj = new CourseDTO()
            {
                CourseName = "Test Course Name",
                Description = "Test Course Description",
                CourseID = 1,
                CourseIconFileURL = string.Empty,
                CourseItems = new HashSet<CourseItemsDTO>()
                {
                    new CourseItemsDTO()
                    {
                        DisplayOrder = 2,
                        Lesson = new HashSet<LessonDTO>()
                        {
                            new LessonDTO()
                            {
                                Title = "Test Lesson 2"
                            }
                        }
                    }
                },
                ImportContentType = (int)ImportContentType.UploadCoursesByFile
            };

            List<CourseContentItem> courseLessons = new List<CourseContentItem>();

            var mockCourseDAO = new Mock<ICourse>();
            mockCourseDAO.Setup(m => m.GetAsync(It.IsAny<int>(), It.IsAny<bool>())).ReturnsAsync(courseObj);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockCourseDataProvider.Setup(m => m.GetCourseLessonsAsync(1, true, 1, string.Empty, false, true, It.IsAny<bool>())).Returns(Task.FromResult(courseLessons));

            var currentLoggedInUser = new MlxUser { Id = 1, EmailAddress = "+91 1012640639" };
            var ex = await Assert.ThrowsAsync<HttpException>(() => courseServiceInternal.CompleteCourseForUserAsync(1, currentLoggedInUser, string.Empty, string.Empty));

            Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.HttpStatus);
            mockDataAccessFactory.Verify(mock => mock.GetCourseInstance(It.IsAny<int?>()), Times.Once);
            mockCourseDataProvider.Verify(mock => mock.GetCourseLessonsAsync(1, true, 1, string.Empty, false, true, It.IsAny<bool>()), Times.Once);
        }

        [Fact]
        public async Task GetCourseGroups_Success()
        {
            int courseId = 1;
            var expected = new List<CourseGroupInfo> { new CourseGroupInfo { GroupId = 1 } };
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>()).GetCourseGroupsAsync(It.IsAny<int>())).ReturnsAsync(expected);

            var actual = await courseServiceInternal.GetCourseGroupsAsync(courseId);

            Assert.IsType<List<CourseGroupInfo>>(actual);
            mockDataAccessFactory.Verify(mock => mock.GetCourseInstance(It.IsAny<int?>()), Times.Once);
        }

        [Fact]
        public async Task CreateToken_Success()
        {
            var mockUserDAO = new Mock<IUser>();
            var mockCourseDAO = new Mock<ICourse>();
            var mockCourseAdminDAO = new Mock<ICourseAdmin>();
            int userId = 1;
            int CourseId = 1;
            CourseDTO course = new CourseDTO()
            {
                CourseID = 1,
                CourseRegistrationFlow = 2,
                ParentCourseId = 1,
                CourseName = "Test Course",
                CertificateStatus = (byte)CertificateStatus.CompletionStatus
            };
            mockCourseDAO.Setup(m => m.Get(It.IsAny<int>())).Returns(course);
            CourseDTO childCourse = new CourseDTO();
            ClassPropertyHelper.CopyProperties(course, course.GetType(), childCourse, false);
            childCourse.CourseID = 1;
            childCourse.CourseName = "Test Course";
            childCourse.ContentLanguage = 1081;

            var defaultContext = new DefaultHttpContext();
            var currentLoggedInUser = new MlxUser { Id = 1, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;

            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(It.IsAny<DatabaseType>())).Returns(mockCourseAdminDAO.Object);
            mockCourseDAO.Setup(m => m.GetChildCourseByLanguage(It.IsAny<int>(), It.IsAny<int>())).Returns(childCourse);

            string mockedResult = "resultToken";
            videoCertificateHelper.Setup(v => v.SignUsingKeyVaultAsync(It.IsAny<string>())).Returns(Task.FromResult(mockedResult));

            var tokenResult = courseServiceInternal.CreateTokenAsync(userId, CourseId, ContentLanguage.EN_IN);
            Assert.NotNull(tokenResult);
        }

        [Fact]
        public void SearchUsers_Success()
        {
            var mockUserDAO = new Mock<IUser>();

            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);

            courseServiceInternal.SearchUsers("Sangam", 1);
            mockUserDAO.Verify(m => m.SearchCourseUsers(It.IsAny<string>(), It.IsAny<int>()), Times.Once);
        }

        [Fact]
        public async Task GetCourseAdmins_Success()
        {
            var mockCourseDAO = new Mock<ICourse>();
            var mockCourseUserDAO = new Mock<ICourseUser>();
            var mockUserDAO = new Mock<IUser>();
            var mockCourseAdminDAO = new Mock<ICourseAdmin>();
            int userId = 1;
            int courseId = 1;
            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = TestMockFactory.GetMockLearnerModel();

            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetCourseAdminInstance(It.IsAny<DatabaseType>())).Returns(mockCourseAdminDAO.Object);

            courseServiceInternal.GetCourseAdmins(userId, 1, courseId, 127);
            mockCourseAdminDAO.Verify(m => m.GetCoursesForAdmin(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>()), Times.Once);
        }

        [Fact]
        public async Task UpdateCourseModuleStatus_WithSingleCourseModuleSuccess()
        {
            int userId = 1;
            ModulesList modulesList = new ModulesList();
            var mockCourseAdminDAO = new Mock<ICourseAdmin>();

            CourseModule courseModule = new CourseModule();
            courseModule.Id = 1;
            courseModule.Status = CourseModuleStatus.completed;

            List<CourseModule> courseModules = new List<CourseModule>();
            courseModules.Add(courseModule);
            modulesList.CourseModules = courseModules;

            var statusResult = courseServiceInternal.UpdateCourseModuleStatusAsync(modulesList, userId);
            Assert.NotNull(statusResult);
        }

        [Fact]
        public async Task UpdateCourseModuleStatus_NullCourseModuleFailTest()
        {
            int userId = 1;
            ModulesList modulesList = null;

            var ex = await Assert.ThrowsAsync<HttpException>(() => courseServiceInternal.UpdateCourseModuleStatusAsync(modulesList, userId));
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal("Invalid query parameter value provided for CourseModules", ex.Message);
        }

        [Fact]
        public async Task UpdateCourseModuleStatus_WithMultipleCourseModuleSuccess()
        {
            int userId = 1;
            ModulesList modulesList = new ModulesList();
            var mockCourseAdminDAO = new Mock<ICourseAdmin>();

            CourseModule courseModule1 = new CourseModule();
            courseModule1.Id = 1;
            courseModule1.Status = CourseModuleStatus.completed;

            CourseModule courseModule2 = new CourseModule();
            courseModule2.Id = 2;
            courseModule2.Status = CourseModuleStatus.notCompleted;

            List<CourseModule> courseModules = new List<CourseModule>();
            courseModules.Add(courseModule1);
            courseModules.Add(courseModule2);
            modulesList.CourseModules = courseModules;

            var lmpMock = new Mock<ILearnerModuleProgress>();
            lmpMock.Setup(mock => mock.GetExamProgressForUserAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(new List<double>() { 100, 80 });

            mockDataAccessFactory.Setup(mock => mock.GetLearnerModuleProgressInstance(DatabaseType.MSSQL)).Returns(lmpMock.Object);
            var statusResult = courseServiceInternal.UpdateCourseModuleStatusAsync(modulesList, userId);
            Assert.NotNull(statusResult);
        }

        [Fact]
        public async Task CompleteUsersProgress_Success()
        {
            List<CourseContentItem> courseLessons = new List<CourseContentItem>();
            int dummyQuizId = 1;
            Tuple<int, int> dummyCourseIdCourseItemId = new Tuple<int, int>(1, 1);
            List<int> dummyQuestionIds = new List<int> { 1, 2, 3, 4 };
            UserQuestionAnswerModel userQuestionAnswerModel = new UserQuestionAnswerModel
            {
                QuizId = dummyQuizId,
                SubmittedAnswers = dummyQuestionIds.Select(x => new LearnerAnswers { QuestionId = x }).ToList()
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
                                Answer = string.Empty,
                                IsCorrect = true,
                                UserAnswerExplanation = string.Empty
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
                new CourseContentItem()
                {
                    Data = new Quiz()
                    {
                        Questions = new List<QuestionResult>()
                        {
                            new QuestionResult()
                            {
                                Answer = string.Empty,
                                IsCorrect = true,
                                UserAnswerExplanation = testQuestionData.Comments
                            }
                        },
                        QuizData = new QuizResult()
                        {
                            QuizType = QuizType.Practice.ToString(),
                            IsShuffleQuestions = true,
                            IsAnswerCorrectnessHidden = false
                        }
                    },
                    DisplayOrder = 3
                },
                new CourseContentItem()
                {
                    Data = new Quiz()
                    {
                        Questions = new List<QuestionResult>()
                        {
                            new QuestionResult()
                            {
                                Answer = string.Empty,
                                IsCorrect = true,
                                UserAnswerExplanation = testQuestionData.Comments
                            }
                        },
                        QuizData = new QuizResult()
                        {
                            QuizType = QuizType.Practice.ToString(),
                            IsShuffleQuestions = true,
                            IsAnswerCorrectnessHidden = false
                        }
                    },
                    DisplayOrder = 2
                },
            };
            mockCourseDataProvider.Setup(m => m.GetCourseQuizzesAsync(true, 1, 1)).Returns(Task.FromResult(courseQuizzes));

            Mock<ICourse> courseMock = new Mock<ICourse>();
            courseMock.Setup(x => x.GetCourseIdCourseItemIdForQuizId(It.IsAny<int>(), It.IsAny<bool>())).Returns(dummyCourseIdCourseItemId);
            mockDataAccessFactory.Setup(x => x.GetCourseInstance(It.IsAny<int?>())).Returns(courseMock.Object);
            //await quizServiceInternalMock.Object.SubmitAnswersToQuizAsync(userQuestionAnswerModel, TestMockFactory.GetMockLearnerModel(), "en-US");
            mockCourseDataProvider.Setup(m => m.GetCourseLessonsAsync(1, true, 1, string.Empty, false, true, It.IsAny<bool>())).Returns(Task.FromResult(courseLessons));

            var defaultContext = new DefaultHttpContext();
            var currentLoggedInUser = new MlxUser { Id = 1, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;
            List<string> contactList = new List<string>();
            contactList.Add("1012640639");
            contactList.Add("1012640477");
            UserContactsDataHolder userContactsDataHolder = new UserContactsDataHolder();
            userContactsDataHolder.UserContacts = contactList;

            var statusResult = courseServiceInternal.CompleteUsersProgressAsync(1, 1, userContactsDataHolder, string.Empty);
            Assert.NotNull(statusResult);
        }

        [Fact]
        public async Task CompleteUsersProgress_LessonContentAndQuizContentEqualsZeroFailure()
        {
            List<CourseContentItem> courseLessons = new List<CourseContentItem>();
            int dummyQuizId = 1;
            Tuple<int, int> dummyCourseIdCourseItemId = new Tuple<int, int>(1, 1);
            List<int> dummyQuestionIds = new List<int> { 1, 2, 3, 4 };
            UserQuestionAnswerModel userQuestionAnswerModel = new UserQuestionAnswerModel
            {
                QuizId = dummyQuizId,
                SubmittedAnswers = dummyQuestionIds.Select(x => new LearnerAnswers { QuestionId = x }).ToList()
            };
            var testQuestionData = TestConstants.GetTestQuestion();
            List<CourseContentItem> courseQuizzes = new List<CourseContentItem>();

            mockCourseDataProvider.Setup(m => m.GetCourseQuizzesAsync(true, 1, 1)).Returns(Task.FromResult(courseQuizzes));

            Mock<ICourse> courseMock = new Mock<ICourse>();
            courseMock.Setup(x => x.GetCourseIdCourseItemIdForQuizId(It.IsAny<int>(), It.IsAny<bool>())).Returns(dummyCourseIdCourseItemId);
            mockDataAccessFactory.Setup(x => x.GetCourseInstance(It.IsAny<int?>())).Returns(courseMock.Object);
            //await quizServiceInternalMock.Object.SubmitAnswersToQuizAsync(userQuestionAnswerModel, TestMockFactory.GetMockLearnerModel(), "en-US");
            mockCourseDataProvider.Setup(m => m.GetCourseLessonsAsync(1, true, 1, string.Empty, false, true, It.IsAny<bool>())).Returns(Task.FromResult(courseLessons));

            var defaultContext = new DefaultHttpContext();
            var currentLoggedInUser = new MlxUser { Id = 1, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;
            List<string> contactList = new List<string>();
            contactList.Add("1012640639");
            contactList.Add("1012640477");
            UserContactsDataHolder userContactsDataHolder = new UserContactsDataHolder();
            userContactsDataHolder.UserContacts = contactList;

            var ex = await Assert.ThrowsAsync<HttpException>(() => courseServiceInternal.CompleteUsersProgressAsync(1, 1, userContactsDataHolder, string.Empty));
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal("The course doesn't contain any lesson or quiz", ex.Message);
        }

        [Fact]
        public async Task UpdateCourseModuleStatus_WithMlxUserModuleSuccess()
        {
            var defaultContext = new DefaultHttpContext();
            var currentLoggedInUser = new MlxUser { Id = 1, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;

            ModulesList modulesList = new ModulesList();
            var mockCourseAdminDAO = new Mock<ICourseAdmin>();

            CourseModule courseModule1 = new CourseModule();
            courseModule1.Id = 1;
            courseModule1.Status = CourseModuleStatus.completed;

            CourseModule courseModule2 = new CourseModule();
            courseModule2.Id = 2;
            courseModule2.Status = CourseModuleStatus.notCompleted;

            List<CourseModule> courseModules = new List<CourseModule>();
            courseModules.Add(courseModule1);
            courseModules.Add(courseModule2);
            modulesList.CourseModules = courseModules;

            var lmpMock = new Mock<ILearnerModuleProgress>();
            lmpMock.Setup(mock => mock.GetExamProgressForUserAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(new List<double>() { 100, 80 });

            mockDataAccessFactory.Setup(mock => mock.GetLearnerModuleProgressInstance(DatabaseType.MSSQL)).Returns(lmpMock.Object);
            var statusResult = courseServiceInternal.UpdateCourseModuleStatusAsync(modulesList, currentLoggedInUser, "en-US");
            Assert.NotNull(statusResult);
        }

        [Fact]
        public async Task GetCourseValidLessonUrls_ValidSuccess()
        {
            int userId = 1;
            int courseId = 1;
            var mockUserDAO = new Mock<IUser>();

            var validLesson = new CourseContentItem { Data = new LessonResult { Id = 1, Title = "Valid Lesson", Url = GlobalResource.AssetIDPrefix + "assetName" } };
            mockCourseDataProvider.Setup(c => c.GetCourseLessonsAsync(courseId, true, userId, string.Empty, false, true, It.IsAny<bool>())).ReturnsAsync(new List<CourseContentItem>() { validLesson });
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);

            await courseServiceInternal.GetCourseValidLessonUrlsAsync(userId, courseId, string.Empty);
            mockCourseDataProvider.Verify(m => m.GetCourseLessonsAsync(It.IsAny<int>(), true, It.IsAny<int>(), string.Empty, false, true, It.IsAny<bool>()), Times.Once);
        }

        [Fact]
        public async Task ParseQuizCorrectAnswersQuestionTypeWise_Success()
        {
            var testQuestionData = TestConstants.GetTestQuestion();

            Quiz quizData = new Quiz()
            {
                Questions = new List<QuestionResult>()
                        {
                            new QuestionResult()
                            {
                                Answer = testQuestionData.Answer,
                                IsCorrect = true,
                                UserAnswerExplanation = testQuestionData.Comments,
                                AnswerOptions = testQuestionData.AnswerOptions,
                                IsShuffleAnswers = true,
                                QuestionTypeId = testQuestionData.Type
                            }
                        },
                QuizData = new QuizResult()
                {
                    QuizType = QuizType.Exam.ToString(),
                    IsShuffleQuestions = true,
                    IsAnswerCorrectnessHidden = false
                }
            };

            var statusResult = courseServiceInternal.ParseQuizCorrectAnswersQuestionTypeWise(quizData);
            Assert.NotNull(statusResult);
        }

        [Fact]
        public void AddCourseUsersAndIncreaseEnrollments_Success()
        {
            var mockCourseUserDAO = new Mock<ICourseUser>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockCourseUserDAO.Object);
            var courseUser = new CourseUsers()
            {
                CourseId = 1,
                UserId = 1,
                CreatedDate = DateTime.UtcNow
            };
            courseServiceInternal.AddCourseUsersAndIncreaseEnrollments(new List<CourseUsers> { courseUser });
            mockDataAccessFactory.Verify(mock => mock.GetCourseUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>()), Times.Once);
        }

        [Fact]
        public async Task GetRegisteredLearningPathsAsync_Success()
        {
            int userId = 1;
            var mockCourse = new Mock<ICourse>();
            var mockGroup = new Mock<IGroup>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourse.Object);
            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroup.Object);
            mockCourse.Setup(mock => mock.GetRegisteredLearningPathCoursesForUserAsync(userId)).ReturnsAsync(new List<LearningPathCourseWrapper>());

            var result = courseServiceInternal.GetRegisteredLearningPathsAsync(userId, GetListCommonModel(), It.IsAny<string>());
            Assert.NotNull(result);
        }

        [Fact]
        public async Task GetFeedbackForm_Failure_EmptyFeedbackFormURL()
        {
            string FeedbackFormURL = string.Empty;
            string CourseName = "Test Course";

            var result = courseServiceInternal.GetFeedbackForm(TestConstants.SuperAdmin, FeedbackFormURL, CourseName);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllRegisteredCoursesAsync_Success()
        {
            int userId = 1;
            var mockCourse = new Mock<ICourse>();
            List<spGetRegisteredCourses_Result> testCourseList = new List<spGetRegisteredCourses_Result>();
            int offerCount = 1;
            int courseCount = 1;
            while (courseCount < 11)
            {
                spGetRegisteredCourses_Result course = new spGetRegisteredCourses_Result();
                ClassPropertyHelper.CopyProperties(TestConstants.Course1, course.GetType(), course, true);
                course.ParentCourseId = courseCount;
                course.ContentLanguage = 1033;
                course.CourseID = courseCount;
                course.OfferID = offerCount;
                testCourseList.Add(course);
                courseCount++;
                offerCount++;
            }

            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourse.Object);
            mockCourse.Setup(mock => mock.GetRegisteredLearningPathCoursesForUserAsync(userId)).ReturnsAsync(new List<LearningPathCourseWrapper>());
            mockCourse.Setup(mock => mock.GetRegisteredCoursesForUserAsync(userId, 1033)).ReturnsAsync(testCourseList);

            var result = courseServiceInternal.GetAllRegisteredCoursesAsync(userId, 1033);
            Assert.NotNull(result);
            Assert.Equal("RanToCompletion", result.Status.ToString());
        }

        [Fact]
        public async Task BulkUpdateCourseModuleStatusAsync_Success()
        {
            int userId = 1;
            ModulesList modulesList = new ModulesList();
            var mockCourseAdminDAO = new Mock<ICourseAdmin>();

            CourseModule courseModule = new CourseModule();
            courseModule.Id = 1;
            courseModule.Status = CourseModuleStatus.completed;

            List<CourseModule> courseModules = new List<CourseModule>();
            courseModules.Add(courseModule);
            modulesList.CourseModules = courseModules;

            var lmpMock = new List<LearnerModuleProgress>();

            var statusResult = courseServiceInternal.BulkUpdateCourseModuleStatusAsync(lmpMock, courseModules, userId);
            Assert.NotNull(statusResult);
        }

        [Fact]
        public async Task SingleUpdateCourseModuleStatusAsync_Success()
        {
            int userId = 1;
            ModulesList modulesList = new ModulesList();
            var mockCourseAdminDAO = new Mock<ICourseAdmin>();

            CourseModule courseModule1 = new CourseModule();
            courseModule1.Id = 1;
            courseModule1.Status = CourseModuleStatus.completed;

            CourseModule courseModule2 = new CourseModule();
            courseModule2.Id = 2;
            courseModule2.Status = CourseModuleStatus.notCompleted;

            List<CourseModule> courseModules = new List<CourseModule>();
            courseModules.Add(courseModule1);
            courseModules.Add(courseModule2);
            modulesList.CourseModules = courseModules;

            var lmpMock = new Mock<ILearnerModuleProgress>();
            lmpMock.Setup(mock => mock.GetExamProgressForUserAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(new List<double>() { 100, 80 });

            mockDataAccessFactory.Setup(mock => mock.GetLearnerModuleProgressInstance(DatabaseType.MSSQL)).Returns(lmpMock.Object);
            var statusResult = courseServiceInternal.SingleUpdateCourseModuleStatusAsync(courseModules, userId);
            Assert.NotNull(statusResult);
        }

        [Fact]
        public async Task SingleUpdateCourseModuleStatusAsync_Succcess()
        {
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
                            QuizType = QuizType.Practice.ToString(),
                            IsShuffleQuestions = true,
                            IsAnswerCorrectnessHidden = false
                        }
                    },
                    DisplayOrder = 3
                },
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
                            QuizType = QuizType.Practice.ToString(),
                            IsShuffleQuestions = true,
                            IsAnswerCorrectnessHidden = false
                        }
                    },
                    DisplayOrder = 2
                },
            };

            List<CourseContentItem> courseContent = courseServiceInternal.FilterMultipleChoiceQuestions(courseQuizzes);
            Assert.Equal(3, courseContent.Count);
            Assert.Equal(1, courseContent[0].DisplayOrder);
            Assert.Equal(3, courseContent[1].DisplayOrder);
        }

        [Fact]
        public async Task SendCourseStartEvent_Success()
        {
            int userId = 1;
            LearnerCourseCertificate learnerCourseCertificate = new LearnerCourseCertificate()
            {
                CertificateUrl = string.Empty,
                LearnerCourseCertificateStatus = 1,
                CourseCompletionStatus = (byte)CourseCompletionStatus.Completed
            };
            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = TestMockFactory.GetMockLearnerModel();
            mockConfigHelper.Setup(mock => mock.ShouldSendCourseStartEvent()).Returns(true);

            courseServiceInternal.SendCourseStartEvent(userId, 2, learnerCourseCertificate, TestConstants.SuperAdmin);
            mockConfigHelper.Verify(mock => mock.ShouldSendCourseStartEvent(), Times.Once);
        }

        /* commenting out for dependency on Commonhelper, will add back after commonHelper db context cleanup
        [Fact]
        public async Task ImportProgress_Success()
        {
            int dummyLessonId = 1, dummyCourseId = 1, dummyCourseItemId = 1;
            Tuple<int, int> dummyCourseIdCourseItemId = new Tuple<int, int>(dummyCourseId, dummyCourseItemId);

            // Create test course
            List<int> dummyLessonIds = new List<int>()
            {
                1, 2, 3, 4
            };

            List<CourseModuleStatus> dummyLessonStatus = new List<CourseModuleStatus>()
            {
                CourseModuleStatus.completed, CourseModuleStatus.notCompleted, CourseModuleStatus.completed, CourseModuleStatus.completed
            };

            CourseDTO dummyCourse = GetCourseWithLessons(dummyCourseId, dummyLessonIds);

            // Create test learner
            var learner = TestMockFactory.GetMockLearnerModel();

            // Create test request
            ImportLessonProgressHolder lessonProgress = new ImportLessonProgressHolder();
            lessonProgress.UserContact = learner.EmailAddress;
            lessonProgress.LessonProgress = new List<CourseModule>()
            {
                    new CourseModule() { Id = 1, Status = CourseModuleStatus.completed }
            };

            // Create test status response
            CourseModuleResponseList courseStatusResponseList = new CourseModuleResponseList()
            {
                CourseModuleResponseItemList = new List<CourseModuleResponse>()
            };

            for (int i = 0; i < dummyLessonIds.Count; i++)
            {
                courseStatusResponseList.CourseModuleResponseItemList.Add(new CourseModuleResponse()
                {
                    Id = dummyLessonIds[i],
                    Status = dummyLessonStatus[i].ToString()
                });
            }

            // Mock the course
            Mock<ICourse> courseMock = new Mock<ICourse>();
            courseMock.Setup(x => x.Get(It.IsAny<int>())).Returns(dummyCourse);
            mockDataAccessFactory.Setup(x => x.GetCourseInstance(It.IsAny<int?>())).Returns(courseMock.Object);

            // Mock the user
            var mockUserDAO = new Mock<IUser>();

            MLXUser user = new MLXUser()
            {
                RoleTypeBitMaskList = learner.RoleBitmask,
                FirstName = learner.FirstName,
                LastName = learner.LastName,
                UserID = learner.Id,
                EmailAddress = learner.EmailAddress,
                OrganizationID = learner.OrganizationId,
            };

            // Mock the user service
            mockUserDAO.Setup(m => m.GetUserBasedOnContactAsync(It.IsAny<string>())).ReturnsAsync(user);
            mockDataAccessFactory.Setup(x => x.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);

            // Call the service which is tested
            CourseModuleResponseList courseModuleResponseList = await courseServiceInternal.ImportLessonProgressAsync(dummyCourseId, lessonProgress, "en-US");

            // Test the responses
            CourseModuleResponse courseModuleResponse = courseModuleResponseList.CourseModuleResponseItemList.Where(lesson => lesson.Id == dummyLessonId).FirstOrDefault();

            CourseModuleStatus moduleStatus = lessonProgress.LessonProgress.Where(lesson => lesson.Id == dummyLessonId).Select(lesson => lesson.Status).FirstOrDefault();

            Assert.Equal(dummyLessonId, courseModuleResponse.Id);
            Assert.Equal(moduleStatus.ToString(), courseModuleResponse.Status);
        }
        */

        [Theory]
        [InlineData(ContentLanguage.EN_US)]
        [InlineData(ContentLanguage.FR_FR)]
        [InlineData(ContentLanguage.ES_ES)]
        [InlineData(ContentLanguage.HI_IN)]
        public void FilterCoursesByContentLanguage_ReturnsContentLocalizedCourse_Success(ContentLanguage contentLanguage)
        {
            // dummy data with child courses like the data layer would return
            var registeredCourses = TestConstants.GetRegisteredCourseWithChildCoursesDummyData();

            // filter method
            var registeredCoursesFilteredByContentLanguage = courseServiceInternal.FilterCoursesByContentLanguage(registeredCourses, contentLanguage);

            // assertions
            Assert.All(registeredCoursesFilteredByContentLanguage, rc =>
            {
                Assert.Equal(contentLanguage, rc.ContentLanguage);
            });
        }

        [Theory]
        [InlineData(ContentLanguage.EN_US)]
        [InlineData(ContentLanguage.FR_FR)]
        [InlineData(ContentLanguage.ES_ES)]
        [InlineData(ContentLanguage.HI_IN)]
        public void FilterCoursesByContentLanguage_ReturnsParentCourseAsNoContentLocalization_Success(ContentLanguage contentLanguage)
        {
            // dummy data with child courses like the data layer would return
            var registeredCourses = TestConstants.GetRegisteredCourseWithoutChildCourseDummyData();
            var registeredCoursesLookup = registeredCourses.ToDictionary(rc => rc.ParentCourseId, rc => rc);

            // filter method
            var registeredCoursesFilteredByContentLanguage = courseServiceInternal.FilterCoursesByContentLanguage(registeredCourses, contentLanguage);

            // assertions
            Assert.All(registeredCoursesFilteredByContentLanguage, rc =>
            {
                var expectedContentLanguage = registeredCoursesLookup[rc.ParentCourseId].ContentLanguage;

                // irrespective of the content language passed, the list
                // should contain all of the parent courses only
                Assert.Equal(expectedContentLanguage, rc.ContentLanguage);

                // these courses are parent courses hence the two Ids should be equal
                Assert.Equal(rc.ParentCourseId, rc.CourseId);
            });
        }

        [Fact]
        public void FilterLowerPriorityCourses_ReturnsCompleteRegisteredCoursesList_Success()
        {
            // dummy data with course priorty and completion percentage as received from data layer
            var contentLanguageFilteredCourses = TestConstants.GetCoursesWithPriorityAndCompletionPercentage();

            // filter method
            var lowerPriorityCoursesFiltered = courseServiceInternal.FilterLowerPriortyCourses(contentLanguageFilteredCourses, CoursePriority.Required);

            // assertions: the list of courses should be identical
            Assert.Equal(contentLanguageFilteredCourses.Count, lowerPriorityCoursesFiltered.Count);
        }

        [Fact]
        public void FilterLowerPriorityCourses_ReturnsHighPriorityCoursesOnly_Success()
        {
            // dummy data with course priorty and completion percentage as received from data layer
            var contentLanguageFilteredCourses = TestConstants.GetCoursesWithPriorityAndCompletionPercentage(false);

            // filter method
            var lowerPriorityCoursesFiltered = courseServiceInternal.FilterLowerPriortyCourses(contentLanguageFilteredCourses, CoursePriority.Required);

            // assertions
            Assert.All(lowerPriorityCoursesFiltered, rc =>
            {
                // only required courses should be present in this list
                Assert.Equal((int)CoursePriority.Required, rc.Priority);
            });
        }

        [Fact]
        public void FilterUniqueCoursesByMaximumPriority_ReturnsUniqueListOfCourses_Success()
        {
            // dummy data
            var registeredCoursesWithDuplicates = TestConstants.GetRegisteredCoursesWithDuplicatesDummyData();

            // filter
            var uniqueCoursesByMaxPriority = courseServiceInternal.FilterUniqueCoursesByMaximumPriority(registeredCoursesWithDuplicates);

            // assertions
            Assert.Equal(registeredCoursesWithDuplicates.Count / 2, uniqueCoursesByMaxPriority.Count);

            Assert.All(uniqueCoursesByMaxPriority, c =>
            {
                // since dummy data has both 0 and non 0 priority
                // and the filter method should fetch the one with
                // higher priority
                Assert.NotEqual(0, c.Priority);
            });
        }

        [Theory]
        [InlineData("en-US")]
        [InlineData("es-ES")]
        [InlineData("fr-FR")]
        [InlineData("hi-IN")]
        public void ListEnrolledLearningPaths_ReturnsCorrectLearningPathCollection_Success(string currentLanguageCode)
        {
            int expectedEnrolledLearningPathsCount = 2;

            // setup arguments for method
            var registeredCourses = TestConstants.GetCoursesWithPriorityAndCompletionPercentage();
            var registeredLearningPathCourses = TestConstants.GetLearningPathCoursesForUserDummyData();

            // invoke method
            var learningPaths = courseServiceInternal.ListEnrolledLearningPaths(currentLanguageCode, registeredLearningPathCourses, registeredCourses);

            // assertions
            Assert.NotEmpty(learningPaths);
            Assert.Equal(expectedEnrolledLearningPathsCount, learningPaths.Count);

            // assertions for learning path with Id 0            
            var learningPathWithId0 = learningPaths[0];
            double expectedCompletionPercentageForLpId0 = 100.0;

            Assert.Equal(CoursePriority.Required.ToString(), learningPathWithId0.Priority);
            Assert.Equal(expectedCompletionPercentageForLpId0, learningPathWithId0.CompletionPercentage);
            Assert.Single(learningPathWithId0.AdminEnrolledCourseIds);
            Assert.Equal($"learning path name - {currentLanguageCode}", learningPathWithId0.Name);
            Assert.Equal($"learning path desc. - {currentLanguageCode}", learningPathWithId0.Description);

            // assertions for learning path with Id 1
            var learningPathWithId1 = learningPaths[1];
            double expectedCompletionPercentageForLpId1 = 0.0;

            Assert.Equal(CoursePriority.Recommended.ToString(), learningPathWithId1.Priority);
            Assert.Equal(expectedCompletionPercentageForLpId1, learningPathWithId1.CompletionPercentage);
            Assert.Empty(learningPathWithId1.AdminEnrolledCourseIds);
            Assert.Equal($"learning path name - {currentLanguageCode}", learningPathWithId1.Name);
            Assert.Equal($"learning path desc. - {currentLanguageCode}", learningPathWithId1.Description);
        }

        private CourseDTO GetCourseWithLessons(int dummyCourseId, List<int> dummyLessonIds)
        {
            CourseItemsDTO dummyCourseItem = new CourseItemsDTO()
            {
                CourseItemId = dummyCourseId,
                Lesson = new List<LessonDTO>()
            };

            foreach (int lessonId in dummyLessonIds)
            {
                LessonDTO dummyLesson = new LessonDTO()
                {
                    LessonId = lessonId,
                    LessonType = (int)LessonType.ExternalLink
                };

                dummyCourseItem.Lesson.Add(dummyLesson);
            }

            CourseDTO dummyCourse = new CourseDTO()
            {
                CourseID = dummyCourseId,
                CourseItems = new List<CourseItemsDTO>()
                {
                    dummyCourseItem
                }
            };

            return dummyCourse;
        }

        private List<CommonModel> GetListCommonModel()
        {
            CommonModel commonModel = new CommonModel();
            commonModel.CertificateStatus = 1;
            commonModel.CertificateTemplateId = 1;
            commonModel.ChildCount = 0;
            commonModel.Id = 1;
            commonModel.IsRegistered = true;
            commonModel.LastLessonID = 1;
            commonModel.ContentLanguage = "en-US";
            commonModel.ParentCourseId = commonModel.Id;
            commonModel.ParentId = 1;
            commonModel.Priority = CoursePriority.Recommended;
            commonModel.CompletionPercentage = TestConstants.LearningPathCompletionPercentage;

            CommonModel commonModel1 = new CommonModel();
            commonModel1.CertificateStatus = 1;
            commonModel1.CertificateTemplateId = 1;
            commonModel1.ChildCount = 0;
            commonModel1.Id = 2;
            commonModel1.IsRegistered = true;
            commonModel1.LastLessonID = 1;
            commonModel1.ContentLanguage = "en-IN";
            commonModel1.ParentCourseId = 2;
            commonModel1.ParentId = 1;

            CommonModel commonModel2 = new CommonModel();
            commonModel2.CertificateStatus = 1;
            commonModel2.CertificateTemplateId = 1;
            commonModel2.ChildCount = 0;
            commonModel2.Id = 3;
            commonModel2.IsRegistered = true;
            commonModel2.LastLessonID = 1;
            commonModel2.ContentLanguage = "hi-IN";
            commonModel2.ParentCourseId = 2;
            commonModel2.ParentId = 1;
            commonModel2.Priority = CoursePriority.Required;

            List<CommonModel> commonModels = new List<CommonModel>
            {
                commonModel,
                commonModel1,
                commonModel2
            };

            return commonModels;
        }
    }
}
