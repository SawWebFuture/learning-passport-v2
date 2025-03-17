// ***********************************************************************************
// <copyright file="LearningPathAdminControllerTests.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.FrontEnd.API;
    using Microsoft.Learning.Mlx.FrontEnd.Models.LearningPaths.V1;
    using Microsoft.Learning.Mlx.FrontEnd.Models.Utils;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Users;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using Microsoft.Net.Http.Headers;
    using Moq;
    using Xunit;

    /// <summary>
    /// Test class for LearningPathAdminController.
    /// </summary>
    public class LearningPathAdminControllerTests
    {
        private readonly LearningPathAdminController learningPathAdminController;

        private readonly Mock<ILearningPathAdminServiceInternal> mockLearningPathAdminServiceInternal;

        private readonly Mock<AuthorizationManager> mockAuthorizationManager;

        private readonly Mock<ResourceValidator> mockResourceValidator;

        private readonly Mock<ConfigHelper> mockConfigHelper;

        private readonly Mock<AssignLearningPathToUserMapper> mockUserMapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="LearningPathAdminControllerTests"/> class.
        /// Sets up required mocks and controller classes.
        /// </summary>
        public LearningPathAdminControllerTests()
        {
            mockLearningPathAdminServiceInternal = new Mock<ILearningPathAdminServiceInternal>();
            var mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockAuthorizationManager = new Mock<AuthorizationManager>(mockDataAccessFactory.Object);
            mockResourceValidator = new Mock<ResourceValidator>(new Mock<ILogger<ResourceValidator>>().Object, mockDataAccessFactory.Object);
            mockConfigHelper = new Mock<ConfigHelper>();
            mockUserMapper = new Mock<AssignLearningPathToUserMapper>(new Mock<IdentityValidator>().Object);
            learningPathAdminController = new LearningPathAdminController(new Mock<ILogger<LearningPathAdminController>>().Object, mockLearningPathAdminServiceInternal.Object, mockUserMapper.Object, mockAuthorizationManager.Object, mockResourceValidator.Object, mockConfigHelper.Object);
            learningPathAdminController.ControllerContext.HttpContext = new DefaultHttpContext();
        }


        #region Tests

        [Fact]
        public void AddLearningPathV2_InvalidOrgId_Failure()
        {
            LearningPathLocalizedUIMetadata lpData = new LearningPathLocalizedUIMetadata() { OrganizationId = -1 };
            mockResourceValidator.Setup(mock => mock.DoesExistOrganization(-1)).Returns(false);
            var ex = Assert.Throws<HttpException>(() => learningPathAdminController.AddLearningPathV2(lpData));
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(lpData.OrganizationId), lpData.OrganizationId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.AddLearningPathV2(It.IsAny<MlxUser>(), It.IsAny<LearningPathLocalizedUIMetadata>()), Times.Never);
        }

        [Fact]
        public void AddLearningPathV2_InvalidCertificateTemplate_Failure()
        {
            LearningPathLocalizedUIMetadata lpData = new LearningPathLocalizedUIMetadata() { OrganizationId = 1, CertificateTemplateIds = new List<LocalizedCertificateTemplateData>() { new LocalizedCertificateTemplateData() { CertificateTemplateId = 1 } } };
            mockResourceValidator.Setup(mock => mock.DoesExistOrganization(1)).Returns(true); 
            mockResourceValidator.Setup(m => m.DoesExistCertificateTemplate(1)).Returns(false);
            var ex = Assert.Throws<HttpException>(() => learningPathAdminController.AddLearningPathV2(lpData));
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorInvalidRequestBodyAttribute, "CertificateTemplateId"), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.AddLearningPathV2(It.IsAny<MlxUser>(), It.IsAny<LearningPathLocalizedUIMetadata>()), Times.Never);
        }

        [Fact]
        public void AddLearningPathV2_Success()
        {
            LearningPathLocalizedUIMetadata lpData = new LearningPathLocalizedUIMetadata() { OrganizationId = 1, CertificateTemplateIds = new List<LocalizedCertificateTemplateData>() { new LocalizedCertificateTemplateData() { CertificateTemplateId = 1 } } };
            mockResourceValidator.Setup(mock => mock.DoesExistOrganization(1)).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistCertificateTemplate(1)).Returns(true);
            mockLearningPathAdminServiceInternal.Setup(mock => mock.AddLearningPathV2(It.IsAny<MlxUser>(), lpData)).Returns(1);

            var result = (ObjectResult)learningPathAdminController.AddLearningPathV2(lpData);
            Assert.Equal(201, result.StatusCode);
        }

        [Fact]
        public void GetLearningPathAdministrators_InvalidLearningPath_Failure()
        {
            var learningPathId = 1;
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(false);

            var ex = Assert.Throws<HttpException>(() => learningPathAdminController.GetLearningPathAdministrators(learningPathId));
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.GetLearningPathAdministrators(It.IsAny<MlxUser>(), learningPathId, It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void GetLearningPathAdministrators_ForbiddenLearningPath_Failure()
        {
            var learningPathId = 1;
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(false);

            var ex = Assert.Throws<HttpException>(() => learningPathAdminController.GetLearningPathAdministrators(learningPathId));
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.GetLearningPathAdministrators(It.IsAny<MlxUser>(), learningPathId, It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void GetLearningPathAdministrators_Success()
        {
            var learningPathId = 1;
            var admins = new List<LearningPathAdministrator>() { new LearningPathAdministrator() { Id = 1 } };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(true);
            mockLearningPathAdminServiceInternal.Setup(mock => mock.GetLearningPathAdministrators(It.IsAny<MlxUser>(), learningPathId, It.IsAny<string>())).Returns(admins);

            var result = (ObjectResult)learningPathAdminController.GetLearningPathAdministrators(learningPathId);

            Assert.Equal(200, result.StatusCode);
            Assert.Equal(admins, result.Value);
        }

        [Fact]
        public async Task AddLearningPathAdministratorsAsync_InvalidLearningPath_Failure()
        {
            var learningPathId = 1;
            ContactsDataHolder contacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => learningPathAdminController.AddLearningPathAdministratorsAsync(learningPathId, contacts));
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.AddLearningPathAdministratorsAsync(It.IsAny<MlxUser>(), learningPathId, contacts), Times.Never);
        }

        [Fact]
        public async Task AddLearningPathAdministratorsAsync_ForbiddenLearningPath_Failure()
        {
            var learningPathId = 1;
            ContactsDataHolder contacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => learningPathAdminController.AddLearningPathAdministratorsAsync(learningPathId, contacts));
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.AddLearningPathAdministratorsAsync(It.IsAny<MlxUser>(), learningPathId, contacts), Times.Never);
        }

        [Fact]
        public async Task AddLearningPathAdministratorsAsync_InvalidUser_Offline_Failure()
        {
            var learningPathId = 1;
            ContactsDataHolder contacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(true);
            mockConfigHelper.Setup(mock => mock.IsHubDevice()).Returns(true);
            mockResourceValidator.Setup(mock => mock.IsUserRegisteredOnDevice(TestConstants.TestEmail1)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => learningPathAdminController.AddLearningPathAdministratorsAsync(learningPathId, contacts));
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, "adminContact", TestConstants.TestEmail1), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.AddLearningPathAdministratorsAsync(It.IsAny<MlxUser>(), learningPathId, contacts), Times.Never);
        }

        [Fact]
        public async Task AddLearningPathAdministratorsAsync_Success()
        {
            var learningPathId = 1;
            ContactsDataHolder contacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            var admins = new List<LearningPathAdministrator>() { new LearningPathAdministrator() { Id = 1 } };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockResourceValidator.Setup(mock => mock.IsUserRegisteredOnDevice(TestConstants.TestEmail1)).Returns(false);
            mockResourceValidator.Setup(mock => mock.DoesExistUserAsync(TestConstants.TestEmail1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(true);
            mockConfigHelper.Setup(mock => mock.IsHubDevice()).Returns(false);

            var result = (StatusCodeResult)await learningPathAdminController.AddLearningPathAdministratorsAsync(learningPathId, contacts);

            Assert.Equal(204, result.StatusCode);
            mockLearningPathAdminServiceInternal.Verify(mock => mock.AddLearningPathAdministratorsAsync(It.IsAny<MlxUser>(), learningPathId, contacts), Times.Once);
        }

        [Fact]
        public async Task RemoveLearningPathAdministratorsAsync_InvalidLearningPath_Failure()
        {
            var learningPathId = 1;
            ContactsDataHolder contacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => learningPathAdminController.RemoveLearningPathAdministratorsAsync(learningPathId, contacts));
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.RemoveLearningPathAdministratorsAsync(It.IsAny<MlxUser>(), learningPathId, contacts), Times.Never);
        }

        [Fact]
        public async Task RemoveLearningPathAdministratorsAsync_ForbiddenLearningPath_Failure()
        {
            var learningPathId = 1;
            ContactsDataHolder contacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => learningPathAdminController.RemoveLearningPathAdministratorsAsync(learningPathId, contacts));
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.RemoveLearningPathAdministratorsAsync(It.IsAny<MlxUser>(), learningPathId, contacts), Times.Never);
        }

        [Fact]
        public async Task RemoveLearningPathAdministratorsAsync_Success()
        {
            var learningPathId = 1;
            ContactsDataHolder contacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            var admins = new List<LearningPathAdministrator>() { new LearningPathAdministrator() { Id = 1 } };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(true);
            mockLearningPathAdminServiceInternal.Setup(mock => mock.GetLearningPathAdministrators(It.IsAny<MlxUser>(), learningPathId, It.IsAny<string>())).Returns(admins);

            var res = (StatusCodeResult)await learningPathAdminController.RemoveLearningPathAdministratorsAsync(learningPathId, contacts);
            Assert.Equal(204, res.StatusCode);
            mockLearningPathAdminServiceInternal.Verify(mock => mock.RemoveLearningPathAdministratorsAsync(It.IsAny<MlxUser>(), learningPathId, contacts), Times.Once);
        }

        [Fact]
        public async Task RemoveLearningPathAdministratorAsync_InvalidLearningPath_Failure()
        {
            var learningPathId = 1;
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => learningPathAdminController.RemoveLearningPathAdministratorAsync(learningPathId, 1));
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.RemoveLearningPathAdministratorAsync(It.IsAny<MlxUser>(), learningPathId, 1), Times.Never);
        }

        [Fact]
        public async Task RemoveLearningPathAdministratorAsync_ForbiddenLearningPath_Failure()
        {
            var learningPathId = 1;
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => learningPathAdminController.RemoveLearningPathAdministratorAsync(learningPathId, 1));
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.RemoveLearningPathAdministratorAsync(It.IsAny<MlxUser>(), learningPathId, 1), Times.Never);
        }

        [Fact]
        public async Task RemoveLearningPathAdministratorAsync_Success()
        {
            var learningPathId = 1;
            var admins = new List<LearningPathAdministrator>() { new LearningPathAdministrator() { Id = 1 } };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(true);
            mockLearningPathAdminServiceInternal.Setup(mock => mock.GetLearningPathAdministrators(It.IsAny<MlxUser>(), learningPathId, It.IsAny<string>())).Returns(admins);

            var res = (StatusCodeResult)await learningPathAdminController.RemoveLearningPathAdministratorAsync(learningPathId, 1);

            Assert.Equal(204, res.StatusCode);
            mockLearningPathAdminServiceInternal.Verify(mock => mock.RemoveLearningPathAdministratorAsync(It.IsAny<MlxUser>(), learningPathId, 1), Times.Once);
        }

        [Fact]
        public void EditLearningPathMetadataV2_InvalidLearningPath_Failure()
        {
            var learningPathId = 1;
            LearningPathLocalizedUIMetadata lpData = new LearningPathLocalizedUIMetadata() { OrganizationId = 1 };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(false);

            var ex = Assert.Throws<HttpException>(() => learningPathAdminController.EditLearningPathMetadataV2(learningPathId, lpData));
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId), ex.Message);
            mockLearningPathAdminServiceInternal.Verify(mock => mock.UpdateLearningPathMetadataV2(It.IsAny<MlxUser>(), learningPathId, lpData), Times.Never);
        }

        [Fact]
        public void EditLearningPathMetadataV2_ForbiddenLearningPath_Failure()
        {
            var learningPathId = 1;
            LearningPathLocalizedUIMetadata lpData = new LearningPathLocalizedUIMetadata() { OrganizationId = 1 };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(false);

            var ex = Assert.Throws<HttpException>(() => learningPathAdminController.EditLearningPathMetadataV2(learningPathId, lpData));
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId), ex.Message);
            mockLearningPathAdminServiceInternal.Verify(mock => mock.UpdateLearningPathMetadataV2(It.IsAny<MlxUser>(), learningPathId, lpData), Times.Never);
        }

        [Fact]
        public void EditLearningPathMetadataV2_InvalidCertificateTemplate_Failure()
        {
            var learningPathId = 1;
            LearningPathLocalizedUIMetadata lpData = new LearningPathLocalizedUIMetadata() { OrganizationId = 1, CertificateTemplateIds = new List<LocalizedCertificateTemplateData>() { new LocalizedCertificateTemplateData() { CertificateTemplateId = 1 } } };

            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(true); 
            mockResourceValidator.Setup(m => m.DoesExistCertificateTemplate(1)).Returns(false);

            var ex = Assert.Throws<HttpException>(() => learningPathAdminController.EditLearningPathMetadataV2(learningPathId, lpData));
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorInvalidRequestBodyAttribute, "CertificateTemplateId"), ex.Message);
            mockLearningPathAdminServiceInternal.Verify(mock => mock.UpdateLearningPathMetadataV2(It.IsAny<MlxUser>(), learningPathId, lpData), Times.Never);
        }

        [Fact]
        public void EditLearningPathMetadataV2_Success()
        {
            var learningPathId = 1;
            LearningPathLocalizedUIMetadata lpData = new LearningPathLocalizedUIMetadata() { OrganizationId = 1, CertificateTemplateIds = new List<LocalizedCertificateTemplateData>() { new LocalizedCertificateTemplateData() { CertificateTemplateId = 1 } } };

            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin; 
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistCertificateTemplate(1)).Returns(true);

            var result = (StatusCodeResult)learningPathAdminController.EditLearningPathMetadataV2(learningPathId, lpData);

            Assert.Equal(204, result.StatusCode);
            mockLearningPathAdminServiceInternal.Verify(mock => mock.UpdateLearningPathMetadataV2(It.IsAny<MlxUser>(), learningPathId, lpData), Times.Once);
        }

        [Fact]
        public void DeleteLearningPath_InvalidLearningPath_Failure()
        {
            var learningPathId = 1;
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(false);

            var ex = Assert.Throws<HttpException>(() => learningPathAdminController.DeleteLearningPath(learningPathId));
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.DeleteLearningPath(It.IsAny<MlxUser>(), learningPathId), Times.Never);
        }

        [Fact]
        public void DeleteLearningPath_ForbiddenLearningPath_Failure()
        {
            var learningPathId = 1;
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(false);

            var ex = Assert.Throws<HttpException>(() => learningPathAdminController.DeleteLearningPath(learningPathId));
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.DeleteLearningPath(It.IsAny<MlxUser>(), learningPathId), Times.Never);
        }

        [Fact]
        public void DeleteLearningPath_Success()
        {
            var learningPathId = 1;
            var admins = new List<LearningPathAdministrator>() { new LearningPathAdministrator() { Id = 1 } };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(true);
            
            var res = (StatusCodeResult)learningPathAdminController.DeleteLearningPath(learningPathId);

            Assert.Equal(204, res.StatusCode);
            mockLearningPathAdminServiceInternal.Verify(mock => mock.DeleteLearningPath(It.IsAny<MlxUser>(), learningPathId), Times.Once);
        }

        [Fact]
        public void GetLearningPathCourses_InvalidLearningPath_Failure()
        {
            var learningPathId = 1;
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(false);

            var ex = Assert.Throws<HttpException>(() => learningPathAdminController.GetLearningPathCourses(learningPathId));
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.GetLearningPathCourses(It.IsAny<MlxUser>(), learningPathId, string.Empty), Times.Never);
        }

        [Fact]
        public void GetLearningPathCourses_ForbiddenLearningPath_Failure()
        {
            var learningPathId = 1;
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(false);

            var ex = Assert.Throws<HttpException>(() => learningPathAdminController.GetLearningPathCourses(learningPathId));
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.GetLearningPathCourses(It.IsAny<MlxUser>(), learningPathId, string.Empty), Times.Never);
        }

        [Fact]
        public void GetLearningPathCourses_Success()
        {
            var learningPathId = 1;
            var admins = new List<LearningPathAdministrator>() { new LearningPathAdministrator() { Id = 1 } };
            List<LearningPathCourse> lpCourses = new List<LearningPathCourse>() { new LearningPathCourse() { CourseId = 1 } };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(true);

            mockLearningPathAdminServiceInternal.Setup(mock => mock.GetLearningPathCourses(It.IsAny<MlxUser>(), learningPathId, string.Empty)).Returns(lpCourses);

            var result = (ObjectResult)learningPathAdminController.GetLearningPathCourses(learningPathId);

            Assert.Equal(200, result.StatusCode);
            Assert.Equal(lpCourses, result.Value);
        }

        [Fact]
        public async Task UpdateLearningPathCoursesAsync_InvalidLearningPath_Failure()
        {
            var learningPathId = 1;
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            LearningPathCourseUpdateRequest lpUpdate = new LearningPathCourseUpdateRequest() { AddedCourses = new List<LearningPathCourseBase> { new LearningPathCourseBase { CourseId = 1 } } };
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => learningPathAdminController.UpdateLearningPathCoursesAsync(learningPathId, lpUpdate));
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.UpdateLearningPathCoursesAsync(It.IsAny<MlxUser>(), learningPathId, lpUpdate), Times.Never);
        }

        [Fact]
        public async Task UpdateLearningPathCoursesAsync_ForbiddenLearningPath_Failure()
        {
            var learningPathId = 1;
            LearningPathCourseUpdateRequest lpUpdate = new LearningPathCourseUpdateRequest() { AddedCourses = new List<LearningPathCourseBase> { new LearningPathCourseBase { CourseId = 1 } } };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => learningPathAdminController.UpdateLearningPathCoursesAsync(learningPathId, lpUpdate));
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.UpdateLearningPathCoursesAsync(It.IsAny<MlxUser>(), learningPathId, lpUpdate), Times.Never);
        }

        [Fact]
        public async Task UpdateLearningPathCoursesAsync_Success()
        {
            var learningPathId = 1;
            LearningPathCourseUpdateRequest lpUpdate = new LearningPathCourseUpdateRequest() { AddedCourses = new List<LearningPathCourseBase> { new LearningPathCourseBase { CourseId = 1 } } };
            var admins = new List<LearningPathAdministrator>() { new LearningPathAdministrator() { Id = 1 } };
            List<LearningPathCourse> lpCourses = new List<LearningPathCourse>() { new LearningPathCourse() { CourseId = 1 } };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            learningPathAdminController.ControllerContext.HttpContext.Request.Headers[HeaderNames.AcceptLanguage] = "en-US";
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(true);

            var res = (StatusCodeResult)await learningPathAdminController.UpdateLearningPathCoursesAsync(learningPathId, lpUpdate);

            Assert.Equal(204, res.StatusCode);
            mockLearningPathAdminServiceInternal.Verify(mock => mock.UpdateLearningPathCoursesAsync(It.IsAny<MlxUser>(), learningPathId, lpUpdate), Times.Once);
        }

        [Fact]
        public void RemoveLearningPathUsers_InvalidLearningPath_Failure()
        {
            var learningPathId = 1;
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            UserIdDataHolder userIds = new UserIdDataHolder() { Ids = new List<int> { 1 } };
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(false);

            var ex = Assert.Throws<HttpException>(() => learningPathAdminController.RemoveLearningPathUsers(learningPathId, userIds));
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.RemoveLearningPathUsers(It.IsAny<MlxUser>(), learningPathId, userIds), Times.Never);
        }

        [Fact]
        public void RemoveLearningPathUsers_ForbiddenLearningPath_Failure()
        {
            var learningPathId = 1;
            UserIdDataHolder userIds = new UserIdDataHolder() { Ids = new List<int> { 1 } };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(false);

            var ex = Assert.Throws<HttpException>(() => learningPathAdminController.RemoveLearningPathUsers(learningPathId, userIds));
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.RemoveLearningPathUsers(It.IsAny<MlxUser>(), learningPathId, userIds), Times.Never);
        }

        [Fact]
        public void RemoveLearningPathUsers_Success()
        {
            var learningPathId = 1;
            UserIdDataHolder userIds = new UserIdDataHolder() { Ids = new List<int> { 1 } };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(true);

            var res = (StatusCodeResult)learningPathAdminController.RemoveLearningPathUsers(learningPathId, userIds);
            Assert.Equal(204, res.StatusCode);
            mockLearningPathAdminServiceInternal.Verify(mock => mock.RemoveLearningPathUsers(It.IsAny<MlxUser>(), learningPathId, userIds), Times.Once);
        }

        [Fact]
        public void GetLearningPathUsers_InvalidLearningPath_Failure()
        {
            var learningPathId = 1;
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(false);

            var ex = Assert.Throws<HttpException>(() => learningPathAdminController.GetLearningPathUsers(learningPathId, string.Empty));
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.GetLearningPathUsers(It.IsAny<MlxUser>(), learningPathId, string.Empty, 0, 1000), Times.Never);
        }

        [Fact]
        public void GetLearningPathUsers_ForbiddenLearningPath_Failure()
        {
            var learningPathId = 1;
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(false);

            var ex = Assert.Throws<HttpException>(() => learningPathAdminController.GetLearningPathUsers(learningPathId, string.Empty));
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.GetLearningPathUsers(It.IsAny<MlxUser>(), learningPathId, string.Empty, 0, 1000), Times.Never);
        }

        [Fact]
        public void GetLearningPathUsers_InvalidSearchTerm_Failure()
        {
            var learningPathId = 1;
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(true);

            var ex = Assert.Throws<HttpException>(() => learningPathAdminController.GetLearningPathUsers(learningPathId, "ab"));
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal(ErrorResource.ErrorInvalidUserSearch, ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.GetLearningPathUsers(It.IsAny<MlxUser>(), learningPathId, "ab", 0, 1000), Times.Never);
        }

        [Fact]
        public void GetLearningPathUsers_Success()
        {
            var learningPathId = 1;
            UsersModel users = new UsersModel() { TotalUsers = 1 };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            learningPathAdminController.ControllerContext.HttpContext.Request.Headers[HeaderNames.AcceptLanguage] = "en-US";
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(true);

            mockLearningPathAdminServiceInternal.Setup(mock => mock.GetLearningPathUsers(It.IsAny<MlxUser>(), learningPathId, "abcd", 0, 1000)).Returns(users);

            var result = (ObjectResult)learningPathAdminController.GetLearningPathUsers(learningPathId, "abcd");
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(users, result.Value);
        }

        [Fact]
        public async Task GetLearningPathGroupsAsync_InvalidLearningPath_Failure()
        {
            var learningPathId = 1;
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => learningPathAdminController.GetLearningPathGroupsAsync(learningPathId));
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.GetLearningPathGroupsAsync(learningPathId), Times.Never);
        }

        [Fact]
        public async Task GetLearningPathGroupsAsync_ForbiddenLearningPath_Failure()
        {
            var learningPathId = 1;
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => learningPathAdminController.GetLearningPathGroupsAsync(learningPathId));
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.GetLearningPathGroupsAsync(learningPathId), Times.Never);
        }

        [Fact]
        public async Task GetLearningPathGroupsAsync_Success()
        {
            // setup
            int learningPathId = 1;
            var expected = new List<GroupInfo> { new GroupInfo { GroupId = 1, GroupName = "G" } };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockLearningPathAdminServiceInternal.Setup(service => service.GetLearningPathGroupsAsync(It.IsAny<int>())).ReturnsAsync(expected);

            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(true);
            // test method
            var actual = await learningPathAdminController.GetLearningPathGroupsAsync(learningPathId);
            ObjectResult res = (ObjectResult)actual;

            // asserts
            Assert.Equal(200, res.StatusCode);
            Assert.IsType<List<GroupInfo>>(res.Value);
            mockLearningPathAdminServiceInternal.Verify(c => c.GetLearningPathGroupsAsync(learningPathId), Times.Once);
        }

        [Fact]
        public async Task DeleteProgressAsync_InvalidLearningPath_Failure()
        {
            var learningPathId = 1;
            ContactsDataHolder userContacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => learningPathAdminController.DeleteProgressAsync(learningPathId, userContacts));
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.DeleteLearningPathUserProgressAsync(It.IsAny<int>(), learningPathId, userContacts), Times.Never);
        }

        [Fact]
        public async Task DeleteProgressAsync_InvalidUser_Failure()
        {
            var learningPathId = 1;
            ContactsDataHolder userContacts = new ContactsDataHolder() { Contacts = new List<string>() { string.Empty } };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(true);

            var ex = await Assert.ThrowsAsync<HttpException>(() => learningPathAdminController.DeleteProgressAsync(learningPathId,userContacts));
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorInvalidRequestBodyAttribute, "userContact"), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.DeleteLearningPathUserProgressAsync(It.IsAny<int>(), learningPathId, userContacts), Times.Never);
        }

        [Fact]
        public async Task DeleteProgressAsync_Success()
        {
            var learningPathId = 1;
            ContactsDataHolder userContacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            UsersModel users = new UsersModel() { TotalUsers = 1 };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(true);

            var res = (StatusCodeResult)await learningPathAdminController.DeleteProgressAsync(learningPathId, userContacts);
            Assert.Equal(204, res.StatusCode);
            mockLearningPathAdminServiceInternal.Verify(mock => mock.DeleteLearningPathUserProgressAsync(It.IsAny<int>(), learningPathId, userContacts), Times.Once);
        }

        [Fact]
        public async Task GetCategoriesAndCoursesAsync_InvalidLearningPath_Failure()
        {
            var learningPathId = 1;
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => learningPathAdminController.GetCategoriesAndCoursesAsync(learningPathId));
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.GetCategoriesAndCoursesAsync(learningPathId, It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task GetCategoriesAndCoursesAsync_ForbiddenLearningPath_Failure()
        {
            var learningPathId = 1;
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => learningPathAdminController.GetCategoriesAndCoursesAsync(learningPathId));
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId), ex.Message);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.GetCategoriesAndCoursesAsync(learningPathId, It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task GetCategoriesAndCoursesAsync_ReturnSuccessResponse()
        {
            var learningPathId = 1;
            var homeModel = new HomeModel();
            learningPathAdminController.ControllerContext.HttpContext.Request.Headers[HeaderNames.AcceptLanguage] = "en-US";
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(true);
            var lp = new LearningPath() { LearningPathID = 1 };
            mockAuthorizationManager.Setup(m => m.CanPerformLearningPathAdminOperations(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<HashSet<string>>())).Returns(true);

            mockLearningPathAdminServiceInternal.Setup(m => m.GetCategoriesAndCoursesAsync(It.IsAny<int>(), It.IsAny<string>())).ReturnsAsync(homeModel);
            ObjectResult result = (ObjectResult)(await learningPathAdminController.GetCategoriesAndCoursesAsync(learningPathId));

            // Assert
            Assert.Equal(((int)HttpStatusCode.OK).ToString(), result.StatusCode.ToString());
            Assert.Equal(homeModel, result.Value);

            mockLearningPathAdminServiceInternal.Verify(mock => mock.GetCategoriesAndCoursesAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task AssignLearningPathToUsersAsync_InvalidLearningPath_Failure()
        {
            var learningPathId = 1;
            ContactsDataHolder contacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => learningPathAdminController.AssignLearningPathToUsersAsync(learningPathId, contacts));
            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId), ex.Message);
            mockLearningPathAdminServiceInternal.Verify(mock => mock.AssignLearningPathToUsersAsync(learningPathId, It.IsAny<List<UserDto>>(), TestConstants.LearningPathAdmin, true, 10), Times.Never);
        }

        [Fact]
        public async Task AssignLearningPathToUsersAsync_ForbiddenLearningPath_Failure()
        {
            var learningPathId = 1;
            ContactsDataHolder contacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(false);

            var ex = await Assert.ThrowsAsync<HttpException>(() => learningPathAdminController.AssignLearningPathToUsersAsync(learningPathId, contacts));
            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId), ex.Message);
            mockLearningPathAdminServiceInternal.Verify(mock => mock.AssignLearningPathToUsersAsync(learningPathId, It.IsAny<List<UserDto>>(), TestConstants.LearningPathAdmin, true, 10), Times.Never);
        }

        [Fact]
        public async Task AssignLearningPathToUsersAsync_NoUser_Failure()
        {
            var learningPathId = 1;
            ContactsDataHolder contacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(true);
            List<UserDto> userdtoS = new List<UserDto>();
            mockUserMapper.Setup(mock => mock.ToUserDtos(It.IsAny<List<string>>(), 10)).Returns(userdtoS);

            var ex = await Assert.ThrowsAsync<HttpException>(() => learningPathAdminController.AssignLearningPathToUsersAsync(learningPathId, contacts));
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal(ErrorResource.ErrorEmptyUserList, ex.Message);
            mockLearningPathAdminServiceInternal.Verify(mock => mock.AssignLearningPathToUsersAsync(learningPathId, It.IsAny<List<UserDto>>(), TestConstants.LearningPathAdmin, true, 10), Times.Never);
        }

        [Fact]
        public async Task AssignLearningPathToUsersAsync_Success()
        {
            var learningPathId = 1;
            ContactsDataHolder contacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            learningPathAdminController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.LearningPathAdmin;
            mockResourceValidator.Setup(mock => mock.DoesExistLearningPath(learningPathId)).Returns(true);
            mockAuthorizationManager.Setup(mock => mock.CanPerformLearningPathAdminOperations(learningPathId, TestConstants.LearningPathAdmin.Id, new HashSet<string>())).Returns(true);

            List<UserDto> userdtoS = new List<UserDto>() { new UserDto() { FirstName = string.Empty } };
            mockUserMapper.Setup(mock => mock.ToUserDtos(It.IsAny<List<string>>(), 10)).Returns(userdtoS);

            var res = (StatusCodeResult)await learningPathAdminController.AssignLearningPathToUsersAsync(learningPathId, contacts);
            Assert.Equal(204, res.StatusCode);
            mockLearningPathAdminServiceInternal.Verify(mock => mock.AssignLearningPathToUsersAsync(learningPathId, It.IsAny<List<UserDto>>(), TestConstants.LearningPathAdmin, true, 10), Times.Once);
        }
        #endregion
    }
}
