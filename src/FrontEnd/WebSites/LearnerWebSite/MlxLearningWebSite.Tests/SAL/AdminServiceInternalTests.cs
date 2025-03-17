// ***********************************************************************************
// <copyright file="AdminServiceInternalTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.SAL
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for AdminServiceInternalTests class.
    /// </summary>
    public class AdminServiceInternalTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly AdminServiceInternal adminServiceInternal;

        private readonly Mock<ConfigHelper> mockConfigHelper;

        private readonly Mock<MaskingHelper> mockMaskingHelper;

        private readonly Mock<AuthorizationManager> mockAccessCheck;

        public AdminServiceInternalTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockConfigHelper = new Mock<ConfigHelper>();
            mockMaskingHelper = new Mock<MaskingHelper>(mockConfigHelper.Object);
            mockAccessCheck = new Mock<AuthorizationManager>(mockDataAccessFactory.Object);

            var mockCacheBlobSas = new Mock<ICBlobSAS>();
            var mockCloudStorageHelper = Tests.TestMockFactory.GetMockCloudStorageHelper();
            var mockSecureAccessHelper = new Mock<SecureAccessHelper>(mockCloudStorageHelper.Object, mockCacheBlobSas.Object);

            adminServiceInternal = new AdminServiceInternal(mockDataAccessFactory.Object, mockSecureAccessHelper.Object, mockConfigHelper.Object, mockMaskingHelper.Object, mockAccessCheck.Object);
        }

        [Fact]
        public async Task GetCategoriesAndCoursesForAdmin_Success_HappyFlowAsync()
        {
            HomeModelLocalized homeModelLocalized = TestConstants.PrepareHomeModelLocalized();

            var defaultContext = new DefaultHttpContext();
            MlxUser mlxUser = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1 };
            defaultContext.Items["ContextCurrentUser"] = mlxUser;
            Mock<IOrganizationConfig> mockIOrganizationConfig = new Mock<IOrganizationConfig>();
            Mock<IOfferAdmin> mockIOfferAdmin = new Mock<IOfferAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetOrganizationConfigInstance(It.IsAny<int?>())).Returns(mockIOrganizationConfig.Object);
            mockIOrganizationConfig.Setup(mock => mock.IsRestrictGroupCourseFlagEnabled()).Returns(RestrictedGroupType.Disabled);
            mockDataAccessFactory.Setup(mock => mock.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockIOfferAdmin.Object);
            mockIOfferAdmin.Setup(mock => mock.GetL2sAndL3sForAdmin(false)).Returns(homeModelLocalized);

            var result = await adminServiceInternal.GetCategoriesAndCoursesForAdminAsync(mlxUser, false);

            // Assert
            Assert.IsType<HomeModel>(result);
        }

        [Fact]
        public async Task GetCategoriesAndCoursesForAdmin_AsAdministrator_SuccessAsync()
        {
            HomeModelLocalized homeModelLocalized = TestConstants.PrepareHomeModelLocalized();

            var defaultContext = new DefaultHttpContext();
            MlxUser mlxUser = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = Roles.GetBitmaskForRoles(Roles.Administrator) };
            defaultContext.Items[TestConstants.ContextCurrentUser] = mlxUser;

            OfferAdmins offerAdmins = new OfferAdmins { OfferId = 1 };
            List<OfferAdmins> offerAdminsList = new List<OfferAdmins>();
            offerAdminsList.Add(offerAdmins);

            Mock<IOfferAdmin> mockIOfferAdmin = new Mock<IOfferAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockIOfferAdmin.Object);
            mockIOfferAdmin.Setup(mock => mock.GetL2sAndL3sForAdmin(It.IsAny<bool>())).Returns(homeModelLocalized);
            mockIOfferAdmin.Setup(mock => mock.GetOfferForAdminEmail(It.IsAny<string>())).Returns(offerAdminsList);

            var result = await adminServiceInternal.GetCategoriesAndCoursesForAdminAsync(mlxUser, true);

            // Assert
            Assert.IsType<HomeModel>(result);
            mockIOfferAdmin.Verify(m => m.GetOfferForAdminEmail(It.IsAny<string>()), Times.Once);
            Assert.Single(result.Offers);
            Assert.Equal(1, result.Offers[0].Id);
            Assert.Single(result.CourseItems);
            Assert.Equal(1, result.CourseItems[0].Id);
        }

        [Fact]
        public async Task GetCategoriesAndCoursesForAdmin_AsInstructor_SuccessAsync()
        {
            HomeModelLocalized homeModel = TestConstants.PrepareHomeModelLocalized();

            var defaultContext = new DefaultHttpContext();
            MlxUser mlxUser = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = Roles.GetBitmaskForRoles(Roles.Instructor) };
            defaultContext.Items[TestConstants.ContextCurrentUser] = mlxUser;

            spGetCoursesForInstructor_Result spGetCoursesForInstructor_Result = new spGetCoursesForInstructor_Result();
            spGetCoursesForInstructor_Result.CourseID = 1;
            List<spGetCoursesForInstructor_Result> spGetCoursesForInstructor_Results = new List<spGetCoursesForInstructor_Result>();
            spGetCoursesForInstructor_Results.Add(spGetCoursesForInstructor_Result);

            Mock<ICourse> mockICourse = new Mock<ICourse>();
            Mock<IOfferAdmin> mockIOfferAdmin = new Mock<IOfferAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(null)).Returns(mockICourse.Object);
            mockDataAccessFactory.Setup(mock => mock.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockIOfferAdmin.Object);
            mockIOfferAdmin.Setup(mock => mock.GetL2sAndL3sForAdmin(It.IsAny<bool>())).Returns(homeModel);
            mockICourse.Setup(mock => mock.GetCourseForInstructorAsync(It.IsAny<string>())).ReturnsAsync(spGetCoursesForInstructor_Results);

            var result = await adminServiceInternal.GetCategoriesAndCoursesForAdminAsync(mlxUser, true);

            // Assert
            Assert.IsType<HomeModel>(result);
            mockICourse.Verify(m => m.GetCourseForInstructorAsync(It.IsAny<string>()), Times.Once);
            Assert.Single(result.Offers);
            Assert.Equal(1, result.Offers[0].Id);
            Assert.Single(result.CourseItems);
            Assert.Equal(1, result.CourseItems[0].Id);
        }

        [Fact]
        public async Task GetCategoriesAndCoursesForAdmin_WhenGlobalContentEnabled_SuccessAsync()
        {
            HomeModelLocalized homeModelLocalized = TestConstants.PrepareHomeModelLocalized();

            var defaultContext = new DefaultHttpContext();
            MlxUser mlxUser = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = Roles.GetBitmaskForRoles(Roles.Administrator) };
            defaultContext.Items[TestConstants.ContextCurrentUser] = mlxUser;

            OfferAdmins offerAdmins = new OfferAdmins { OfferId = 2 };
            List<OfferAdmins> offerAdminsList = new List<OfferAdmins>();
            offerAdminsList.Add(offerAdmins);

            spGetCoursesForDefaultOrg_Result spGetCoursesForDefaultOrg_Result = new spGetCoursesForDefaultOrg_Result();
            spGetCoursesForDefaultOrg_Result.CourseID = 1;
            List<spGetCoursesForDefaultOrg_Result> spGetCoursesForDefaultOrg_Results = new List<spGetCoursesForDefaultOrg_Result>();
            spGetCoursesForDefaultOrg_Results.Add(spGetCoursesForDefaultOrg_Result);

            Mock<ICourse> mockICourse = new Mock<ICourse>();
            Mock<IOfferAdmin> mockIOfferAdmin = new Mock<IOfferAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(null)).Returns(mockICourse.Object);
            mockDataAccessFactory.Setup(mock => mock.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockIOfferAdmin.Object);
            mockIOfferAdmin.Setup(mock => mock.GetL2sAndL3sForAdmin(It.IsAny<bool>())).Returns(homeModelLocalized);
            mockICourse.Setup(mock => mock.GetCourseForDefaultOrgAsync(It.IsAny<string>())).ReturnsAsync(spGetCoursesForDefaultOrg_Results);
            mockConfigHelper.Setup(mock => mock.GetMultiOrgDeployment()).Returns(true);
            mockConfigHelper.Setup(mock => mock.GetGlobalContent()).Returns(true);
            mockIOfferAdmin.Setup(mock => mock.GetOfferForAdminEmail(It.IsAny<string>())).Returns(offerAdminsList);

            var result = await adminServiceInternal.GetCategoriesAndCoursesForAdminAsync(mlxUser, true);

            // Assert
            Assert.IsType<HomeModel>(result);
            mockICourse.Verify(m => m.GetCourseForDefaultOrgAsync(It.IsAny<string>()), Times.Once);
            mockIOfferAdmin.Verify(m => m.GetOfferForAdminEmail(It.IsAny<string>()), Times.Once);
            Assert.Equal(2, result.Offers.Count);
            Assert.Equal(2, result.Offers[0].Id);
            Assert.Equal(1, result.Offers[1].Id);
            Assert.Equal(2, result.CourseItems.Count);
            Assert.Equal(2, result.CourseItems[0].Id);
            Assert.Equal(1, result.CourseItems[1].Id);
        }

        [Fact]
        public async Task GetSuperAdmins_Success_HappyFlow()
        {
            int userId = 1;
            var userMock = new Mock<IUser>();
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL)).Returns(userMock.Object);
            userMock.Setup(mock => mock.Get(userId)).Returns(TestConstants.TestLearner);
            var result = adminServiceInternal.GetSuperAdmins();
            Assert.IsType<SuperAdminsModel>(result);
        }

        [Fact]
        public async Task GetAllUsers_Success_HappyFlow()
        {
            var currentLoggedInUser = new MlxUser { Id = 1, EmailAddress = "+91 1012640639" };
            int userId = 1;
            var userMock = new Mock<IUser>();
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL)).Returns(userMock.Object);
            userMock.Setup(mock => mock.Get(userId)).Returns(TestConstants.TestLearner);
            var result = adminServiceInternal.GetAll(0, 1);
            Assert.IsType<AllUsersModel>(result);
        }

        [Fact]
        public async Task GetLearnerAnalyticsForCourse_Success_HappyFlow()
        {
            int categoryId = 1;
            int userId = 10;
            var courseId = 11;
            var courseMetadata = GetCourseMetadata();

            var mockCourse = new Mock<ICourse>();
            var userMock = new Mock<IUser>();
            var mockLearnerAnalyticsDTOList = new Mock<List<LearnerAnalyticsDTO>>();

            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL)).Returns(userMock.Object);
            userMock.Setup(mock => mock.Get(userId)).Returns(TestConstants.TestLearner);
            mockCourse.Setup(mock => mock.AddCourse(categoryId, userId, courseMetadata)).Returns(courseId);
            mockDataAccessFactory.Setup(k => k.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourse.Object);

            mockDataAccessFactory.Setup(mock => mock.GetAdministratorAnalyticsInstance(It.IsAny<DatabaseType>()).GetLearnersInCourseAnalytics(courseId, It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(mockLearnerAnalyticsDTOList.Object);

            adminServiceInternal.GetLearnerAnalyticsForCourse(courseId, "Test Search term");
            mockDataAccessFactory.Verify(mock => mock.GetAdministratorAnalyticsInstance(It.IsAny<DatabaseType>()).GetLearnersInCourseAnalytics(courseId, It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Once);
        }


        [Fact]
        public async Task AddSuperAdmins_Success_ValidData()
        {
            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1 };
            var contactsDataHolder = new Microsoft.Learning.Mlx.SAL.Models.DataHolder.ContactsDataHolder();
            List<string> contactlist = new List<string>();
            contactlist.Add("917777777777");
            contactsDataHolder.Contacts = contactlist;

            var mockUserDAO = new Mock<IUser>();
            var mockOrgDAO = new Mock<IOrganization>();

            mockDataAccessFactory.Setup(m => m.GetOrganizationInstance()).Returns(mockOrgDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);
            await adminServiceInternal.AddGlobalAdminsAsync(contactsDataHolder, -1);

            // assertions
            mockUserDAO.Verify(m => m.AddSuperAdminAsync(It.IsAny<string>(), It.IsAny<int>()), Times.Once);
        }

        [Fact]
        public async Task DeleteSuperAdmins_Success_ValidData()
        {
            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1 };
            var contactsDataHolder = new Microsoft.Learning.Mlx.SAL.Models.DataHolder.ContactsDataHolder();
            List<string> contactlist = new List<string>();
            contactlist.Add("917777777777");
            contactsDataHolder.Contacts = contactlist;

            var mockUserDAO = new Mock<IUser>();
            var mockOrgDAO = new Mock<IOrganization>();

            mockDataAccessFactory.Setup(m => m.GetOrganizationInstance()).Returns(mockOrgDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);

            await adminServiceInternal.DeleteGlobalAdminsAsync(contactsDataHolder, -1);

            // assertions
            mockUserDAO.Verify(m => m.DeleteSuperAdminAsync(It.IsAny<string>(), It.IsAny<int>()), Times.Once);
        }

        private CourseMetadata GetCourseMetadata()
        {
            return new CourseMetadata
            {
                ContentLanguage = "en-US",
                ParentCourseId = 0,
                CourseName = "Course Name",
                CourseDesc = "Course Desc",
                CourseRegistrationFlow = CourseRegistrationFlow.AdminManaged,
                CertificateStatus = CertificateStatus.NotApplicable,
                OrganizationId = TestConstants.DefaultOrganizationId,
            };
        }
    }
}
