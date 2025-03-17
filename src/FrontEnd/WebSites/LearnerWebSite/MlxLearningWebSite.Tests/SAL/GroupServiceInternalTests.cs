// <copyright file="GroupServiceInternalTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.SAL
{
    using System.Collections.Generic;
    using System.IO;
    using System.Net;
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
    using Microsoft.Learning.Mlx.DAL.Triggers.GroupAction;
    using Microsoft.Learning.Mlx.DAL.Triggers.UserLogin;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using Microsoft.Learning.Mlx.SAL.NotificationLayer.Implementation;
    using Microsoft.Learning.Mlx.StAL;

    using Moq;

    using Xunit;

    /// <summary>
    /// Unit tests for <see cref="GroupServiceInternal"/> class.
    /// </summary>
    public class GroupServiceInternalTests
    {
        private readonly GroupServiceInternal groupService;

        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly Mock<IHttpContextAccessor> mockHttpContextAccessor;

        private readonly Mock<AuthorizationManager> mockAccessCheck;

        private readonly Mock<QueueServiceProvider> mockQueueServiceProvider;

        private readonly Mock<GroupActionTriggerServiceProvider> mockGroupActionTriggerServiceProvider;

        private readonly Mock<ConfigHelper> mockConfigHelper;

        private readonly Mock<MaskingHelper> mockMaskingHelper;

        private readonly Mock<GroupUserRemovalAsyncProcessor> mockGroupUserRemovalAsyncProcessor;
        private readonly Mock<GroupCourseUserAdditionAsyncProcessor> mockGroupCourseAdditionAsyncProcessor;
        private readonly Mock<GroupCourseRemovalAsyncProcessor> mockGroupCourseRemovalAsyncrocessor;
        private readonly Mock<GroupLearningPathUpdationAsyncProcessor> mockGroupLearningPathAdditionAsyncProcessor;
        private readonly Mock<UserDataImportHelper> mockUserDataImportHelper;

        private readonly Mock<CloudStorageHelper> mockCloudStorageHelper;

        private readonly Mock<AsyncOperationOrchestrator> mockAsyncOrchestrator;
        private readonly Mock<AddUsersToAGroupAsyncProcessor> mockAddUsersToAGroupAsyncProcessor;

        public GroupServiceInternalTests()
        {
            var mockLogger = new Mock<ILogger<GroupServiceInternal>>();

            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            mockAccessCheck = new Mock<AuthorizationManager>(mockDataAccessFactory.Object);
            mockConfigHelper = new Mock<ConfigHelper>();
            mockMaskingHelper = new Mock<MaskingHelper>(mockConfigHelper.Object);

            mockCloudStorageHelper = TestMockFactory.GetMockCloudStorageHelper();
            mockQueueServiceProvider = new Mock<QueueServiceProvider>(mockCloudStorageHelper.Object);
            mockAsyncOrchestrator = TestMockFactory.GetMockAsyncOrchestrator(mockDataAccessFactory, mockQueueServiceProvider, mockConfigHelper);
            var mockNotificationProcessorFactory = new Mock<NotificationProcessorFactory>(new Mock<ILogger<NotificationProcessorFactory>>().Object, mockDataAccessFactory.Object, mockConfigHelper.Object);
            var mockNotificationHelper = new Mock<NotificationHelper>(mockDataAccessFactory.Object, mockNotificationProcessorFactory.Object, mockConfigHelper.Object);
            var mockCommonTaskHelper = new Mock<CommonTaskHelper>(mockDataAccessFactory.Object);
            var mockCacheBlobSas = new Mock<ICBlobSAS>();
            var mockSecureAccessHelper = new Mock<SecureAccessHelper>(mockCloudStorageHelper.Object, mockCacheBlobSas.Object);
            mockGroupActionTriggerServiceProvider = new Mock<GroupActionTriggerServiceProvider>(mockDataAccessFactory.Object, mockQueueServiceProvider.Object);

            var mockUserLoginService = new Mock<IUserLoginService>();
            var mockManageUser = new Mock<IManageUserService>();
            var mockUserAdditionAsyncProcessor = new Mock<UserAdditionAsyncProcessor>(new Mock<ILogger<UserAdditionAsyncProcessor>>().Object, mockDataAccessFactory.Object);
            var mockSmartGroupOperationHelper = new Mock<SmartGroupOperationHelper>(new Mock<ILogger<SmartGroupOperationHelper>>().Object, mockDataAccessFactory.Object);
            var mockSmartGroupUserUpdationAsyncProcessor = new Mock<SmartGroupUserUpdationAsyncProcessor>(new Mock<ILogger<SmartGroupUserUpdationAsyncProcessor>>().Object, mockDataAccessFactory.Object, mockSmartGroupOperationHelper.Object);
            mockUserDataImportHelper = new Mock<UserDataImportHelper>(new Mock<ILogger<UserDataImportHelper>>().Object, mockDataAccessFactory.Object, mockAsyncOrchestrator.Object, mockUserAdditionAsyncProcessor.Object, mockSmartGroupUserUpdationAsyncProcessor.Object, mockManageUser.Object);

            mockGroupUserRemovalAsyncProcessor = new Mock<GroupUserRemovalAsyncProcessor>(new Mock<ILogger<GroupUserRemovalAsyncProcessor>>().Object, mockDataAccessFactory.Object);
            mockGroupCourseAdditionAsyncProcessor = new Mock<GroupCourseUserAdditionAsyncProcessor>(new Mock<ILogger<GroupCourseUserAdditionAsyncProcessor>>().Object, mockDataAccessFactory.Object);
            mockGroupCourseRemovalAsyncrocessor = new Mock<GroupCourseRemovalAsyncProcessor>(new Mock<ILogger<GroupCourseRemovalAsyncProcessor>>().Object, mockDataAccessFactory.Object);
            mockGroupLearningPathAdditionAsyncProcessor = new Mock<GroupLearningPathUpdationAsyncProcessor>(new Mock<ILogger<GroupLearningPathUpdationAsyncProcessor>>().Object, mockDataAccessFactory.Object);

            mockAddUsersToAGroupAsyncProcessor = new Mock<AddUsersToAGroupAsyncProcessor>(
               null,
               mockDataAccessFactory.Object,
               mockCloudStorageHelper.Object,
               mockAsyncOrchestrator.Object,
               mockSmartGroupUserUpdationAsyncProcessor.Object,
               mockNotificationHelper.Object);

            groupService = new GroupServiceInternal(
                mockLogger.Object,
                mockHttpContextAccessor.Object,
                mockDataAccessFactory.Object,
                mockGroupActionTriggerServiceProvider.Object,
                mockUserLoginService.Object,
                mockUserDataImportHelper.Object,
                mockAccessCheck.Object,
                mockNotificationHelper.Object,
                mockAsyncOrchestrator.Object,
                mockCommonTaskHelper.Object,
                mockSecureAccessHelper.Object,
                mockConfigHelper.Object,
                mockMaskingHelper.Object,
                mockGroupUserRemovalAsyncProcessor.Object,
                mockGroupCourseAdditionAsyncProcessor.Object,
                mockGroupCourseRemovalAsyncrocessor.Object,
                mockGroupLearningPathAdditionAsyncProcessor.Object,
                mockSmartGroupUserUpdationAsyncProcessor.Object,
                mockAddUsersToAGroupAsyncProcessor.Object,
                mockCloudStorageHelper.Object);
        }

        [Fact]
        public void AddGroup_ThrowBadRequest_GroupNameEmpty()
        {
            var ex = Assert.Throws<SangamException>(() => groupService.AddGroup(new Mock<GroupMetadata>().Object));

            Assert.Equal(ex.Message, string.Format(ErrorResource.ErrorInvalidParameterValue, "GroupName"));
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.HttpStatusCode);
            mockDataAccessFactory.Verify(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>()), Times.Never);
        }

        [Fact]
        public void AddGroup_ThrowBadRequest_InvalidOrgId()
        {
            var groupMetadata = new GroupMetadata
            {
                GroupName = "TestGroup",
                OrganizationId = -1
            };

            var ex = Assert.Throws<SangamException>(() => groupService.AddGroup(groupMetadata));

            Assert.Equal(ex.Message, string.Format(ErrorResource.ErrorInvalidParameterValue, "OrganizationId"));
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.HttpStatusCode);
            mockDataAccessFactory.Verify(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>()), Times.Never);
        }

        [Fact]
        public void AddGroup_Success_ValidData()
        {
            var groupMetadata = new GroupMetadata
            {
                GroupName = "TestGroup",
                OrganizationId = 2
            };

            var mockGroupDAO = new Mock<IGroup>();
            var mockOrgAdminDAO = new Mock<IOrganizationAdmin>();
            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1 };

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);

            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockGroupDAO.Setup(m => m.AddGroup(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(new GroupInfo());

            var result = groupService.AddGroup(groupMetadata);

            // assertions
            Assert.IsType<GroupInfo>(result);
            mockGroupDAO.Verify(m => m.AddGroup(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()));
        }

        [Fact]
        public async Task DeleteGroup_ThrowPreconditionFailed_GroupContainsUsers()
        {
            int groupId = 1;
            var defaultContext = new DefaultHttpContext();
            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 127 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);

            var mockGroupDAO = new Mock<IGroup>();
            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockGroupDAO.Setup(mock => mock.GetTotalUsersInGroup(It.IsAny<int>())).Returns(1);

            var ex = await Assert.ThrowsAsync<SangamException>(() => groupService.DeleteGroupAsync(groupId));

            Assert.Equal(ex.Message, ErrorResource.ErrorDeleteGroupUsersNotAllowed);
            Assert.Equal(System.Net.HttpStatusCode.PreconditionFailed, ex.HttpStatusCode);
            mockGroupDAO.Verify(mock => mock.DeleteGroupAsync(It.IsAny<int>(), It.IsAny<bool>()), Times.Never);
        }

        [Fact]
        public async Task DeleteGroup_Success_GroupDoesNotContainUsers()
        {
            int groupId = 1;
            var defaultContext = new DefaultHttpContext();
            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 127 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);

            var mockGroupDAO = new Mock<IGroup>();
            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockGroupDAO.Setup(mock => mock.GetTotalUsersInGroup(It.IsAny<int>())).Returns(0);

            await groupService.DeleteGroupAsync(groupId);

            mockGroupDAO.Verify(mock => mock.DeleteGroupAsync(1, It.IsAny<bool>()), Times.Once);
        }

        [Fact]
        public void RemoveUsersFromGroup_ThrowPreconditionFailed_UserCountLimitExceeded()
        {
            int groupId = 1;
            var defaultContext = new DefaultHttpContext();
            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 127 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);

            var mockGroupDAO = new Mock<IGroup>();
            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);

            List<int> userIds = new List<int>();
            for (int i = 500; i <= 1501; i++)
            {
                userIds.Add(i);
            }

            UserIdDataHolder usersToRemove = new UserIdDataHolder()
            {
                Ids = userIds
            };
            var ex = Assert.Throws<SangamException>(() => groupService.RemoveUsersFromGroup(groupId, usersToRemove, 2));

            Assert.Equal(ex.Message, string.Format(ErrorResource.ErrorRemoveUsersFromGroupLimitExceeded, 1000));
            Assert.Equal(System.Net.HttpStatusCode.PreconditionFailed, ex.HttpStatusCode);
            mockGroupDAO.Verify(mock => mock.DeleteUsersInGroup(It.IsAny<List<int>>(), It.IsAny<int>()), Times.Never);
        }

        /*  [TODO] :: fix these test after removing commonhelper DBContext
        [Fact]
        public async Task EditGroupRules_ThrowMethodNotAllowed_ValueRemovedfromRuleAsync()
        {
            var defaultContext = new DefaultHttpContext();
            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 127 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockAccessCheck.Setup(m => m.CanPerformGroupOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);

            var mockGroupDAO = new Mock<IGroup>();
            var mockOrganizationConfig = new Mock<IOrganizationConfigNew>();
            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetOrganizationConfigNewInstance(It.IsAny<int?>())).Returns(mockOrganizationConfig.Object);

            string groupRules = "{\"Query\":[{\"Field\":\"City\",\"FieldKey\":\"20\",\"Expr\":{\"Operator\":\"or\",\"Operands\":[\"Delhi\",\"Mumbai\"]}},{\"Field\":\"Color\",\"FieldKey\":\"21\",\"Expr\":{\"Operator\":\"or\",\"Operands\":[\"red\",\"yellow\"]}}],\"QueryOp\":\"and\"}";
            mockOrganizationConfig.Setup(mock => mock.GetCustomProfileFieldsAsync(It.IsAny<int>())).Returns(Task.FromResult(new List<ProfileField>() { TestConstants.TestTextfieldType }));
            mockGroupDAO.Setup(mock => mock.GetGroupRules(It.IsAny<int>())).Returns(groupRules);

            string operator1 = "or";
            List<string> operands1 = new List<string>() { "Bangalore" };
            Expression expr1 = new Expression() { Operands = operands1, Operator = operator1 };
            string field1 = "City";
            string fieldKey1 = "20";
            Query query1 = new Query() { Field = field1, FieldKey = fieldKey1, Expr = expr1 };

            string operator2 = "or";
            List<string> operands2 = new List<string>() { "green", "blue" };
            Expression expr2 = new Expression() { Operands = operands2, Operator = operator2 };
            string field2 = "Color";
            string fieldKey2 = "21";
            Query query2 = new Query() { Field = field2, FieldKey = fieldKey2, Expr = expr2 };

            RulesObject rules = new RulesObject()
            {
                Query = new List<Query>() { query1, query2 },
                QueryOp = "and"
            };

            var ex = await Assert.ThrowsAsync<SangamException>(() => groupService.UpdateGroupRulesAsync(1, rules, true));

            Assert.Equal(ex.Message, ErrorResource.ErrorEditRulesValueRemoved);
            Assert.Equal(HttpStatusCode.PreconditionFailed, ex.HttpStatusCode);
            mockGroupDAO.Verify(mock => mock.UpdateRulesInGroup(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task EditGroupRules_ThrowMethodNotAllowed_MoreThanOneRuleEditedAsync()
        {
            var defaultContext = new DefaultHttpContext();
            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 127 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockAccessCheck.Setup(m => m.CanPerformGroupOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);

            var mockGroupDAO = new Mock<IGroup>();
            var mockOrganizationConfig = new Mock<IOrganizationConfigNew>();
            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetOrganizationConfigNewInstance(It.IsAny<int?>())).Returns(mockOrganizationConfig.Object);

            string groupRules = "{\"Query\":[{\"Field\":\"City\",\"FieldKey\":\"20\",\"Expr\":{\"Operator\":\"or\",\"Operands\":[\"Delhi\",\"Mumbai\"]}},{\"Field\":\"Color\",\"FieldKey\":\"21\",\"Expr\":{\"Operator\":\"or\",\"Operands\":[\"red\",\"yellow\"]}}],\"QueryOp\":\"and\"}";
            mockOrganizationConfig.Setup(mock => mock.GetCustomProfileFieldsAsync(It.IsAny<int>())).Returns(Task.FromResult(new List<ProfileField>() { TestConstants.TestTextfieldType }));
            mockGroupDAO.Setup(mock => mock.GetGroupRules(It.IsAny<int>())).Returns(groupRules);

            string operator1 = "or";
            List<string> operands1 = new List<string>() { "Delhi", "Mumbai", "Bangalore" };
            Expression expr1 = new Expression() { Operands = operands1, Operator = operator1 };
            string field1 = "City";
            string fieldKey1 = "20";
            Query query1 = new Query() { Field = field1, FieldKey = fieldKey1, Expr = expr1 };

            string operator2 = "or";
            List<string> operands2 = new List<string>() { "green", "blue", "red", "yellow" };
            Expression expr2 = new Expression() { Operands = operands2, Operator = operator2 };
            string field2 = "Color";
            string fieldKey2 = "21";
            Query query2 = new Query() { Field = field2, FieldKey = fieldKey2, Expr = expr2 };

            RulesObject rules = new RulesObject()
            {
                Query = new List<Query>() { query1, query2 },
                QueryOp = "and"
            };

            var ex = await Assert.ThrowsAsync<SangamException>(() => groupService.UpdateGroupRulesAsync(1, rules, true));

            Assert.Equal(ex.Message, ErrorResource.ErrorMultipleRulesEdit);
            Assert.Equal(HttpStatusCode.PreconditionFailed, ex.HttpStatusCode);
            mockGroupDAO.Verify(mock => mock.UpdateRulesInGroup(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task EditGroupRules_ThrowMethodNotAllowed_NoRulesEditedAsync()
        {
            var defaultContext = new DefaultHttpContext();
            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 127 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockAccessCheck.Setup(m => m.CanPerformGroupOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);

            var mockGroupDAO = new Mock<IGroup>();
            var mockOrganizationConfig = new Mock<IOrganizationConfigNew>();
            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetOrganizationConfigNewInstance(It.IsAny<int?>())).Returns(mockOrganizationConfig.Object);

            string groupRules = "{\"Query\":[{\"Field\":\"City\",\"FieldKey\":\"20\",\"Expr\":{\"Operator\":\"or\",\"Operands\":[\"Delhi\",\"Mumbai\"]}},{\"Field\":\"Color\",\"FieldKey\":\"21\",\"Expr\":{\"Operator\":\"or\",\"Operands\":[\"red\",\"yellow\"]}}],\"QueryOp\":\"and\"}";
            mockOrganizationConfig.Setup(mock => mock.GetCustomProfileFieldsAsync(It.IsAny<int>())).Returns(Task.FromResult(new List<ProfileField>() { TestConstants.TestTextfieldType }));
            mockGroupDAO.Setup(mock => mock.GetGroupRules(It.IsAny<int>())).Returns(groupRules);

            string operator1 = "or";
            List<string> operands1 = new List<string>() { "Delhi", "Mumbai" };
            Expression expr1 = new Expression() { Operands = operands1, Operator = operator1 };
            string field1 = "City";
            string fieldKey1 = "20";
            Query query1 = new Query() { Field = field1, FieldKey = fieldKey1, Expr = expr1 };

            string operator2 = "or";
            List<string> operands2 = new List<string>() { "red", "yellow" };
            Expression expr2 = new Expression() { Operands = operands2, Operator = operator2 };
            string field2 = "Color";
            string fieldKey2 = "21";
            Query query2 = new Query() { Field = field2, FieldKey = fieldKey2, Expr = expr2 };

            RulesObject rules = new RulesObject()
            {
                Query = new List<Query>() { query1, query2 },
                QueryOp = "and"
            };

            var ex = await Assert.ThrowsAsync<SangamException>(() => groupService.UpdateGroupRulesAsync(1, rules, true));

            Assert.Equal(ex.Message, ErrorResource.ErrorEditRulesNoDifference);
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.HttpStatusCode);
            mockGroupDAO.Verify(mock => mock.UpdateRulesInGroup(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        /* [TODO] :: fix this test after removing commonhelper DBContext
        [Fact]
        public async Task EditGroupRules_SuccessAsync()
        {
            int groupId = 1;
            var defaultContext = new DefaultHttpContext();
            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 127 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockAccessCheck.Setup(m => m.CanPerformGroupOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);

            var mockGroupDAO = new Mock<IGroup>();
            var mockOrganizationConfig = new Mock<IOrganizationConfigNew>();
            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetOrganizationConfigNewInstance()).Returns(mockOrganizationConfig.Object);

            string groupRules = "{\"Query\":[{\"Field\":\"City\",\"FieldKey\":\"20\",\"Expr\":{\"Operator\":\"or\",\"Operands\":[\"Delhi\",\"Mumbai\"]}},{\"Field\":\"Color\",\"FieldKey\":\"21\",\"Expr\":{\"Operator\":\"or\",\"Operands\":[\"red\",\"yellow\"]}}],\"QueryOp\":\"and\"}";
            mockOrganizationConfig.Setup(mock => mock.GetCustomProfileFieldsAsync(It.IsAny<int>())).Returns(Task.FromResult(new List<ProfileField>() { TestConstants.TestDropdownTypeCity, TestConstants.TestDropdownTypeColor }));
            mockGroupDAO.Setup(mock => mock.GetGroupRules(It.IsAny<int>())).Returns(groupRules);
            mockGroupDAO.Setup(mock => mock.UpdateRulesInGroup(It.IsAny<int>(), It.IsAny<string>()))
           .Callback(() =>
           {
           });

              mockGroupDAO.Setup(mock => mock.RuleBasedImportToGroup(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<AsyncOperationOrchestrator>(), It.IsAny<bool>()))
              .Callback(() =>
              {
              });

            string operator1 = "or";
            List<string> operands1 = new List<string>() { "Delhi", "Mumbai", "Bangalore" };
            Expression expr1 = new Expression() { Operands = operands1, Operator = operator1 };
            string field1 = "City";
            string fieldKey1 = "20";
            Query query1 = new Query() { Field = field1, FieldKey = fieldKey1, Expr = expr1 };

            string operator2 = "or";
            List<string> operands2 = new List<string>() { "red", "yellow" };
            Expression expr2 = new Expression() { Operands = operands2, Operator = operator2 };
            string field2 = "Color";
            string fieldKey2 = "21";
            Query query2 = new Query() { Field = field2, FieldKey = fieldKey2, Expr = expr2 };

            RulesObject rules = new RulesObject()
            {
                Query = new List<Query>() { query1, query2 },
                QueryOp = "and"
            };

            await groupService.UpdateGroupRulesAsync(1, rules, true);
            mockGroupDAO.Verify(mock => mock.UpdateRulesInGroup(1, It.IsAny<string>()), Times.Once);
        }*/

        [Fact]
        public void CanAdminGroupRules_ReturnTrue_UserIsSuperAdmin()
        {
            var mockOrgAdminDAO = new Mock<IOrganizationAdmin>();
            var defaultContext = new DefaultHttpContext();
            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 64 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(m => m.GetOrgAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOrgAdminDAO.Object);

            var result = groupService.CanCreateOrEditSmartGroup();

            // assertions
            Assert.IsType<bool>(result);
            Assert.True(result);
            mockOrgAdminDAO.Verify(m => m.IsUserOrganizationAdmin(sampleLoggedInSuperAdmin.EmailAddress), Times.Never);
        }

        [Fact]
        public void CanAdminGroupRules_ReturnFalse_UserIsGroupAdmin()
        {
            var mockOrgAdminDAO = new Mock<IOrganizationAdmin>();
            var defaultContext = new DefaultHttpContext();
            var sampleLoggedInGroupAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 16 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInGroupAdmin;

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(m => m.GetOrgAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOrgAdminDAO.Object);
            mockOrgAdminDAO.Setup(m => m.IsUserOrganizationAdmin(sampleLoggedInGroupAdmin.EmailAddress)).Returns(false);

            var result = groupService.CanCreateOrEditSmartGroup();

            // assertions
            Assert.IsType<bool>(result);
            Assert.True(result);
            mockOrgAdminDAO.Verify(m => m.IsUserOrganizationAdmin(sampleLoggedInGroupAdmin.EmailAddress), Times.Never);
        }

        [Fact]
        public void CanAdminGroupRules_ReturnTrue_UserIsOrgAdmin()
        {
            var mockOrgAdminDAO = new Mock<IOrganizationAdmin>();
            var defaultContext = new DefaultHttpContext();
            var sampleLoggedInOrgAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 63 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInOrgAdmin;

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(m => m.GetOrgAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOrgAdminDAO.Object);
            mockOrgAdminDAO.Setup(m => m.IsUserOrganizationAdmin(sampleLoggedInOrgAdmin.EmailAddress)).Returns(true);

            var result = groupService.CanCreateOrEditSmartGroup();

            // assertions
            Assert.IsType<bool>(result);
            Assert.True(result);
            mockOrgAdminDAO.Verify(m => m.IsUserOrganizationAdmin(sampleLoggedInOrgAdmin.EmailAddress), Times.Never);
        }

        [Fact]
        public void AddCoursesToGroup_ThrowBadRequest_InvalidGroupId()
        {
            int groupId = -1;
            List<CoursePriorityDataHolder> courses = new List<CoursePriorityDataHolder>();

            var ex = Assert.Throws<SangamException>(() => groupService.AddCoursesToGroup(groupId, courses, TestConstants.SuperAdmin));

            Assert.Equal(ex.Message, string.Format(ErrorResource.ErrorInvalidParameterValue, "groupId"));
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.HttpStatusCode);
            mockDataAccessFactory.Verify(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>()), Times.Never);
        }

        [Fact]
        public void AddCoursesToGroup_ThrowForbidden_UserDontHaveAccessToGroup()
        {
            int groupId = 2;
            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = TestMockFactory.GetMockLearnerModel();
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(false);

            var ex = Assert.Throws<SangamException>(() => groupService.AddCoursesToGroup(groupId, It.IsAny<List<CoursePriorityDataHolder>>(), TestMockFactory.GetMockLearnerModel()));

            Assert.Equal(ex.Message, ErrorResource.ErrorPermissionDeniedForOperation);
            Assert.Equal(System.Net.HttpStatusCode.Forbidden, ex.HttpStatusCode);
            mockDataAccessFactory.Verify(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>()), Times.Never);
        }

        [Fact]
        public void AddCoursesToGroup_Success_ValidData()
        {
            int groupId = 2;
            List<CoursePriorityDataHolder> coursePriorityDataHolders = new List<CoursePriorityDataHolder>();
            CoursePriorityDataHolder coursePriorityDataHolder = new CoursePriorityDataHolder();
            coursePriorityDataHolder.CourseId = 1;
            coursePriorityDataHolder.Priority = CoursePriority.Required;
            coursePriorityDataHolders.Add(coursePriorityDataHolder);
            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1 };
            var mockGroupDAO = new Mock<IGroup>();

            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);
            mockGroupDAO.Setup(m => m.FilterCoursesInCourseIds(It.IsAny<List<int>>(), groupId, It.IsAny<string>(), It.IsAny<HashSet<string>>())).Returns(new List<int>());

            groupService.AddCoursesToGroup(groupId, coursePriorityDataHolders, TestConstants.SuperAdmin);
        }

        [Fact]
        public void GetCategoriesAndCoursesInGroup_ThrowBadRequest_InvalidGroupId()
        {
            int groupId = -1;

            var ex = Assert.Throws<SangamException>(() => groupService.AddCoursesToGroup(groupId, It.IsAny<List<CoursePriorityDataHolder>>(), It.IsAny<MlxUser>()));

            Assert.Equal(ex.Message, string.Format(ErrorResource.ErrorInvalidParameterValue, "groupId"));
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public void GetCategoriesAndCoursesInGroup_ThrowForbidden_UserDontHaveAccessToGroup()
        {
            int groupId = 1;
            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = TestMockFactory.GetMockLearnerModel();
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(false);

            var ex = Assert.Throws<SangamException>(() => groupService.AddCoursesToGroup(groupId, It.IsAny<List<CoursePriorityDataHolder>>(), TestMockFactory.GetMockLearnerModel()));

            Assert.Equal(ex.Message, ErrorResource.ErrorPermissionDeniedForOperation);
            Assert.Equal(System.Net.HttpStatusCode.Forbidden, ex.HttpStatusCode);
        }

        [Fact]
        public void GetCategoriesAndCoursesInGroup_Success_ValidData()
        {
            int groupId = 2;
            var categoryList = new List<CategoryLocalizedInfo>();
            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1 };
            var mockGroupDAO = new Mock<IGroup>();

            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockGroupDAO.Setup(m => m.GetCategoriesInGroup(It.IsAny<int>())).Returns(categoryList);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);

            var categoryCourseInfo = groupService.GetCategoriesAndCoursesInGroup(groupId, "en-US");
            Assert.IsType<CategoryCourseInfo>(categoryCourseInfo);
        }

        [Fact]
        public async Task GetSearchGroups_Success_DataValidation_Async()
        {
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();

            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;

            var expected = new List<spSearchGroups_Result> { new spSearchGroups_Result { GroupId = 1, GroupName = "G", GroupType = 1, Rules = "R", OrgId = 1, OrganizationName = "O" } };

            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockGroupDAO.Setup(m => m.SearchGroupsAsync(It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<string>())).Returns(Task.FromResult(expected));

            var actual = await groupService.GetSearchGroupsForAdminAsync(sampleLoggedInSuperAdmin, TestConstants.TestUserSearchTerm);

            Assert.IsType<List<GroupInfo>>(actual);
            mockDataAccessFactory.Verify(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>()), Times.Once);
            mockGroupDAO.Verify(m => m.SearchGroupsAsync(It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<string>()), Times.Once);
        }

        [Theory]
        [InlineData(-25)]
        [InlineData(0)]
        public async Task GetSearchGroups_Failure_InvalidUser_Async(int userId)
        {
            var mockGroupDAO = new Mock<IGroup>();
            var currentUser = new MlxUser { Id = userId, RoleBitmask = 127 };

            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);

            var ex = await Assert.ThrowsAsync<SangamException>(() => groupService.GetSearchGroupsForAdminAsync(currentUser, TestConstants.TestUserSearchTerm));
            Assert.Equal(ex.Message, string.Format(ErrorResource.ErrorInvalidParameterValue, "Id"));
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Theory]
        [InlineData("ja")]
        [InlineData("Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry's standard dummy text ever since the 1500s")]
        public async Task GetSearchGroups_Failure_InvalidSearchTerm_Async(string searchTerm)
        {
            var mockGroupDAO = new Mock<IGroup>();
            var currentUser = new MlxUser { Id = 2, RoleBitmask = 127 };

            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);

            var ex = await Assert.ThrowsAsync<SangamException>(() => groupService.GetSearchGroupsForAdminAsync(currentUser, searchTerm));
            Assert.Equal(ex.Message, ErrorResource.ErrorInvalidUserSearch);
            Assert.Equal(System.Net.HttpStatusCode.PreconditionFailed, ex.HttpStatusCode);
        }

        [Fact]
        public async Task GetGroupsBelongingToAdmin_Success_DataValidation()
        {
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var listGroupInfo = new List<GroupInfo>();
            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;

            var expected = new List<spSearchGroups_Result> { new spSearchGroups_Result { GroupId = 1, GroupName = "G", GroupType = 1, Rules = "R", OrgId = 1, OrganizationName = "O" } };

            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockGroupDAO.Setup(m => m.GetGroupsBelongingToAdmin(It.IsAny<int>(), It.IsAny<bool>())).Returns(listGroupInfo);

            var result = groupService.GetGroupsBelongingToAdmin();
            Assert.IsType<List<GroupInfo>>(result);
            mockGroupDAO.Verify(m => m.GetGroupsBelongingToAdmin(It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
        }

        [Fact]
        public async Task GetGroupLearnerPerformanceGrid_Success_DataValidation()
        {
            int groupId = 1;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);

            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;

            var expected = new List<spSearchGroups_Result> { new spSearchGroups_Result { GroupId = 1, GroupName = "G", GroupType = 1, Rules = "R", OrgId = 1, OrganizationName = "O" } };

            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockGroupDAO.Setup(mock => mock.GetTotalUsersInGroup(It.IsAny<int>())).Returns(1);

            var result = groupService.GetGroupLearnerPerformanceGrid(groupId, TestConstants.TestUserSearchTerm, 0);
            Assert.True(result.TotalUsers > 0);
            mockGroupDAO.Verify(m => m.GetGroupLearnerPerformanceGrid(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task GetGroupLearnerPerformanceGrid_InvalidGroupId()
        {
            int groupId = 0;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);

            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;

            var ex = Assert.Throws<SangamException>(() => groupService.GetGroupLearnerPerformanceGrid(groupId, TestConstants.TestUserSearchTerm, 0));

            Assert.Equal(ex.Message, string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)));
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public async Task GetGroupLearnerPerformanceGrid_CanPerformGroupOperationsFalse_Failure()
        {
            int groupId = 1;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(false);

            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;

            var ex = Assert.Throws<SangamException>(() => groupService.GetGroupLearnerPerformanceGrid(groupId, TestConstants.TestUserSearchTerm, 0));

            Assert.Equal(ex.Message, ErrorResource.ErrorPermissionDeniedForOperation);
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatusCode);
        }

        [Fact]
        public async Task GetGroupLearnerPerformanceGridInCourse_Success_DataValidation()
        {
            int groupId = 2;
            int courseId = 1;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var mockCourseDAO = new Mock<ICourse>();
            var mockGroupUserAnalytics = new Mock<GroupCourseUserAnalytics>();
            CourseMetadata courseMetadata = GetCourseMetadata();

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);

            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 127 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;

            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockGroupDAO.Setup(mock => mock.GetTotalUsersInGroup(It.IsAny<int>())).Returns(1);

            CourseDTO course = new CourseDTO
            {
                CourseID = 1,
                ParentCourseId = 4,
                CourseRegistrationFlow = 2,
                CourseStartDate = new System.DateTime(1994, 10, 09),
                CourseName = "MCT Course",
            };

            CourseCategoryInfo courseCategoryInfo = new CourseCategoryInfo();
            List<CourseCategoryInfo> childCourseList = new List<CourseCategoryInfo>();
            childCourseList.Add(courseCategoryInfo);

            mockCourseDAO.Setup(mock => mock.Get(courseId)).Returns(course);
            mockCourseDAO.Setup(mock => mock.GetChildCourses(courseId)).Returns(childCourseList);
            mockCourseDAO.Setup(mock => mock.Get(courseMetadata.ParentCourseId)).Returns((CourseDTO)null);

            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);
            mockGroupDAO.Setup(m => m.FilterCoursesInCourseIds(It.IsAny<List<int>>(), groupId, It.IsAny<string>(), It.IsAny<HashSet<string>>())).Returns(new List<int>());

            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockGroupDAO.Setup(m => m.GetGroupLearnerPerformanceGridInCourse(groupId, courseId, It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(mockGroupUserAnalytics.Object);

            var result = groupService.GetGroupLearnerPerformanceGridInCourse(groupId, courseId, TestConstants.TestUserSearchTerm, 0);
            Assert.True(result.IsSuperAdminLogin);
            mockGroupDAO.Verify(m => m.GetGroupLearnerPerformanceGridInCourse(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task GetGroupLearnerPerformanceGridInCourse_InvalidGroupId_Failure()
        {
            int groupId = 0;
            int courseId = 1;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(false);

            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;

            var ex = Assert.Throws<SangamException>(() => groupService.GetGroupLearnerPerformanceGridInCourse(groupId, courseId, TestConstants.TestUserSearchTerm, 0));

            Assert.Equal(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ex.Message);
            Assert.Equal(ErrorResourceCode.ErrorInvalidParameterValue, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public async Task GetGroupLearnerPerformanceGridInCourse_InvalidCourseId_Failure()
        {
            int groupId = 1;
            int courseId = 0;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(false);

            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;

            var ex = Assert.Throws<SangamException>(() => groupService.GetGroupLearnerPerformanceGridInCourse(groupId, courseId, TestConstants.TestUserSearchTerm, 0));

            Assert.Equal(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(courseId)), ex.Message);
            Assert.Equal(ErrorResourceCode.ErrorInvalidParameterValue, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public async Task GetGroupLearnerPerformanceGridInCourse_CanPerformGroupOperationsFalse_Failure()
        {
            int groupId = 1;
            int courseId = 1;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(false);

            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;

            var ex = Assert.Throws<SangamException>(() => groupService.GetGroupLearnerPerformanceGridInCourse(groupId, courseId, TestConstants.TestUserSearchTerm, 0));

            Assert.Equal(ex.Message, ErrorResource.ErrorPermissionDeniedForOperation);
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatusCode);
        }

        [Fact]
        public void UpdateGroup_Failure_InvalidGroupId()
        {
            int groupId = 0;
            var groupMetadata = new GroupMetadata
            {
                GroupName = "Updated_TestGroup",
                OrganizationId = 2
            };

            var mockGroupDAO = new Mock<IGroup>();
            var mockOrgAdminDAO = new Mock<IOrganizationAdmin>();
            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1 };

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);

            var ex = Assert.Throws<SangamException>(() => groupService.UpdateGroup(groupId, groupMetadata));

            Assert.Equal(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ex.Message);
            Assert.Equal(ErrorResourceCode.ErrorInvalidParameterValue, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public void UpdateGroup_Success_ValidData()
        {
            int groupId = 1;
            var groupMetadata = new GroupMetadata
            {
                GroupName = "Updated_TestGroup",
                OrganizationId = 2
            };

            var mockGroupDAO = new Mock<IGroup>();
            var mockOrgAdminDAO = new Mock<IOrganizationAdmin>();
            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1 };

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);

            groupService.UpdateGroup(groupId, groupMetadata);
            mockDataAccessFactory.Verify(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>()).EditGroupDetails(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()));
        }

        [Fact]
        public void UpdateGroup_CanPerformGroupOperationsFalse_Failure()
        {
            int groupId = 1;
            var groupMetadata = new GroupMetadata
            {
                GroupName = "Updated_TestGroup",
                OrganizationId = 2
            };

            var mockGroupDAO = new Mock<IGroup>();
            var mockOrgAdminDAO = new Mock<IOrganizationAdmin>();
            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1 };

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(false);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);

            var ex = Assert.Throws<SangamException>(() => groupService.UpdateGroup(groupId, groupMetadata));

            Assert.Equal(ex.Message, ErrorResource.ErrorPermissionDeniedForOperation);
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatusCode);
        }

        [Fact]
        public void UpdateGroup_Failure_InvalidGroupName()
        {
            int groupId = 1;
            string GroupName = null;
            var groupMetadata = new GroupMetadata
            {
                GroupName = GroupName,
                OrganizationId = 2
            };

            var mockGroupDAO = new Mock<IGroup>();
            var mockOrgAdminDAO = new Mock<IOrganizationAdmin>();
            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1 };

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);

            var ex = Assert.Throws<SangamException>(() => groupService.UpdateGroup(groupId, groupMetadata));

            Assert.Equal(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(GroupName)), ex.Message);
            Assert.Equal(ErrorResourceCode.ErrorInvalidParameterValue, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public void UpsertUsers_Success()
        {
            var org = TestConstants.GetDefaultOrganization();
            var users = TestConstants.GetUserDtos();
            var mlxUsers = TestConstants.GetDefaultOrgMLXUsers();
            var groupId = 2;
            var apiCaller = 101;

            var mockUserDao = new Mock<IUser>();
            var mockGroupDao = new Mock<IGroup>();

            var courses = new List<CourseInfo>();

            var url = "https://test.blob.core.windows.net/usersbulkoperations/guid";

            // Function: NewAndExistingUsersAsync
            mockDataAccessFactory.Setup(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDao.Object);
            mockUserDao.Setup(m => m.ListUsersAsync(It.IsAny<List<string>>())).ReturnsAsync(mlxUsers);

            mockCloudStorageHelper.Setup(m => m.UploadBlobAsync(
                It.IsAny<string>(),
                MediaTypeNames.Application.Octet,
                It.IsAny<Stream>(),
                Constants.UsersBulkOperationsContainerName,
                It.IsAny<bool>())).ReturnsAsync(url);

            mockAsyncOrchestrator.Setup(m => m.ProcessV2Async(
                mockAddUsersToAGroupAsyncProcessor.Object,
                It.IsAny<AddUsersToAGroupMessage>(),
                AsyncTaskActionType.AddUsersToAGroup,
                It.IsAny<bool>())).ReturnsAsync(string.Empty);

            var result = groupService.UpsertUsersAsync(org, groupId, users, apiCaller: apiCaller, errorLimit: 10, isAsync: true);
            Assert.Equal(TaskStatus.RanToCompletion, result.Status);
        }

        [Fact]
        public async Task UpsertUsers_Failure_InvalidOrganizationAsync()
        {
            var org = TestConstants.GetTestOrganization();
            var users = TestConstants.GetUserDtos();
            var mlxUsers = TestConstants.GetDefaultOrgMLXUsers();
            var groupId = 2;
            var apiCaller = 101;

            var mockUserDao = new Mock<IUser>();

            // Function: NewAndExistingUsersAsync
            mockDataAccessFactory.Setup(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDao.Object);
            mockUserDao.Setup(m => m.ListUsersAsync(It.IsAny<List<string>>())).ReturnsAsync(mlxUsers);

            _ = await Assert.ThrowsAsync<HttpAggregateException>(() => groupService.UpsertUsersAsync(
                org, groupId, users, apiCaller: apiCaller, errorLimit: 10, isAsync: true));
        }

        [Fact]
        public async Task GetGroupAdmins_Success_ValidData()
        {
            int groupId = 2;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var listGroupAdminInfo = new List<GroupAdminInfo>();

            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockGroupDAO.Setup(mock => mock.GetTotalUsersInGroup(It.IsAny<int>())).Returns(1);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>()).GetAdminsOfGroup(It.IsAny<int>())).Returns(listGroupAdminInfo);

            var result = groupService.GetGroupAdmins(groupId);
            Assert.IsType<List<GroupAdminInfo>>(result);
            mockDataAccessFactory.Verify(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>()).GetAdminsOfGroup(It.IsAny<int>()), Times.Once);
        }

        [Fact]
        public async Task GetGroupAdmins_Failure_InvalidGroupId()
        {
            int groupId = 0;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();

            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);

            var ex = Assert.Throws<SangamException>(() => groupService.GetGroupAdmins(groupId));

            Assert.Equal(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ex.Message);
            Assert.Equal(ErrorResourceCode.ErrorInvalidParameterValue, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public async Task GetGroupAdmins_Failure_CanPerformGroupOperationsFalse()
        {
            int groupId = 2;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();

            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(false);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);

            var ex = Assert.Throws<SangamException>(() => groupService.GetGroupAdmins(groupId));

            Assert.Equal(ErrorResource.ErrorPermissionDeniedForOperation, ex.Message);
            Assert.Equal(ErrorResourceCode.ErrorPermissionDeniedForOperation, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatusCode);
        }

        [Fact]
        public async Task AddGroupAdmins_Failure_InvalidGroupId()
        {
            int groupId = 0;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var listGroupAdminInfo = new List<GroupAdminInfo>();
            List<string> contactList = new List<string>();
            contactList.Add("1012640639");
            ContactsDataHolder contactsDataHolder = new ContactsDataHolder();
            contactsDataHolder.Contacts = contactList;

            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);

            var ex = Assert.Throws<SangamException>(() => groupService.AddGroupAdmins(groupId, contactsDataHolder));

            Assert.Equal(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ex.Message);
            Assert.Equal(ErrorResourceCode.ErrorInvalidParameterValue, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public async Task AddGroupAdmins_Success_ValidData()
        {
            int groupId = 2;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var listGroupAdminInfo = new List<GroupAdminInfo>();
            List<string> contactList = new List<string>();
            contactList.Add("1012640639");
            ContactsDataHolder contactsDataHolder = new ContactsDataHolder();
            contactsDataHolder.Contacts = contactList;

            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>()).AddGroupAdmin(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()));

            groupService.AddGroupAdmins(groupId, contactsDataHolder);
            mockDataAccessFactory.Verify(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>()).AddGroupAdmin(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }

        [Fact]
        public async Task AddGroupAdmins_Failure_CanPerformGroupOperationsFalse()
        {
            int groupId = 2;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var listGroupAdminInfo = new List<GroupAdminInfo>();
            List<string> contactList = new List<string>();
            contactList.Add("1012640639");
            ContactsDataHolder contactsDataHolder = new ContactsDataHolder();
            contactsDataHolder.Contacts = contactList;

            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(false);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>()).AddGroupAdmin(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()));

            var ex = Assert.Throws<SangamException>(() => groupService.AddGroupAdmins(groupId, contactsDataHolder));

            Assert.Equal(ErrorResource.ErrorPermissionDeniedForOperation, ex.Message);
            Assert.Equal(ErrorResourceCode.ErrorPermissionDeniedForOperation, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatusCode);
        }

        [Fact]
        public async Task RemoveAdminsFromGroup_Success_ValidData()
        {
            int groupId = 2;
            int userId = 2;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var mockIUser = new Mock<IUser>();
            List<int> userIds = new List<int>();
            for (int i = 500; i <= 1001; i++)
            {
                userIds.Add(i);
            }

            UserIdDataHolder usersToRemove = new UserIdDataHolder()
            {
                Ids = userIds
            };
            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 127 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockIUser.Object);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>()).DeleteGroupAdmin(It.IsAny<int>(), It.IsAny<int>()));
            mockDataAccessFactory.Setup(mock => mock.GetAuditLogInstance(It.IsAny<DatabaseType>()).InsertAuditLog(It.IsAny<AuditLog>())).Returns(1);

            await groupService.RemoveAdminsFromGroupAsync(groupId, usersToRemove, userId);
            mockDataAccessFactory.Verify(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>()).DeleteGroupAdmin(It.IsAny<int>(), It.IsAny<int>()));
        }

        [Fact]
        public async Task RemoveAdminsFromGroup_Failure_InvalidGroupId()
        {
            int groupId = 0;
            int userId = 2;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var mockIUser = new Mock<IUser>();
            List<int> userIds = new List<int>();
            for (int i = 500; i <= 1001; i++)
            {
                userIds.Add(i);
            }

            UserIdDataHolder usersToRemove = new UserIdDataHolder()
            {
                Ids = userIds
            };
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockIUser.Object);

            var ex = await Assert.ThrowsAsync<SangamException>(() => groupService.RemoveAdminsFromGroupAsync(groupId, usersToRemove, userId));

            Assert.Equal(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ex.Message);
            Assert.Equal(ErrorResourceCode.ErrorInvalidParameterValue, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public async Task RemoveAdminsFromGroup_Failure_CanPerformGroupOperationsFalse()
        {
            int groupId = 2;
            int userId = 2;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var mockIUser = new Mock<IUser>();
            List<int> userIds = new List<int>();
            for (int i = 500; i <= 1001; i++)
            {
                userIds.Add(i);
            }

            UserIdDataHolder usersToRemove = new UserIdDataHolder()
            {
                Ids = userIds
            };
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(false);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockIUser.Object);

            var ex = await Assert.ThrowsAsync<SangamException>(() => groupService.RemoveAdminsFromGroupAsync(groupId, usersToRemove, userId));

            Assert.Equal(ErrorResource.ErrorPermissionDeniedForOperation, ex.Message);
            Assert.Equal(ErrorResourceCode.ErrorPermissionDeniedForOperation, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatusCode);
        }

        [Fact]
        public async Task AssignLearningPathCoursesToGroup_Success_ValidData()
        {
            int groupId = 2;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var mockIUser = new Mock<IUser>();
            var mockLearningpathGroup = new Mock<ILearningPathGroup>();
            List<CoursePriorityDataHolder> coursePriorityDataHolders = new List<CoursePriorityDataHolder>();
            CoursePriorityDataHolder coursePriorityDataHolder = new CoursePriorityDataHolder();
            coursePriorityDataHolder.CourseId = 1;
            coursePriorityDataHolder.Priority = CoursePriority.Required;
            coursePriorityDataHolders.Add(coursePriorityDataHolder);
            var learningPathGroupAssigmentRequest = new LearningPathGroupAssigmentRequest();
            var mockLearningPathGroupDAO = new Mock<ILearningPathGroup>();
            var mockLearningPathCourseDAO = new Mock<ILearningPathCourse>();

            List<int> addLearningPathIds = new List<int>();
            for (int i = 500; i <= 700; i++)
            {
                addLearningPathIds.Add(i);
            }

            learningPathGroupAssigmentRequest.AddedLearningPathIds = addLearningPathIds;

            List<int> removeLearningPathIds = new List<int>();
            for (int i = 200; i <= 400; i++)
            {
                removeLearningPathIds.Add(i);
            }

            learningPathGroupAssigmentRequest.RemovedLearningPathIds = removeLearningPathIds;
            learningPathGroupAssigmentRequest.AddedCoursePriorities = coursePriorityDataHolders;
            learningPathGroupAssigmentRequest.UpdatedCoursePriorities = coursePriorityDataHolders;
            learningPathGroupAssigmentRequest.RemovedCourseIds = removeLearningPathIds;

            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 127 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;
            mockDataAccessFactory.Setup(m => m.GetLearningPathGroupInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningpathGroup.Object);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockIUser.Object);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>()).GetGroupOrganizationId(It.IsAny<int>()));
            mockDataAccessFactory.Setup(mock => mock.GetAuditLogInstance(It.IsAny<DatabaseType>()).InsertAuditLog(It.IsAny<AuditLog>())).Returns(1);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);
            mockDataAccessFactory.Setup(m => m.GetOrganizationConfigNewInstance(It.IsAny<int?>()).GetProfileFieldsDefaultNamesAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(new List<string>()));
            mockLearningPathGroupDAO.Setup(m => m.GetAssignedLearningPaths(It.IsAny<int>())).Returns(new List<int>() { 1, 2, 3 });
            mockDataAccessFactory.Setup(m => m.GetLearningPathCourseInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathCourseDAO.Object);
            mockGroupDAO.Setup(m => m.FilterCoursesInCourseIds(It.IsAny<List<int>>(), groupId, It.IsAny<string>(), It.IsAny<HashSet<string>>())).Returns(new List<int>());

            groupService.AssignLearningPathCoursesToGroup(sampleLoggedInSuperAdmin, groupId, learningPathGroupAssigmentRequest);
            mockDataAccessFactory.Verify(m => m.GetLearningPathCourseInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>()));
        }

        [Fact]
        public async Task RemoveCoursesFromGroup_Success_ValidData()
        {
            int groupId = 2;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var mockIUser = new Mock<IUser>();
            var mockLearningpathGroup = new Mock<ILearningPathGroup>();
            var mockLearningPathGroupDAO = new Mock<ILearningPathGroup>();
            var mockLearningPathCourseDAO = new Mock<ILearningPathCourse>();

            List<int> courseIdToRemove = new List<int>();
            for (int i = 200; i <= 400; i++)
            {
                courseIdToRemove.Add(i);
            }

            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 127 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;
            mockDataAccessFactory.Setup(m => m.GetLearningPathGroupInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningpathGroup.Object);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockIUser.Object);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);
            mockLearningPathGroupDAO.Setup(m => m.GetAssignedLearningPaths(It.IsAny<int>())).Returns(new List<int>() { 1, 2, 3 });
            mockDataAccessFactory.Setup(m => m.GetLearningPathCourseInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathCourseDAO.Object);
            mockGroupDAO.Setup(m => m.FilterCoursesInCourseIds(It.IsAny<List<int>>(), groupId, It.IsAny<string>(), It.IsAny<HashSet<string>>())).Returns(new List<int>());
            mockDataAccessFactory.Setup(mock => mock.GetAuditLogInstance(It.IsAny<DatabaseType>()).InsertAuditLog(It.IsAny<AuditLog>())).Returns(1);

            groupService.RemoveCoursesFromGroup(sampleLoggedInSuperAdmin, groupId, courseIdToRemove);
            mockDataAccessFactory.Verify(m => m.GetLearningPathCourseInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>()));
        }

        [Fact]
        public async Task RemoveCoursesFromGroup_Failure_InvalidGroupId()
        {
            int groupId = 0;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var mockIUser = new Mock<IUser>();

            List<int> courseIdToRemove = new List<int>();
            for (int i = 200; i <= 400; i++)
            {
                courseIdToRemove.Add(i);
            }

            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 127 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockIUser.Object);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);

            var ex = Assert.Throws<SangamException>(() => groupService.RemoveCoursesFromGroup(sampleLoggedInSuperAdmin, groupId, courseIdToRemove));

            Assert.Equal(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ex.Message);
            Assert.Equal(ErrorResourceCode.ErrorInvalidParameterValue, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public async Task RemoveCoursesFromGroup_Failure_CanPerformGroupOperationsFalse()
        {
            int groupId = 2;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var mockIUser = new Mock<IUser>();

            List<int> courseIdToRemove = new List<int>();
            for (int i = 200; i <= 400; i++)
            {
                courseIdToRemove.Add(i);
            }

            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 127 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockIUser.Object);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(false);

            var ex = Assert.Throws<SangamException>(() => groupService.RemoveCoursesFromGroup(sampleLoggedInSuperAdmin, groupId, courseIdToRemove));

            Assert.Equal(ErrorResource.ErrorPermissionDeniedForOperation, ex.Message);
            Assert.Equal(ErrorResourceCode.ErrorPermissionDeniedForOperation, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatusCode);
        }

        [Fact]
        public async Task GetGroupRules_Success_ValidData()
        {
            int groupId = 2;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var mockIUser = new Mock<IUser>();
            var mockOrganizationConfig = new Mock<IOrganizationConfigNew>();
            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 127 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;

            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockIUser.Object);
            string groupRules = "{\"Query\":[{\"Field\":\"City\",\"FieldKey\":\"20\",\"Expr\":{\"Operator\":\"or\",\"Operands\":[\"Delhi\",\"Mumbai\"]}},{\"Field\":\"Color\",\"FieldKey\":\"21\",\"Expr\":{\"Operator\":\"or\",\"Operands\":[\"red\",\"yellow\"]}}],\"QueryOp\":\"and\"}";
            mockOrganizationConfig.Setup(mock => mock.GetCustomProfileFieldsAsync(It.IsAny<int>())).Returns(Task.FromResult(new List<ProfileField>() { TestConstants.TestTextfieldType }));
            mockGroupDAO.Setup(mock => mock.GetGroupRules(It.IsAny<int>())).Returns(groupRules);

            var result = groupService.GetGroupRules(groupId);
            Assert.Equal("City", result.Query[0].Field);
            Assert.Equal("20", result.Query[0].FieldKey);
            Assert.Equal("Color", result.Query[1].Field);
            Assert.Equal("21", result.Query[1].FieldKey);
            mockGroupDAO.Verify(m => m.GetGroupRules(It.IsAny<int>()), Times.Once);
        }

        [Fact]
        public async Task GetGroupRules_Failure_InvalidGroupId()
        {
            int groupId = 0;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var mockIUser = new Mock<IUser>();

            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 127 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockIUser.Object);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);

            var ex = Assert.Throws<SangamException>(() => groupService.GetGroupRules(groupId));

            Assert.Equal(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ex.Message);
            Assert.Equal(ErrorResourceCode.ErrorInvalidParameterValue, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public async Task GetGroupRules_Failure_CanPerformGroupOperationsFalse()
        {
            int groupId = 2;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var mockIUser = new Mock<IUser>();

            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 127 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockIUser.Object);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(false);

            var ex = Assert.Throws<SangamException>(() => groupService.GetGroupRules(groupId));

            Assert.Equal(ErrorResource.ErrorPermissionDeniedForOperation, ex.Message);
            Assert.Equal(ErrorResourceCode.ErrorPermissionDeniedForOperation, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatusCode);
        }

        [Fact]
        public async Task GetGroupsSyncStatus_SuccessValidData()
        {
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var mockIUser = new Mock<IUser>();
            var mockIUserStatus = new Mock<IUserStatus>();
            var userStatus = new Microsoft.Learning.Mlx.DataAccess.Entities.UserStatus();

            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 127 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(m => m.GetUserStatusInstance(It.IsAny<DatabaseType>())).Returns(mockIUserStatus.Object);
            mockIUserStatus.Setup(mock => mock.GetUserStatus(It.IsAny<int>())).Returns(userStatus);

            var res = groupService.GetGroupsSyncStatus();
            Assert.Equal("Done", res.ToString());
            mockIUserStatus.Verify(mock => mock.GetUserStatus(It.IsAny<int>()), Times.Once);
        }

        [Fact]
        public async Task SyncGroupsForAdmin_SuccessValidData()
        {
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var mockIUser = new Mock<IUser>();
            var userLoginService = new Mock<IUserLoginService>();

            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 127 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            userLoginService.Setup(m => m.ProcessUserGroupsSyncAction(It.IsAny<int>())).Returns(ProcessingStatus.Started);

            var result = groupService.SyncGroupsForAdmin();
            Assert.Equal("Done", result.ToString());
        }

        [Fact]
        public async Task GetGroupUsersSyncStatus_Success_ValidData()
        {
            int groupId = 2;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var mockIUser = new Mock<IUser>();
            var mockIGroupMapping = new Mock<IGroupMapping>();
            var groupMapping = new GroupMapping();
            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 127 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;

            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockIUser.Object);
            mockDataAccessFactory.Setup(mock => mock.GetGroupMappingInstance(It.IsAny<DatabaseType>())).Returns(mockIGroupMapping.Object);
            mockIGroupMapping.Setup(mock => mock.GetGroupMapping(It.IsAny<int>())).Returns(groupMapping);

            var result = groupService.GetGroupUsersSyncStatus(groupId);
            Assert.Equal("Done", result.ToString());
            mockDataAccessFactory.Verify(mock => mock.GetGroupMappingInstance(It.IsAny<DatabaseType>()), Times.Once);
        }

        [Fact]
        public async Task GetGroupUsersSyncStatus_Failure_InvalidGroupId()
        {
            int groupId = 0;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var mockIUser = new Mock<IUser>();

            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 127 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockIUser.Object);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);

            var ex = Assert.Throws<SangamException>(() => groupService.GetGroupUsersSyncStatus(groupId));

            Assert.Equal(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ex.Message);
            Assert.Equal(ErrorResourceCode.ErrorInvalidParameterValue, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public async Task GetGroupUsersSyncStatus_CanPerformGroupOperationsFalse()
        {
            int groupId = 2;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var mockIUser = new Mock<IUser>();

            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 127 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockIUser.Object);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(false);

            var ex = Assert.Throws<SangamException>(() => groupService.GetGroupUsersSyncStatus(groupId));

            Assert.Equal(ErrorResource.ErrorPermissionDeniedForOperation, ex.Message);
            Assert.Equal(ErrorResourceCode.ErrorPermissionDeniedForOperation, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatusCode);
        }

        [Fact]
        public async Task SyncUsersForGroup_Success_ValidData()
        {
            int groupId = 2;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var mockIUser = new Mock<IUser>();
            var mockIGroupActionPerformedService = new Mock<IGroupActionPerformedService>();
            var sampleLoggedInSuperAdmin = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1, RoleBitmask = 127 };
            defaultContext.Items["ContextCurrentUser"] = sampleLoggedInSuperAdmin;

            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockIUser.Object);

            var result = groupService.SyncUsersForGroup(groupId);
            Assert.Equal("Done", result.ToString());
        }

        [Fact]
        public async Task SyncUsersForGroup_Failure_InvalidGroupId()
        {
            int groupId = 0;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var mockIUser = new Mock<IUser>();

            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockIUser.Object);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);

            var ex = Assert.Throws<SangamException>(() => groupService.SyncUsersForGroup(groupId));

            Assert.Equal(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ex.Message);
            Assert.Equal(ErrorResourceCode.ErrorInvalidParameterValue, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public async Task SyncUsersForGroup_CanPerformGroupOperationsFalse()
        {
            int groupId = 2;
            var mockGroupDAO = new Mock<IGroup>();
            var defaultContext = new DefaultHttpContext();
            var mockIUser = new Mock<IUser>();

            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockIUser.Object);
            mockAccessCheck.Setup(m => m.CanPerformGroupAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(false);

            var ex = Assert.Throws<SangamException>(() => groupService.SyncUsersForGroup(groupId));

            Assert.Equal(ErrorResource.ErrorPermissionDeniedForOperation, ex.Message);
            Assert.Equal(ErrorResourceCode.ErrorPermissionDeniedForOperation, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatusCode);
        }

        [Fact]
        public async Task PrepareCategoryCourseInfoResponse_WithRestrictedGroupTypeDisabledSuccess()
        {
            int categoryId = 1, userId = 10, courseId = 11, groupId = 0;
            var courseMetadata = GetCourseMetadata();

            var homeModel = TestConstants.PrepareHomeModel();
            var homeModelLocalized = TestConstants.PrepareHomeModelLocalized();

            var mockAccessCheck = new Mock<AuthorizationManager>();
            var mockCourse = new Mock<ICourse>();
            var userMock = new Mock<IUser>();
            var mockLearnerAnalyticsDTOList = new Mock<List<LearnerAnalyticsDTO>>();
            var mockIOfferAdmin = new Mock<IOfferAdmin>();

            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL)).Returns(userMock.Object);
            userMock.Setup(mock => mock.Get(userId)).Returns(TestConstants.TestLearner);
            mockCourse.Setup(mock => mock.AddCourse(categoryId, userId, courseMetadata)).Returns(courseId);
            mockDataAccessFactory.Setup(k => k.GetOfferAdminInstance(DatabaseType.MSSQL).GetRestrictedCoursesAsync(groupId)).Returns(Task.FromResult(homeModelLocalized.RestrictedCourseItems));
            mockDataAccessFactory.Setup(mock => mock.GetGlobalConfigInstance().IsRestrictGroupCourseFlagEnabled()).Returns(RestrictedGroupType.Disabled);

            mockDataAccessFactory.Setup(mock => mock.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockIOfferAdmin.Object);
            mockIOfferAdmin.Setup(mock => mock.GetRestrictedCoursesAsync(groupId)).Returns(Task.FromResult(homeModelLocalized.RestrictedCourseItems));

            var result = groupService.PrepareCategoryCourseInfoResponse(homeModel, false);
            Assert.Equal("DummyCategory", result.CategoryList[0].CategoryName);
        }

        [Fact]
        public void PrepareCategoryCourseInfoResponse_WithRestrictedGroupTypeEnabledSuccess()
        {
            int categoryId = 1, userId = 10, courseId = 11, groupId = 0;
            var courseMetadata = GetCourseMetadata();

            var homeModelLocalized = TestConstants.PrepareHomeModelLocalized();
            var homeModel = TestConstants.PrepareHomeModel();

            var mockCourse = new Mock<ICourse>();
            var userMock = new Mock<IUser>();
            var mockIOfferAdmin = new Mock<IOfferAdmin>();

            var defaultContext = new DefaultHttpContext();
            defaultContext.Items[TestConstants.ContextCurrentUser] = new MlxUser { Id = userId, EmailAddress = TestConstants.TestEmail1 };

            mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(defaultContext);

            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(null, DatabaseType.MSSQL)).Returns(userMock.Object);
            userMock.Setup(mock => mock.Get(userId)).Returns(TestConstants.TestLearner);
            mockCourse.Setup(mock => mock.AddCourse(categoryId, userId, courseMetadata)).Returns(courseId);
            mockDataAccessFactory.Setup(k => k.GetOfferAdminInstance(DatabaseType.MSSQL).GetRestrictedCoursesAsync(groupId)).Returns(Task.FromResult(homeModelLocalized.RestrictedCourseItems));
            mockDataAccessFactory.Setup(mock => mock.GetGlobalConfigInstance().IsRestrictGroupCourseFlagEnabled()).Returns(RestrictedGroupType.Enabled);

            mockDataAccessFactory.Setup(mock => mock.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockIOfferAdmin.Object);
            mockIOfferAdmin.Setup(mock => mock.GetRestrictedCoursesAsync(groupId)).Returns(Task.FromResult(homeModelLocalized.RestrictedCourseItems));

            var result = groupService.PrepareCategoryCourseInfoResponse(homeModel, false);
            Assert.Equal("DummyCategory", result.CategoryList[0].CategoryName);
        }

        [Fact]
        public async Task GetCategoriesAndCoursesForGroup_SuccessAsync()
        {
            var homeModel = TestConstants.PrepareHomeModelLocalized();
            var defaultOrg = TestConstants.GetDefaultOrganization();

            Mock<IOfferAdmin> mockIOfferAdmin = new Mock<IOfferAdmin>();
            mockDataAccessFactory.Setup(mock => mock.GetGlobalConfigInstance().IsRestrictGroupCourseFlagEnabled()).Returns(RestrictedGroupType.Disabled);
            mockDataAccessFactory.Setup(mock => mock.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockIOfferAdmin.Object);

            mockIOfferAdmin.Setup(mock => mock.GetOrganizationCategoriesAndCoursesAsync(defaultOrg, true)).ReturnsAsync(homeModel);

            var result = await groupService.GetGroupCategoriesAndCoursesAsync(defaultOrg, 0);

            // Assert
            Assert.IsType<HomeModel>(result);
            Assert.Equal(2, result.Offers.Count);
            Assert.Equal(1, result.Offers[0].Id);
            Assert.Equal(2, result.CourseItems.Count);
            Assert.Equal(1, result.CourseItems[0].Id);
        }

        [Fact]
        public async Task GetGroupCategoriesAndCourses_WhenGlobalContentEnabled_SuccessAsync()
        {
            var defaultHomeModel = TestConstants.DefaultOrgHomeModel();
            var homeModel = TestConstants.PrepareHomeModelLocalized();
            var defaultOrg = TestConstants.GetDefaultOrganization();
            var testOrg = TestConstants.GetTestOrganization();

            Mock<IOfferAdmin> mockIOfferAdmin = new Mock<IOfferAdmin>();

            mockDataAccessFactory.Setup(mock => mock.GetOfferAdminInstance(It.IsAny<DatabaseType>())).Returns(mockIOfferAdmin.Object);
            mockDataAccessFactory.Setup(mock => mock.GetGlobalConfigInstance().IsRestrictGroupCourseFlagEnabled()).Returns(RestrictedGroupType.Disabled);

            mockIOfferAdmin.Setup(mock => mock.GetOrganizationCategoriesAndCoursesAsync(testOrg, true)).ReturnsAsync(homeModel);
            mockIOfferAdmin.Setup(mock => mock.GetOrganizationCategoriesAndCoursesAsync(It.Is<OrganizationDTO>(o => o.Id == TestConstants.DefaultOrganizationId), true)).ReturnsAsync(defaultHomeModel);

            mockConfigHelper.Setup(mock => mock.GetMultiOrgDeployment()).Returns(true);
            mockConfigHelper.Setup(mock => mock.GetGlobalContent()).Returns(true);

            var result = await groupService.GetGroupCategoriesAndCoursesAsync(testOrg, TestConstants.TestOrganizationId);

            // Assert
            Assert.IsType<HomeModel>(result);
            Assert.Equal(3, result.Offers.Count);
            Assert.Equal(4, result.CourseItems.Count);
        }

        [Fact]
        public async Task GenerateGroupNotifications_Success()
        {
            int groupId = 2;

            CourseInfo courseInfo = new CourseInfo();
            courseInfo.CourseIdKey = 1;
            courseInfo.CourseName = TestConstants.Course1.CourseName;
            courseInfo.CoursePriority = "High";
            courseInfo.IsSelected = true;
            courseInfo.ParentId = 2;

            List<CourseInfo> courseList = new List<CourseInfo>();
            courseList.Add(courseInfo);

            var defaultContext = new DefaultHttpContext();
            defaultContext.Items["ContextCurrentUser"] = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1 };
            var mockGroupDAO = new Mock<IGroup>();

            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockGroupDAO.Setup(mock => mock.GetUsersInGroup(It.IsAny<int>())).Returns(It.IsAny<List<int>>());

            groupService.GenerateGroupNotifications(groupId, courseList, 2);
        }

        private CourseMetadata GetCourseMetadata()
        {
            return new CourseMetadata
            {
                ContentLanguage = "en-US",
                ParentCourseId = 4,
                RegCode = "Registration code",
                CourseName = "Microsoft Course",
                CourseRegistrationFlow = CourseRegistrationFlow.SelfSignup,
                Authors = "changedCourse.Authors",
                Skype = "changedCourse.Skype",
                Lync = "Lync",
                EndDate = new System.DateTime(1994, 10, 09).ToString(),
                StartDate = new System.DateTime(1994, 10, 09).ToString(),
                CourseDesc = "Course description.",
                ImgUrl = "https:://CourseIconfile.microsoft.com/",
                CertificateStatus = CertificateStatus.CertificationQuiz,
                CertificateTemplateId = 1,
                LearningFlowType = LearningFlowType.LearningFlowOrderedType
            };
        }
    }
}
