// ***********************************************************************
// <copyright file="CategoryController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.API
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.FrontEnd.CustomFilter;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using Microsoft.Learning.Mlx.StAL;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class Category Controller
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    public class CategoryController : BaseController
    {
        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly ICategoryServiceInternal categoryService;

        /// <summary>
        /// Instance of CloudStorageHelper.
        /// </summary>
        private readonly CloudStorageHelper cloudStorageHelper;

        /// <summary>
        /// AuthorizationManager instance used for authorization.
        /// </summary>
        private readonly AuthorizationManager authorizationManager;

        /// <summary>
        /// ResourceValidationHelper instance used for validating resources.
        /// </summary>
        private readonly ResourceValidator resourceValidator;

        /// <summary>
        /// ConfigHelper instance.
        /// </summary>
        private readonly ConfigHelper configHelper;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="CategoryController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="categoryService">Instance of ICategoryServiceInternal</param>
        /// <param name="cloudStorageHelper">Instance of CloudStorageHelper </param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        /// <param name="resourceValidator">ResourceValidationHelper instance used for validating resources.</param>
        /// <param name="configHelper">ConfigHelper instance.</param>
        public CategoryController(
            ILogger<CategoryController> logger, 
            ICategoryServiceInternal categoryService,
            CloudStorageHelper cloudStorageHelper,
            AuthorizationManager authorizationManager,
            ResourceValidator resourceValidator,
            ConfigHelper configHelper)
            : base(logger)
        {
            this.categoryService = categoryService;
            this.cloudStorageHelper = cloudStorageHelper;
            this.authorizationManager = authorizationManager;
            this.resourceValidator = resourceValidator;
            this.configHelper = configHelper;
        }
        #endregion

        #region Public APIs

        /// <summary>
        /// Create a new category
        /// Category data is not localized
        /// </summary>
        /// <param name="categoryMetadata">Category metadata</param>
        /// <returns>IActionResult indicating the status for category addition</returns>
        /// <response code="201">Returns the category Id after successfully creating a new category</response>
        /// <response code="403">The caller doesn't have necessary permission for this organization</response>
        /// <response code="404">Organization doesn't exist</response>
        [HttpPost]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/Category")]
        [Authorize(Roles = Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
        [Consumes(Constants.ApplicationJson)]
        [ValidateModel]
        public async Task<IActionResult> AddCategoryAsync([FromBody] CategoryMetadata categoryMetadata)
        {
            var currentUser = this.HttpContext.GetCurrentUser();
            categoryMetadata.OrganizationId = categoryMetadata.OrganizationId == 0 ? currentUser.OrganizationId : categoryMetadata.OrganizationId;
            if (!resourceValidator.DoesExistOrganization(categoryMetadata.OrganizationId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryMetadata.OrganizationId), categoryMetadata.OrganizationId));
            }

            if (!(await authorizationManager.CanPerformOrganizationAdminOperationsAsync(categoryMetadata.OrganizationId, currentUser.EmailAddress, HttpContext.GetCurrentUserRoles())))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(categoryMetadata.OrganizationId), categoryMetadata.OrganizationId));
            }

            try
            {
                Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "creating a new category", Constants.March23ReleaseAPIExpiryDate));
                return this.StatusCode(StatusCodes.Status201Created, this.categoryService.AddCategory(currentUser, categoryMetadata));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddCategory);
            }
        }

        /// <summary>
        /// Create a new category 
        /// The request body has localized category data
        /// </summary>
        /// <param name="categoryLocalizedUIMetadata">Category metadata</param>
        /// <returns>IActionResult indicating the status for category addition</returns>
        /// <response code="201">Returns the category Id after successfully creating a new category</response>
        /// <response code="403">The caller doesn't have necessary permission for this organization</response>
        /// <response code="404">Organization doesn't exist</response>
        [HttpPost]
        [MapToApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/Category")]
        [Authorize(Roles = Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
        [Consumes(Constants.ApplicationJson)]
        [ValidateModel]
        public async Task<IActionResult> AddCategoryV2Async([FromBody] CategoryLocalizedUIMetadata categoryLocalizedUIMetadata)
        {
            var currentUser = this.HttpContext.GetCurrentUser();
            categoryLocalizedUIMetadata.OrganizationId = (categoryLocalizedUIMetadata.OrganizationId == 0) ? currentUser.OrganizationId : categoryLocalizedUIMetadata.OrganizationId;
            if (!resourceValidator.DoesExistOrganization(categoryLocalizedUIMetadata.OrganizationId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryLocalizedUIMetadata.OrganizationId), categoryLocalizedUIMetadata.OrganizationId));
            }

            if (!(await authorizationManager.CanPerformOrganizationAdminOperationsAsync(categoryLocalizedUIMetadata.OrganizationId, currentUser.EmailAddress, HttpContext.GetCurrentUserRoles())))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(categoryLocalizedUIMetadata.OrganizationId), categoryLocalizedUIMetadata.OrganizationId));
            }

            try
            {
                return this.StatusCode(StatusCodes.Status201Created, this.categoryService.AddCategoryV2(currentUser, categoryLocalizedUIMetadata));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddCategory);
            }
        }

        /// <summary>
        /// Update an existing category
        /// </summary>
        /// <remarks>
        /// Category data not localized.
        /// Changes
        /// 1. Move all the courses in the selected category to the new organization.
        /// 2. If category is being moved from a non common organization to common organization and 'IsGlobalContentEnabled' is enabled.
        ///    No relationship is broken.Update the category organization
        /// 3. Else
        /// 
        ///    3.1. Remove courses assigned to the users in current organization.
        ///    
        ///    3.2. Remove category and its courses from learning paths in current organization.
        ///    
        ///    3.3. Remove category and courses assigned to groups in current organization.
        ///    
        ///    3.4. Update category organization.
        ///    
        /// 4. Only super admin or organization admin of organization to which category is being moved to can call this api.   
        /// </remarks>
        /// <param name="categoryId">Identifier for the category to be updated</param>
        /// <param name="category">Category metadata for update</param>
        /// <param name="isAsync">Run this operation asynchronously.</param>
        /// <returns>Response Message with HTTP status code</returns>
        /// <response code="204">Category updated successfully</response>
        /// <response code="400">Category's Organization can't be updated from Global organization</response>
        /// <response code="403">The caller doesn't have necessary permission for this category/organization</response>
        /// <response code="404">Organization/Category doesn't exist</response>
        [HttpPut]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/Category/{categoryId:int}")]
        [Authorize(Roles = Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        [Consumes(Constants.ApplicationJson)]
        public async Task<IActionResult> UpdateCategoryAsync(
            [FromRoute] int categoryId,
            [FromBody] CategoryMetadata category,
            [FromQuery] bool isAsync = true)
        {
            var currentUser = HttpContext.GetCurrentUser();
            if (!(await resourceValidator.DoesExistCategoryAsync(categoryId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryId), categoryId));
            }

            if (!authorizationManager.CanPerformCategoryAdminOperations(categoryId, currentUser.Id))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(categoryId), categoryId));
            }

            CategoryMetadata existingCategory = await this.categoryService.GetAsync(categoryId);
            if (existingCategory.OrganizationId != category.OrganizationId)
            {
                if (!resourceValidator.DoesExistOrganization(category.OrganizationId))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.NotFound,
                        code: ErrorCode.ResourseNotFound.ToString(),
                        message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(category.OrganizationId), category.OrganizationId));
                }

                if (configHelper.GetGlobalContent() == true && existingCategory.OrganizationId == Constants.DefaultOrganizationId)
                {
                    throw new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: ErrorResource.ErrorDefaultOrgContentMigration);
                }

                if (!(await authorizationManager.CanPerformOrganizationAdminOperationsAsync(category.OrganizationId, currentUser.EmailAddress, HttpContext.GetCurrentUserRoles())))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.Forbidden,
                        code: ErrorCode.Forbidden.ToString(),
                        message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(category.OrganizationId), category.OrganizationId));
                }
            }

            try
            {
                this.categoryService.UpdateCategory(categoryId, currentUser.Id, category);

                // Check if category organization is updated.   
                if (existingCategory.OrganizationId != category.OrganizationId)
                {
                    ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });
                    await this.categoryService.UpdateCategoryOrganizationAsync(
                        categoryId: categoryId,
                        fromOrgId: existingCategory.OrganizationId,
                        toOrgId: category.OrganizationId,
                        apiCaller: currentUser.Id,
                        isAsync: isAsync);
                }

                Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "updating an existing category", Constants.March23ReleaseAPIExpiryDate));
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.UpdateCategory);
            }
        }

        /// <summary>
        /// Update an existing category
        /// </summary>
        /// <remarks>
        /// Category data is localized
        /// Changes
        /// 1. Move all the courses in the selected category to the new organization.
        /// 2. If category is being moved from a non common organization to common organization and 'IsGlobalContentEnabled' is enabled.
        ///    No relationship is broken.Update the category organization
        /// 3. Else
        /// 
        ///    3.1. Remove courses assigned to the users in current organization.
        ///    
        ///    3.2. Remove category and its courses from learning paths in current organization.
        ///    
        ///    3.3. Remove category and courses assigned to groups in current organization.
        ///    
        ///    3.4. Update category organization.
        ///    
        /// 4. Only super admin or organization admin of organization to which category is being moved to can call this api.   
        /// </remarks>
        /// <param name="categoryId">Identifier for the category to be updated</param>
        /// <param name="category">Category metadata for update</param>
        /// <param name="isAsync">Run this operation asynchronously.</param>
        /// <returns>Response Message with HTTP status code</returns>
        /// <response code="204">Category updated successfully</response>
        /// <response code="400">Category's Organization can't be updated from Global organization</response>
        /// <response code="403">The caller doesn't have necessary permission for this category/organization</response>
        /// <response code="404">Organization/Category doesn't exist</response>
        [HttpPut]
        [MapToApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/Category/{categoryId:int}")]
        [Authorize(Roles = Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        [Consumes(Constants.ApplicationJson)]
        public async Task<IActionResult> UpdateCategoryV2Async(
            [FromRoute] int categoryId,
            [FromBody] CategoryLocalizedUIMetadata category,
            [FromQuery] bool isAsync = true)
        {
            var currentUser = HttpContext.GetCurrentUser();
            if (!(await resourceValidator.DoesExistCategoryAsync(categoryId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryId), categoryId));
            }

            if (!authorizationManager.CanPerformCategoryAdminOperations(categoryId, currentUser.Id))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(categoryId), categoryId));
            }

            CategoryMetadata existingCategory = await this.categoryService.GetAsync(categoryId);
            if (existingCategory.OrganizationId != category.OrganizationId)
            {
                if (!resourceValidator.DoesExistOrganization(category.OrganizationId))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.NotFound,
                        code: ErrorCode.ResourseNotFound.ToString(),
                        message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(category.OrganizationId), category.OrganizationId));
                }

                if (configHelper.GetGlobalContent() && existingCategory.OrganizationId == Constants.DefaultOrganizationId)
                {
                    throw new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: ErrorResource.ErrorDefaultOrgContentMigration);
                }

                if (!(await authorizationManager.CanPerformOrganizationAdminOperationsAsync(category.OrganizationId, currentUser.EmailAddress, HttpContext.GetCurrentUserRoles())))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.Forbidden,
                        code: ErrorCode.Forbidden.ToString(),
                        message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(category.OrganizationId), category.OrganizationId));
                }
            }

            try
            {
                this.categoryService.UpdateCategoryV2(categoryId, currentUser.Id, category);

                // Check if category organization is updated.
                if (existingCategory.OrganizationId != category.OrganizationId)
                {
                    ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });
                
                    await this.categoryService.UpdateCategoryOrganizationAsync(
                        categoryId: categoryId,
                        fromOrgId: existingCategory.OrganizationId,
                        toOrgId: category.OrganizationId,
                        apiCaller: currentUser.Id,
                        isAsync: isAsync);
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.UpdateCategory);
            }
        }

        /// <summary>
        /// Delete an existing category
        /// </summary>
        /// <param name="categoryId">Identifier for the category to be deleted</param>
        /// <returns>Response Message with HTTP status code</returns>
        /// <response code="204">Category deleted successfully</response>
        /// <response code="403">The caller doesn't have necessary permission for this category</response>
        /// <response code="404">Category doesn't exist</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/Category/{categoryId:int}")]
        [Authorize(Roles = Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        public async Task<IActionResult> DeleteCategoryAsync([FromRoute] int categoryId)
        {
            var currentUserId = HttpContext.GetCurrentUser().Id;
            if (!(await resourceValidator.DoesExistCategoryAsync(categoryId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryId), categoryId));
            }

            if (!authorizationManager.CanPerformCategoryAdminOperations(categoryId, currentUserId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(categoryId), categoryId));
            }

            try
            {
                this.categoryService.DeleteCategory(categoryId, currentUserId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.DeleteCategory);
            }
        }

        /// <summary>
        /// Add category administrators
        /// </summary>
        /// <param name="categoryId">Category identifier for which administrators are to be added</param>
        /// <param name="administratorContacts">List of administrator contacts to be added</param>
        /// <returns>Response Message with HTTP status code</returns>
        /// <response code="204">Category administrators added successfully</response>
        /// <response code="403">The caller doesn't have necessary permission for this category</response>
        /// <response code="404">Category/user doesn't exist</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/Category/{categoryId:int}/Administrators")]
        [Authorize(Roles = Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> AddCategoryAdminsAsync([FromRoute] int categoryId, [FromBody]ContactsDataHolder administratorContacts)
        {
            var currentUserId = HttpContext.GetCurrentUser().Id;
            if (!(await resourceValidator.DoesExistCategoryAsync(categoryId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryId), categoryId));
            }

            if (!authorizationManager.CanPerformCategoryAdminOperations(categoryId, currentUserId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(categoryId), categoryId));
            }

            foreach (string adminContact in administratorContacts.Contacts)
            {
                if (configHelper.IsHubDevice() && !resourceValidator.IsUserRegisteredOnDevice(adminContact))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.NotFound,
                        code: ErrorCode.ResourseNotFound.ToString(),
                        message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(adminContact), adminContact));
                }
            }

            try
            {
                this.categoryService.AddCategoryAdmins(categoryId, administratorContacts.Contacts, currentUserId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddCategoryAdmins);
            }
        }

        /// <summary>
        /// Remove category administrators.
        /// </summary>
        /// <param name="categoryId">Category identifier from which administrators are to be removed</param>
        /// <param name="administratorContacts">List of administrator contacts to be removed</param>
        /// <returns>Response Message with HTTP status code</returns>
        /// <response code="204">Category administrators removed successfully</response>
        /// <response code="403">The caller doesn't have necessary permission for this category</response>
        /// <response code="404">Category doesn't exist</response>
        [HttpDelete]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/Category/{categoryId:int}/Administrators")]
        [Authorize(Roles = Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> RemoveCategoryAdminsAsync([FromRoute] int categoryId, [FromBody] ContactsDataHolder administratorContacts)
        {
            var currentUserId = HttpContext.GetCurrentUser().Id;            
            Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "removing category administrators", Constants.March23ReleaseAPIExpiryDate));

            if (!(await resourceValidator.DoesExistCategoryAsync(categoryId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryId), categoryId));
            }

            if (!authorizationManager.CanPerformCategoryAdminOperations(categoryId, currentUserId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(categoryId), categoryId));
            }

            try
            {
                this.categoryService.RemoveCategoryAdmins(categoryId, administratorContacts.Contacts, currentUserId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.RemoveCategoryAdmins);
            }
        }

        /// <summary>
        /// Remove category administrator.
        /// </summary>
        /// <param name="categoryId">Category identifier from which administrator is to be removed</param>
        /// <param name="adminUserId">User Id of the administrator to be removed</param>
        /// <returns>Response Message with HTTP status code</returns>
        /// <response code="204">Category administrator removed successfully</response>
        /// <response code="403">The caller doesn't have necessary permission for this category</response>
        /// <response code="404">Category doesn't exist</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/category/{categoryId:int}/administrator/{adminUserId:int}")]
        [Authorize(Roles = Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> RemoveCategoryAdminsAsync([FromRoute] int categoryId, [FromRoute] int adminUserId)
        {
            var currentUserId = HttpContext.GetCurrentUser().Id;
            if (!(await resourceValidator.DoesExistCategoryAsync(categoryId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryId), categoryId));
            }

            if (!authorizationManager.CanPerformCategoryAdminOperations(categoryId, currentUserId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(categoryId), categoryId));
            }

            try
            {
                this.categoryService.RemoveCategoryAdmin(categoryId, adminUserId, currentUserId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.RemoveCategoryAdmins);
            }
        }

        /// <summary>
        /// Add a new course under a category
        /// </summary>
        /// <param name="categoryId">Identifier for the category in which the course is to be added</param>
        /// <param name="courseMetadata">Course metadata for addition</param>
        /// <returns>Response Message with HTTP status code</returns>
        /// <response code="201">Course added successfully</response>
        /// <response code="400">Input validation fails</response>
        /// <response code="404">Category doesn't exist</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/Category/{categoryId:int}/Course")]
        [Authorize(Roles = Roles.Administrator + "," + Roles.SuperAdministrator + "," + Roles.Instructor)]
        [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
        public async Task<IActionResult> AddCourseAsync([FromRoute] int categoryId, [FromBody] CourseMetadata courseMetadata)
        {
            if (!(await resourceValidator.DoesExistCategoryAsync(categoryId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryId), categoryId));
            }

            try
            {
                return this.StatusCode(StatusCodes.Status201Created, this.categoryService.AddCourse(categoryId, this.HttpContext.GetCurrentUser().Id, courseMetadata));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.UploadCourse);
            }
        }

        /// <summary>
        /// Get SAS token with file upload permission
        /// </summary>
        /// <returns>SAS URL with file upload permission</returns>
        /// <response code="200">SAS token generated successfully.</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Category/Upload/SAS")]
        [Authorize(Roles = Roles.Administrator + "," + Roles.SuperAdministrator + "," + Roles.Instructor)]
        public IActionResult GetSASTokenforContainer()
        {
            try
            {
                string blobWriteSASUrl = cloudStorageHelper.GetWriteSASUrlForContainer(Constants.ClientContentUploadContainer);
                return Ok(ContentDeliveryHelper.ReplaceContentEndpoint(blobWriteSASUrl, cloudStorageHelper.Storage.BlobEndpoint, ContentDeliveryHelper.ContentEndpoint));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.BulkUploadContent);
            }
        }

        /// <summary>
        /// Bulk upload courses
        /// </summary>
        /// <remarks>
        /// Bulk upload of course should be done in following manner:
        /// 
        /// 1. Course content files should be organized in a predefined structure.
        /// 2. Get a SAS token for the container in which the course content files are to be uploaded.
        /// 3. Upload the course content files to the container using the SAS token.
        /// 4. Call this API with the category identifier.
        /// </remarks>
        /// <param name="categoryId">Identifier for the category in which the courses are to be added</param>
        /// <param name="importContent">Import content object for holding import related data.</param>
        /// <returns>Response Message with HTTP status code</returns>
        /// <response code="202">Course content files successfully validated and accepted for addition</response>
        /// <response code="400">Invalid Content type/file structure</response>
        /// <response code="404">Category doesn't exist</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/Category/{categoryId:int}/Courses")]
        [Authorize(Roles = Roles.Administrator + "," + Roles.SuperAdministrator + "," + Roles.Instructor)]
        public async Task<IActionResult> AddCoursesAsync([FromRoute] int categoryId, [FromBody] ImportContent importContent)
        {
            if (!(await resourceValidator.DoesExistCategoryAsync(categoryId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryId), categoryId));
            }

            try
            {
                if (importContent.ImportType == ImportContentType.UploadCoursesByFile)
                {
                    if (string.IsNullOrWhiteSpace(importContent.ContentBody))
                    {
                        throw new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: ErrorResource.ErrorInvalidFile);
                    }

                    List<string> fileNames = importContent.ContentBody.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();

                    await this.categoryService.AddCoursesAsync(categoryId, HttpContext.GetCurrentUser().Id, fileNames);
                }
                else
                {
                    await this.categoryService.AddCoursesAsync(categoryId, HttpContext.GetCurrentUser().Id, importContent, string.Concat(HttpContext.Request.Scheme, Uri.SchemeDelimiter, HttpContext.Request.Host.Value));
                }

                return Accepted();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.BulkUploadContent);
            }
        }

        /// <summary>
        /// Get category administrators
        /// </summary>
        /// <param name="offerId">Category identifier for which administrators are to be retrieved</param>
        /// <param name="organizationId">Identifier for the organization containing the category</param>
        /// <returns>List of category administrators and their details</returns>
        /// <response code="200">Category administrators retrieved successfully</response>
        /// <response code="403">Insufficient permissions to get administrators of provided category</response>
        /// <response code="404">Category not found</response>
        [HttpGet]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/category/administrators")]
        [Authorize(Roles = Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(CategoryOfferEntity), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOfferAdminsAsync(
            [FromQuery][Required] int offerId,
            [FromQuery][Required] int organizationId)
        {
            Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "retrieving category administrators", Constants.June23ReleaseAPIExpiryDate));

            int currentUserId = HttpContext.GetCurrentUser().Id;
            if (!(await resourceValidator.DoesExistCategoryAsync(offerId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(offerId), offerId));
            }

            if (!authorizationManager.CanPerformCategoryAdminOperations(offerId, currentUserId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(offerId), offerId));
            }

            try
            {
                CategoryOfferEntity categoryOfferEntity = this.categoryService.GetCategoryAdmins(currentUserId, HttpContext.GetCurrentUser().RoleBitmask, offerId, organizationId);
                return Ok(categoryOfferEntity);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetCategoryAdmin);
            }
        }

        /// <summary>
        /// Get category administrators
        /// </summary>
        /// <param name="categoryId">Category identifier for which administrators are to be retrieved</param>
        /// <param name="organizationId">Identifier for the organization containing the category</param>
        /// <returns>List of category administrators and their details</returns>
        /// <response code="200">Category administrators retrieved successfully</response>
        /// <response code="403">Insufficient permissions to get administrators of provided category</response>
        /// <response code="404">Category not found</response>
        [HttpGet]
        [MapToApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/category/administrators")]
        [Authorize(Roles = Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(CategoryOfferEntity), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCategoryAdminsAsync(
            [FromQuery][Required] int categoryId,
            [FromQuery][Required] int organizationId)
        {
            int currentUserId = HttpContext.GetCurrentUser().Id;
            if (!(await resourceValidator.DoesExistCategoryAsync(categoryId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryId), categoryId));
            }

            if (!authorizationManager.CanPerformCategoryAdminOperations(categoryId, currentUserId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(categoryId), categoryId));
            }

            try
            {
                CategoryOfferEntity categoryOfferEntity = this.categoryService.GetCategoryAdmins(currentUserId, HttpContext.GetCurrentUser().RoleBitmask, categoryId, organizationId);
                return Ok(categoryOfferEntity);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetCategoryAdmin);
            }
        }

        #endregion
    }
}
