// ***********************************************************************************
// <copyright file="LearningPathLearnerControllerTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.API
{
    using System.Collections.Generic;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.FrontEnd.API;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for <see cref="LearningPathLearnerController"/> class.
    /// </summary>
    public class LearningPathLearnerControllerTests
    {
        private readonly LearningPathLearnerController learningPathLearnerController;

        private readonly Mock<ILearningPathLearnerServiceInternal> mockLearningPathLearnerService;

        private readonly Mock<ResourceValidator> mockResourceValidator;

        private readonly Mock<AuthorizationManager> mockAuthorizationManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="LearningPathLearnerControllerTests"/> class.
        /// Sets up required mocks and controller classes.
        /// </summary>
        public LearningPathLearnerControllerTests()
        {
            mockLearningPathLearnerService = new Mock<ILearningPathLearnerServiceInternal>();
            var mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockAuthorizationManager = new Mock<AuthorizationManager>(mockDataAccessFactory.Object);
            mockResourceValidator = new Mock<ResourceValidator>(new Mock<ILogger<ResourceValidator>>().Object, mockDataAccessFactory.Object);

            learningPathLearnerController = new LearningPathLearnerController(new Mock<ILogger<LearningPathLearnerController>>().Object, mockLearningPathLearnerService.Object, mockResourceValidator.Object, mockAuthorizationManager.Object)
            {
                ControllerContext = new ControllerContext(),
            };
            learningPathLearnerController.ControllerContext.HttpContext = new DefaultHttpContext();
        }

        [Fact]
        public async Task GetLearningPathCoursesAsync_InvalidLearningPathId_Failure()
        {
            learningPathLearnerController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistLearningPath(-1)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await learningPathLearnerController.GetLearningPathCoursesAsync(-1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter learningPathId having value -1", ex.Message);
            mockLearningPathLearnerService.Verify(m => m.GetLearningPathCoursesAsync(It.IsAny<MlxUser>(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task GetLearningPathCoursesAsync_ForbiddenLearningPathId_Failure()
        {
            var learningPathId = 1;
            learningPathLearnerController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(m => m.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(m => m.CanPerformLearningPathLearnerOperationsAsync(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await learningPathLearnerController.GetLearningPathCoursesAsync(learningPathId));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId), ex.Message);
            mockLearningPathLearnerService.Verify(m => m.GetLearningPathCoursesAsync(It.IsAny<MlxUser>(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task GetLearningPathCoursesAsync_Success()
        {
            var learningPathId = 1;
            learningPathLearnerController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(m => m.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(m => m.CanPerformLearningPathLearnerOperationsAsync(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).ReturnsAsync(true);
            var learningPathResponseEntity = new LearningPathResponseEntity() { Id = 1 };
            mockLearningPathLearnerService.Setup(m => m.GetLearningPathCoursesAsync(TestConstants.LearningPathAdmin, learningPathId, It.IsAny<string>())).ReturnsAsync(learningPathResponseEntity);
            var result = (ObjectResult)(await learningPathLearnerController.GetLearningPathCoursesAsync(learningPathId));

            Assert.Equal(learningPathResponseEntity, result.Value);
        }

        [Fact]
        public async Task GetCertificateAsync_InvalidLearningPathId_Failure()
        {
            learningPathLearnerController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistLearningPath(-1)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await learningPathLearnerController.GetCertificateAsync(-1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter learningPathId having value -1", ex.Message);
            mockLearningPathLearnerService.Verify(m => m.EnsureAndGetCertificateIfApplicableAsync(TestConstants.SuperAdmin.Id, TestConstants.SuperAdmin.EmailAddress, -1, string.Empty, null), Times.Never);
        }

        [Fact]
        public async Task GetCertificateAsync_WithCertificate_Success()
        {
            var learningPathId = 1;
            learningPathLearnerController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistLearningPath(learningPathId)).Returns(true);
            var expected = new LearningPathUserCertificate() { LearningPathName = string.Empty, CertificateUrl = "random" };
            mockLearningPathLearnerService.Setup(m => m.EnsureAndGetCertificateIfApplicableAsync(TestConstants.SuperAdmin.Id, TestConstants.SuperAdmin.EmailAddress, learningPathId, string.Empty, It.IsAny<int?>())).ReturnsAsync(expected);
            var result = (ObjectResult)(await learningPathLearnerController.GetCertificateAsync(learningPathId));

            Assert.Equal(expected.CertificateUrl, result.Value);
            Assert.Equal(200, result.StatusCode);
        }

        [Fact]
        public async Task GetCertificateAsync_WithOutCertificate_Success()
        {
            var learningPathId = 1;
            learningPathLearnerController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistLearningPath(learningPathId)).Returns(true);
            var expected = new LearningPathUserCertificate() { LearningPathName = string.Empty, CertificateUrl = string.Empty };
            mockLearningPathLearnerService.Setup(m => m.EnsureAndGetCertificateIfApplicableAsync(TestConstants.SuperAdmin.Id, TestConstants.SuperAdmin.EmailAddress, learningPathId, string.Empty, It.IsAny<int?>())).ReturnsAsync(expected);
            var result = (await learningPathLearnerController.GetCertificateAsync(learningPathId));

            Assert.IsType<NoContentResult>(result);
        }
    }
}
