// ***********************************************************************************
// <copyright file="LearningPathCourseAssignmentAsyncProviderTests.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Moq;
    using Newtonsoft.Json;
    using Xunit;

    /// <summary>
    /// Unit tests for LearningPathCourseAssignmentAsyncProvider class.
    /// </summary>
    public class LearningPathCourseAssignmentAsyncProviderTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly LearningPathCourseAssignmentAsyncProcessor mockLearningPathCourseAssignmentAsyncProcessor;

        public LearningPathCourseAssignmentAsyncProviderTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockLearningPathCourseAssignmentAsyncProcessor = new LearningPathCourseAssignmentAsyncProcessor(new Mock<ILogger<LearningPathCourseAssignmentAsyncProcessor>>().Object, mockDataAccessFactory.Object);
        }

        [Fact]
        public async Task ProcessLearningPathCourseAssignment_Valid_Method_Invoke()
        {
            var mockLearningPathUserDAO = new Mock<ILearningPathUser>();
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathUserDAO.Object);
            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.LearningPathCourseAddition,
                Content = JsonConvert.SerializeObject(new LearningPathCourseAdditionMessage
                {
                    AdminUserId = 1,
                    LearningPathId = 1,
                    OrgId = 1,
                    CourseIds = new List<int>()
                })
            };

            await mockLearningPathCourseAssignmentAsyncProcessor.ExecuteAsync(queueMessage);
            mockLearningPathUserDAO.Verify(mock => mock.AddCourseMappingForLearningPathUsers(1, 1, 1, It.IsAny<List<int>>()), Times.Once());
        }
    }
}
