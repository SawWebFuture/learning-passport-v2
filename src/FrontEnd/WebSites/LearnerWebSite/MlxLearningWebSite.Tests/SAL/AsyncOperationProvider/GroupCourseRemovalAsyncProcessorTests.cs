//-------------------------------------------------------------------------------------
// <copyright file="GroupCourseRemovalAsyncProcessorTests.cs" company="Microsoft Corporation">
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
    public class GroupCourseRemovalAsyncProcessorTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly GroupCourseRemovalAsyncProcessor mockGroupCourseRemovalAsyncProcessor;

        public GroupCourseRemovalAsyncProcessorTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockGroupCourseRemovalAsyncProcessor = new GroupCourseRemovalAsyncProcessor(new Mock<ILogger<GroupCourseRemovalAsyncProcessor>>().Object, mockDataAccessFactory.Object);
        }

        [Fact]
        public async Task ProcessCourseRemoval_In_Group()
        {
            var mockGroupDAO = new Mock<IGroup>();
            var mockCourseDAO = new Mock<ICourse>();
            var mockLearningPathUserDAO = new Mock<ILearningPathUser>();
            var mockLearningPathCourseDAO = new Mock<ILearningPathCourse>();
            var mockCourseUserDAO = new Mock<ICourseUser>();

            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathUserDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathCourseInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathCourseDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetCourseUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockCourseUserDAO.Object);

            mockGroupDAO.Setup(mock => mock.GetTotalUsersInGroup(It.IsAny<int>())).Returns(25000);
            List<int> sampleUserIds = new List<int>();
            for (int i = 1; i <= 5000; i++)
            {
                sampleUserIds.Add(i);
            }

            mockGroupDAO.Setup(mock => mock.GetUsersInGroup(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(sampleUserIds);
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
            mockGroupDAO.Setup(mock => mock.GetAdminEnrollSelfEnrollCoursesAssignedToGroups(It.IsAny<HashSet<int>>())).Returns(new HashSet<int>() { 3, 4 });
            mockCourseUserDAO.Setup(mock => mock.RemoveUserFromCourse(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(0);
            mockCourseDAO.Setup(mock => mock.FilterAdminEnrollSelfEnrollCourses(It.IsAny<HashSet<int>>())).Returns(new HashSet<int>() { 1, 2, 3, 4 });

            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.RemoveCoursesFromGroup,
                Content = JsonConvert.SerializeObject(new GroupCourseRemovalMessage
                {
                    CurrentUserId = 99999,
                    GroupId = 1,
                    CourseIdsToRemove = new List<int>() { 1, 2, 3, 4 }
                })
            };

            await mockGroupCourseRemovalAsyncProcessor.ExecuteAsync(queueMessage);

            mockGroupDAO.Verify(mock => mock.GetTotalUsersInGroup(1), Times.Once);
            mockCourseDAO.Verify(mock => mock.FilterAdminEnrollSelfEnrollCourses(new HashSet<int>() { 1, 2, 3, 4 }), Times.Once);
            mockGroupDAO.Verify(mock => mock.GetUsersInGroup(1, It.IsAny<int>(), AppConstants.ContentDeassignmentBatchSize), Times.Exactly(5));
            mockGroupDAO.Verify(mock => mock.GetGroupsForUser(It.IsAny<int>()), Times.Exactly(25000));
            mockGroupDAO.Verify(mock => mock.GetAdminEnrollSelfEnrollCoursesAssignedToGroups(It.IsAny<HashSet<int>>()), Times.Exactly(25000));
            for (int i = 1; i <= 2; i++)
            {
                mockCourseUserDAO.Verify(mock => mock.RemoveUserFromCourse(i, It.IsAny<int>(), 99999), Times.Exactly(25000));
            }
        }
    }
}