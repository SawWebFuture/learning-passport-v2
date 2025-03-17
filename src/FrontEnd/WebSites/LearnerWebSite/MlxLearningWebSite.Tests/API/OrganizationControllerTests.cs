// <copyright file="OrganizationControllerTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.API
{
    using System.Collections.Generic;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Learning.Mlx.FrontEnd.API;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.Models;
    using Moq;
    using Xunit;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Commons;
    using System.Net;
    using Microsoft.Learning.Mlx.DAL.Models;
    using System.Threading.Tasks;

    /// <summary>
    /// Unit tests for <see cref="OrganizationController"/> class.
    /// </summary>
    public class OrganizationControllerTests
    {
        private readonly OrganizationController organizationController;

        private readonly Mock<IOrganizationServiceInternal> mockOrganizationService;
        private readonly Mock<AuthorizationManager> mockAuthorizationManager;
        private readonly Mock<ResourceValidator> mockResourceValidator;

        public OrganizationControllerTests()
        {
            mockOrganizationService = new Mock<IOrganizationServiceInternal>();
            var mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockAuthorizationManager = new Mock<AuthorizationManager>(mockDataAccessFactory.Object);
            mockResourceValidator = new Mock<ResourceValidator>(new Mock<ILogger<ResourceValidator>>().Object, mockDataAccessFactory.Object);
            organizationController = new OrganizationController(new Mock<ILogger<OrganizationController>>().Object, mockOrganizationService.Object, mockAuthorizationManager.Object, mockResourceValidator.Object)
            {
                ControllerContext = new ControllerContext()
            };
            organizationController.ControllerContext.HttpContext = new DefaultHttpContext();
        }

        #region GetDivisions
        [Fact]
        public void GetOrganizations_ReturnsNoContent_EmptyListRetured()
        {
            mockOrganizationService.Setup(m => m.GetAllOrganizations()).Returns(new List<OrganizationDTO>());
            var result = organizationController.GetAllOrganizations();

            Assert.IsType<NoContentResult>(result);
            mockOrganizationService.Verify(m => m.GetAllOrganizations(), Times.Once);
        }

        [Fact]
        public void GetOrganizations_ReturnsOk_NonEmptyListReturned()
        {
            mockOrganizationService.Setup(m => m.GetAllOrganizations()).Returns(new List<OrganizationDTO>() { TestConstants.TestOrganization });
            var result = organizationController.GetAllOrganizations();

            Assert.IsType<OkObjectResult>(result);
            mockOrganizationService.Verify(m => m.GetAllOrganizations(), Times.Once);
        }

        [Fact]
        public async Task AddOrganization_OrgExist_Failure()
        {
            organizationController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            OrganizationDTO orgData = new OrganizationDTO() { Name = TestConstants.DefaultOrganizationName };
            mockResourceValidator.Setup(m => m.DoesExistOrganization(TestConstants.DefaultOrganizationName)).Returns(true);
            var ex = await Assert.ThrowsAsync<HttpException>(() => organizationController.AddOrganizationAsync(orgData));

            Assert.Equal(HttpStatusCode.Conflict, ex.HttpStatus);
            Assert.Equal(ErrorResource.ErrorUniqueOrganizationNameViolation, ex.Message);

            mockOrganizationService.Verify(mock => mock.AddOrganization(TestConstants.SuperAdmin.Id, orgData), Times.Never);
        }

        [Fact]
        public async Task AddOrganization_TenantExist_Failure()
        {
            organizationController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            OrganizationDTO orgData = new OrganizationDTO() { Name = TestConstants.DefaultOrganizationName, TenantId = "abc" };
            mockResourceValidator.Setup(m => m.DoesExistOrganization(TestConstants.DefaultOrganizationName)).Returns(false);
            mockResourceValidator.Setup(m => m.DoesExistTenantAsync("abc")).ReturnsAsync(true);
            var ex = await Assert.ThrowsAsync<HttpException>(() => organizationController.AddOrganizationAsync(orgData));

            Assert.Equal(HttpStatusCode.Conflict, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorUniqueTenantIdViolation, "abc"), ex.Message);

            mockOrganizationService.Verify(mock => mock.AddOrganization(TestConstants.SuperAdmin.Id, orgData), Times.Never);
        }

        [Fact]
        public void AddOrganization_Success()
        {
            organizationController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            OrganizationDTO orgData = new OrganizationDTO() { Name = TestConstants.DefaultOrganizationName };
            mockResourceValidator.Setup(m => m.DoesExistOrganization(TestConstants.DefaultOrganizationName)).Returns(false);
            var result = (ObjectResult)organizationController.AddOrganizationAsync(orgData).Result;

            Assert.Equal(((int)HttpStatusCode.Created).ToString(), result.StatusCode.ToString());
            mockOrganizationService.Verify(mock => mock.AddOrganization(TestConstants.SuperAdmin.Id, orgData), Times.Once);
        }

        [Fact]
        public void UpdateOrganization_InvalidOrgId_Failure()
        {
            organizationController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            OrganizationDTO orgData = new OrganizationDTO() { Name = TestConstants.DefaultOrganizationName };
            mockResourceValidator.Setup(m => m.DoesExistOrganization(-1)).Returns(false);
            var ex = Assert.Throws<HttpException>(() => organizationController.UpdateOrganization(-1, orgData));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter orgId having value -1", ex.Message);

            mockOrganizationService.Verify(mock => mock.UpdateOrganization(TestConstants.SuperAdmin.Id, -1, orgData), Times.Never);
        }

        [Fact]
        public void UpdateOrganization_DefaultOrgId_Failure()
        {
            organizationController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            OrganizationDTO orgData = new OrganizationDTO() { Name = TestConstants.DefaultOrganizationName };
            mockResourceValidator.Setup(m => m.DoesExistOrganization(1)).Returns(true);
            var ex = Assert.Throws<HttpException>(() => organizationController.UpdateOrganization(1, orgData));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on orgId having value 1", ex.Message);

            mockOrganizationService.Verify(mock => mock.UpdateOrganization(TestConstants.SuperAdmin.Id, 1, orgData), Times.Never);
        }

        [Fact]
        public void UpdateOrganization_Success()
        {
            organizationController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            OrganizationDTO orgData = new OrganizationDTO() { Name = TestConstants.DefaultOrganizationName };
            mockResourceValidator.Setup(m => m.DoesExistOrganization(-1)).Returns(true);
            var result = (NoContentResult)organizationController.UpdateOrganization(-1, orgData);

            Assert.Equal(((int)HttpStatusCode.NoContent).ToString(), result.StatusCode.ToString());
            mockOrganizationService.Verify(mock => mock.UpdateOrganization(TestConstants.SuperAdmin.Id, -1,orgData), Times.Once);
        }

        [Fact]
        public void DeleteOrganization_InvalidOrgId_Failure()
        {
            organizationController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            OrganizationDTO orgData = new OrganizationDTO() { Name = TestConstants.DefaultOrganizationName };
            mockResourceValidator.Setup(m => m.DoesExistOrganization(-1)).Returns(false);
            var ex = Assert.Throws<HttpException>(() => organizationController.DeleteOrganization(-1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter orgId having value -1", ex.Message);
            mockOrganizationService.Verify(mock => mock.DeleteOrganization(TestConstants.SuperAdmin.Id, -1), Times.Never);
        }

        [Fact]
        public void DeleteOrganization_DefaultOrgId_Failure()
        {
            organizationController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistOrganization(1)).Returns(true);
            var ex = Assert.Throws<HttpException>(() => organizationController.DeleteOrganization(1));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on orgId having value 1", ex.Message);
            mockOrganizationService.Verify(mock => mock.DeleteOrganization(TestConstants.SuperAdmin.Id, 1), Times.Never);
        }

        [Fact]
        public void DeleteOrganization_Success()
        {
            organizationController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistOrganization(-1)).Returns(true);
            var result = (NoContentResult)organizationController.DeleteOrganization(-1);

            Assert.Equal(((int)HttpStatusCode.NoContent).ToString(), result.StatusCode.ToString());
            mockOrganizationService.Verify(mock => mock.DeleteOrganization(TestConstants.SuperAdmin.Id, -1), Times.Once);
        }

        [Fact]
        public void GetOrganizationConfig_InvalidOrgId_Failure()
        {
            organizationController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            OrganizationDTO orgData = new OrganizationDTO() { Name = TestConstants.DefaultOrganizationName };
            mockResourceValidator.Setup(m => m.DoesExistOrganization(-1)).Returns(false);
            var ex = Assert.Throws<HttpException>(() => organizationController.GetOrganizationConfig(-1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter organizationId having value -1", ex.Message);
            mockOrganizationService.Verify(mock => mock.GetOrganizationSetting(-1), Times.Never);
        }

        [Fact]
        public void GetOrganizationConfig_Success()
        {
            OrganizationSetting expectedOrganizationSettings = new OrganizationSetting();
            OrganizationModel organizationModel = new OrganizationModel()
            {
                OrganizationSetting = expectedOrganizationSettings,
                OrganizationId = -1,
                OrganizationCode = string.Empty,
                Idp = string.Empty
            };

            organizationController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistOrganization(-1)).Returns(true);
            mockOrganizationService.Setup(mock => mock.GetOrganizationSetting(-1)).Returns(expectedOrganizationSettings);
            var result = (ObjectResult)organizationController.GetOrganizationConfig(-1);

            Assert.Equal(((int)HttpStatusCode.OK).ToString(), result.StatusCode.ToString());
            mockOrganizationService.Verify(mock => mock.GetOrganizationSetting(-1), Times.Once);
        }

        [Fact]
        public async Task UpdateOrganizationConfigAsync_InvalidOrgId_Failure()
        {
            organizationController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistOrganization(-1)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => organizationController.UpdateOrganizationConfigAsync(-1));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter organizationId having value -1", ex.Message);
            mockOrganizationService.Verify(mock => mock.UpdateOrganizationSettingAsync(-1, It.IsAny<OrganizationSetting>(), It.IsAny<IFormFile>(), It.IsAny<IFormFile>(), It.IsAny<IFormFile>(), TestConstants.SuperAdmin), Times.Never);
        }

        [Fact]
        public async Task UpdateOrganizationConfigAsync_ForbiddenOrgId_Failure()
        {
            organizationController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            OrganizationDTO orgData = new OrganizationDTO() { Name = TestConstants.DefaultOrganizationName };
            mockResourceValidator.Setup(m => m.DoesExistOrganization(-1)).Returns(true);
            mockAuthorizationManager.Setup(m => m.CanPerformOrganizationAdminOperationsAsync(-1, TestConstants.SuperAdmin.EmailAddress, It.IsAny<HashSet<string>>())).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => organizationController.UpdateOrganizationConfigAsync(-1));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal("Current user does not have permission for this operation on organizationId having value -1", ex.Message);
            mockOrganizationService.Verify(mock => mock.UpdateOrganizationSettingAsync(-1, It.IsAny<OrganizationSetting>(), It.IsAny<IFormFile>(), It.IsAny<IFormFile>(), It.IsAny<IFormFile>(), TestConstants.SuperAdmin), Times.Never);
        }
        #endregion
    }
}
