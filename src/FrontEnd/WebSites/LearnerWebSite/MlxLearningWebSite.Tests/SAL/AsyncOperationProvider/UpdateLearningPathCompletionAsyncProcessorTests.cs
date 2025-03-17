// ***********************************************************************************
// <copyright file="UpdateLearningPathCompletionAsyncProcessorTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.SAL.AsyncOperationProvider
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Moq;
    using Newtonsoft.Json;
    using Xunit;

    /// <summary>
    /// Unit tests for UpdateLearningPathCompletionAsyncProcessorTests class.
    /// </summary>
    public class UpdateLearningPathCompletionAsyncProcessorTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;
        private readonly Mock<ILearningPathLearnerServiceInternal> mockLearningPathLearnerService;
        private readonly LearningPathCompletionUpdateAsyncProcessor updateLearningPathCompletionAsyncProcessor;

        public UpdateLearningPathCompletionAsyncProcessorTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockLearningPathLearnerService = new Mock<ILearningPathLearnerServiceInternal>();
            updateLearningPathCompletionAsyncProcessor = new LearningPathCompletionUpdateAsyncProcessor(new Mock<ILogger<LearningPathCompletionUpdateAsyncProcessor>>().Object, mockDataAccessFactory.Object, mockLearningPathLearnerService.Object);
        }

        [Fact]
        public async Task ProcessUpdateLearningPathCompletion_Valid_Method_Invoke()
        {
            var mockCourseDao = new Mock<ICourse>();
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDao.Object);

            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.LearningPathCompletion,
                Content = JsonConvert.SerializeObject(new UpdateLearningPathCompletionMessage
                {
                    UserId = 1,
                    ParentCourseId = 1,
                    EmailAddress = TestConstants.TestEmail1
                })
            };

            await updateLearningPathCompletionAsyncProcessor.ExecuteAsync(queueMessage);

            mockCourseDao.Verify(mock => mock.UpdateLearningPathCompletionStatus(1, 1), Times.Once());
            mockLearningPathLearnerService.Verify(mock => mock.EnsureCompletionAndUpdateAllCertificatesApplicableAsync(1, TestConstants.TestEmail1, 1, It.IsAny<string>(), It.IsAny<int?>()), Times.Once());
        }
    }
}
