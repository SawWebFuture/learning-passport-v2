// ***********************************************************************************
// <copyright file="CertificateResetAsyncProcessorTests.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for CertificateResetAsyncProcessor class.
    /// </summary>
    public class CertificateResetAsyncProcessorTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;
        private readonly CertificateResetAsyncProcessor certificateResetAsyncProcessor;

        public CertificateResetAsyncProcessorTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            certificateResetAsyncProcessor = new CertificateResetAsyncProcessor(new Mock<ILogger<CertificateResetAsyncProcessor>>().Object, mockDataAccessFactory.Object);
        }

        [Fact]
        public async Task ProcessCertificateReset_Valid_Method_Invoke()
        {
            var mockLCADao = new Mock<ILearnerCourseActivity>();
            mockDataAccessFactory.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLCADao.Object);
            await certificateResetAsyncProcessor.ExecuteAsync(new AsyncTaskExecutorMessage());
            mockLCADao.Verify(mock => mock.MarkLearnerCertificatesDirty(), Times.Once());
        }
    }
}