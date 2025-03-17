// ***********************************************************************************
// <copyright file="GroupCourseAdditionAsyncProviderTests.cs" company="Microsoft Corporation">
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
    /// Unit tests for GroupCourseAdditionAsyncProvider class.
    /// </summary>
    public class GroupCourseAdditionAsyncProvidertests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly GroupCourseUserAdditionAsyncProcessor mockGroupCourseAdditionAsyncProcessor;

        public GroupCourseAdditionAsyncProvidertests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockGroupCourseAdditionAsyncProcessor = new GroupCourseUserAdditionAsyncProcessor(new Mock<ILogger<GroupCourseUserAdditionAsyncProcessor>>().Object, mockDataAccessFactory.Object);
        }

        [Fact]
        public async Task ProcessGroupCourseAssignment_Valid_Method_Invoke()
        {
            var mockGroupDAO = new Mock<IGroup>();
            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.AddCoursesToGroup,
                Content = JsonConvert.SerializeObject(new GroupCourseUserAdditionMessage
                {
                    GroupId = 1,
                    AdminUserId = 1,
                    CourseIds = new List<int>()
                })
            };

            await mockGroupCourseAdditionAsyncProcessor.ExecuteAsync(queueMessage);
            mockGroupDAO.Verify(mock => mock.AssignCoursesToGroupUsers(1, It.IsAny<string>(), 1), Times.Once());
        }
    }
}
