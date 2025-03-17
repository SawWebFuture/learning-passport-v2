//-------------------------------------------------------------------------------------
// <copyright file="LearningPathCourseRemovalAsyncProcessorTests.cs" company="Microsoft Corporation">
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
    /// Unit tests for LearningPathCourseRemovalAsyncProcessor class.
    /// </summary>
    public class LearningPathCourseRemovalAsyncProcessorTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly LearningPathCourseRemovalAsyncProcessor mockLearningPathCourseRemovalAsyncProcessor;

        public LearningPathCourseRemovalAsyncProcessorTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockLearningPathCourseRemovalAsyncProcessor = new LearningPathCourseRemovalAsyncProcessor(new Mock<ILogger<LearningPathCourseRemovalAsyncProcessor>>().Object, mockDataAccessFactory.Object);
        }

        [Fact]
        public async Task ProcessCourseRemoval_In_LearningPath()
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

            List<User> sampleUsers = new List<User>();
            for (int i = 1; i <= 5000; i++)
            {
                sampleUsers.Add(new User()
                {
                    Id = i
                });
            }

            mockLearningPathUserDAO.Setup(mock => mock.GetUsersCountInLearningPath(It.IsAny<int>())).Returns(25000);
            mockLearningPathUserDAO.Setup(mock => mock.GetLearningPathUsers(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(sampleUsers);         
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
                Content = JsonConvert.SerializeObject(new LearningPathCourseRemovalMessage
                {
                    CurrentUserId = 99999,
                    LearningPathId = 1,
                    CourseIdsRemoved = new List<int>() { 1, 2, 3, 4 }
                })
            };

            await mockLearningPathCourseRemovalAsyncProcessor.ExecuteAsync(queueMessage);

            mockLearningPathUserDAO.Verify(mock => mock.GetUsersCountInLearningPath(1), Times.Once);
            mockCourseDAO.Verify(mock => mock.FilterAdminEnrollSelfEnrollCourses(new HashSet<int>() { 1, 2, 3, 4 }), Times.Once);
            mockLearningPathUserDAO.Verify(mock => mock.GetLearningPathUsers(1, It.IsAny<int>(), AppConstants.ContentDeassignmentBatchSize), Times.Exactly(5));
            mockGroupDAO.Verify(mock => mock.GetGroupsForUser(It.IsAny<int>()), Times.Exactly(25000));
            mockGroupDAO.Verify(mock => mock.GetAdminEnrollSelfEnrollCoursesAssignedToGroups(It.IsAny<HashSet<int>>()), Times.Exactly(25000));
            for (int i = 1; i <= 2; i++)
            {
                mockCourseUserDAO.Verify(mock => mock.RemoveUserFromCourse(i, It.IsAny<int>(), 99999), Times.Exactly(25000));
            }
        }     
    }
}