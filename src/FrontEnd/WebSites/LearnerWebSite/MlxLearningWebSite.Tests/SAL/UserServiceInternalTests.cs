// <copyright file="UserServiceInternalTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.SAL
{
    using System.Collections.Generic;
    using System.IO;
    using System.Net.Mime;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.Models.Users;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.StAL;

    using Moq;
    using Newtonsoft.Json;
    using Xunit;

    /// <summary>
    /// Unit tests for <see cref="UserServiceInternal"/> class.
    /// </summary>
    public class UserServiceInternalTests
    {
        private readonly UserServiceInternal userService;

        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly Mock<BlobOperation> mockBlobOperation;

        private readonly Mock<UserDataImportHelper> mockUserDataImportHelper;

        private readonly Mock<AsyncOperationOrchestrator> mockAsyncOrchestrator;

        private readonly Mock<QueueServiceProvider> mockQueueServiceProvider;

        private readonly Mock<ConfigHelper> mockConfigHelper;

        private readonly Mock<CloudStorageHelper> mockCloudStorageHelper;

        private readonly Mock<UserDeletionAsyncProcessor> mockUserDeletionAsyncProcessor;

        private readonly Mock<UpsertUsersAsyncProcessor> mockUpsertUsersAsyncProcessor;

        private readonly Mock<UserContactMigrationAsyncProcessor> mockUserContactMigrationAsyncProcessor;

        private readonly Mock<AuthorizationManager> mockAccessCheck;

        private readonly Mock<SecureAccessHelper> mockSecureAccessHelper;

        public UserServiceInternalTests()
        {
            var mockLogger = new Mock<ILogger<UserServiceInternal>>();
            mockDataAccessFactory = new Mock<IDataAccessFactory>();

            mockConfigHelper = new Mock<ConfigHelper>();
            mockCloudStorageHelper = TestMockFactory.GetMockCloudStorageHelper();

            var mockCacheBlobSas = new Mock<ICBlobSAS>();
            mockSecureAccessHelper = new Mock<SecureAccessHelper>(mockCloudStorageHelper.Object, mockCacheBlobSas.Object);

            mockQueueServiceProvider = new Mock<QueueServiceProvider>(mockCloudStorageHelper.Object);
            mockAsyncOrchestrator = TestMockFactory.GetMockAsyncOrchestrator(mockDataAccessFactory, mockQueueServiceProvider, mockConfigHelper);

            var mockManageUser = new Mock<IManageUserService>();
            var mockUserAdditionAsyncProcessor = new Mock<UserAdditionAsyncProcessor>(new Mock<ILogger<UserAdditionAsyncProcessor>>().Object, mockDataAccessFactory.Object);
            var mockSmartGroupOperationHelper = new Mock<SmartGroupOperationHelper>(new Mock<ILogger<SmartGroupOperationHelper>>().Object, mockDataAccessFactory.Object);
            var mockSmartGroupUserUpdationAsyncProcessor = new Mock<SmartGroupUserUpdationAsyncProcessor>(new Mock<ILogger<SmartGroupUserUpdationAsyncProcessor>>().Object, mockDataAccessFactory.Object, mockSmartGroupOperationHelper.Object);
            mockUserDataImportHelper = new Mock<UserDataImportHelper>(new Mock<ILogger<UserDataImportHelper>>().Object, mockDataAccessFactory.Object, mockAsyncOrchestrator.Object, mockUserAdditionAsyncProcessor.Object, mockSmartGroupUserUpdationAsyncProcessor.Object, mockManageUser.Object);

            var mockDeviceDataSyncProcessor = new Mock<DeviceDataSyncProcessor>(new Mock<ILogger<DeviceDataSyncProcessor>>().Object, mockDataAccessFactory.Object, mockUserDataImportHelper.Object);
            mockBlobOperation = new Mock<BlobOperation>(new Mock<ILogger<BlobOperation>>().Object, mockCloudStorageHelper.Object);
            mockUserDeletionAsyncProcessor = new Mock<UserDeletionAsyncProcessor>(new Mock<ILogger<UserDeletionAsyncProcessor>>().Object, mockDataAccessFactory.Object);

            mockUpsertUsersAsyncProcessor = new Mock<UpsertUsersAsyncProcessor>(
               null,
               mockDataAccessFactory.Object,
               mockCloudStorageHelper.Object,
               mockAsyncOrchestrator.Object,
               mockSmartGroupUserUpdationAsyncProcessor.Object);
            mockUserContactMigrationAsyncProcessor = new Mock<UserContactMigrationAsyncProcessor>(
               null,
               mockDataAccessFactory.Object,
               mockCloudStorageHelper.Object);

            mockAccessCheck = new Mock<AuthorizationManager>(mockDataAccessFactory.Object);

            userService = new UserServiceInternal(
                    mockLogger.Object,
                    mockDataAccessFactory.Object,
                    mockUserDataImportHelper.Object,
                    mockBlobOperation.Object,
                    mockAsyncOrchestrator.Object,
                    mockDeviceDataSyncProcessor.Object,
                    mockSecureAccessHelper.Object,
                    mockUserDeletionAsyncProcessor.Object,
                    mockUpsertUsersAsyncProcessor.Object,
                    mockUserContactMigrationAsyncProcessor.Object,
                    mockCloudStorageHelper.Object,
                    mockAccessCheck.Object);
        }

        [Fact]
        public async Task UpdateUserOrganization_Success_DataValidation()
        {
            var mockUserDAO = new Mock<IUser>();
            var mockOrganizationDAO = new Mock<IOrganization>();
            var mockGroupDAO = new Mock<IGroup>();
            var mockSmartGroupsInOrgList = new Mock<List<GroupInfo>>();
            var eligibleSmartGroups = new List<int> { TestConstants.TestGroupId };

            var defaultContext = new DefaultHttpContext();
            var currentLoggedInUser = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1 };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;

            mockUserDAO.Setup(m => m.GetUserBasedOnContactAsync(It.IsAny<string>())).ReturnsAsync(TestConstants.TestLearner);
            mockUserDAO.Setup(m => m.FilterSmartGroupsForUser(mockSmartGroupsInOrgList.Object, It.IsAny<string>())).Returns(eligibleSmartGroups);
            mockOrganizationDAO.Setup(m => m.GetOrganizationByName(It.IsAny<string>())).Returns(TestConstants.TestDbOrganization);
            mockGroupDAO.Setup(m => m.GetAllRuleBasedGroups(It.IsAny<int>())).Returns(mockSmartGroupsInOrgList.Object);

            mockDataAccessFactory.Setup(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetOrganizationInstance()).Returns(mockOrganizationDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);

            await userService.UpdateUserOrganizationAsync(TestConstants.TestEmail1, TestConstants.TestOrganizationName, currentLoggedInUser.Id);
            mockUserDAO.Verify(mockUserDAO => mockUserDAO.UpdateUserOrganization(TestConstants.TestLearner.UserID, TestConstants.TestDbOrganization.Id, TestConstants.TestLearner.EmailAddress), Times.Once);
            mockGroupDAO.Verify(mockGroupDAO => mockGroupDAO.GetAllRuleBasedGroups(TestConstants.TestDbOrganization.Id), Times.Once);
            mockGroupDAO.Verify(mockGroupDAO => mockGroupDAO.ImportUserIntoGroups(currentLoggedInUser.Id, string.Join(',', eligibleSmartGroups), TestConstants.TestLearner.UserID), Times.Once);
        }

        [Fact]
        public async Task GetUserGroups_Success_DataValidation()
        {
            var mockUserDAO = new Mock<IUser>();
            var expected = new List<GroupInfo> { };
            mockUserDAO.Setup(m => m.GetUserGroupsAsync(It.IsAny<int>())).ReturnsAsync(expected);
            mockDataAccessFactory.Setup(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);

            var actual = await userService.GetUserGroupsAsync(TestConstants.SuperAdmin.Id);

            mockUserDAO.Verify(mockUserDAO => mockUserDAO.GetUserGroupsAsync(TestConstants.SuperAdmin.Id), Times.Once);
            mockDataAccessFactory.Verify(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>()), Times.Once);
            Assert.IsType<List<GroupInfo>>(actual);
        }

        [Fact]
        public async Task GetUserLearningPaths_Success_DataValidation()
        {
            var mockUserDAO = new Mock<IUser>();
            var expected = new List<LearningPathMetadataResponseEntity> { };
            mockUserDAO.Setup(m => m.GetUserLearningPathsAsync(It.IsAny<int>())).ReturnsAsync(expected);
            mockDataAccessFactory.Setup(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);

            var actual = await userService.GetUserLearningPathsAsync(TestConstants.SuperAdmin.Id);

            mockUserDAO.Verify(mockUserDAO => mockUserDAO.GetUserLearningPathsAsync(TestConstants.SuperAdmin.Id), Times.Once);
            mockDataAccessFactory.Verify(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>()), Times.Once);
            Assert.IsType<List<LearningPathMetadataResponseEntity>>(actual);
        }

        [Fact]
        public async Task GetUserByContact_ReturnsUserObject()
        {
            string contact = "radom@xyz.com";
            var mockUserDAO = new Mock<IUser>();
            string profilePicUrl = "http://profilepicurl.com";
            MLXUser user = new MLXUser
            {
                UserID = 1,
                FirstName = "First",
                LastName = "Last",
                EmailAddress = "email",
                ProfilePicUrl = profilePicUrl,
                OrganizationID = 2
            };

            mockUserDAO.Setup(m => m.GetUserBasedOnContactAsync(It.IsAny<string>())).ReturnsAsync(user);
            mockDataAccessFactory.Setup(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);
            mockSecureAccessHelper.Setup(m => m.GetBlobSasUri(profilePicUrl, false)).Returns(profilePicUrl);

            var expectedUser = new MlxUser
            {
                Id = 1,
                FirstName = "First",
                LastName = "Last",
                EmailAddress = "email",
                ProfilePicUrl = profilePicUrl,
                OrganizationId = 2
            };

            var actualUser = await userService.GetUserByContactAsync(contact);

            mockUserDAO.Verify(m => m.GetUserBasedOnContactAsync(contact), Times.Once());
            var actualStr = JsonConvert.SerializeObject(actualUser);
            var expectedStr = JsonConvert.SerializeObject(expectedUser);
            Assert.Equal(expectedStr, actualStr);
        }

        [Fact]
        public void UpdateUserContact_Success_DataValidation()
        {
            var mockUserDAO = new Mock<IUser>();
            MLXUser user = new MLXUser
            {
                UserID = 1,
                FirstName = "First",
                LastName = "Last",
                Phone = "+91 7777777777"
            };
            mockUserDAO.Setup(m => m.GetUserBasedOnContactAsync(It.IsAny<string>())).ReturnsAsync(user);
            mockDataAccessFactory.Setup(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);

            Microsoft.Learning.Mlx.SAL.Models.DataHolder.UserContactDataHolder userContactDataHolder = new Microsoft.Learning.Mlx.SAL.Models.DataHolder.UserContactDataHolder();
            userContactDataHolder.CurrentContact = "+91 7777777777";
            userContactDataHolder.NewContact = TestConstants.TestPhoneContact;

            userService.UpdateUserContact(userContactDataHolder);
            mockUserDAO.Verify(mockUserDAO => mockUserDAO.UpdateUserContact("+91 7777777777", TestConstants.TestPhoneContact), Times.Once);
        }

        [Fact]
        public void UpdateUserContact_Throws_InValidNewContactNumber()
        {
            Microsoft.Learning.Mlx.SAL.Models.DataHolder.UserContactDataHolder userContactDataHolder = new Microsoft.Learning.Mlx.SAL.Models.DataHolder.UserContactDataHolder();
            userContactDataHolder.CurrentContact = "+ 91 7777777777";
            userContactDataHolder.NewContact = "Invalid Contact";

            var ex = Assert.Throws<SangamException>(() => userService.UpdateUserContact(userContactDataHolder));
            Chec_UpdateUserInvalidContactNumberException(ex);
        }

        [Fact]
        public void UpdateByContact_Throws_InValidCurrentContactNumber()
        {
            Microsoft.Learning.Mlx.SAL.Models.DataHolder.UserContactDataHolder userContactDataHolder = new Microsoft.Learning.Mlx.SAL.Models.DataHolder.UserContactDataHolder();
            userContactDataHolder.CurrentContact = "Invalid Contact";
            userContactDataHolder.NewContact = TestConstants.TestPhoneContact;

            var ex = Assert.Throws<SangamException>(() => userService.UpdateUserContact(userContactDataHolder));
            Chec_UpdateUserInvalidContactNumberException(ex);
        }

        [Fact]
        public void SearchUser_ReturnsUserList()
        {
            var mockUserDAO = new Mock<IUser>();
            var mockOrgAdminDAO = new Mock<IOrganizationAdmin>();

            MLXUser user = new MLXUser
            {
                UserID = 1,
                FirstName = "FirstName",
                LastName = "LastName",
                EmailAddress = "firstname@gmail.com",
                ProfilePicUrl = "http://profilepicurl.com",
                OrganizationID = 2
            };

            mockUserDAO.Setup(m => m.GetUserBasedOnContactAsync(It.IsAny<string>())).ReturnsAsync(user);
            mockOrgAdminDAO.Setup(m => m.IsUserOrganizationAdmin(It.IsAny<string>())).Returns(false);

            mockDataAccessFactory.Setup(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetOrgAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOrgAdminDAO.Object);

            var mlxUser = new MlxUser
            {
                Id = 1,
                FirstName = "FirstName",
                LastName = "LastName",
                EmailAddress = "firstname@gmail.com",
                ProfilePicUrl = "http://profilepicurl.com",
                OrganizationId = 2
            };
            List<MlxUser> userList = userService.SearchUsers("firstname@gmail.com", mlxUser);
            mockUserDAO.Verify(m => m.SearchUsers(It.IsAny<string>(), null), Times.Once());
        }

        [Fact]
        public void UpsertUsersInternalAsync_Success()
        {
            var url = "https://test.blob.core.windows.net/usersbulkoperations/guid";

            mockCloudStorageHelper.Setup(m => m.UploadBlobAsync(
                It.IsAny<string>(),
                MediaTypeNames.Application.Octet,
                It.IsAny<Stream>(),
                Constants.UsersBulkOperationsContainerName,
                It.IsAny<bool>())).ReturnsAsync(url);

            mockAsyncOrchestrator.Setup(m => m.ProcessV2Async(
                mockUpsertUsersAsyncProcessor.Object,
                It.IsAny<UpsertUsersMessage>(),
                AsyncTaskActionType.UpsertUsers,
                It.IsAny<bool>())).ReturnsAsync(string.Empty);

            var result = userService.UpsertUsersAsync(TestConstants.TestOrganization.Id, TestConstants.GetUserDtos(), 1, false, 10);
            mockAsyncOrchestrator.Verify(
                m => m.ProcessV2Async(
                    mockUpsertUsersAsyncProcessor.Object,
                    It.IsAny<UpsertUsersMessage>(),
                    AsyncTaskActionType.UpsertUsers,
                    It.IsAny<bool>()),
                Times.Once());
        }

        private void Chec_UpdateUserInvalidContactNumberException(SangamException ex)
        {
            Assert.Equal(ex.Message, ErrorResource.ErrorUserContactProvideValidPhoneNumber);
            Assert.Equal(System.Net.HttpStatusCode.PreconditionFailed, ex.HttpStatusCode);
        }
    }
}
