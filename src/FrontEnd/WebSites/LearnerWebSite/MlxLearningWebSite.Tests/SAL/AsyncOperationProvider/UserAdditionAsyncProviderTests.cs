// ***********************************************************************************
// <copyright file="UserAdditionAsyncProviderTests.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Moq;
    using Newtonsoft.Json;
    using Xunit;

    /// <summary>
    /// Unit tests for UserAdditionAsyncProvider class.
    /// </summary>
    public class UserAdditionAsyncProviderTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly UserAdditionAsyncProcessor mockUserAdditionAsyncProcessor;

        public UserAdditionAsyncProviderTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockUserAdditionAsyncProcessor = new UserAdditionAsyncProcessor(new Mock<ILogger<UserAdditionAsyncProcessor>>().Object, mockDataAccessFactory.Object);
        }

        [Fact]
        public async Task ProcessUserAddition_In_Group()
        {
            var mockGroupDAO = new Mock<IGroup>();
            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.AddUsers,
                Content = JsonConvert.SerializeObject(new UserAdditionMessage
                {
                    AdminUserId = 1,
                    GroupId = 1,
                    UserList = new List<CsvUserData>()
                })
            };

            await mockUserAdditionAsyncProcessor.ExecuteAsync(queueMessage);
            mockGroupDAO.Verify(mock => mock.ImportUsersIntoGroup(1, It.IsAny<string>(), 1, 1), Times.Once());
        }

        [Fact]
        public async Task ProcessUserAddition_In_AllUser()
        {
            var mockUserDAO = new Mock<IUser>();
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);
            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.AddUsers,
                Content = JsonConvert.SerializeObject(new UserAdditionMessage
                {
                    AdminUserId = 1,
                    UserList = new List<CsvUserData>()
                })
            };

            await mockUserAdditionAsyncProcessor.ExecuteAsync(queueMessage);
            mockUserDAO.Verify(mock => mock.AddOrUpdateUsers(It.IsAny<List<CsvUserData>>(), 1), Times.Once());
        }
    }
}
