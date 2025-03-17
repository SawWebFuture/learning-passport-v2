// ***********************************************************************************
// <copyright file="UserControllerTests.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.FrontEnd.API;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.Models;
    using Moq;
    using Xunit;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using System;
    using Microsoft.Learning.Mlx.FrontEnd.Models.Users.V1;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.StAL;

    /// <summary>
    /// Unit tests for <see cref="UserController"/> class.
    /// </summary>
    public class UserControllerTests
    {
        /// <summary>
        /// Instance of UserController.
        /// </summary>
        private readonly UserController userController;

        /// <summary>
        /// Mock instance of UserServiceInternal.
        /// </summary>
        private readonly Mock<IUserServiceInternal> mockUserService;

        private readonly Mock<AuthorizationManager> mockAuthorizationManager;

        private readonly Mock<ResourceValidator> mockResourceValidator;

        private readonly Mock<UserContactMigrationCsvMapper> mockUsercontactMigrationCsvMapper;

        private readonly Mock<CloudStorageHelper> mockCloudStorageHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserControllerTests"/> class.
        /// Sets up required mocks and controller classes.
        /// </summary>
        public UserControllerTests()
        {
            mockUserService = new Mock<IUserServiceInternal>();
            var mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockAuthorizationManager = new Mock<AuthorizationManager>(mockDataAccessFactory.Object);
            mockResourceValidator = new Mock<ResourceValidator>(new Mock<ILogger<ResourceValidator>>().Object, mockDataAccessFactory.Object);
            mockUsercontactMigrationCsvMapper = new Mock<UserContactMigrationCsvMapper>();
            userController = new UserController(new Mock<ILogger<UserController>>().Object, mockUserService.Object, null, null, mockAuthorizationManager.Object, mockResourceValidator.Object, mockUsercontactMigrationCsvMapper.Object)
            {
                ControllerContext = new ControllerContext(),
            };
            userController.ControllerContext.HttpContext = new DefaultHttpContext();
        }

        #region UpdateUserContact

        /// <summary>
        /// Validates the response of UpdateUserContact API in case of success.
        /// </summary>
        [Fact]
        public async Task UpdateUserContact_ReturnsNoContent_GivenValidRequest()
        {
            var userContacts = new UserContactDataHolder()
            {
                CurrentContact = TestConstants.TestEmail1,
                NewContact = TestConstants.TestEmail2
            };

            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestEmail1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestEmail2)).ReturnsAsync(false);
            mockUserService.Setup(repo => repo.UpdateUserContact(It.IsAny<UserContactDataHolder>()));

            var result = await userController.UpdateUserContactAsync(userContacts);

            // Assert
            Assert.IsType<NoContentResult>(result);
            mockUserService.Verify(c => c.UpdateUserContact(userContacts), Times.Once);
        }

        /// <summary>
        /// Validates the error response of UpdateUserContact API in case current user contact is empty.
        /// </summary>
        [Fact]
        public async Task UpdateUserContact_ReturnsErrorResponse_IfCurrentContactEmpty()
        {
            var userContacts = new UserContactDataHolder()
            {
                CurrentContact = " ",
                NewContact = TestConstants.TestEmail2
            };

            mockUserService.Setup(repo => repo.UpdateUserContact(It.IsAny<UserContactDataHolder>()));
            var ex = await Assert.ThrowsAsync<HttpException>(() => userController.UpdateUserContactAsync(userContacts));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal("The CurrentContact attribute provided in request body is invalid or unprocessable.", ex.Message);
        }

        /// <summary>
        /// Validates the error response of UpdateUserContact API in case new user contact is empty.
        /// </summary>
        [Fact]
        public async Task UpdateUserContact_ReturnsErrorResponse_IfNewContactEmpty()
        {
            var userContacts = new UserContactDataHolder()
            {
                CurrentContact = TestConstants.TestEmail1,
                NewContact = " "
            };

            mockUserService.Setup(repo => repo.UpdateUserContact(It.IsAny<UserContactDataHolder>()));
            var ex = await Assert.ThrowsAsync<HttpException>(() => userController.UpdateUserContactAsync(userContacts));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal("The NewContact attribute provided in request body is invalid or unprocessable.", ex.Message);
        }

        [Fact]
        public async Task UpdateUserContact_ReturnsErrorResponse_IfCurrentContactDoesntExists()
        {
            var userContacts = new UserContactDataHolder()
            {
                CurrentContact = TestConstants.TestEmail1,
                NewContact = TestConstants.TestEmail2
            };

            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestEmail1)).ReturnsAsync(false);
            mockUserService.Setup(repo => repo.UpdateUserContact(It.IsAny<UserContactDataHolder>()));
            var ex = await Assert.ThrowsAsync<HttpException>(() => userController.UpdateUserContactAsync(userContacts));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter CurrentContact having value " + TestConstants.TestEmail1, ex.Message);
        }

        [Fact]
        public async Task UpdateUserContact_ReturnsErrorResponse_IfNewContactAlreadyExists()
        {
            var userContacts = new UserContactDataHolder()
            {
                CurrentContact = TestConstants.TestEmail1,
                NewContact = TestConstants.TestEmail2
            };

            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestEmail1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestEmail2)).ReturnsAsync(true);
            mockUserService.Setup(repo => repo.UpdateUserContact(It.IsAny<UserContactDataHolder>()));
            var ex = await Assert.ThrowsAsync<HttpException>(() => userController.UpdateUserContactAsync(userContacts));

            Assert.Equal(HttpStatusCode.Conflict, ex.HttpStatus);
            Assert.Equal(ErrorResource.ErrorUserContactPreexists, ex.Message);
        }

        [Fact]
        public async Task GetUserGroups_Sucess()
        {
            int userId = 1;
            var expected = new List<GroupInfo> { new GroupInfo { GroupId = 1, GroupName = "G" } };
            mockResourceValidator.Setup(m => m.DoesExistUser(userId)).Returns(true);
            mockUserService.Setup(repo => repo.GetUserGroupsAsync(It.IsAny<int>())).ReturnsAsync(expected);
            var actual = await userController.GetUserGroupsAsync(userId);

            ObjectResult res = (ObjectResult)actual;
            Assert.True(res.StatusCode.Equals(200));
            Assert.IsType<List<GroupInfo>>(res.Value);
        }

        [Fact]
        public async Task GetUserGroups_Failure_UserNotFound()
        {
            int userId = 1;
            var expected = new List<GroupInfo> { new GroupInfo { GroupId = 1, GroupName = "G" } };
            mockResourceValidator.Setup(m => m.DoesExistUser(userId)).Returns(false);
            mockUserService.Setup(repo => repo.GetUserGroupsAsync(It.IsAny<int>())).ReturnsAsync(expected);
            var ex = await Assert.ThrowsAsync<HttpException>(() => userController.GetUserGroupsAsync(userId));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter userId having value 1", ex.Message);
        }

        [Fact]
        public async Task GetUserLearningPaths_Success()
        {
            int userId = 1;
            var expected = new List<LearningPathMetadataResponseEntity> { new LearningPathMetadataResponseEntity { Id = 1, Name = "L" } };
            mockUserService.Setup(repo => repo.GetUserLearningPathsAsync(It.IsAny<int>())).ReturnsAsync(expected);
            mockResourceValidator.Setup(m => m.DoesExistUser(userId)).Returns(true);
            var actual = await userController.GetUserLearningPathsAsync(userId);

            ObjectResult res = (ObjectResult)actual;
            Assert.True(res.StatusCode.Equals(200));
            Assert.IsType<List<LearningPathMetadataResponseEntity>>(res.Value);
        }

        [Fact]
        public async Task GetUserLearningPaths_Failure_UserNotFound()
        {
            int userId = 1;
            var expected = new List<LearningPathMetadataResponseEntity> { new LearningPathMetadataResponseEntity { Id = 1, Name = "L" } };
            mockUserService.Setup(repo => repo.GetUserLearningPathsAsync(It.IsAny<int>())).ReturnsAsync(expected);
            mockResourceValidator.Setup(m => m.DoesExistUser(userId)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => userController.GetUserLearningPathsAsync(userId));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter userId having value 1", ex.Message);
        }

        [Fact]
        public async Task GetAsync_ReturnsErrorResponse_IfSearchTermLengthIsLess()
        {
            userController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            var ex = await Assert.ThrowsAsync<HttpException>(() => userController.GetAsync(1, "ab"));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal(ErrorResource.ErrorInvalidUserSearch, ex.Message);
        }

        [Fact]
        public async Task GetAsync_ReturnsErrorResponse_IfNonSuperAdminCallsWithoutOrgId()
        {
            userController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            var ex = await Assert.ThrowsAsync<HttpException>(() => userController.GetAsync(null, "abc"));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(ErrorResource.ErrorPermissionDeniedForOperation, ex.Message);
        }

        [Fact]
        public async Task GetAsync_ReturnsSuccessResponse_IfSuperAdminCallsWithoutOrgId()
        {
            List<MlxUser> usersModel = new List<MlxUser>() { TestConstants.SuperAdmin };
            userController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockUserService.Setup(m => m.SearchUsers("abc", TestConstants.SuperAdmin)).Returns(usersModel);
                        
            var result = (ObjectResult)(await userController.GetAsync(null, "abc"));

            Assert.True(result.StatusCode.Equals(200));
            Assert.Equal(usersModel, result.Value);
        }

        [Fact]
        public async Task GetAsync_ReturnsErrorResponse_IfOrgIdDoesntExist()
        {
            userController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistOrganization(1)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => userController.GetAsync(1, "abc"));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter orgId having value 1", ex.Message);
        }

        [Fact]
        public async Task GetAsync_ReturnsErrorResponse_IfOrgIdIsFrbidden()
        {
            userController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistOrganization(1)).Returns(true);
            mockAuthorizationManager.Setup(m => m.CanPerformOrganizationAdminOperationsAsync(1, TestConstants.SuperAdmin.EmailAddress, new HashSet<string>())).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => userController.GetAsync(1, "abc"));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on orgId having value 1", ex.Message);
        }

        [Fact]
        public async Task GetAsync_ReturnsSuccessResponse_IfOrgIdIsValid()
        {
            List<MlxUser> usersModel = new List<MlxUser>() { TestConstants.SuperAdmin };
            userController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistOrganization(1)).Returns(true);
            mockAuthorizationManager.Setup(m => m.CanPerformOrganizationAdminOperationsAsync(1, TestConstants.SuperAdmin.EmailAddress, new HashSet<string>())).ReturnsAsync(true);
            mockUserService.Setup(m => m.SearchUsersInAnOrganization(1, "abc")).Returns(usersModel);
            var result = (ObjectResult)(await userController.GetAsync(1, "abc"));

            Assert.True(result.StatusCode.Equals(200));
            Assert.Equal(usersModel, result.Value);
        }

        [Fact]
        public async Task GetUserByContactAsync_ReturnsErrorResponse_IfUserDoesntExist()
        {
            userController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestEmail1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => userController.GetUserByContactAsync(TestConstants.TestEmail1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter contact having value " + TestConstants.TestEmail1, ex.Message);
        }

        [Fact]
        public async Task GetUserByContactAsync_ReturnsSuccessResponse_IfUserExist()
        {
            userController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestEmail1)).ReturnsAsync(true);
            mockUserService.Setup(m => m.GetUserByContactAsync(TestConstants.TestEmail1)).ReturnsAsync(TestConstants.SuperAdmin);
            var result = (ObjectResult)(await userController.GetUserByContactAsync(TestConstants.TestEmail1));

            Assert.True(result.StatusCode.Equals(200));
            Assert.Equal(TestConstants.SuperAdmin, result.Value);
        }

        [Fact]
        public async Task GetUsersMigrationStatusAsync_ReturnsSuccess_UserExists()
        {
            ContactMigrationMapping contactMigrationMapping = new ContactMigrationMapping() { MigrationStatus = 1, OldContact = TestConstants.TestPhoneContact, NewContact = TestConstants.TestEmail1};
            userController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.TestLearner;
            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestEmail1)).ReturnsAsync(true);
            mockUserService.Setup(m => m.GetUsersMigrationStatusAsync(TestConstants.TestEmail1)).ReturnsAsync(contactMigrationMapping);
            var result = (ObjectResult)(await userController.GetUsersMigrationStatusAsync(TestConstants.TestEmail1));

            Assert.True(result.StatusCode.Equals(200));
        }

        [Fact]
        public async Task GetUsersMigrationStatusAsync_ReturnsError_UserDoesntExist()
        {
            userController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.TestLearner;
            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestEmail2)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => userController.GetUsersMigrationStatusAsync(TestConstants.TestEmail1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter contact having value " + TestConstants.TestEmail1, ex.Message);
        }

        [Fact]
        public async Task MigrateUsersContactAsync_ReturnsSuccess_GivenValidRequest()
        {
            ContactMigrationMapping contactMigrationMapping = new ContactMigrationMapping() { MigrationStatus = 1, OldContact = TestConstants.TestLearner.EmailAddress, NewContact = TestConstants.TestEmail1 };
            ContactMigrationMapping userContacts = new ContactMigrationMapping() { OldContact = TestConstants.TestLearner.EmailAddress, NewContact = TestConstants.TestEmail1 };
            userController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.TestLearner;
            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestLearner.EmailAddress)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestEmail2)).ReturnsAsync(false);
            var result = (ObjectResult)await userController.MigrateUsersContactAsync(userContacts);

            Assert.True(result.StatusCode.Equals(200));
        }

        [Fact]
        public async Task MigrateUsersContactAsync_ReturnsErrorResponse_WhenOldContactNotFound()
        {
            ContactMigrationMapping contactMigrationMapping = new ContactMigrationMapping() { MigrationStatus = 1, OldContact = TestConstants.TestLearner.EmailAddress, NewContact = TestConstants.TestEmail1 };
            ContactMigrationMapping userContacts = new ContactMigrationMapping() { OldContact = TestConstants.TestPhoneContact, NewContact = TestConstants.TestEmail1 };
            userController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.TestLearner;
            mockUserService.Setup(repo => repo.MigrateUsersContactAsync(It.IsAny<ContactMigrationMapping>(), TestConstants.TestLearner.UserID));
            var ex = await Assert.ThrowsAsync<HttpException>(() => userController.MigrateUsersContactAsync(contactMigrationMapping));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter OldContact having value +91 1012640639", ex.Message);
        }

        [Fact]
        public async Task UpdateUserOrganizationAsync_ReturnsError_IfUserDoesntExist()
        {
            UserOrganizationDataHolder organizationData = new UserOrganizationDataHolder() { UserContact = TestConstants.TestEmail1, OrganizationName = TestConstants.TestOrganization.Name };
            userController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestEmail1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => userController.UpdateUserOrganizationAsync(organizationData));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter UserContact having value " + TestConstants.TestEmail1, ex.Message);
        }

        [Fact]
        public async Task UpdateUserOrganizationAsync_ReturnsError_IfOrganizationDoesntExist()
        {
            UserOrganizationDataHolder organizationData = new UserOrganizationDataHolder() { UserContact = TestConstants.TestEmail1, OrganizationName = TestConstants.TestOrganization.Name };
            userController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestEmail1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistOrganization(TestConstants.TestOrganization.Name)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => userController.UpdateUserOrganizationAsync(organizationData));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter OrganizationName having value " + TestConstants.TestOrganization.Name, ex.Message);
        }

        [Fact]
        public async Task UpdateUserOrganizationAsync_ReturnsSuccess_GivenValidRequest()
        {
            UserOrganizationDataHolder organizationData = new UserOrganizationDataHolder() { UserContact = TestConstants.TestEmail1, OrganizationName = TestConstants.TestOrganization.Name };
            userController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistUserAsync(TestConstants.TestEmail1)).ReturnsAsync(true);
            mockResourceValidator.Setup(m => m.DoesExistOrganization(TestConstants.TestOrganization.Name)).Returns(true);
            var result = (StatusCodeResult)await userController.UpdateUserOrganizationAsync(organizationData);

            Assert.Equal((int)HttpStatusCode.NoContent, result.StatusCode);
            mockUserService.Verify(c => c.UpdateUserOrganizationAsync(TestConstants.TestEmail1, TestConstants.TestOrganization.Name, TestConstants.SuperAdmin.Id), Times.Once);
        }

        [Fact]
        public async Task AddOrUpdateUsersAsync_ReturnsErrorMessage_IfContentTypeHeaderIsEmpty()
        {
            userController.ControllerContext.HttpContext.Request.ContentType = string.Empty;
            UserController.UsersCsvFile usersCsvFile = null; 
            var ex = await Assert.ThrowsAsync<HttpException>(() => userController.AddOrUpdateUsersAsync(usersCsvFile, 1, string.Empty));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal(ErrorResource.ErrorContentHeaderRequired, ex.Message);
        }

        [Fact]
        public async Task AddOrUpdateUsersAsync_ReturnsErrorMessage_IfOrgIdIsInvalid()
        {
            userController.ControllerContext.HttpContext.Request.ContentType = "application/json";
            mockResourceValidator.Setup(m => m.DoesExistOrganization(1)).Returns(false);
            UserController.UsersCsvFile usersCsvFile = null;
            var ex = await Assert.ThrowsAsync<HttpException>(() => userController.AddOrUpdateUsersAsync(usersCsvFile, 1, string.Empty));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter orgId having value 1", ex.Message);
        }

        [Fact]
        public async Task AddOrUpdateUsersAsync_ReturnsErrorMessage_IfOrgNameIsInvalid()
        {
            userController.ControllerContext.HttpContext.Request.ContentType = "application/json";
            mockResourceValidator.Setup(m => m.DoesExistOrganization("abc")).Returns(false);
            UserController.UsersCsvFile usersCsvFile = null;
            var ex = await Assert.ThrowsAsync<HttpException>(() => userController.AddOrUpdateUsersAsync(usersCsvFile, null, "abc"));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter orgName having value abc", ex.Message);
        }

        [Fact]
        public async Task AddOrUpdateUsersAsync_ReturnsErrorMessage_IfOrgIdIsForbidden()
        {
            userController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            userController.ControllerContext.HttpContext.Request.ContentType = "application/json";
            UserController.UsersCsvFile usersCsvFile = null;
            mockResourceValidator.Setup(m => m.DoesExistOrganization(1)).Returns(true);
            mockAuthorizationManager.Setup(m => m.CanPerformOrganizationAdminOperationsAsync(1, TestConstants.SuperAdmin.EmailAddress, new HashSet<string>())).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => userController.AddOrUpdateUsersAsync(usersCsvFile, 1, string.Empty));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on orgId having value 1", ex.Message);
        }

        [Fact]
        public async Task AddOrUpdateUsersAsync_ReturnsErrorMessage_IfOrgNameIsForbidden()
        {
            userController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            userController.ControllerContext.HttpContext.Request.ContentType = "application/json";
            mockResourceValidator.Setup(m => m.DoesExistOrganization("abc")).Returns(true);
            UserController.UsersCsvFile usersCsvFile = null;
            mockAuthorizationManager.Setup(m => m.CanPerformOrganizationAdminOperationsAsync("abc", TestConstants.SuperAdmin.EmailAddress, new HashSet<string>())).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => userController.AddOrUpdateUsersAsync(usersCsvFile, null, "abc"));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on orgName having value abc", ex.Message);
        }

        #endregion
    }
}
