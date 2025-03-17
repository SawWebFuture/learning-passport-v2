// ***********************************************************************************
// <copyright file="LearningPathCertificateGenerationAsyncProcessorTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.SAL.AsyncOperationProvider
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Moq;
    using Newtonsoft.Json;
    using Xunit;

    /// <summary>
    /// Unit tests for LearningPathCertificateGenerationAsyncProcessor class.
    /// </summary>
    public class LearningPathCertificateGenerationAsyncProcessorTests
    {
        private readonly Mock<ICertificateServiceInternal> mockCertificateService;
        private readonly LearningPathCertificateGenerationAsyncProcessor learningPathCertificateGenerationAsyncProcessor;

        public LearningPathCertificateGenerationAsyncProcessorTests()
        {
            mockCertificateService = new Mock<ICertificateServiceInternal>();
            learningPathCertificateGenerationAsyncProcessor = new LearningPathCertificateGenerationAsyncProcessor(new Mock<ILogger<LearningPathCertificateGenerationAsyncProcessor>>().Object, mockCertificateService.Object);
        }

        [Fact]
        public async Task ProcessLearningPathCertificateGeneration_Valid_Method_Invoke()
        {
            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.LearningPathCertificateGeneration,
                Content = JsonConvert.SerializeObject(new LearningPathCertificateGenerationMessage
                {
                    UserContact = TestConstants.TestEmail1,
                    LearningPathId = 1,
                    CertificateDateTime = DateTime.UtcNow,
                    CurrentCertificateUrl = string.Empty,
                    CurrentLanguageCode = "en-US"
                })
            };

            await learningPathCertificateGenerationAsyncProcessor.ExecuteAsync(queueMessage);

            mockCertificateService.Verify(mock => mock.GenerateLearningPathCertificateAsync(TestConstants.TestEmail1, 1, It.IsAny<LearningPathUserCertificate>(), "en-US"), Times.Once());
        }
    }
}
