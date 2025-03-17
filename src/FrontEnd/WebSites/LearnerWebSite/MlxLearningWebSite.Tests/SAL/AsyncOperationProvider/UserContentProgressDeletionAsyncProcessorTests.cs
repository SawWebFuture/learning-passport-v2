// ***********************************************************************************
// <copyright file="UserContentProgressDeletionAsyncProcessorTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.SAL.AsyncOperationProvider
{
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Moq;
    using Newtonsoft.Json;
    using Xunit;

    /// <summary>
    /// Unit tests for UserContentProgressDeletionAsyncProcessor class.
    /// </summary>
    public class UserContentProgressDeletionAsyncProcessorTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly UserContentProgressDeletionAsyncProcessor mockUserContentProgressDeletionAsyncProcessor;

        public UserContentProgressDeletionAsyncProcessorTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockUserContentProgressDeletionAsyncProcessor = new UserContentProgressDeletionAsyncProcessor(new Mock<ILogger<UserContentProgressDeletionAsyncProcessor>>().Object, mockDataAccessFactory.Object);
        }

        [Fact]
        public async Task ProcessUserContentProgressDeletion()
        {
            var mockUserProgressDAO = new Mock<IUserProgress>();

            mockDataAccessFactory.Setup(mock => mock.GetUserContentProgressInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserProgressDAO.Object);

            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.SmartGroupUserUpdation,
                Content = JsonConvert.SerializeObject(new UserContentProgressDeletionMessage
                {
                    CurrentUserId = 1,
                    UserContact = "test@gmail.com",
                    ContentId = 1,
                    IsLearningPath = false
                })
            };

            await mockUserContentProgressDeletionAsyncProcessor.ExecuteAsync(queueMessage);

            mockUserProgressDAO.Verify(mock => mock.DeleteProgressUserAsync(1, "test@gmail.com", false, 1), Times.Once);         
        }
    }
}