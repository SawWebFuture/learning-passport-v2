// <copyright file="OrganizationAdminControllerTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.API
{
    using System.Collections.Generic;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.FrontEnd.API;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.Models;
    using Moq;
    using Xunit;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using System.Net;

    /// <summary>
    /// Unit tests for <see cref="OrganizationAdminController"/> class.
    /// </summary>
    public class OrganizationAdminControllerTests
    {
        private readonly OrganizationAdminController organizationAdminController;

        private readonly Mock<IOrganizationAdminServiceInternal> mockOrganizationAdminService;
        private readonly Mock<AuthorizationManager> mockAuthorizationManager;
        private readonly Mock<ResourceValidator> mockResourceValidator;
        private readonly Mock<ConfigHelper> mockConfigHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationAdminControllerTests"/> class.
        /// Sets up required mocks and controller classes.
        /// </summary>
        public OrganizationAdminControllerTests()
        {
            mockOrganizationAdminService = new Mock<IOrganizationAdminServiceInternal>();
            var mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockConfigHelper = new Mock<ConfigHelper>();
            mockAuthorizationManager = new Mock<AuthorizationManager>(mockDataAccessFactory.Object);
            mockResourceValidator = new Mock<ResourceValidator>(new Mock<ILogger<ResourceValidator>>().Object, mockDataAccessFactory.Object);
            organizationAdminController = new OrganizationAdminController(
                new Mock<ILogger<OrganizationAdminController>>().Object, 
                mockOrganizationAdminService.Object,
                mockAuthorizationManager.Object,
                mockResourceValidator.Object,
                mockConfigHelper.Object)
            {
                ControllerContext = new ControllerContext()
            };
            organizationAdminController.ControllerContext.HttpContext = new DefaultHttpContext();
        }

        #region GetOrganizationAdmins
        [Fact]
        public void GetOrganizationAdmins_ForbiddenOrg_Failure()
        {
            organizationAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAuthorizationManager.Setup(m => m.CanPerformOrganizationAdminOperations(TestConstants.SuperAdmin.EmailAddress, It.IsAny<HashSet<string>>())).Returns(false);
            mockOrganizationAdminService.Setup(m => m.GetOrganizationAdmins(It.IsAny<bool>(), It.IsAny<string>())).Returns(new List<OrganizationAdminDTO>());
            var ex = Assert.Throws<HttpException>(() => organizationAdminController.GetOrganizationAdmins());

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(ErrorResource.ErrorPermissionDeniedForOperation, ex.Message);
            mockOrganizationAdminService.Verify(m => m.GetOrganizationAdmins(It.IsAny<bool>(), It.IsAny<string>()), Times.Never);
        }
        [Fact]
        public void GetOrganizationAdmins_ReturnsNoContent_EmptyListReturned()
        {
            organizationAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAuthorizationManager.Setup(m => m.CanPerformOrganizationAdminOperations(TestConstants.SuperAdmin.EmailAddress, It.IsAny<HashSet<string>>())).Returns(true);
            mockOrganizationAdminService.Setup(m => m.GetOrganizationAdmins(It.IsAny<bool>(), It.IsAny<string>())).Returns(new List<OrganizationAdminDTO>());
            var result = organizationAdminController.GetOrganizationAdmins();

            Assert.IsType<NoContentResult>(result);
            mockOrganizationAdminService.Verify(m => m.GetOrganizationAdmins(It.IsAny<bool>(), It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public void GetOrganizationAdmins_ReturnsOk_NonEmptyListReturned()
        {
            organizationAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAuthorizationManager.Setup(m => m.CanPerformOrganizationAdminOperations(TestConstants.SuperAdmin.EmailAddress, It.IsAny<HashSet<string>>())).Returns(true);
            mockOrganizationAdminService.Setup(m => m.GetOrganizationAdmins(It.IsAny<bool>(), It.IsAny<string>())).Returns(new List<OrganizationAdminDTO>() { TestConstants.TestOrganizationAdmin });
            var result = organizationAdminController.GetOrganizationAdmins();

            Assert.IsType<OkObjectResult>(result);
            mockOrganizationAdminService.Verify(m => m.GetOrganizationAdmins(It.IsAny<bool>(), It.IsAny<string>()), Times.Once);
        }
        #endregion

        #region GetOrganizationsForUser
        [Fact]
        public void GetOrganizationsForUser_ReturnsNoContent_EmptyListReturned()
        {
            mockOrganizationAdminService.Setup(m => m.GetOrganizationsForUser(It.IsAny<bool>(), It.IsAny<string>())).Returns(new List<OrganizationDTO>());
            var result = organizationAdminController.GetOrganizationsForUser();

            Assert.IsType<NoContentResult>(result);
            mockOrganizationAdminService.Verify(m => m.GetOrganizationsForUser(It.IsAny<bool>(), It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public void GetOrganizationsForUser_ReturnsOk_NonEmptyListReturned()
        {
            mockOrganizationAdminService.Setup(m => m.GetOrganizationsForUser(It.IsAny<bool>(), It.IsAny<string>())).Returns(new List<OrganizationDTO> { TestConstants.TestOrganization });
            var result = organizationAdminController.GetOrganizationsForUser();

            Assert.IsType<OkObjectResult>(result);
            mockOrganizationAdminService.Verify(m => m.GetOrganizationsForUser(It.IsAny<bool>(), It.IsAny<string>()), Times.Once);
        }
        #endregion

        #region DeleteOrganizationAdmin
        [Fact]
        public void DeleteOrganizationAdmin_ReturnsNoContent_ValidRequestPayload()
        {
            var adminContact = new ContactsDataHolder
            {
                Contacts = new List<string> { TestConstants.TestEmail1 }
            };

            mockOrganizationAdminService.Setup(m => m.DeleteOrganizationAdmin(It.IsAny<int>(), It.IsAny<ContactsDataHolder>()));
            organizationAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = new MlxUser { EmailAddress = TestConstants.TestEmail2 };

            var result = organizationAdminController.DeleteOrganizationAdmin(adminContact);

            Assert.IsType<NoContentResult>(result);

            mockOrganizationAdminService.Verify(m => m.DeleteOrganizationAdmin(It.IsAny<int>(), It.IsAny<ContactsDataHolder>()), Times.Once);
        }

        [Fact]
        public void DeleteOrganizationAdmin_ReturnsForbidden_ValidRequestPayload()
        {
            var adminContact = new ContactsDataHolder
            {
                Contacts = new List<string> { TestConstants.TestEmail1 }
            };

            mockOrganizationAdminService.Setup(m => m.DeleteOrganizationAdmin(It.IsAny<int>(), It.IsAny<ContactsDataHolder>()));
            organizationAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = new MlxUser { EmailAddress = TestConstants.TestEmail1 };

            var ex = Assert.Throws<HttpException>(() => organizationAdminController.DeleteOrganizationAdmin(adminContact));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(ErrorResource.ErrorSelfRemovalFromAdminListNotAllowed, ex.Message);
            mockOrganizationAdminService.Verify(m => m.DeleteOrganizationAdmin(It.IsAny<int>(), It.IsAny<ContactsDataHolder>()), Times.Never);
        }
        #endregion

        [Fact]
        public void AddOrganizationAdmin_ForbiddenOrg_Failure()
        {
            organizationAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAuthorizationManager.Setup(m => m.CanPerformOrganizationAdminOperations(TestConstants.SuperAdmin.EmailAddress, It.IsAny<HashSet<string>>())).Returns(false);
            mockOrganizationAdminService.Setup(m => m.GetOrganizationAdmins(It.IsAny<bool>(), It.IsAny<string>())).Returns(new List<OrganizationAdminDTO>());
            var ex = Assert.Throws<HttpException>(() => organizationAdminController.AddOrganizationAdmin(new OrganizationAdminDTO()));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(ErrorResource.ErrorPermissionDeniedForOperation, ex.Message);
            mockOrganizationAdminService.Verify(m => m.AddOrganizationAdmin(It.IsAny<OrganizationAdminDTO>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void AddOrganizationAdmin_EmptyList_BadRequest()
        {
            organizationAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAuthorizationManager.Setup(m => m.CanPerformOrganizationAdminOperations(TestConstants.SuperAdmin.EmailAddress, It.IsAny<HashSet<string>>())).Returns(true);

            var ex = Assert.Throws<HttpException>(() => organizationAdminController.AddOrganizationAdmin(new OrganizationAdminDTO()));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal("The OrganizationIds attribute provided in request body is invalid or unprocessable.", ex.Message);
            mockOrganizationAdminService.Verify(m => m.AddOrganizationAdmin(It.IsAny<OrganizationAdminDTO>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void AddOrganizationAdmin_NonHubDevice_Success()
        {
            var orgAdminDTO = new OrganizationAdminDTO() { OrganizationIds = new List<int>() { 1 } };
            organizationAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAuthorizationManager.Setup(m => m.CanPerformOrganizationAdminOperations(TestConstants.SuperAdmin.EmailAddress, It.IsAny<HashSet<string>>())).Returns(true);
            mockOrganizationAdminService.Setup(m => m.GetOrganizationAdmins(It.IsAny<bool>(), It.IsAny<string>())).Returns(new List<OrganizationAdminDTO>());
            mockConfigHelper.Setup(m => m.IsHubDevice()).Returns(false);
            var result = (StatusCodeResult)organizationAdminController.AddOrganizationAdmin(orgAdminDTO);

            Assert.Equal((int)HttpStatusCode.Created, result.StatusCode);
            mockOrganizationAdminService.Verify(m => m.AddOrganizationAdmin(orgAdminDTO, TestConstants.SuperAdmin.Id), Times.Once);
        }

        [Fact]
        public void AddOrganizationAdmin_HubDevice_UnRegisteredUser_Failure()
        {
            var orgAdminDTO = new OrganizationAdminDTO() { Contact = TestConstants.TestEmail1, OrganizationIds = new List<int>() { 1 } };
            organizationAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAuthorizationManager.Setup(m => m.CanPerformOrganizationAdminOperations(TestConstants.SuperAdmin.EmailAddress, It.IsAny<HashSet<string>>())).Returns(true);
            mockOrganizationAdminService.Setup(m => m.GetOrganizationAdmins(It.IsAny<bool>(), It.IsAny<string>())).Returns(new List<OrganizationAdminDTO>());
            mockConfigHelper.Setup(m => m.IsHubDevice()).Returns(true);
            mockResourceValidator.Setup(m => m.IsUserRegisteredOnDevice(TestConstants.TestEmail1)).Returns(false);

            var ex = Assert.Throws<HttpException>(() => organizationAdminController.AddOrganizationAdmin(orgAdminDTO));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal("No resource found with parameter Contact having value "+ TestConstants.TestEmail1, ex.Message);
            mockOrganizationAdminService.Verify(m => m.AddOrganizationAdmin(It.IsAny<OrganizationAdminDTO>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void AddOrganizationAdmin_HubDevice_Success()
        {
            var orgAdminDTO = new OrganizationAdminDTO() { Contact = TestConstants.TestEmail1, OrganizationIds = new List<int>() { 1 } };
            organizationAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAuthorizationManager.Setup(m => m.CanPerformOrganizationAdminOperations(TestConstants.SuperAdmin.EmailAddress, It.IsAny<HashSet<string>>())).Returns(true);
            mockOrganizationAdminService.Setup(m => m.GetOrganizationAdmins(It.IsAny<bool>(), It.IsAny<string>())).Returns(new List<OrganizationAdminDTO>());
            mockConfigHelper.Setup(m => m.IsHubDevice()).Returns(true);
            mockResourceValidator.Setup(m => m.IsUserRegisteredOnDevice(TestConstants.TestEmail1)).Returns(true);
            var result = (StatusCodeResult)organizationAdminController.AddOrganizationAdmin(orgAdminDTO);

            Assert.Equal((int)HttpStatusCode.Created, result.StatusCode);
            mockOrganizationAdminService.Verify(m => m.AddOrganizationAdmin(orgAdminDTO, TestConstants.SuperAdmin.Id), Times.Once);
        }

        [Fact]
        public void UpdateOrganizationAdmin_ForbiddenOrg_Failure()
        {
            organizationAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAuthorizationManager.Setup(m => m.CanPerformOrganizationAdminOperations(TestConstants.SuperAdmin.EmailAddress, It.IsAny<HashSet<string>>())).Returns(false);
            mockOrganizationAdminService.Setup(m => m.GetOrganizationAdmins(It.IsAny<bool>(), It.IsAny<string>())).Returns(new List<OrganizationAdminDTO>());
            var ex = Assert.Throws<HttpException>(() => organizationAdminController.UpdateOrganizationAdmin(new OrganizationAdminDTO()));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(ErrorResource.ErrorPermissionDeniedForOperation, ex.Message);
            mockOrganizationAdminService.Verify(m => m.UpdateOrganizationAdmin(It.IsAny<OrganizationAdminDTO>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void UpdateOrganizationAdmin_EmptyList_BadRequest()
        {
            organizationAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAuthorizationManager.Setup(m => m.CanPerformOrganizationAdminOperations(TestConstants.SuperAdmin.EmailAddress, It.IsAny<HashSet<string>>())).Returns(true);

            var ex = Assert.Throws<HttpException>(() => organizationAdminController.UpdateOrganizationAdmin(new OrganizationAdminDTO()));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal("The OrganizationIds attribute provided in request body is invalid or unprocessable.", ex.Message);
            mockOrganizationAdminService.Verify(m => m.UpdateOrganizationAdmin(It.IsAny<OrganizationAdminDTO>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void UpdateOrganizationAdmin_Success()
        {
            var orgAdminDTO = new OrganizationAdminDTO() { OrganizationIds = new List<int>() { 1 } };
            organizationAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockAuthorizationManager.Setup(m => m.CanPerformOrganizationAdminOperations(TestConstants.SuperAdmin.EmailAddress, It.IsAny<HashSet<string>>())).Returns(true);
            mockOrganizationAdminService.Setup(m => m.GetOrganizationAdmins(It.IsAny<bool>(), It.IsAny<string>())).Returns(new List<OrganizationAdminDTO>());
            var result = organizationAdminController.UpdateOrganizationAdmin(orgAdminDTO);

            Assert.IsType<NoContentResult>(result);
            mockOrganizationAdminService.Verify(m => m.UpdateOrganizationAdmin(orgAdminDTO, TestConstants.SuperAdmin.Id), Times.Once);
        }
    }
}
