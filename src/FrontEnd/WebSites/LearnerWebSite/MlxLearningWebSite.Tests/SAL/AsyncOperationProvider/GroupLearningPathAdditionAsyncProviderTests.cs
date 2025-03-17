// ***********************************************************************************
// <copyright file="GroupLearningPathAdditionAsyncProviderTests.cs" company="Microsoft Corporation">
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
    /// Unit tests for GroupLearningPathAdditionAsyncProvider class.
    /// </summary>
    public class GroupLearningPathAdditionAsyncProviderTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly GroupLearningPathUpdationAsyncProcessor mockGroupLearningPathAdditionAsyncProcessor;

        public GroupLearningPathAdditionAsyncProviderTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockGroupLearningPathAdditionAsyncProcessor = new GroupLearningPathUpdationAsyncProcessor(new Mock<ILogger<GroupLearningPathUpdationAsyncProcessor>>().Object, mockDataAccessFactory.Object);
        }

        [Fact]
        public async Task ProcessGroupLearningPathAssignment_Valid_Method_Invoke()
        {
            var mockGroupDAO = new Mock<IGroup>();
            var mockCourseDAO = new Mock<ICourse>();
            var mockLearningPathUserDAO = new Mock<ILearningPathUser>();
            var mockLearningPathCourseDAO = new Mock<ILearningPathCourse>();
            var mockCourseUserDAO = new Mock<ICourseUser>();
            var mockLearningPathGroupDAO = new Mock<ILearningPathGroup>();

            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathUserDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathGroupInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathGroupDAO.Object);

            mockGroupDAO.Setup(mock => mock.GetTotalUsersInGroup(It.IsAny<int>())).Returns(25000);
            List<int> sampleUserIds = new List<int>();
            for (int i = 1; i <= 5000; i++)
            {
                sampleUserIds.Add(i);
            }

            mockGroupDAO.Setup(mock => mock.GetUsersInGroup(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(sampleUserIds);
            mockGroupDAO.Setup(mock => mock.GetGroupsForUser(It.IsAny<int>())).Returns(new List<GroupInfo>()
            {
                new GroupInfo()
                {
                    GroupId = 2,
                    GroupName = "testgroup1",
                    GroupDescription = "testgroup1",
                    GroupType = GroupType.Default.ToString()
                },
                new GroupInfo()
                {
                    GroupId = 3,
                    GroupName = "testgroup2",
                    GroupDescription = "testgroup2",
                    GroupType = GroupType.Default.ToString()
                }
            });

            mockLearningPathGroupDAO.Setup(mock => mock.GetAssignedLearningPaths(It.IsAny<int>())).Returns(new HashSet<int>() { });
            mockLearningPathUserDAO.Setup(mock => mock.RemoveLearningPathsUser(It.IsAny<int>(), It.IsAny<HashSet<int>>()))
            .Callback(() =>
            {
            });

            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.UpdateLearningPathsInGroup,
                Content = JsonConvert.SerializeObject(new GroupLearningPathUpdationMessage
                {
                    GroupId = 1,
                    AdminUserId = 1,
                    OrganizationId = 1,
                    LearningPathIdsAdded = new List<int>(),
                    LearningPathIdsRemoved = new List<int>() { 1, 2, 3, 4 },
                    CourseIdsToRemove = new List<int>()
                })
            };

            await mockGroupLearningPathAdditionAsyncProcessor.ExecuteAsync(queueMessage);

            mockLearningPathGroupDAO.Verify(mock => mock.AddLearningPathsToGroupUsers(1, 1, 1, It.IsAny<List<int>>()), Times.Never());
            mockGroupDAO.Verify(mock => mock.GetUsersInGroup(1, It.IsAny<int>(), AppConstants.ContentDeassignmentBatchSize), Times.Exactly(5));
            mockGroupDAO.Verify(mock => mock.GetGroupsForUser(It.IsAny<int>()), Times.Exactly(25000));
            mockLearningPathGroupDAO.Verify(mock => mock.GetAssignedLearningPaths(It.IsAny<HashSet<int>>()), Times.Exactly(25000));
            mockLearningPathUserDAO.Verify(mock => mock.RemoveLearningPathsUser(It.IsAny<int>(), new HashSet<int>() { 1, 2, 3, 4 }), Times.Exactly(25000));
        }
    }
}