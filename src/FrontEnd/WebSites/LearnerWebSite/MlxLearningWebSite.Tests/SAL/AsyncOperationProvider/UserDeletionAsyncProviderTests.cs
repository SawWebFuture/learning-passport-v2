// ***********************************************************************************
// <copyright file="UserDeletionAsyncProviderTests.cs" company="Microsoft Corporation">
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
    /// Unit tests for UserDeletionAsyncProvider class.
    /// </summary>
    public class UserDeletionAsyncProviderTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly UserDeletionAsyncProcessor mockUserDeletionAsyncProcessor;

        public UserDeletionAsyncProviderTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockUserDeletionAsyncProcessor = new UserDeletionAsyncProcessor(new Mock<ILogger<UserDeletionAsyncProcessor>>().Object, mockDataAccessFactory.Object);
        }

        [Fact]
        public async Task ProcessUserDeletion_Valid_Method_Invoke()
        {
            var mockUserDAO = new Mock<IUser>();
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);
            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.DeleteUsers,
                Content = JsonConvert.SerializeObject(new UserDeletionMessage
                {
                    AdminUserId = 1,
                    UserIds = new List<int>()
                })
            };

            await mockUserDeletionAsyncProcessor.ExecuteAsync(queueMessage);
            mockUserDAO.Verify(mock => mock.DeleteUsersAsync(1, string.Empty, false), Times.Once());
        }
    }
}
