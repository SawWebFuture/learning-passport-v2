// ***********************************************************************************
// <copyright file="CourseCertificateGenerationAsyncProcessorTests.cs" company="Microsoft Corporation">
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
    /// Unit tests for CourseCertificateGenerationAsyncProcessor class.
    /// </summary>
    public class CourseCertificateGenerationAsyncProcessorTests
    {
        private readonly Mock<ICertificateServiceInternal> mockCertificateService;
        private readonly CourseCertificateGenerationAsyncProcessor courseCertificateGenerationAsyncProcessor;

        public CourseCertificateGenerationAsyncProcessorTests()
        {
            mockCertificateService = new Mock<ICertificateServiceInternal>();
            courseCertificateGenerationAsyncProcessor = new CourseCertificateGenerationAsyncProcessor(new Mock<ILogger<CourseCertificateGenerationAsyncProcessor>>().Object, mockCertificateService.Object);
        }

        [Fact]
        public async Task ProcessCourseCertificateGeneration_Valid_Method_Invoke()
        {
            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.CourseCertificateGeneration,
                Content = JsonConvert.SerializeObject(new CourseCertificateGenerationMessage
                {
                    UserContact = TestConstants.TestEmail1,
                    CourseId = 1,
                    CertificateEligibilityCriteria = CertificateStatus.CertificationQuiz,
                    AverageExamScore = 90,
                    MaximumExamScore = 100,
                    CertificateDateTime = DateTime.UtcNow,
                    CurrentCertificateUrl = string.Empty
                })
            };

            await courseCertificateGenerationAsyncProcessor.ExecuteAsync(queueMessage);

            mockCertificateService.Verify(mock => mock.GenerateCourseCertificateAsync(TestConstants.TestEmail1, 1, CertificateStatus.CertificationQuiz, It.IsAny<LearnerCourseCertificateProgress>()), Times.Once());
        }
    }
}
