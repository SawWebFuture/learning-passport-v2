// ***********************************************************************************
// <copyright file="ExternalContentControllerTests.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.FrontEnd.API;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for <see cref="ExternalContentController"/> class.
    /// </summary>
    public class ExternalContentControllerTests
    {
        private readonly ExternalContentController externalContentController;

        private readonly Mock<IExternalContentService> mockExternalContentService;

        private readonly Mock<ResourceValidator> mockResourceValidator;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExternalContentControllerTests"/> class.
        /// Sets up required mocks and controller classes.
        /// </summary>
        public ExternalContentControllerTests()
        {
            mockExternalContentService = new Mock<IExternalContentService>();
            var mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockResourceValidator = new Mock<ResourceValidator>(new Mock<ILogger<ResourceValidator>>().Object, mockDataAccessFactory.Object);

            externalContentController = new ExternalContentController(new Mock<ILogger<ExternalContentController>>().Object, mockExternalContentService.Object, mockResourceValidator.Object)
            {
                ControllerContext = new ControllerContext(),
            };
            externalContentController.ControllerContext.HttpContext = new DefaultHttpContext();
        }

        [Fact]
        public void GetExternalContentProvidersList_Success()
        {
            externalContentController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            List<ContentProviderModel> models = new();
            mockExternalContentService.Setup(m => m.GetContentProviders()).Returns(models);
            var result = (ObjectResult)externalContentController.GetExternalContentProvidersList();

            // Assert
            Assert.Equal(((int)HttpStatusCode.OK).ToString(), result.StatusCode.ToString());
            Assert.Equal(models, result.Value);
        }

        [Fact]
        public async Task GetExternalCoursesByContentProviderIdAsync_InvalidContentProvider_Failure()
        {
            externalContentController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistContentProvider(1)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await externalContentController.GetExternalCoursesByContentProviderIdAsync(1, 10, 0));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter contentProviderId having value 1", ex.Message);
            mockExternalContentService.Verify(m => m.GetExternalContentProvidersAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetExternalCoursesByContentProviderIdAsync_ValidContentProvider_Success()
        {
            externalContentController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistContentProvider(1)).Returns(true);
            ExternalDigitalContentPaginatedResponse model = new ExternalDigitalContentPaginatedResponse();
            mockExternalContentService.Setup(m => m.GetExternalContentProvidersAsync(1, 10, 0)).ReturnsAsync(model);
            var result = (ObjectResult)(await externalContentController.GetExternalCoursesByContentProviderIdAsync(1, 10, 0));

            Assert.Equal(((int)HttpStatusCode.OK).ToString(), result.StatusCode.ToString());
            Assert.Equal(model, result.Value);
        }

        [Fact]
        public async Task SearchExternalCoursesByContentProviderIdAsync_InvalidContentProvider_Failure()
        {
            externalContentController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistContentProvider(1)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(async () => await externalContentController.SearchExternalCoursesByContentProviderIdAsync(1, "search", 10, 0));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter contentProviderId having value 1", ex.Message);
            mockExternalContentService.Verify(m => m.SearchExternalContentProvidersAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task SearchExternalCoursesByContentProviderIdAsync_ValidContentProvider_Success()
        {
            externalContentController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistContentProvider(1)).Returns(true);
            ExternalDigitalContentPaginatedResponse model = new ExternalDigitalContentPaginatedResponse();
            mockExternalContentService.Setup(m => m.SearchExternalContentProvidersAsync("search", 1, 10, 0)).ReturnsAsync(model);
            var result = (ObjectResult)(await externalContentController.SearchExternalCoursesByContentProviderIdAsync(1, "search", 10, 0));

            Assert.Equal(((int)HttpStatusCode.OK).ToString(), result.StatusCode.ToString());
            Assert.Equal(model, result.Value);
        }
    }
}
