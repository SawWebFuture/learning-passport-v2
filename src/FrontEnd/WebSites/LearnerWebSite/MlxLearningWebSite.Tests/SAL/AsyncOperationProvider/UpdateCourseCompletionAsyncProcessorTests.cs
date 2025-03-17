// ***********************************************************************************
// <copyright file="UpdateCourseCompletionAsyncProcessorTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.SAL.AsyncOperationProvider
{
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
    /// Unit tests for UpdateCourseCompletionAsyncProcessor class.
    /// </summary>
    public class UpdateCourseCompletionAsyncProcessorTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;
        private readonly CourseCompletionUpdateAsyncProcessor updateCourseCompletionAsyncProcessor;

        public UpdateCourseCompletionAsyncProcessorTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            updateCourseCompletionAsyncProcessor = new CourseCompletionUpdateAsyncProcessor(new Mock<ILogger<CourseCompletionUpdateAsyncProcessor>>().Object, mockDataAccessFactory.Object);
        }

        [Fact]
        public async Task ProcessUpdateCourseCompletion_Valid_Method_Invoke()
        {
            var mockLCADao = new Mock<ILearnerCourseActivity>();
            mockDataAccessFactory.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLCADao.Object);
            
            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.CourseCompletionUpdate,
                Content = JsonConvert.SerializeObject(new UpdateCourseCompletionMessage
                {
                    CourseId = 1
                })
            };

            await updateCourseCompletionAsyncProcessor.ExecuteAsync(queueMessage);
            mockLCADao.Verify(mock => mock.UpdateCourseCompletionStatus(1, 0), Times.Once());
        }
    }
}
