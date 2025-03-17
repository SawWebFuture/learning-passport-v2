// ***********************************************************************************
// <copyright file="CertificateControllerTests.cs" company="Microsoft Corporation">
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
    /// Unit tests for <see cref="CertificateController"/> class.
    /// </summary>
    public class CertificateControllerTests
    {
        /// <summary>
        /// Instance of CertificateController.
        /// </summary>
        private readonly CertificateController certificateController;

        private readonly Mock<ICertificateServiceInternal> mockCertificateService;

        private readonly Mock<ResourceValidator> mockResourceValidator;

        /// <summary>
        /// Initializes a new instance of the <see cref="CertificateControllerTests"/> class.
        /// Sets up required mocks and controller classes.
        /// </summary>
        public CertificateControllerTests()
        {
            mockCertificateService = new Mock<ICertificateServiceInternal>();
            var mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockResourceValidator = new Mock<ResourceValidator>(new Mock<ILogger<ResourceValidator>>().Object, mockDataAccessFactory.Object);

            certificateController = new CertificateController(new Mock<ILogger<CertificateController>>().Object, mockCertificateService.Object, mockResourceValidator.Object)
            {
                ControllerContext = new ControllerContext(),
            };
            certificateController.ControllerContext.HttpContext = new DefaultHttpContext();
        }

        [Fact]
        public void GetAllTemplates_ExisitingTemplates_Success()
        {
            var models = new List<CertificateTemplate>() { new CertificateTemplate() };
            certificateController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockCertificateService.Setup(m => m.GetAllTemplates()).Returns(models);
            var result = (ObjectResult)(certificateController.GetAllTemplates());

            Assert.Equal(((int)HttpStatusCode.OK).ToString(), result.StatusCode.ToString());
            Assert.Equal(models, result.Value);
        }

        [Fact]
        public void GetTemplate_InvalidTemplateID_Failure()
        {
            certificateController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCertificateTemplate(-1)).Returns(false);
            var ex = Assert.Throws<HttpException>(() => certificateController.GetTemplate(-1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter templateId having value -1", ex.Message);
            mockCertificateService.Verify(m => m.GetTemplate(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetTemplate_Success()
        {
            var model = new CertificateTemplate();
            certificateController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCertificateTemplate(-1)).Returns(true);
            mockCertificateService.Setup(m => m.GetTemplate(-1)).Returns(model);
            var result = (ObjectResult)certificateController.GetTemplate(-1);

            Assert.Equal(((int)HttpStatusCode.OK).ToString(), result.StatusCode.ToString());
            Assert.Equal(model, result.Value);
        }

        [Fact]
        public void UpdateTemplate_InvalidTemplateID_Failure()
        {
            certificateController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCertificateTemplate(-1)).Returns(false);
            var ex = Assert.Throws<HttpException>(() => certificateController.UpdateTemplate(-1, new CertificateTemplate()));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter templateId having value -1", ex.Message);
            mockCertificateService.Verify(m => m.UpdateTemplate(It.IsAny<int>(), It.IsAny<CertificateTemplate>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task UpdateTemplate_Success()
        {
            var model = new CertificateTemplate();
            certificateController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCertificateTemplate(-1)).Returns(true);
            certificateController.UpdateTemplate(-1, model);

            mockCertificateService.Verify(m => m.UpdateTemplate(-1, model, TestConstants.SuperAdmin.Id), Times.Once);
        }

        [Fact]
        public void DeleteTemplate_InvalidTemplateID_Failure()
        {
            certificateController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCertificateTemplate(-1)).Returns(false);
            var ex = Assert.Throws<HttpException>(() => certificateController.DeleteTemplate(-1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter templateId having value -1", ex.Message);
            mockCertificateService.Verify(m => m.DeleteTemplate(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task DeleteTemplate_Success()
        {
            var model = new CertificateTemplate();
            certificateController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCertificateTemplate(-1)).Returns(true);
            certificateController.DeleteTemplate(-1);

            mockCertificateService.Verify(m => m.DeleteTemplate(-1, TestConstants.SuperAdmin.Id), Times.Once);
        }
    }
}
