// ***********************************************************************************
// <copyright file="SmartGroupUserUpdationAsyncProviderTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.SAL.AsyncOperationProvider
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;

    using Moq;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    using Xunit;

    /// <summary>
    /// Unit tests for SmartGroupUserUpdationAsyncProvider class.
    /// </summary>
    public class SmartGroupUserUpdationAsyncProviderTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;
        private readonly Mock<SmartGroupOperationHelper> mockSmartGroupOperationHelper;

        private readonly SmartGroupUserUpdationAsyncProcessor mockSmartGroupUserUpdationAsyncProcessor;

        public SmartGroupUserUpdationAsyncProviderTests()
        {
            var mockLogger = new Mock<ILogger<SmartGroupUserUpdationAsyncProcessor>>();
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockSmartGroupOperationHelper = new Mock<SmartGroupOperationHelper>(new Mock<ILogger<SmartGroupOperationHelper>>().Object, mockDataAccessFactory.Object);
            mockSmartGroupUserUpdationAsyncProcessor = new SmartGroupUserUpdationAsyncProcessor(mockLogger.Object, mockDataAccessFactory.Object, mockSmartGroupOperationHelper.Object);
        }

        [Fact]
        public async Task ProcessSmartGroupUserUpdation_With_RuleJson_Valid_Invoke()
        {
            var mockUserDAO = new Mock<IUser>();
            var mockGroupDAO = new Mock<IGroup>();
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);

            List<ExtendedGroupUser> groupUsers = new List<ExtendedGroupUser>()
            {
                new ExtendedGroupUser
                {
                    Id = 1,
                    Name = string.Empty,
                    ContactInfo = string.Empty,
                    Status = string.Empty,
                    CustomProfileFields = string.Empty,
                    CustomProfile = new JObject(),
                    CustomProfileKeys = new List<string>(),
                }
            };
            mockUserDAO.Setup(mock => mock.GetOrderedUsers(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(groupUsers);
            mockUserDAO.Setup(mock => mock.RuleBasedUserFiltration(It.IsAny<List<ExtendedGroupUser>>(), It.IsAny<string>())).Returns(groupUsers);

            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.SmartGroupUserUpdation,
                Content = JsonConvert.SerializeObject(new SmartGroupUserAdditionDeletionMessage
                {
                    CreatorId = 1,
                    RulesJsonString = "...",
                    GroupId = 1,
                    OrgId = 1,
                    FirstRowIndex = 1,
                    PageSize = 1,
                    UserAdditionScenario = "CREATE_GROUP"
                })
            };

            await mockSmartGroupUserUpdationAsyncProcessor.ExecuteAsync(queueMessage);
            mockSmartGroupOperationHelper.Verify(mock => mock.UpdateSmartGroupToUsers(It.IsAny<SmartGroupUserAdditionDeletionMessage>(), It.IsAny<int>()), Times.Once);
        }

        [Fact]
        public async Task ProcessSmartGroupUserUpdation_Without_RuleJson_Valid_Invoke()
        {
            var mockUserDAO = new Mock<IUser>();
            var mockOrganizationConfigDAO = new Mock<IOrganizationConfigNew>();
            MLXUser user = TestConstants.TestLearner;
            user.CustomProfileFields = JsonConvert.SerializeObject(new JObject());

            mockUserDAO.Setup(mock => mock.GetUserBasedOnContactAsync(It.IsAny<string>())).Returns(Task.FromResult(user));
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);

            mockOrganizationConfigDAO.Setup(mock => mock.GetProfileFieldsAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(new List<ProfileField>()));
            mockDataAccessFactory.Setup(mock => mock.GetOrganizationConfigNewInstance(It.IsAny<int?>())).Returns(mockOrganizationConfigDAO.Object);

            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.SmartGroupUserUpdation,
                Content = JsonConvert.SerializeObject(new SmartGroupUserAdditionDeletionMessage
                {
                    CreatorId = 1,
                    UserContacts = new List<string>() { TestConstants.TestEmail1 }
                })
            };

            await mockSmartGroupUserUpdationAsyncProcessor.ExecuteAsync(queueMessage);
            mockSmartGroupOperationHelper.Verify(mock => mock.UpdateUserToSmartGroups(It.IsAny<MLXUser>(), 1, It.IsAny<int>(), false), Times.Once);
        }
    }
}
