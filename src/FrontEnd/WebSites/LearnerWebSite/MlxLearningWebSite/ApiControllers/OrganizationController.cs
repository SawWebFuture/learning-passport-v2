// ***********************************************************************
// <copyright file="OrganizationController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>All rest API for tenant related activities like create Tenant/organization, update Tenant/organization Settings</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.API
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using LocResources;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.FrontEnd.CustomFilter;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Organization controller.
    /// </summary>
    /// <seealso cref="OrganizationController" />
    [ApiController]
    [ApiVersion("1.0")]
    public class OrganizationController : BaseController
    {
        /// <summary>
        /// Injected in the constructor.
        /// </summary>
        private readonly IOrganizationServiceInternal organizationService;

        /// <summary>
        /// AuthorizationManager instance used for authorization.
        /// </summary>
        private readonly AuthorizationManager authorizationManager;

        /// <summary>
        /// ResourceValidationHelper instance used for validating resources.
        /// </summary>
        private readonly ResourceValidator resourceValidator;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationController" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="organizationService">The organization service.</param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        /// <param name="resourceValidator">ResourceValidationHelper instance used for validating resources.</param>
        public OrganizationController(
            ILogger<OrganizationController> logger, 
            IOrganizationServiceInternal organizationService,
            AuthorizationManager authorizationManager,
            ResourceValidator resourceValidator)
            : base(logger)
        {
            this.organizationService = organizationService;
            this.authorizationManager = authorizationManager;
            this.resourceValidator = resourceValidator;
        }
        #endregion

        #region Public APIs

        /// <summary>
        /// Get all organizations.
        /// </summary>
        /// <returns>List of all Organizations.</returns>
        /// <response code="200">Successful retrieval of organizations.</response>
        /// <response code="204">No additional organizations created.</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/organization")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(List<OrganizationDTO>), StatusCodes.Status200OK)]
        public IActionResult GetAllOrganizations()
        {
            try
            {
                List<OrganizationDTO> organizations = this.organizationService.GetAllOrganizations();
                return organizations.Any() ? this.Ok(organizations) : this.NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetAllOrganizations);
            }
        }

        /// <summary>
        /// Create an Organization.
        /// </summary>
        /// <param name="data">The organization data <see cref="OrganizationDTO"/>.</param>
        /// <returns>Http response containing the identifier of the newly created organization.</returns>
        /// <response code="201">Successful creation of organization.</response>
        /// <response code="409">Organization name and/or tenantId is not unique.</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/organization")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [ValidateModel]
        [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
        [Consumes(Constants.ApplicationJson)]
        public async Task<IActionResult> AddOrganizationAsync([FromBody] OrganizationDTO data)
        {
            if (resourceValidator.DoesExistOrganization(data.Name))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Conflict,
                    code: ErrorCode.Conflict.ToString(),
                    message: ErrorResource.ErrorUniqueOrganizationNameViolation);
            }

            if (!string.IsNullOrWhiteSpace(data.TenantId) && (await resourceValidator.DoesExistTenantAsync(data.TenantId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Conflict,
                    code: ErrorCode.Conflict.ToString(),
                    message: string.Format(ErrorResource.ErrorUniqueTenantIdViolation, data.TenantId));
            }

            try
            {
                return this.StatusCode(StatusCodes.Status201Created, this.organizationService.AddOrganization(HttpContext.GetCurrentUser().Id, data));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.CreateOrganization);
            }
        }

        /// <summary>
        /// Update organization.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <param name="data">The updated organization data.</param>
        /// <returns>Http response with status code.</returns>
        /// <response code="204">Successful updation of organization.</response>
        /// <response code="404">Organization with specified Id/name does not exist.</response>
        /// <response code="403">Organization identifier is of default organization.</response>
        [HttpPut]
        [Route("api/v{version:apiVersion}/organization/{orgId:int}")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        [Consumes(Constants.ApplicationJson)]
        [ValidateModel]
        public IActionResult UpdateOrganization([FromRoute] int orgId, [FromBody] OrganizationDTO data)
        {
            if (!resourceValidator.DoesExistOrganization(orgId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(orgId), orgId));
            }

            // The check is for preventing update of default organization
            if (orgId == 1)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(orgId), orgId));
            }

            try
            {
                this.organizationService.UpdateOrganization(HttpContext.GetCurrentUser().Id, orgId, data);
                return this.NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.UpdateOrganization);
            }
        }

        /// <summary>
        /// Delete Organization.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <returns>Http response with status code.</returns>
        /// <response code="204">Successful deletion of organization.</response>
        /// <response code="404">Organization with specified Id does not exist.</response>
        /// <response code="403">Organization identifier is of default organization.</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/organization/{orgId:int}")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        public IActionResult DeleteOrganization([FromRoute] int orgId)
        {
            if (!resourceValidator.DoesExistOrganization(orgId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(orgId), orgId));
            }

            // The check is for preventing update of default organization
            if (orgId == 1)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(orgId), orgId));
            }

            try
            {
                this.organizationService.DeleteOrganization(HttpContext.GetCurrentUser().Id, orgId);
                return this.NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.DeleteOrganization);
            }
        }

        /// <summary>
        /// Get organization data.
        /// </summary>
        /// <param name="organizationId">The organization identifier.</param>
        /// <returns>Returns Organization data.</returns>
        /// <response code="200">Successful retrieval of Organization data.</response>
        /// <response code="404">Organization with specified Id does not exist.</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/organization/{organizationId:int}/config")]
        [Authorize(Roles = Roles.SuperAdministrator + "," + Roles.Instructor + "," + Roles.Administrator + "," + Roles.LearningPathAdministrator)]
        [ProducesResponseType(typeof(OrganizationModel), StatusCodes.Status200OK)]
        public IActionResult GetOrganizationConfig([FromRoute] int organizationId)
        {
            if (!resourceValidator.DoesExistOrganization(organizationId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(organizationId), organizationId));
            }

            try
            {
                OrganizationSetting organizationSettings = this.organizationService.GetOrganizationSetting(organizationId);
                OrganizationModel organizationModel = new OrganizationModel()
                {
                    OrganizationSetting = organizationSettings,
                    OrganizationId = organizationId,
                    OrganizationCode = string.Empty,
                    Idp = string.Empty
                };

                return this.Ok(organizationModel);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetOrganizationConfig);
            }
        }

        /// <summary>
        /// Update organization data by identifier.
        /// </summary>
        /// <param name="organizationId">Organization identifier.</param>
        /// <returns>IActionResult with status code OK if no exception occurred.</returns>
        /// <response code="200">Successful updation of Organization data.</response>
        /// <response code="400">Provided OrgData is invalid.</response>
        /// <response code="403">User doesn't have access to Organization with specified Id.</response>
        /// <response code="404">Organization with specified Id does not exist.</response>
        [HttpPut]
        [Route("api/v{version:apiVersion}/organization/{organizationId:int}/config")]
        [Consumes(Constants.MultipartFormData)]
        [Authorize(Roles = Roles.SuperAdministrator + "," + Roles.Administrator)]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateOrganizationConfigAsync([FromRoute] int organizationId)
        {
            var currentUser = HttpContext.GetCurrentUser();
            if (!resourceValidator.DoesExistOrganization(organizationId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(organizationId), organizationId));
            }

            if (!(await authorizationManager.CanPerformOrganizationAdminOperationsAsync(organizationId, currentUser.EmailAddress, HttpContext.GetCurrentUserRoles())))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(organizationId), organizationId));
            }

            try
            {
                var httpRequest = HttpContext.Request;
                string orgData = httpRequest.Form["orgData"].ToString();
                IFormFile bannerImg = this.GetFile("bannerBkImg");
                IFormFile logoImg = this.GetFile("logoImg");
                IFormFile mobileLogoImg = this.GetFile("mobileLogoImg");

                var organizationModel = JsonConvert.DeserializeObject<OrganizationModel>(orgData, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });

                if (organizationModel.OrganizationSetting == null)
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorResourceCode.OrganizationSettingsNotFound.ToString(),
                        message: ErrorResource.OrganizationSettingsNotFound);
                }

                await this.organizationService.UpdateOrganizationSettingAsync(organizationId, organizationModel.OrganizationSetting, bannerImg, logoImg, mobileLogoImg, currentUser);
                return this.Ok(GenericResource.DONE);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.UpdateOrganizationConfig);
            }
        }
        #endregion
    }
}
