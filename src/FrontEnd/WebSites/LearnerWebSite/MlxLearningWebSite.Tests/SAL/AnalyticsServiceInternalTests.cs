// ***********************************************************************************
// <copyright file="AnalyticsServiceInternalTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.SAL
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using AutoMapper;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for AnalyticsServiceInternalTests class
    /// </summary>
    public class AnalyticsServiceInternalTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly AnalyticsServiceInternal analyticsServiceInternal;

        private readonly Mock<CommonHelper> mockCommonHelper;

        private readonly Mock<ConfigHelper> mockConfigHelper;

        private readonly Mock<MaskingHelper> mockMaskingHelper;

        private readonly IMapper mapper;

        public AnalyticsServiceInternalTests()
        {
            mapper = TestMockFactory.GetMapperInstance();
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockCommonHelper = new Mock<CommonHelper>();
            mockConfigHelper = new Mock<ConfigHelper>();
            mockMaskingHelper = new Mock<MaskingHelper>(mockConfigHelper.Object);
            analyticsServiceInternal = new AnalyticsServiceInternal(mockDataAccessFactory.Object, mapper, mockCommonHelper.Object, mockMaskingHelper.Object);
        }

        [Fact]
        public async Task GetLearnerCourseProgressDetails_Success_ValidData()
        {
            int userId = 2;
            int courseId = 2;
            var defaultContext = new DefaultHttpContext();
            var mockAdministratorAnalytics = new Mock<IAdministratorAnalytics>();
            var listLearnerModuleProgressDetail = new List<LearnerModulesProgressDetail>();
            var currentLoggedInUser = new MlxUser { Id = 0, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;

            mockDataAccessFactory.Setup(m => m.GetCourseAdminInstance(It.IsAny<DatabaseType>()).CanAdminCourse(It.IsAny<int>(), It.IsAny<int>()));
            mockDataAccessFactory.Setup(m => m.GetAdministratorAnalyticsInstance(It.IsAny<DatabaseType>())).Returns(mockAdministratorAnalytics.Object);
            mockAdministratorAnalytics.Setup(m => m.GetLearnerCourseProgressDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(listLearnerModuleProgressDetail);

            var result = analyticsServiceInternal.GetLearnerCourseProgressDetails(courseId, userId);
            Assert.IsType<List<LearnerModulesProgressDetail>>(result);
            mockDataAccessFactory.Verify(m => m.GetAdministratorAnalyticsInstance(It.IsAny<DatabaseType>()).GetLearnerCourseProgressDetails(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }

        [Fact]
        public async Task GetLearnerQuizProgressDetails_Success_ValidData()
        {
            int userId = 2;
            int courseId = 2;
            int quizId = 1;
            var defaultContext = new DefaultHttpContext();
            var mockCourseDAO = new Mock<ICourse>();
            var mockAdministratorAnalytics = new Mock<IAdministratorAnalytics>();
            var userQuizProgressDetails = new UserQuizProgressDetails();
            var currentLoggedInUser = new MlxUser { Id = 0, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;

            mockDataAccessFactory.Setup(m => m.GetCourseAdminInstance(It.IsAny<DatabaseType>()).CanAdminCourse(It.IsAny<int>(), It.IsAny<int>()));
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetAdministratorAnalyticsInstance(It.IsAny<DatabaseType>())).Returns(mockAdministratorAnalytics.Object);
            mockAdministratorAnalytics.Setup(m => m.GetLearnerQuizProgressDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<Microsoft.Learning.Mlx.DataAccess.Entities.Course>())).Returns(userQuizProgressDetails);
          
            var result = analyticsServiceInternal.GetLearnerQuizProgressDetails(courseId, quizId, userId);
            Assert.IsType<UserQuizProgressDetails>(result);
            mockDataAccessFactory.Verify(m => m.GetAdministratorAnalyticsInstance(It.IsAny<DatabaseType>()).GetLearnerQuizProgressDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<Microsoft.Learning.Mlx.DataAccess.Entities.Course>()), Times.Once);
        }

        [Fact]
        public async Task GetLearnerReportCardAsync_Success_ValidData()
        {
            int userId = 2;
            var defaultContext = new DefaultHttpContext();
            var mockCourseDAO = new Mock<ICourse>();
            var mockGroupDAO = new Mock<IGroup>();
            var mockUserDAO = new Mock<IUser>();
            var mockAdministratorAnalytics = new Mock<IAdministratorAnalytics>();
            var listLearnerReportCardModuleDetails = new List<LearnerReportCardModuleDetails>();
            var listCourseAndLearningPathDTO = new List<CourseAndLearningPathDTO>();
            var listCommonModel = new List<CommonModel>();

            mockDataAccessFactory.Setup(m => m.GetAdministratorAnalyticsInstance(It.IsAny<DatabaseType>())).Returns(mockAdministratorAnalytics.Object);
            mockAdministratorAnalytics.Setup(m => m.GetLearnerReportCardData(It.IsAny<int>())).Returns(listLearnerReportCardModuleDetails);

            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockCourseDAO.Setup(mock => mock.GetCoursesDataForBlockedCoursesList(It.IsAny<int>())).Returns(listCourseAndLearningPathDTO);
            mockCourseDAO.Setup(mock => mock.GetCoursesForUserAsync(It.IsAny<int>())).ReturnsAsync(listCommonModel);

            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockGroupDAO.Setup(mock => mock.GetCoursePrioritiesForUserAsync(It.IsAny<int>())).ReturnsAsync(new Dictionary<int, int>());

            mockCommonHelper.Setup(mock => mock.GetBlockedCourses(It.IsAny<List<CourseAndLearningPathDTO>>())).Returns(It.IsAny<HashSet<int>>());
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);
            mockUserDAO.Setup(m => m.Get(It.IsAny<int>())).Returns(TestConstants.TestLearner);

            LearnerReportCard reportcard = await analyticsServiceInternal.GetLearnerReportCardAsync(userId, -1);
            Assert.IsType<LearnerReportCard>(reportcard);
            Assert.Equal(TestConstants.TestLearner.EmailAddress, reportcard.EmailOfUser);
            Assert.Equal(TestConstants.TestLearner.FirstName + " " + TestConstants.TestLearner.LastName, reportcard.NameOfUser);
            mockDataAccessFactory.Verify(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>()), Times.Once);
            mockDataAccessFactory.Verify(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>()), Times.Once);
        }
    }
}
