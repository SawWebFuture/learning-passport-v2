// <copyright file="ReportsServiceInternalTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.SAL
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Http;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Implementations;

    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for LessonServiceInternalTests class.
    /// </summary>
    public class ReportsServiceInternalTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly ReportsServiceInternal reportsServiceInternal;

        private readonly Mock<AuthorizationManager> mockAccessCheck;

        private readonly Mock<IHttpContextAccessor> mockHttpContextAccessor;

        private readonly Mock<ConfigHelper> mockConfigHelper;

        private readonly Mock<MaskingHelper> mockMaskingHelper;

        public ReportsServiceInternalTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            mockAccessCheck = new Mock<AuthorizationManager>(mockDataAccessFactory.Object);
            var mockCommonHelper = new Mock<CommonHelper>();
            mockConfigHelper = new Mock<ConfigHelper>();
            mockMaskingHelper = new Mock<MaskingHelper>(mockConfigHelper.Object);

            reportsServiceInternal = new ReportsServiceInternal(
                mockDataAccessFactory.Object, 
                mockAccessCheck.Object, 
                mockCommonHelper.Object, 
                mockMaskingHelper.Object);
        }

        [Fact]
        public async Task DownloadCategoriesInOverviewAnalytics_Success_ValidData()
        {
            int userId = 2;
            var userMock = new Mock<IUser>();
            var defaultContext = new DefaultHttpContext();
            var listCategoryDetailsAnalytics = new List<CategoryDetailsAnalytics>();
            var currentLoggedInUser = new MlxUser { Id = 2, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL)).Returns(userMock.Object);
            userMock.Setup(mock => mock.Get(userId)).Returns(TestConstants.TestLearner);
            mockDataAccessFactory.Setup(mock => mock.GetAdministratorAnalyticsInstance(It.IsAny<DatabaseType>()).GetCategoriesOverviewAnalyticsList(It.IsAny<int>())).Returns(listCategoryDetailsAnalytics);

            var res = reportsServiceInternal.DownloadCategoriesInOverviewAnalytics(userId);
            Assert.Equal("text/csv", res.ContentType);
            Assert.Equal("Categories.csv", res.FileDownloadName);
            Assert.NotNull(res.FileContents);
        }

        [Fact]
        public async Task DownloadCoursesInCategoryAnalytics_Success_ValidData()
        {
            int userId = 2;
            int categoryId = 2;
            var userMock = new Mock<IUser>();
            var mockAdministratorAnalytics = new Mock<IAdministratorAnalytics>();
            var listModulesDetailsAnalytics = new List<ModulesDetailsAnalytics>();
            var defaultContext = new DefaultHttpContext();
            var currentLoggedInUser = new MlxUser { Id = 2, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL)).Returns(userMock.Object);
            mockDataAccessFactory.Setup(mock => mock.GetOfferAdminInstance(DatabaseType.MSSQL).CanAdminCategory(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(true);
            mockAccessCheck.Setup(mock => mock.CanPerformCategoryAdminOperations(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            mockDataAccessFactory.Setup(mock => mock.GetAdministratorAnalyticsInstance(It.IsAny<DatabaseType>())).Returns(mockAdministratorAnalytics.Object);
            mockAdministratorAnalytics.Setup(mock => mock.GetModuleCategoryAnalyticsList(It.IsAny<int>())).Returns(listModulesDetailsAnalytics);
            mockAdministratorAnalytics.Setup(mock => mock.GetFileName(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(It.IsAny<string>());

            var res = reportsServiceInternal.DownloadCoursesInCategoryAnalytics(categoryId, userId);
            Assert.Equal("text/csv", res.ContentType);
            Assert.Equal(" Courses.csv", res.FileDownloadName);
            Assert.NotNull(res.FileContents);
        }

        [Fact]
        public async Task DownloadLessonsInCourseAnalytics_Success_ValidData()
        {
            int userId = 2;
            int courseId = 2;
            var userMock = new Mock<IUser>();
            var mockAdministratorAnalytics = new Mock<IAdministratorAnalytics>();
            var listModulesDetailsAnalytics = new List<LessonAnalytics>();
            var defaultContext = new DefaultHttpContext();
            var currentLoggedInUser = new MlxUser { Id = 2, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL)).Returns(userMock.Object);
            mockDataAccessFactory.Setup(mock => mock.GetOfferAdminInstance(DatabaseType.MSSQL).CanAdminCategory(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(true);
            mockAccessCheck.Setup(mock => mock.CanPerformCourseAdminOperations(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            mockDataAccessFactory.Setup(mock => mock.GetAdministratorAnalyticsInstance(It.IsAny<DatabaseType>())).Returns(mockAdministratorAnalytics.Object);
            mockAdministratorAnalytics.Setup(mock => mock.GetLessonsCourseAnalyticsList(It.IsAny<int>())).Returns(listModulesDetailsAnalytics);
            mockAdministratorAnalytics.Setup(mock => mock.GetFileName(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(It.IsAny<string>());

            var res = reportsServiceInternal.DownloadLessonsInCourseAnalytics(courseId, userId);
            Assert.Equal("text/csv", res.ContentType);
            Assert.Equal(" Lessons.csv", res.FileDownloadName);
            Assert.NotNull(res.FileContents);
        }

        [Fact]
        public async Task DownloadQuizzesInCourseAnalytics_Success_ValidData()
        {
            int userId = 2;
            int courseId = 2;
            var userMock = new Mock<IUser>();
            var mockAdministratorAnalytics = new Mock<IAdministratorAnalytics>();
            var listModulesDetailsAnalytics = new List<QuizAnalytics>();
            var defaultContext = new DefaultHttpContext();
            var currentLoggedInUser = new MlxUser { Id = 2, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL)).Returns(userMock.Object);
            mockDataAccessFactory.Setup(mock => mock.GetOfferAdminInstance(DatabaseType.MSSQL).CanAdminCategory(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(true);
            mockAccessCheck.Setup(mock => mock.CanPerformCourseAdminOperations(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            mockDataAccessFactory.Setup(mock => mock.GetAdministratorAnalyticsInstance(It.IsAny<DatabaseType>())).Returns(mockAdministratorAnalytics.Object);
            mockAdministratorAnalytics.Setup(mock => mock.GetQuizCourseAnalyticsList(It.IsAny<int>())).Returns(listModulesDetailsAnalytics);
            mockAdministratorAnalytics.Setup(mock => mock.GetFileName(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(It.IsAny<string>());

            var res = reportsServiceInternal.DownloadQuizzesInCourseAnalytics(courseId, userId);
            Assert.Equal("text/csv", res.ContentType);
            Assert.Equal(" Quizzes.csv", res.FileDownloadName);
            Assert.NotNull(res.FileContents);
        }

        [Fact]
        public async Task DownloadLearnersInCourseAnalytics_Success_ValidData()
        {
            int userId = 2;
            int courseId = 2;
            var userMock = new Mock<IUser>();
            var courseMock = new Mock<ICourse>();
            var mockCourseDTO = new Mock<CourseDTO>();
            var mockAdministratorAnalytics = new Mock<IAdministratorAnalytics>();
            var listModulesDetailsAnalytics = new List<spGetCourseUsersProgressForAdmin_Result>();
            var defaultContext = new DefaultHttpContext();
            var currentLoggedInUser = new MlxUser { Id = 2, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL)).Returns(userMock.Object);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(null)).Returns(courseMock.Object);
            courseMock.Setup(mock => mock.Get(It.IsAny<int>())).Returns(mockCourseDTO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetCourseUserInstance(null, DatabaseType.MSSQL).GetUsersCountInCourse(It.IsAny<int>())).Returns(It.IsAny<int>());
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL).GetUsersCount()).Returns(It.IsAny<int>());
            mockDataAccessFactory.Setup(mock => mock.GetAdministratorAnalyticsInstance(It.IsAny<DatabaseType>())).Returns(mockAdministratorAnalytics.Object);
            mockAdministratorAnalytics.Setup(mock => mock.GetLearnersCourseAnalyticsList(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(listModulesDetailsAnalytics);
            mockAccessCheck.Setup(mock => mock.CanPerformCourseAdminOperations(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            mockAdministratorAnalytics.Setup(mock => mock.GetFileName(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(It.IsAny<string>());

            var res = reportsServiceInternal.DownloadLearnersInCourseAnalytics(courseId, userId);
            Assert.Equal("text/csv", res.ContentType);
            Assert.Equal(" Learners.csv", res.FileDownloadName);
            Assert.NotNull(res.FileContents);
        }

        [Fact]
        public async Task DownloadUserInfoForAdminAsync_Success_ValidData()
        {
            int groupId = 2;
            int courseId = 2;
            int skip = 0;
            int UserAnalyticsDownloadPageSize = 50000;
            var userMock = new Mock<IUser>();
            var courseMock = new Mock<ICourse>();
            var groupMock = new Mock<IGroup>();
            var mockCourseDTO = new Mock<CourseDTO>();
            var mockAdministratorAnalytics = new Mock<IAdministratorAnalytics>();
            var mockGroupCourseUserAnalytics = new GroupCourseUserAnalytics();
            var listUserInfo = new List<UserInfo>();
            var defaultContext = new DefaultHttpContext();
            var currentLoggedInUser = new MlxUser { Id = 2, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;
            HashSet<string> userRoles = new HashSet<string>();
            userRoles.Add("SuperAdmin");
            userRoles.Add("CourseAdmin");
            userRoles.Add("Learner");
            mockGroupCourseUserAnalytics.UserList = listUserInfo;

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL)).Returns(userMock.Object);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(null)).Returns(courseMock.Object);
            courseMock.Setup(mock => mock.Get(It.IsAny<int>())).Returns(mockCourseDTO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetOrganizationConfigNewInstance(null).GetCustomProfileFieldsAsync(It.IsAny<int>())).Returns(Task.FromResult(new List<ProfileField>()));
            mockDataAccessFactory.Setup(mock => mock.GetOrgAdminInstance(DatabaseType.MSSQL).IsUserOrganizationAdmin(It.IsAny<string>())).Returns(true);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL).GetUsersReport(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), null)).Returns(listUserInfo);
            mockAccessCheck.Setup(mock => mock.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);

            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(null, DatabaseType.MSSQL)).Returns(groupMock.Object);
            groupMock.Setup(mock => mock.GetTotalUsersInGroup(It.IsAny<int>())).Returns(It.IsAny<int>());
            groupMock.Setup(mock => mock.GetGroupLearnerPerformanceGrid(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), null)).Returns(listUserInfo);
            groupMock.Setup(mock => mock.GetGroupLearnerPerformanceGridInCourse(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), null)).Returns(mockGroupCourseUserAnalytics);
            mockAdministratorAnalytics.Setup(mock => mock.GetFileName(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(It.IsAny<string>());

            var res = await reportsServiceInternal.DownloadUserInfoForAdminAsync(courseId, groupId, currentLoggedInUser.EmailAddress, currentLoggedInUser.RoleBitmask, skip, UserAnalyticsDownloadPageSize);
            Assert.NotNull(res);
        }

        [Fact]
        public async Task ProcessUserListForMaximumPerformanceInChildCoursess_Success_ValidData()
        {
            var userMock = new Mock<IUser>();
            var courseMock = new Mock<ICourse>();
            var mockCourseDTO = new Mock<CourseDTO>();
            var defaultContext = new DefaultHttpContext();
            var currentLoggedInUser = new MlxUser { Id = 2, EmailAddress = "+91 1012640639" };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;

            var CourseUsersProgressForAdmin = new spGetCourseUsersProgressForAdmin_Result();
            CourseUsersProgressForAdmin.CourseID = 2;
            CourseUsersProgressForAdmin.UserID = 2;
            CourseUsersProgressForAdmin.FirstName = "TestName";
            CourseUsersProgressForAdmin.LastName = "LastName";
            CourseUsersProgressForAdmin.ParentCourseId = 1;
            var spGetCourseUsersProgressForAdmin_List = new List<spGetCourseUsersProgressForAdmin_Result>();

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL)).Returns(userMock.Object);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(null)).Returns(courseMock.Object);
            courseMock.Setup(mock => mock.Get(It.IsAny<int>())).Returns(mockCourseDTO.Object);

            var res = reportsServiceInternal.ProcessUserListForMaximumPerformanceInChildCourses(spGetCourseUsersProgressForAdmin_List);
            Assert.IsType<List<spGetCourseUsersProgressForAdmin_Result>>(res);
        }
    }
}
