// ***********************************************************************************
// <copyright file="CategoryControllerTests.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using Microsoft.Learning.Mlx.StAL;

    using Moq;

    using Xunit;

    /// <summary>
    /// Unit tests for <see cref="CategoryController"/> class.
    /// </summary>
    public class CategoryControllerTests
    {
        private readonly CategoryController categoryController;

        private readonly Mock<ICategoryServiceInternal> mockCategoryService;

        private readonly Mock<CloudStorageHelper> mockCloudStorageHelper;

        private readonly Mock<AuthorizationManager> mockAuthorizationManager;

        private readonly Mock<ResourceValidator> mockResourceValidator;

        private readonly Mock<ConfigHelper> mockConfigHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="CategoryControllerTests"/> class.
        ///  sets up required mocks and controller classes.
        /// </summary>
        public CategoryControllerTests()
        {
            mockCloudStorageHelper = TestMockFactory.GetMockCloudStorageHelper();

            mockCategoryService = new Mock<ICategoryServiceInternal>();
            var mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockAuthorizationManager = new Mock<AuthorizationManager>(mockDataAccessFactory.Object);
            mockResourceValidator = new Mock<ResourceValidator>(new Mock<ILogger<ResourceValidator>>().Object, mockDataAccessFactory.Object);
            mockConfigHelper = new Mock<ConfigHelper>();
            categoryController = new CategoryController(new Mock<ILogger<CategoryController>>().Object, mockCategoryService.Object, mockCloudStorageHelper.Object, mockAuthorizationManager.Object, mockResourceValidator.Object, mockConfigHelper.Object)
            {
                ControllerContext = new ControllerContext(),
            };
            categoryController.ControllerContext.HttpContext = new DefaultHttpContext();
        }

        [Fact]
        public async Task AddCategoryV2Async_MissingOrganization_failure()
        {
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            CategoryLocalizedUIMetadata categoryData = new CategoryLocalizedUIMetadata() { OrganizationId = 1, CategoryNames = new List<LocalizedData>() };

            mockResourceValidator.Setup(m => m.DoesExistOrganization(1)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => categoryController.AddCategoryV2Async(categoryData));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryData.OrganizationId), categoryData.OrganizationId), ex.Message);
            mockCategoryService.Verify(mock => mock.AddCategoryV2(TestConstants.SuperAdmin, categoryData), Times.Never);
        }

        [Fact]
        public async Task AddCategoryV2Async_ForbiddenOrganization_failure()
        {
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            CategoryLocalizedUIMetadata categoryData = new CategoryLocalizedUIMetadata() { OrganizationId = 1, CategoryNames = new List<LocalizedData>() };

            mockResourceValidator.Setup(m => m.DoesExistOrganization(1)).Returns(true);
            mockAuthorizationManager.Setup(m => m.CanPerformOrganizationAdminOperationsAsync(1, TestConstants.SuperAdmin.EmailAddress, new HashSet<string>())).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => categoryController.AddCategoryV2Async(categoryData));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(categoryData.OrganizationId), categoryData.OrganizationId), ex.Message);
            mockCategoryService.Verify(mock => mock.AddCategoryV2(TestConstants.SuperAdmin, categoryData), Times.Never);
        }

        [Fact]
        public async Task AddCategoryV2Async_Success()
        {
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            CategoryLocalizedUIMetadata categoryData = new CategoryLocalizedUIMetadata() { OrganizationId = 1, CategoryNames = new List<LocalizedData>() };

            mockResourceValidator.Setup(m => m.DoesExistOrganization(1)).Returns(true);
            mockAuthorizationManager.Setup(m => m.CanPerformOrganizationAdminOperationsAsync(1, TestConstants.SuperAdmin.EmailAddress, new HashSet<string>())).ReturnsAsync(true);
            await categoryController.AddCategoryV2Async(categoryData);

            mockCategoryService.Verify(mock => mock.AddCategoryV2(TestConstants.SuperAdmin, categoryData), Times.Once);
        }

        #region UpdateCategory

        [Fact]
        public async Task UpdateCategoryV2Async_MissingCategory_failure()
        {
            var categoryId = 1;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            CategoryLocalizedUIMetadata categoryData = new CategoryLocalizedUIMetadata() { OrganizationId = 1, CategoryNames = new List<LocalizedData>() };
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => categoryController.UpdateCategoryV2Async(categoryId, categoryData));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryId), categoryId), ex.Message);
            mockCategoryService.Verify(mock => mock.GetAsync(categoryId), Times.Never);
        }

        [Fact]
        public async Task UpdateCategoryV2Async_ForbiddenCategory_failure()
        {
            var categoryId = 1;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            CategoryLocalizedUIMetadata categoryData = new CategoryLocalizedUIMetadata() { OrganizationId = 1, CategoryNames = new List<LocalizedData>() };
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => categoryController.UpdateCategoryV2Async(categoryId, categoryData));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(categoryId), categoryId), ex.Message);
            mockCategoryService.Verify(mock => mock.GetAsync(categoryId), Times.Never);
        }

        [Fact]
        public async Task UpdateCategoryV2Async_MissingOrganization_failure()
        {
            var categoryId = 1;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            CategoryLocalizedUIMetadata categoryData = new CategoryLocalizedUIMetadata() { OrganizationId = 1, CategoryNames = new List<LocalizedData>() };
            CategoryMetadata existingCategory = new CategoryMetadata() { OrganizationId = 2 };
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            mockCategoryService.Setup(m => m.GetAsync(categoryId)).ReturnsAsync(existingCategory);
            mockResourceValidator.Setup(m => m.DoesExistOrganization(1)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => categoryController.UpdateCategoryV2Async(categoryId, categoryData));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryData.OrganizationId), categoryData.OrganizationId), ex.Message);
            mockCategoryService.Verify(mock => mock.UpdateCategoryV2(categoryId, TestConstants.SuperAdmin.Id, categoryData), Times.Never);
        }

        [Fact]
        public async Task UpdateCategoryV2Async_DefaultOrgUpdate_failure()
        {
            var categoryId = 1;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            CategoryLocalizedUIMetadata categoryData = new CategoryLocalizedUIMetadata() { OrganizationId = 2, CategoryNames = new List<LocalizedData>() };
            CategoryMetadata existingCategory = new CategoryMetadata() { OrganizationId = 1 };
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            mockCategoryService.Setup(m => m.GetAsync(categoryId)).ReturnsAsync(existingCategory);
            mockConfigHelper.Setup(m => m.GetGlobalContent()).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistOrganization(2)).Returns(true);
            var ex = await Assert.ThrowsAsync<HttpException>(() => categoryController.UpdateCategoryV2Async(categoryId, categoryData));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal(ErrorResource.ErrorDefaultOrgContentMigration, ex.Message);
            mockCategoryService.Verify(mock => mock.UpdateCategoryV2(categoryId, TestConstants.SuperAdmin.Id, categoryData), Times.Never);
        }

        [Fact]
        public async Task UpdateCategoryV2Async_ForbiddenOrganization_failure()
        {
            var categoryId = 1;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            CategoryLocalizedUIMetadata categoryData = new CategoryLocalizedUIMetadata() { OrganizationId = 3, CategoryNames = new List<LocalizedData>() };
            CategoryMetadata existingCategory = new CategoryMetadata() { OrganizationId = 2 };
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            mockCategoryService.Setup(m => m.GetAsync(categoryId)).ReturnsAsync(existingCategory);
            mockConfigHelper.Setup(m => m.GetGlobalContent()).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistOrganization(3)).Returns(true);
            mockAuthorizationManager.Setup(m => m.CanPerformOrganizationAdminOperationsAsync(3, TestConstants.SuperAdmin.EmailAddress, new HashSet<string>())).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => categoryController.UpdateCategoryV2Async(categoryId, categoryData));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(categoryData.OrganizationId), categoryData.OrganizationId), ex.Message);
            mockCategoryService.Verify(mock => mock.UpdateCategoryV2(categoryId, TestConstants.SuperAdmin.Id, categoryData), Times.Never);
        }

        [Fact]
        public async Task UpdateCategoryV2Async_Success()
        {
            var categoryId = 1;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            CategoryLocalizedUIMetadata categoryData = new CategoryLocalizedUIMetadata() { OrganizationId = 3, CategoryNames = new List<LocalizedData>() };
            CategoryMetadata existingCategory = new CategoryMetadata() { OrganizationId = 2 };
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            mockCategoryService.Setup(m => m.GetAsync(categoryId)).ReturnsAsync(existingCategory);
            mockConfigHelper.Setup(m => m.GetGlobalContent()).Returns(true);
            mockResourceValidator.Setup(m => m.DoesExistOrganization(3)).Returns(true);
            mockAuthorizationManager.Setup(m => m.CanPerformOrganizationAdminOperationsAsync(3, TestConstants.SuperAdmin.EmailAddress, new HashSet<string>())).ReturnsAsync(true);
            await categoryController.UpdateCategoryV2Async(categoryId, categoryData);

            mockCategoryService.Verify(mock => mock.UpdateCategoryV2(categoryId, TestConstants.SuperAdmin.Id, categoryData), Times.Once);
            mockCategoryService.Verify(Mock => Mock.UpdateCategoryOrganizationAsync(categoryId, 2, 3, TestConstants.SuperAdmin.Id, true), Times.Once);
        }

        #endregion

        #region DeleteCategory

        [Fact]
        public async Task DeleteCategoryAsync_MissingCategory_failure()
        {
            var categoryId = 1;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => categoryController.DeleteCategoryAsync(categoryId));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryId), categoryId), ex.Message);
            mockCategoryService.Verify(mock => mock.DeleteCategory(categoryId, TestConstants.SuperAdmin.Id), Times.Never);
        }

        [Fact]
        public async Task DeleteCategoryAsync_ForbiddenCategory_failure()
        {
            var categoryId = 1;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => categoryController.DeleteCategoryAsync(categoryId));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(categoryId), categoryId), ex.Message);
            mockCategoryService.Verify(mock => mock.DeleteCategory(categoryId, TestConstants.SuperAdmin.Id), Times.Never);
        }

        [Fact]
        public async Task DeleteCategory_ReturnsNoContent_IfDeletionSucceeds()
        {
            int categoryId = 1;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            var result = await categoryController.DeleteCategoryAsync(categoryId);

            // Assert
            Assert.IsType<NoContentResult>(result);
            mockCategoryService.Verify(c => c.DeleteCategory(categoryId, It.IsAny<int>()), Times.Once);
        }
        #endregion

        #region AddCategoryAdminsAsync

        [Fact]
        public async Task AddCategoryAdminsAsync_MissingCategory_Failure()
        {
            var categoryId = 1;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(false);
            ContactsDataHolder contacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            var ex = await Assert.ThrowsAsync<HttpException>(() => categoryController.AddCategoryAdminsAsync(categoryId, contacts));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryId), categoryId), ex.Message);
            mockCategoryService.Verify(mock => mock.AddCategoryAdmins(categoryId, contacts.Contacts, TestConstants.SuperAdmin.Id), Times.Never);
        }

        [Fact]
        public async Task AddCategoryAdminsAsync_ForbiddenCategory_Failure()
        {
            var categoryId = 1;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            ContactsDataHolder contacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            var ex = await Assert.ThrowsAsync<HttpException>(() => categoryController.AddCategoryAdminsAsync(categoryId, contacts));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(categoryId), categoryId), ex.Message);
            mockCategoryService.Verify(mock => mock.AddCategoryAdmins(categoryId, contacts.Contacts, TestConstants.SuperAdmin.Id), Times.Never);
        }

        [Fact]
        public async Task AddCategoryAdminsAsync_OfflineUserInvalid_Failure()
        {
            var categoryId = 1;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            mockConfigHelper.Setup(m => m.IsHubDevice()).Returns(true);
            mockResourceValidator.Setup(m => m.IsUserRegisteredOnDevice(TestConstants.TestEmail1)).Returns(false);

            ContactsDataHolder contacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            var ex = await Assert.ThrowsAsync<HttpException>(() => categoryController.AddCategoryAdminsAsync(categoryId, contacts));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, "adminContact", TestConstants.TestEmail1), ex.Message);
            mockCategoryService.Verify(mock => mock.AddCategoryAdmins(categoryId, contacts.Contacts, TestConstants.SuperAdmin.Id), Times.Never);
        }

        [Fact]
        public async Task AddCategoryAdminsAsync_Success()
        {
            var categoryId = 1;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            mockConfigHelper.Setup(m => m.IsHubDevice()).Returns(true);
            mockResourceValidator.Setup(m => m.IsUserRegisteredOnDevice(TestConstants.TestEmail1)).Returns(true);

            ContactsDataHolder contacts = new ContactsDataHolder() { Contacts = new List<string>() { TestConstants.TestEmail1 } };
            await categoryController.AddCategoryAdminsAsync(categoryId, contacts);

            mockCategoryService.Verify(mock => mock.AddCategoryAdmins(categoryId, contacts.Contacts, TestConstants.SuperAdmin.Id), Times.Once);
        }

        #endregion

        #region RemoveCategoryAdminsAsync

        [Fact]
        public async Task RemoveCategoryAdminsAsync_MissingCategory_Failure()
        {
            var categoryId = 1;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => categoryController.RemoveCategoryAdminsAsync(categoryId, TestConstants.LearningPathAdmin.Id));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryId), categoryId), ex.Message);
            mockCategoryService.Verify(mock => mock.RemoveCategoryAdmin(categoryId, TestConstants.LearningPathAdmin.Id, TestConstants.SuperAdmin.Id), Times.Never);
        }

        [Fact]
        public async Task RemoveCategoryAdminsAsync_ForbiddenCategory_Failure()
        {
            var categoryId = 1;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => categoryController.RemoveCategoryAdminsAsync(categoryId, TestConstants.LearningPathAdmin.Id));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(categoryId), categoryId), ex.Message);
            mockCategoryService.Verify(mock => mock.RemoveCategoryAdmin(categoryId, TestConstants.LearningPathAdmin.Id, TestConstants.SuperAdmin.Id), Times.Never);
        }

        [Fact]
        public async Task RemoveCategoryAdminsAsync_Success()
        {
            var categoryId = 1;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            await  categoryController.RemoveCategoryAdminsAsync(categoryId, TestConstants.LearningPathAdmin.Id);

            mockCategoryService.Verify(mock => mock.RemoveCategoryAdmin(categoryId, TestConstants.LearningPathAdmin.Id, TestConstants.SuperAdmin.Id), Times.Once);
        }

        #endregion

        #region AddCourses

        [Fact]
        public async Task AddCourseAsync_CourseMetadata_MissingCategory_Failure()
        {
            var categoryId = 1;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(false);
            CourseMetadata courseData = new CourseMetadata() { CourseName = "abc" };
            var ex = await Assert.ThrowsAsync<HttpException>(() => categoryController.AddCourseAsync(categoryId, courseData));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryId), categoryId), ex.Message);
            mockCategoryService.Verify(mock => mock.AddCourse(categoryId, TestConstants.SuperAdmin.Id, courseData), Times.Never);
        }

        [Fact]
        public async Task AddCourseAsync_CourseMetadata_Success()
        {
            var categoryId = 1;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);
            CourseMetadata courseData = new CourseMetadata() { CourseName = "abc" };
            mockCategoryService.Setup(mock => mock.AddCourse(categoryId, TestConstants.SuperAdmin.Id, courseData)).Returns(2);
            var result = (ObjectResult)await categoryController.AddCourseAsync(categoryId, courseData);

            Assert.Equal(2, result.Value);
        }

        [Fact]
        public async Task AddCourseAsync_MissingCategory_Failure()
        {
            var categoryId = 1;
            ImportContent importContent = new ImportContent();
            importContent.ImportType = ImportContentType.UploadCoursesByFile;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => categoryController.AddCoursesAsync(categoryId, importContent));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryId), categoryId), ex.Message);
            mockCategoryService.Verify(mock => mock.AddCoursesAsync(categoryId, TestConstants.SuperAdmin.Id, It.IsAny<List<string>>()), Times.Never);
        }

        [Fact]
        public async Task AddCourses_ReturnsErrorReponse_ForMissingOrInvalidFileName()
        {
            ImportContent importContent = new ImportContent();
            importContent.ImportType = ImportContentType.UploadCoursesByFile;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);

            var ex = await Assert.ThrowsAsync<HttpException>(() => categoryController.AddCoursesAsync(1, importContent));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal(ErrorResource.ErrorInvalidFile, ex.Message);
            mockCategoryService.Verify(mcs => mcs.AddCoursesAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<string>>()), Times.Never());
        }

        [Fact]
        public async Task AddCourses_ShouldAddCourseFiles_forValidFileNames()
        {
            List<string> fileList = new List<string>() { "file1", "file2" };
            ImportContent importContent = new ImportContent();
            importContent.ImportType = ImportContentType.UploadCoursesByFile;
            importContent.ContentBody = "file1,file2";
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);

            var result = await categoryController.AddCoursesAsync(1, importContent);

            Assert.IsType<AcceptedResult>(result);
            mockCategoryService.Verify(mcs => mcs.AddCoursesAsync(1, It.IsAny<int>(), fileList), Times.Once());
        }
        #endregion

        #region GetCategoryAdmins

        [Fact]
        public async Task GetCategoryAdminsAsync_MissingCategory_Failure()
        {
            var categoryId = 1;
            var orgId = 1;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => categoryController.GetCategoryAdminsAsync(categoryId, orgId));

            Assert.Equal(HttpStatusCode.NotFound, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryId), categoryId), ex.Message);
            mockCategoryService.Verify(mock => mock.GetCategoryAdmins(TestConstants.SuperAdmin.Id, TestConstants.SuperAdmin.RoleBitmask, categoryId, orgId), Times.Never);
        }

        [Fact]
        public async Task GetCategoryAdminsAsync_ForbiddenCategory_Failure()
        {
            var categoryId = 1;
            var orgId = 1;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(false);
            var ex = await Assert.ThrowsAsync<HttpException>(() => categoryController.GetCategoryAdminsAsync(categoryId, orgId));

            Assert.Equal(HttpStatusCode.Forbidden, ex.HttpStatus);
            Assert.Equal(string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(categoryId), categoryId), ex.Message);
            mockCategoryService.Verify(mock => mock.GetCategoryAdmins(TestConstants.SuperAdmin.Id, TestConstants.SuperAdmin.RoleBitmask, categoryId, orgId), Times.Never);
        }

        [Fact]
        public async Task GetCategoryAdminsAsync_Success()
        {
            var categoryId = 1;
            var orgId = 1;
            categoryController.ControllerContext.HttpContext.Items["ContextCurrentUser"] = TestConstants.SuperAdmin;
            mockResourceValidator.Setup(m => m.DoesExistCategoryAsync(1)).ReturnsAsync(true);
            mockAuthorizationManager.Setup(m => m.CanPerformCategoryAdminOperations(1, TestConstants.SuperAdmin.Id)).Returns(true);
            CategoryOfferEntity categoryAdmins = new CategoryOfferEntity() { AdminModel = new CoursesModel() };
            mockCategoryService.Setup(mock => mock.GetCategoryAdmins(TestConstants.SuperAdmin.Id, TestConstants.SuperAdmin.RoleBitmask, categoryId, orgId)).Returns(categoryAdmins);
            var res = (ObjectResult)categoryController.GetCategoryAdminsAsync(categoryId, orgId).Result;

            Assert.Equal(categoryAdmins, res.Value);
        }
        #endregion
    }
}
