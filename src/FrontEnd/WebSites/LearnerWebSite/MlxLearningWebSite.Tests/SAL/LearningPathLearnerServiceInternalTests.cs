// ***********************************************************************************
// <copyright file="LearningPathLearnerServiceInternalTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************************

namespace MlxLearningWebSite.Tests.SAL
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Moq;
    using Newtonsoft.Json;
    using Xunit;

    /// <summary>
    /// Learning Path Service Internal Test Class.
    /// </summary>
    public class LearningPathLearnerServiceInternalTests
    {
        /// <summary>
        /// Instance of LearningPathLearnerServiceInternal.
        /// </summary>
        private readonly LearningPathLearnerServiceInternal learningPathLearnerServiceInternal;

        /// <summary>
        /// Instance of IDataAccessFactory.
        /// </summary>
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        /// <summary>
        /// Instance of AsyncOperationOrchestrator
        /// </summary>
        private readonly Mock<AsyncOperationOrchestrator> mockAsyncOperationOrchestrator;

        private readonly Mock<LearningPathCertificateGenerationAsyncProcessor> mockLearningPathCertificateGenerationAsyncProcessor;

        private LearningPath dummyLearningPath = new LearningPath()
        {
            Name = "Dummy Learning Path",
            CertificateTemplateId = 2,
            LearningPathID = 1,
            CertificateStatus = (byte)CertificateStatus.CompletionStatus
        };

        private MlxUser dummyUser = new MlxUser()
        {
            Id = 1,
            EmailAddress = "DummyEmail@contosso.com",
            FirstName = "Dummy",
            LastName = "User"
        };

        private LearningPathUserCertificate dummyLearningPathUserCertificate = new LearningPathUserCertificate()
        {
            CertificateUrl = string.Empty,
            LearningPathName = string.Empty,
            LearningPathCompletionStatus = (byte)LearningPathCompletionStatus.Completed,
            ChangeDatetime = new DateTime(2000, 1, 1, 0, 0, 0, 0)
        };

        /// <summary>
        /// Initializes a new instance of the <see cref="LearningPathLearnerServiceInternalTests"/> class.
        /// </summary>
        public LearningPathLearnerServiceInternalTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            var mockCloudStorageHelper = Tests.TestMockFactory.GetMockCloudStorageHelper();
            var mockCacheBlobSas = new Mock<ICBlobSAS>();
            var mockSecureAccessHelper = new Mock<SecureAccessHelper>(mockCloudStorageHelper.Object, mockCacheBlobSas.Object);
            var mockQueueServiceProvider = new Mock<QueueServiceProvider>(mockCloudStorageHelper.Object);
            mockAsyncOperationOrchestrator = TestMockFactory.GetMockAsyncOrchestrator(mockDataAccessFactory, mockQueueServiceProvider, new Mock<ConfigHelper>());
            var mockCertificateService = new Mock<ICertificateServiceInternal>();
            mockLearningPathCertificateGenerationAsyncProcessor = new Mock<LearningPathCertificateGenerationAsyncProcessor>(new Mock<ILogger<LearningPathCertificateGenerationAsyncProcessor>>().Object, mockCertificateService.Object);
            learningPathLearnerServiceInternal = new LearningPathLearnerServiceInternal(mockDataAccessFactory.Object, mockAsyncOperationOrchestrator.Object, mockSecureAccessHelper.Object, mockLearningPathCertificateGenerationAsyncProcessor.Object);
        }

        /// <summary>
        /// Validates the list of courses and the learning path's attributes returned by GetLearningPathCourses for a registered user in case of success.
        /// </summary>
        [Fact]
        public async Task GetLearningPathCourses_Success_ValidDataProcessing()
        {
            // Dummy Data for testing
            int learningPathId = 1;

            // Create Dummy Course data
            List<spGetRegisteredLearningPathCourses_Result> dummyCourses = new List<spGetRegisteredLearningPathCourses_Result>();
            int offerCount = 1;
            int courseCount = 1;
            while (courseCount < 7)
            {
                spGetRegisteredLearningPathCourses_Result course = new spGetRegisteredLearningPathCourses_Result()
                {
                    CourseID = courseCount,
                    OfferID = offerCount,
                    CompletionPercentage = TestConstants.HundredPercentCompletion,
                    ParentCourseId = courseCount
                };

                dummyCourses.Add(course);
                courseCount++;
                offerCount++;
            }

            // Mock setup
            var mockGroup = new Mock<IGroup>();
            var mockLearningPathCourse = new Mock<ILearningPathCourse>();
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathCourseInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathCourse.Object);
            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroup.Object);
            mockLearningPathCourse.Setup(mock => mock.GetCoursesForRegisteredLearningPathUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(dummyCourses);
            mockGroup.Setup(mock => mock.GetCoursePrioritiesForUserAsync(dummyUser.Id)).ReturnsAsync(new Dictionary<int, int>());

            var learningPathUserMock = new Mock<ILearningPathUser>();
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathUserInstance(null, DatabaseType.MSSQL)).Returns(learningPathUserMock.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathInstance(mockDataAccessFactory.Object, It.IsAny<int?>(), It.IsAny<DatabaseType>()).GetLearningPathByIdAsync(learningPathId)).ReturnsAsync(dummyLearningPath);
            learningPathUserMock.Setup(mock => mock.GetLearningPathUserCertificateAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(dummyLearningPathUserCertificate);

            var result = await learningPathLearnerServiceInternal.GetLearningPathCoursesAsync(dummyUser, learningPathId, "en-us");

            // Validations
            Assert.IsType<LearningPathResponseEntity>(result);
            Assert.Equal(6, result.Courses.Count);
            Assert.Equal(TestConstants.HundredPercentCompletion, result.CompletionPercentage);

            for (int iteration = 1; iteration <= 6; iteration++)
            {
                Assert.Contains(result.Courses, item => item.CategoryId == iteration && item.ProductId == iteration);
            }
        }

        [Fact]
        public async Task EnsureCompletionAndUpdateAllCertificatesApplicable_success()
        {
            int courseId = 1;

            List<LearningPath> dummyLearningPaths = new List<LearningPath>();
            int learningPathCount = 1;
            while (learningPathCount < 7)
            {
                LocalizedData lpName = new LocalizedData
                {
                    LanguageCode = "en-US",
                    Value = string.Format("Dummy_Learning_Path_{0}", learningPathCount)
                };
                List<LocalizedData> lpNames = new List<LocalizedData>();
                lpNames.Add(lpName);
                string localizedNames = JsonConvert.SerializeObject(lpNames);
                LearningPath learningPath = new LearningPath()
                {
                    Name = string.Format("Dummy_Learning_Path_{0}", learningPathCount),
                    LocalizedNames = localizedNames,
                    LearningPathID = learningPathCount,
                    CertificateStatus = (byte)CertificateStatus.CompletionStatus
                };

                dummyLearningPaths.Add(learningPath);
                learningPathCount++;
                mockDataAccessFactory.Setup(mock => mock.GetLearningPathInstance(mockDataAccessFactory.Object, It.IsAny<int?>(), It.IsAny<DatabaseType>()).GetLearningPathByIdAsync(It.Is<int>(m => m == learningPath.LearningPathID))).ReturnsAsync(learningPath);
            }

            var learningPathCourseMock = new Mock<ILearningPathCourse>();
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathCourseInstance(mockDataAccessFactory.Object, null, DatabaseType.MSSQL)).Returns(learningPathCourseMock.Object);
            learningPathCourseMock.Setup(mock => mock.GetLearningPathsContainingCourse(courseId)).Returns(dummyLearningPaths.Select(lp => lp.LearningPathID));

            var learningPathUserMock = new Mock<ILearningPathUser>();
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathUserInstance(null, DatabaseType.MSSQL)).Returns(learningPathUserMock.Object);
            learningPathUserMock.Setup(mock => mock.GetLearningPathUserCertificateAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(() => new LearningPathUserCertificate()
            {
                CertificateUrl = string.Empty,
                LearningPathName = string.Empty,
                LearningPathCompletionStatus = (byte)LearningPathCompletionStatus.Completed
            });

            await learningPathLearnerServiceInternal.EnsureCompletionAndUpdateAllCertificatesApplicableAsync(dummyUser.Id, dummyUser.EmailAddress, courseId, It.IsAny<string>());

            // Validations
            mockAsyncOperationOrchestrator.Verify(m => m.ProcessAsync(It.IsAny<LearningPathCertificateGenerationAsyncProcessor>(), It.IsAny<LearningPathCertificateGenerationMessage>(), AsyncTaskActionType.LearningPathCertificateGeneration, false), Times.Exactly(6));
        }

        [Fact]
        public async Task EnsureCompletionAndGetCertificateIfApplicable_success()
        {
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathInstance(mockDataAccessFactory.Object, It.IsAny<int?>(), It.IsAny<DatabaseType>()).GetLearningPathByIdAsync(It.Is<int>(m => m == dummyLearningPath.LearningPathID))).ReturnsAsync(dummyLearningPath);
            
            var learningPathUserMock = new Mock<ILearningPathUser>();
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathUserInstance(null, DatabaseType.MSSQL)).Returns(learningPathUserMock.Object);
            learningPathUserMock.Setup(mock => mock.GetLearningPathUserCertificateAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(() => new LearningPathUserCertificate()
            {
                CertificateUrl = string.Empty,
                LearningPathName = string.Empty,
                LearningPathCompletionStatus = (byte)LearningPathCompletionStatus.Completed
            });

            var result = await learningPathLearnerServiceInternal.EnsureAndGetCertificateIfApplicableAsync(dummyUser.Id, dummyUser.EmailAddress, dummyLearningPath.LearningPathID, It.IsAny<string>());

            // Validations
            mockAsyncOperationOrchestrator.Verify(m => m.ProcessAsync(It.IsAny<LearningPathCertificateGenerationAsyncProcessor>(), It.IsAny<LearningPathCertificateGenerationMessage>(), AsyncTaskActionType.LearningPathCertificateGeneration, false), Times.Once);
            Assert.IsType<LearningPathUserCertificate>(result);
        }

        [Fact]
        public async Task GetLearningPathUserCertificateAsync_success()
        {
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathInstance(mockDataAccessFactory.Object, It.IsAny<int?>(), It.IsAny<DatabaseType>()).GetLearningPathByIdAsync(It.Is<int>(m => m == dummyLearningPath.LearningPathID))).ReturnsAsync(dummyLearningPath);

            var learningPathUserMock = new Mock<ILearningPathUser>();
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathUserInstance(null, DatabaseType.MSSQL)).Returns(learningPathUserMock.Object);
            learningPathUserMock.Setup(mock => mock.GetLearningPathUserCertificateAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(() => new LearningPathUserCertificate()
            {
                CertificateUrl = string.Empty,
                LearningPathName = string.Empty,
                LearningPathCompletionStatus = (byte)LearningPathCompletionStatus.Completed
            });

            var result = await learningPathLearnerServiceInternal.GetLearningPathUserCertificateAsync(dummyUser.Id, dummyLearningPath.LearningPathID, It.IsAny<string>());
            Assert.IsType<LearningPathUserCertificate>(result);
        }

        [Fact]
        public async Task GetLearningPathUserCertificateAsync_NullLearningPathUserCertificate()
        {
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathInstance(mockDataAccessFactory.Object, It.IsAny<int?>(), It.IsAny<DatabaseType>()).GetLearningPathByIdAsync(It.Is<int>(m => m == dummyLearningPath.LearningPathID))).ReturnsAsync(dummyLearningPath);

            var learningPathUserMock = new Mock<ILearningPathUser>();
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathUserInstance(null, DatabaseType.MSSQL)).Returns(learningPathUserMock.Object);
            learningPathUserMock.Setup(mock => mock.GetLearningPathUserCertificateAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(() => null);

            var result = await learningPathLearnerServiceInternal.GetLearningPathUserCertificateAsync(dummyUser.Id, dummyLearningPath.LearningPathID, It.IsAny<string>());
            Assert.Null(result);
        }

        [Fact]
        public async Task EnsureCertificateIfApplicableAsync_success_CertificateRegenerateRequired()
        {
            var learningPathUserCertificate = new LearningPathUserCertificate()
            {
                CertificateUrl = "dummy-certi-url.com",
                LearningPathName = "Dummy LP name",
                LearningPathCompletionStatus = (byte)LearningPathCompletionStatus.Completed,
                LearningPathUserCertificateStatus = (byte)CertificateGenerationStatus.Regenerate,
                LearningPathCertificateStatus = (byte)CertificateStatus.CompletionStatus
            };

            var learningPathUserMock = new Mock<ILearningPathUser>();
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathUserInstance(null, DatabaseType.MSSQL)).Returns(learningPathUserMock.Object);

            await learningPathLearnerServiceInternal.EnsureCertificateIfApplicableAsync(dummyUser.Id, dummyUser.EmailAddress, dummyLearningPath.LearningPathID, learningPathUserCertificate, string.Empty);

            mockAsyncOperationOrchestrator.Verify(m => m.ProcessAsync(It.IsAny<LearningPathCertificateGenerationAsyncProcessor>(), It.IsAny<LearningPathCertificateGenerationMessage>(), AsyncTaskActionType.LearningPathCertificateGeneration, false), Times.Once);
        }

        [Fact]
        public async Task EnsureCertificateIfApplicableAsync_success_NoCertificateURL()
        {
            var learningPathUserCertificate = new LearningPathUserCertificate()
            {
                CertificateUrl = string.Empty,
                LearningPathName = "Dummy LP name",
                LearningPathCompletionStatus = (byte)LearningPathCompletionStatus.Completed,
                LearningPathUserCertificateStatus = (byte)CertificateGenerationStatus.NoActionNeeded,
                LearningPathCertificateStatus = (byte)CertificateStatus.CompletionStatus
            };

            var learningPathUserMock = new Mock<ILearningPathUser>();
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathUserInstance(null, DatabaseType.MSSQL)).Returns(learningPathUserMock.Object);

            await learningPathLearnerServiceInternal.EnsureCertificateIfApplicableAsync(dummyUser.Id, dummyUser.EmailAddress, dummyLearningPath.LearningPathID, learningPathUserCertificate, string.Empty);

            mockAsyncOperationOrchestrator.Verify(m => m.ProcessAsync(It.IsAny<LearningPathCertificateGenerationAsyncProcessor>(), It.IsAny<LearningPathCertificateGenerationMessage>(), AsyncTaskActionType.LearningPathCertificateGeneration, false), Times.Once);
        }

        [Fact]
        public async Task EnsureCertificateIfApplicableAsync_RegenerationNotNeeded()
        {
            var learningPathUserCertificate = new LearningPathUserCertificate()
            {
                CertificateUrl = "dummy-certi-url.com",
                LearningPathName = "Dummy LP name",
                LearningPathCompletionStatus = (byte)LearningPathCompletionStatus.Completed,
                LearningPathUserCertificateStatus = (byte)CertificateGenerationStatus.NoActionNeeded,
                LearningPathCertificateStatus = (byte)CertificateStatus.CompletionStatus
            };

            await learningPathLearnerServiceInternal.EnsureCertificateIfApplicableAsync(dummyUser.Id, dummyUser.EmailAddress, dummyLearningPath.LearningPathID, learningPathUserCertificate, string.Empty);

            mockAsyncOperationOrchestrator.Verify(m => m.ProcessAsync(It.IsAny<LearningPathCertificateGenerationAsyncProcessor>(), It.IsAny<LearningPathCertificateGenerationMessage>(), AsyncTaskActionType.LearningPathCertificateGeneration, false), Times.Never);
        }

        [Fact]
        public async Task EnsureCertificateIfApplicableAsync_LearningPathNotCompleted()
        {
            var learningPathUserCertificate = new LearningPathUserCertificate()
            {
                CertificateUrl = "dummy-certi-url.com",
                LearningPathName = "Dummy LP name",
                LearningPathCompletionStatus = (byte)LearningPathCompletionStatus.NotCompleted,
                LearningPathUserCertificateStatus = (byte)CertificateGenerationStatus.Regenerate,
                LearningPathCertificateStatus = (byte)CertificateStatus.CompletionStatus
            };

            await learningPathLearnerServiceInternal.EnsureCertificateIfApplicableAsync(dummyUser.Id, dummyUser.EmailAddress, dummyLearningPath.LearningPathID, learningPathUserCertificate, string.Empty);

            mockAsyncOperationOrchestrator.Verify(m => m.ProcessAsync(It.IsAny<LearningPathCertificateGenerationAsyncProcessor>(), It.IsAny<LearningPathCertificateGenerationMessage>(), AsyncTaskActionType.LearningPathCertificateGeneration, false), Times.Never);
        }

        [Fact]
        public async Task EnsureCertificateIfApplicableAsync_LearningPathCertificateNotApplicable()
        {
            var learningPathUserCertificate = new LearningPathUserCertificate()
            {
                CertificateUrl = "dummy-certi-url.com",
                LearningPathName = "Dummy LP name",
                LearningPathCompletionStatus = (byte)LearningPathCompletionStatus.Completed,
                LearningPathUserCertificateStatus = (byte)CertificateGenerationStatus.Regenerate,
                LearningPathCertificateStatus = (byte)CertificateStatus.NotApplicable
            };

            await learningPathLearnerServiceInternal.EnsureCertificateIfApplicableAsync(dummyUser.Id, dummyUser.EmailAddress, dummyLearningPath.LearningPathID, learningPathUserCertificate, string.Empty);

            mockAsyncOperationOrchestrator.Verify(m => m.ProcessAsync(It.IsAny<LearningPathCertificateGenerationAsyncProcessor>(), It.IsAny<LearningPathCertificateGenerationMessage>(), AsyncTaskActionType.LearningPathCertificateGeneration, false), Times.Never);
        }
    }
}
