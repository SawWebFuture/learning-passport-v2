//-------------------------------------------------------------------------------------
// <copyright file="GroupUserRemovalAsyncProcessorTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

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
    public class GroupUserRemovalAsyncProcessorTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly GroupUserRemovalAsyncProcessor mockGroupUserRemovalAsyncProcessor;

        public GroupUserRemovalAsyncProcessorTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockGroupUserRemovalAsyncProcessor = new GroupUserRemovalAsyncProcessor(new Mock<ILogger<GroupUserRemovalAsyncProcessor>>().Object, mockDataAccessFactory.Object);
        }

        [Fact]
        public async Task ProcessUserRemoval_In_Group()
        {
            var mockGroupDAO = new Mock<IGroup>();
            var mockCourseDAO = new Mock<ICourse>();
            var mockLearningPathUserDAO = new Mock<ILearningPathUser>();
            var mockLearningPathCourseDAO = new Mock<ILearningPathCourse>();
            var mockLearningPathGroupDAO = new Mock<ILearningPathGroup>();
            var mockCourseUserDAO = new Mock<ICourseUser>();

            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathUserDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathCourseInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathCourseDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetCourseUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockCourseUserDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathGroupInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathGroupDAO.Object);

            List<int> sampleUserIds = new List<int>();
            for (int i = 1; i <= 100; i++)
            {
                sampleUserIds.Add(i);
            }

            mockLearningPathGroupDAO.Setup(mock => mock.GetAssignedLearningPaths(It.IsAny<int>())).Returns(new HashSet<int>() { 1, 2, 3, 4 });
            mockLearningPathGroupDAO.Setup(mock => mock.GetAssignedLearningPaths(It.IsAny<HashSet<int>>())).Returns(new HashSet<int>() { });

            mockLearningPathUserDAO.Setup(mock => mock.RemoveLearningPathsUser(It.IsAny<int>(), It.IsAny<HashSet<int>>()))
            .Callback(() =>
            {
            });

            mockLearningPathUserDAO.Setup(mock => mock.GetUserLearningPaths(It.IsAny<int>())).Returns(new HashSet<int>());
            mockLearningPathCourseDAO.Setup(mock => mock.GetLearningPathCourses(It.IsAny<int>())).Returns(new HashSet<LearningPathCourse>());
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
            mockGroupDAO.Setup(mock => mock.GetAdminEnrollSelfEnrollCoursesAssignedToGroups(It.IsAny<HashSet<int>>())).Returns(new HashSet<int>() { 1, 2, 3, 4 });
            mockCourseUserDAO.Setup(mock => mock.RemoveUserFromCourse(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(0);

            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.RemoveUsersFromGroup,
                Content = JsonConvert.SerializeObject(new GroupUserRemovalMessage
                {
                    CurrentUserId = 99999,
                    GroupId = 1,
                    UserIds = sampleUserIds
                })
            };

            await mockGroupUserRemovalAsyncProcessor.ExecuteAsync(queueMessage);

            mockLearningPathGroupDAO.Verify(mock => mock.GetAssignedLearningPaths(1), Times.Once);
            mockLearningPathGroupDAO.Verify(mock => mock.GetAssignedLearningPaths(new HashSet<int>() { 2, 3 }), Times.Exactly(100));
            mockGroupDAO.Verify(mock => mock.GetGroupsForUser(It.IsAny<int>()), Times.Exactly(100));
            mockGroupDAO.Verify(mock => mock.GetAdminEnrollSelfEnrollCoursesAssignedToGroups(It.IsAny<HashSet<int>>()), Times.Exactly(101));
            mockCourseUserDAO.Verify(mock => mock.RemoveUserFromCourse(It.IsAny<int>(), It.IsAny<int>(), 99999), Times.Never);
            mockLearningPathUserDAO.Verify(mock => mock.RemoveLearningPathsUser(It.IsAny<int>(), new HashSet<int>() { 1, 2, 3, 4 }), Times.Exactly(100));
        }
    }
}