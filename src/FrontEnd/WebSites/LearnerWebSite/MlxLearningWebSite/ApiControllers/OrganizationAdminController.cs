// **********************************************************************************
// <copyright file="OrganizationAdminController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// **********************************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.API
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.FrontEnd.CustomFilter;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Organization Administration Controller.
    /// </summary>
    /// <seealso cref="OrganizationAdminController"/>
    [ApiController]
    [ApiVersion("1.0")]
    public class OrganizationAdminController : BaseController
    {
        /// <summary>
        /// The organization administration service injected in constructor.
        /// </summary>
        private readonly IOrganizationAdminServiceInternal organizationAdminService;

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
        /// Initializes a new instance of the <see cref="OrganizationAdminController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="organizationAdminService">The organization administration service object.</param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        /// <param name="resourceValidator">ResourceValidationHelper instance used for validating resources.</param>
        /// <param name="configHelper">ConfigHelper instance.</param>
        public OrganizationAdminController(
            ILogger<OrganizationAdminController> logger, 
            IOrganizationAdminServiceInternal organizationAdminService, 
            AuthorizationManager authorizationManager,
            ResourceValidator resourceValidator,
            ConfigHelper configHelper)
            : base(logger)
        {
            this.organizationAdminService = organizationAdminService;
            this.authorizationManager = authorizationManager;
            this.resourceValidator = resourceValidator;
            this.configHelper = configHelper;
        }
        #endregion

        #region Public APIs

        /// <summary>
        /// Get all organization administrators.
        /// </summary>
        /// <returns>List of all organization administrators.</returns>
        /// <response code="200">Successful retrieval of organization admins.</response>
        /// <response code="204">No organization admins added in instance.</response>
        /// <response code="403">Insufficient permissions to get organization administrators</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/organizationadministrator")]
        [Authorize(Roles = Roles.SuperAdministrator + "," + Roles.GroupAdministrator)]
        [ProducesResponseType(typeof(List<OrganizationAdminDTO>), StatusCodes.Status200OK)]
        public IActionResult GetOrganizationAdmins()
        {
            var currentUser = HttpContext.GetCurrentUser();
            if (!authorizationManager.CanPerformOrganizationAdminOperations(currentUser.EmailAddress, HttpContext.GetCurrentUserRoles()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: ErrorResource.ErrorPermissionDeniedForOperation);
            }

            try
            {
                var isSuperAdmin = authorizationManager.IsUserInRole(currentUser.RoleBitmask, Roles.SuperAdministrator);
                List<OrganizationAdminDTO> organizationAdmins = this.organizationAdminService.GetOrganizationAdmins(isSuperAdmin, currentUser.EmailAddress);
                return organizationAdmins.Any() ? this.Ok(organizationAdmins) : (IActionResult)this.NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetAllOrganizationAdmins);
            }
        }

        /// <summary>
        /// Get organizations for current authenticated user.
        /// </summary>
        /// <returns>List of organization identifiers for which the current user has access.</returns>
        /// <response code="200">Successful retrieval of organizations.</response>
        /// <response code="204">No administrable organizations for current user.</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/organizationadministrator/organizations")]
        [Authorize(Roles = Roles.SuperAdministrator + "," + Roles.LearningPathAdministrator + "," + Roles.Administrator + "," + Roles.GroupAdministrator + "," + Roles.Instructor)]
        [ProducesResponseType(typeof(List<OrganizationDTO>), StatusCodes.Status200OK)]
        public IActionResult GetOrganizationsForUser()
        {
            try
            {
                var currentUser = HttpContext.GetCurrentUser();
                var isSuperAdmin = authorizationManager.IsUserInRole(currentUser.RoleBitmask, Roles.SuperAdministrator);
                List<OrganizationDTO> organizations = this.organizationAdminService.GetOrganizationsForUser(isSuperAdmin, currentUser.EmailAddress);
                return organizations.Any() ? this.Ok(organizations) : (IActionResult)this.NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetAllOrganizationsForUser);
            }
        }

        /// <summary>
        /// Create new Organization Admin.
        /// </summary>
        /// <param name="organizationAdminData">The organization admin data <see cref="OrganizationAdminDTO"/>.</param>
        /// <returns>Http response with status code.</returns>
        /// <response code="201">Successful creation of organization admin.</response>
        /// <response code="400">Request payload format is invalid or Organization Identifier list in request payload is empty.</response>
        /// <response code="403">Insufficient permissions to add organization administrator</response>
        /// <response code="404">No admin found with the provided contact.</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/organizationadministrator")]
        [Authorize(Roles = Roles.SuperAdministrator + "," + Roles.GroupAdministrator)]
        [ProducesResponseType(typeof(void), StatusCodes.Status201Created)]
        [Consumes(Constants.ApplicationJson)]
        [ValidateModel]
        public IActionResult AddOrganizationAdmin([FromBody] OrganizationAdminDTO organizationAdminData)
        {
            var currentUser = HttpContext.GetCurrentUser();
            if (!authorizationManager.CanPerformOrganizationAdminOperations(currentUser.EmailAddress, HttpContext.GetCurrentUserRoles()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: ErrorResource.ErrorPermissionDeniedForOperation);
            }

            if (organizationAdminData.OrganizationIds?.Any() != true)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorInvalidRequestBodyAttribute, nameof(organizationAdminData.OrganizationIds)));
            }

            if (configHelper.IsHubDevice() && !resourceValidator.IsUserRegisteredOnDevice(organizationAdminData.Contact))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(organizationAdminData.Contact), organizationAdminData.Contact));
            }

            try
            {
                this.organizationAdminService.AddOrganizationAdmin(organizationAdminData, currentUser.Id);
                return this.StatusCode(StatusCodes.Status201Created);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddOrganizationAdmin);
            }
        }

        /// <summary>
        /// Update organization admin.
        /// </summary>
        /// <param name="organizationAdminData">The updated organization admin data.</param>
        /// <returns>Http response with status code.</returns>
        /// <response code="204">Successful update of organization admin data.</response>
        /// <response code="400">Organization Identifier list in request payload is empty or Request payload format is invalid.</response>
        /// <response code="403">Insufficient permissions to update organization administrator</response>
        [HttpPut]
        [Route("api/v{version:apiVersion}/organizationadministrator")]
        [Authorize(Roles = Roles.SuperAdministrator + "," + Roles.GroupAdministrator)]
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        [Consumes(Constants.ApplicationJson)]
        [ValidateModel]
        public IActionResult UpdateOrganizationAdmin([FromBody] OrganizationAdminDTO organizationAdminData)
        {
            var currentUser = HttpContext.GetCurrentUser();
            if (!authorizationManager.CanPerformOrganizationAdminOperations(currentUser.EmailAddress, HttpContext.GetCurrentUserRoles()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: ErrorResource.ErrorPermissionDeniedForOperation);
            }

            // If org list is empty return unprocessible entity
            if (organizationAdminData.OrganizationIds?.Any() != true)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorInvalidRequestBodyAttribute, nameof(organizationAdminData.OrganizationIds)));
            }

            try
            {
                this.organizationAdminService.UpdateOrganizationAdmin(organizationAdminData, currentUser.Id);
                return this.NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.UpdateOrganizationAdmin);
            }
        }

        /// <summary>
        /// Delete organization Admin.
        /// </summary>
        /// <param name="adminContacts">The organization admin contacts.</param>
        /// <returns>Http Response with status code.</returns>
        /// <response code="204">Successful deletion of organization admin.</response>
        /// <response code="403">organization admin contact to delete is of current user.</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/organizationadministrator")]
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [Consumes(Constants.ApplicationJson)]
        [ValidateModel]
        public IActionResult DeleteOrganizationAdmin([FromBody] ContactsDataHolder adminContacts)
        {
            var currentUser = HttpContext.GetCurrentUser();
            if (adminContacts.Contacts.Any(adminContact => adminContact.Equals(currentUser.EmailAddress)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: ErrorResource.ErrorSelfRemovalFromAdminListNotAllowed);
            }

            try
            {
                this.organizationAdminService.DeleteOrganizationAdmin(currentUser.Id, adminContacts);
                return this.NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.DeleteOrganizationAdmin);
            }
        }
        #endregion
    }
}
