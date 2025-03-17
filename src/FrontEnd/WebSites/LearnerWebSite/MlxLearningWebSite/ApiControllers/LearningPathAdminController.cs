// ***********************************************************************
// <copyright file="LearningPathAdminController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.API
{
    using System;
    using System.Collections.Generic;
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
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.FrontEnd.Helpers;
    using Microsoft.Learning.Mlx.FrontEnd.Models.LearningPaths.V1;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Users;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using Microsoft.Net.Http.Headers;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class Learning Path admin Controller.
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    public class LearningPathAdminController : BaseController
    {
        /// <summary>
        /// Page Size for Learning path Users page in admin view.
        /// </summary>
        private const int LearningPathUsersPageSize = 1000;

        /// <summary>
        /// Injected in the constructor.
        /// </summary>
        private readonly ILearningPathAdminServiceInternal learningPathAdminService;

        /// <summary>
        /// User view model to user dto mapper.
        /// </summary>
        private readonly AssignLearningPathToUserMapper userMapper;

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
        /// Initializes a new instance of the <see cref="LearningPathAdminController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="learningPathAdminService">Instance of ILearningPathAdminServiceInternal</param>
        /// <param name="userMapper">User view model to user dto mapper.</param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        /// <param name="resourceValidator">ResourceValidationHelper instance used for validating resources.</param>
        /// <param name="configHelper">ConfigHelper instance.</param>
        public LearningPathAdminController(
            ILogger<LearningPathAdminController> logger,
            ILearningPathAdminServiceInternal learningPathAdminService,
            AssignLearningPathToUserMapper userMapper,
            AuthorizationManager authorizationManager,
            ResourceValidator resourceValidator,
            ConfigHelper configHelper)
            : base(logger)
        {
            this.learningPathAdminService = learningPathAdminService;
            this.userMapper = userMapper;
            this.authorizationManager = authorizationManager;
            this.resourceValidator = resourceValidator;
            this.configHelper = configHelper;
        }

        #endregion Constructor

        #region Public APIs

        /// <summary>
        /// Get the list of learning paths for displaying to the administrator.
        /// </summary>
        /// <remarks>
        /// Return non-localized data
        /// </remarks>
        /// <returns>Response Message with HTTP status code and list of learning paths for displaying to the administrator.</returns>
        /// <response code="200">list of learning paths received successfully.</response>
        [HttpGet]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/learningpaths")]
        [Authorize(Roles = Roles.LearningPathAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(List<LearningPathMetadataResponseEntity>), StatusCodes.Status200OK)]
        public IActionResult GetLearningPaths()
        {
            try
            {
                var currentUser = this.HttpContext.GetCurrentUser();
                Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "retrieving administrable learning paths", Constants.March23ReleaseAPIExpiryDate));
                return this.Ok(this.learningPathAdminService.GetLearningPaths(currentUser, authorizationManager.IsUserInRole(currentUser.RoleBitmask, Roles.SuperAdministrator)));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetLearningPaths);
            }
        }

        /// <summary>
        /// Get the list of learning paths for displaying to the administrator.
        /// </summary>
        /// <remarks>
        /// Returns localized data
        /// </remarks>
        /// <returns>Response Message with HTTP status code and list of learning paths for displaying to the administrator.</returns>
        /// <response code="200">list of learning paths received successfully.</response>
        [HttpGet]
        [MapToApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/learningpaths")]
        [Authorize(Roles = Roles.LearningPathAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(List<LearningPathLocalizedUIMetadataResponseEntity>), StatusCodes.Status200OK)]
        public IActionResult GetLearningPathsV2()
        {
            try
            {
                var currentUser = this.HttpContext.GetCurrentUser();
                return this.Ok(this.learningPathAdminService.GetLearningPathsV2(currentUser, authorizationManager.IsUserInRole(currentUser.RoleBitmask, Roles.SuperAdministrator)));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetLearningPaths);
            }
        }

        /// <summary>
        /// Add a learning path.
        /// </summary>
        /// <remarks>
        /// Request content has non-localized data
        /// </remarks>
        /// <param name="learningPathMetadata">Learning path metadata.</param>
        /// <returns>Response Message with HTTP status code.</returns>
        /// <response code="201">Learning path added successfully.</response>
        /// <response code="404">If the organization Id is invalid.</response>
        [HttpPost]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/learningpath")]
        [Authorize(Roles = Roles.LearningPathAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
        [Consumes(Constants.ApplicationJson)]
        public IActionResult AddLearningPath([FromBody] LearningPathMetadata learningPathMetadata)
        {
            if (learningPathMetadata.OrganizationId != 0 && !resourceValidator.DoesExistOrganization(learningPathMetadata.OrganizationId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathMetadata.OrganizationId), learningPathMetadata.OrganizationId));
            }

            try
            {
                Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "adding a new learning path", Constants.March23ReleaseAPIExpiryDate));
                return this.StatusCode(StatusCodes.Status201Created, this.learningPathAdminService.AddLearningPath(this.HttpContext.GetCurrentUser(), learningPathMetadata));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddUpdateLearningPath);
            }
        }

        /// <summary>
        /// Add a learning path.
        /// </summary>
        /// <remarks>
        /// Request content has localized data
        /// </remarks>
        /// <param name="learningPathLocalizedUIMetadata">Learning path metadata.</param>
        /// <returns>Response Message with HTTP status code.</returns>
        /// <response code="201">Learning path added successfully.</response>
        /// <response code="400">If the Certificate Template Id is not proper.</response>
        /// <response code="404">If the organization Id is not proper.</response>
        [HttpPost]
        [MapToApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/learningpath")]
        [Authorize(Roles = Roles.LearningPathAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
        [Consumes(Constants.ApplicationJson)]
        public IActionResult AddLearningPathV2([FromBody] LearningPathLocalizedUIMetadata learningPathLocalizedUIMetadata)
        {
            if (learningPathLocalizedUIMetadata.OrganizationId != 0 && !resourceValidator.DoesExistOrganization(learningPathLocalizedUIMetadata.OrganizationId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathLocalizedUIMetadata.OrganizationId), learningPathLocalizedUIMetadata.OrganizationId));
            }

            if (learningPathLocalizedUIMetadata.CertificateTemplateIds != null && learningPathLocalizedUIMetadata.CertificateTemplateIds.Count != 0)
            {
                foreach (LocalizedCertificateTemplateData certificateTemplate in learningPathLocalizedUIMetadata.CertificateTemplateIds)
                {
                    if (!resourceValidator.DoesExistCertificateTemplate(certificateTemplate.CertificateTemplateId))
                    {
                        throw new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: string.Format(ErrorResource.ErrorInvalidRequestBodyAttribute, nameof(certificateTemplate.CertificateTemplateId)));
                    }
                }
            }

            try
            {
                return this.StatusCode(StatusCodes.Status201Created, this.learningPathAdminService.AddLearningPathV2(this.HttpContext.GetCurrentUser(), learningPathLocalizedUIMetadata));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddUpdateLearningPath);
            }
        }

        /// <summary>
        /// Get the list of Administrators of a learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <returns>Response Message with HTTP status code.</returns>
        /// <response code="200">Learning path administrators received successfully.</response>
        /// <response code="403">If the user doesn't have access to learning path.</response>
        /// <response code="404">The learning path does not exist.</response>
        [HttpGet]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/learningpath/{learningPathId:int}/administrators")]
        [Authorize(Roles = Roles.LearningPathAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(List<LearningPathAdministrator>), StatusCodes.Status200OK)]
        public IActionResult GetLearningPathAdministrators([FromRoute] int learningPathId)
        {
            var currentUser = this.HttpContext.GetCurrentUser();
            if (!resourceValidator.DoesExistLearningPath(learningPathId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId));
            }

            if (!authorizationManager.CanPerformLearningPathAdminOperations(learningPathId, currentUser.Id, this.HttpContext.GetCurrentUserRoles()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId));
            }

            try
            {
                return this.Ok(this.learningPathAdminService.GetLearningPathAdministrators(currentUser, learningPathId));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetLearningPathAdmin);
            }
        }

        /// <summary>
        /// Get the list of Administrators of a learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="version">API Version.</param>
        /// <returns>Response Message with HTTP status code.</returns>
        /// <response code="200">Learning path administrators received successfully.</response>
        /// <response code="403">If the user doesn't have access to learning path.</response>
        /// <response code="404">The learning path does not exist.</response>
        [HttpGet]
        [ApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/learningpath/{learningPathId:int}/administrators")]
        [Authorize(Roles = Roles.LearningPathAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(List<LearningPathAdministrator>), StatusCodes.Status200OK)]
        public IActionResult GetLearningPathAdministratorsV2([FromRoute] int learningPathId, [FromRoute] ApiVersion version)
        {
            var currentUser = this.HttpContext.GetCurrentUser();
            if (!resourceValidator.DoesExistLearningPath(learningPathId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId));
            }

            if (!authorizationManager.CanPerformLearningPathAdminOperations(learningPathId, currentUser.Id, this.HttpContext.GetCurrentUserRoles()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId));
            }

            try
            {
                return this.Ok(this.learningPathAdminService.GetLearningPathAdministrators(currentUser, learningPathId, version?.MajorVersion.ToString()));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetLearningPathAdmin);
            }
        }

        /// <summary>
        /// Add a list of Administrators to a learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="contacts">List of Administrator Contacts.</param>
        /// <returns>Response Message with HTTP status code.</returns>
        /// <response code="204">Learning path administrators added successfully.</response>
        /// <response code="403">If the user doesn't have access to learning path.</response>
        /// <response code="404">The learning path/user does not exist.</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/learningpath/{learningPathId:int}/administrators")]
        [Authorize(Roles = Roles.LearningPathAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        [Consumes(Constants.ApplicationJson)]
        public async Task<IActionResult> AddLearningPathAdministratorsAsync([FromRoute] int learningPathId, [FromBody] ContactsDataHolder contacts)
        {
            var currentUser = this.HttpContext.GetCurrentUser();
            if (!resourceValidator.DoesExistLearningPath(learningPathId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId));
            }

            if (!authorizationManager.CanPerformLearningPathAdminOperations(learningPathId, currentUser.Id, this.HttpContext.GetCurrentUserRoles()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId));
            }

            foreach (string adminContact in contacts.Contacts)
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
                await this.learningPathAdminService.AddLearningPathAdministratorsAsync(currentUser, learningPathId, contacts);
                return this.StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddLearningPathAdmin);
            }
        }

        /// <summary>
        /// Remove a list of Administrators of a learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="contacts">List of Administrator Contacts.</param>
        /// <returns>Response Message with HTTP status code.</returns>
        /// <response code="204">Learning path administrators removed successfully.</response>
        /// <response code="403">If the user doesn't have access to learning path.</response>
        /// <response code="404">The learning path does not exist.</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/learningpath/{learningPathId:int}/administrators")]
        [Authorize(Roles = Roles.LearningPathAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        [Consumes(Constants.ApplicationJson)]
        public async Task<IActionResult> RemoveLearningPathAdministratorsAsync([FromRoute] int learningPathId, [FromBody] ContactsDataHolder contacts)
        {
            var currentUser = this.HttpContext.GetCurrentUser();
            if (!resourceValidator.DoesExistLearningPath(learningPathId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId));
            }

            if (!authorizationManager.CanPerformLearningPathAdminOperations(learningPathId, currentUser.Id, this.HttpContext.GetCurrentUserRoles()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId));
            }

            try
            {
                await this.learningPathAdminService.RemoveLearningPathAdministratorsAsync(currentUser, learningPathId, contacts);
                return this.StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.RemoveLearningPathAdmin);
            }
        }

        /// <summary>
        /// Remove an Administrator of a learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="adminUserId">User Id of the Administrator.</param>
        /// <returns>Response Message with HTTP status code.</returns>
        /// <response code="204">Learning path administrator removed successfully.</response>
        /// <response code="403">If the user doesn't have access to learning path.</response>
        /// <response code="404">The learning path does not exist.</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/learningpath/{learningPathId:int}/administrator/{adminUserId:int}")]
        [Authorize(Roles = Roles.LearningPathAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        [Consumes(Constants.ApplicationJson)]
        public async Task<IActionResult> RemoveLearningPathAdministratorAsync([FromRoute] int learningPathId, [FromRoute] int adminUserId)
        {
            var currentUser = this.HttpContext.GetCurrentUser();
            if (!resourceValidator.DoesExistLearningPath(learningPathId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId));
            }

            if (!authorizationManager.CanPerformLearningPathAdminOperations(learningPathId, currentUser.Id, this.HttpContext.GetCurrentUserRoles()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId));
            }

            await this.learningPathAdminService.RemoveLearningPathAdministratorAsync(currentUser, learningPathId, adminUserId);
            return this.StatusCode(StatusCodes.Status204NoContent);
        }

        /// <summary>
        /// Edit metadata of a learning path.
        /// </summary>
        /// <remarks>
        /// The request content is non-localized
        /// </remarks>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="learningPathMetadata">Learning path metadata.</param>
        /// <returns>Response Message with HTTP status code.</returns>
        /// <response code="204">Learning path metadata updated successfully.</response>
        /// <response code="403">If the user doesn't have access to learning path.</response>
        /// <response code="404">The learning path does not exist.</response>
        [HttpPut]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/learningpath/{learningPathId:int}/metadata")]
        [Authorize(Roles = Roles.LearningPathAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        [Consumes(Constants.ApplicationJson)]
        public IActionResult EditLearningPathMetadata([FromRoute] int learningPathId, [FromBody] LearningPathMetadata learningPathMetadata)
        {
            var currentUser = this.HttpContext.GetCurrentUser();
            if (!resourceValidator.DoesExistLearningPath(learningPathId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId));
            }

            if (!authorizationManager.CanPerformLearningPathAdminOperations(learningPathId, currentUser.Id, this.HttpContext.GetCurrentUserRoles()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId));
            }

            try
            {
                this.learningPathAdminService.UpdateLearningPathMetadata(currentUser, learningPathId, learningPathMetadata);
                Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "updating a learning path", Constants.March23ReleaseAPIExpiryDate));
                return this.StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddUpdateLearningPath);
            }
        }

        /// <summary>
        /// Edit metadata of a learning path.
        /// </summary>
        /// <remarks>
        /// The request content is localized
        /// </remarks>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="learningPathLocalizedUIMetadata">Learning path metadata.</param>
        /// <returns>Response Message with HTTP status code.</returns>
        /// <response code="204">Learning path metadata updated successfully.</response>
        /// <response code="400">If the certificate template Id is not proper.</response>
        /// <response code="403">If the user doesn't have access to learning path.</response>
        /// <response code="404">The learning path does not exist.</response>
        [HttpPut]
        [MapToApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/learningpath/{learningPathId:int}/metadata")]
        [Authorize(Roles = Roles.LearningPathAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        [Consumes(Constants.ApplicationJson)]
        public IActionResult EditLearningPathMetadataV2([FromRoute] int learningPathId, [FromBody] LearningPathLocalizedUIMetadata learningPathLocalizedUIMetadata)
        {
            var currentUser = this.HttpContext.GetCurrentUser();
            if (!resourceValidator.DoesExistLearningPath(learningPathId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId));
            }

            if (!authorizationManager.CanPerformLearningPathAdminOperations(learningPathId, currentUser.Id, this.HttpContext.GetCurrentUserRoles()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId));
            }

            if (learningPathLocalizedUIMetadata.CertificateTemplateIds != null && learningPathLocalizedUIMetadata.CertificateTemplateIds.Count != 0)
            {
                foreach (LocalizedCertificateTemplateData certificateTemplate in learningPathLocalizedUIMetadata.CertificateTemplateIds)
                {
                    if (!resourceValidator.DoesExistCertificateTemplate(certificateTemplate.CertificateTemplateId))
                    {
                        throw new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: string.Format(ErrorResource.ErrorInvalidRequestBodyAttribute, nameof(certificateTemplate.CertificateTemplateId)));
                    }
                }
            }

            try
            {
                this.learningPathAdminService.UpdateLearningPathMetadataV2(currentUser, learningPathId, learningPathLocalizedUIMetadata);
                return this.StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddUpdateLearningPath);
            }
        }

        /// <summary>
        /// Delete a learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <returns>Response Message with HTTP status code.</returns>
        /// <response code="204">Learning path deleted successfully.</response>
        /// <response code="403">If the user doesn't have access to learning path.</response>
        /// <response code="404">The learning path does not exist.</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/learningpath/{learningPathId:int}")]
        [Authorize(Roles = Roles.LearningPathAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        [Consumes(Constants.ApplicationJson)]
        public IActionResult DeleteLearningPath([FromRoute] int learningPathId)
        {
            var currentUser = this.HttpContext.GetCurrentUser();
            if (!resourceValidator.DoesExistLearningPath(learningPathId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId));
            }

            if (!authorizationManager.CanPerformLearningPathAdminOperations(learningPathId, currentUser.Id, this.HttpContext.GetCurrentUserRoles()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId));
            }

            try
            {
                this.learningPathAdminService.DeleteLearningPath(currentUser, learningPathId);
                return this.StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.RemoveLearningPath);
            }
        }

        /// <summary>
        /// Get Courses of a learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <returns>Response Message with HTTP status code.</returns>
        /// <response code="200">Learning path courses received successfully.</response>
        /// <response code="403">If the user doesn't have access to learning path.</response>
        /// <response code="404">The learning path does not exist.</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/admin/learningpath/{learningPathId:int}/courses")]
        [Authorize(Roles = Roles.LearningPathAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(List<LearningPathCourse>), StatusCodes.Status200OK)]
        public IActionResult GetLearningPathCourses([FromRoute] int learningPathId)
        {
            var currentUser = this.HttpContext.GetCurrentUser();
            if (!resourceValidator.DoesExistLearningPath(learningPathId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId));
            }

            if (!authorizationManager.CanPerformLearningPathAdminOperations(learningPathId, currentUser.Id, this.HttpContext.GetCurrentUserRoles()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId));
            }

            try
            {
                List<LearningPathCourse> lpc = this.learningPathAdminService.GetLearningPathCourses(currentUser, learningPathId);
                return this.Ok(lpc);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetLearningPathCourse);
            }
        }

        /// <summary>
        /// Update Courses of a learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="courseMapUpdateRequest">Course mappings entity.</param>
        /// <returns>Response Message with HTTP status code.</returns>
        /// <response code="204">Learning path courses updated successfully.</response>
        /// <response code="403">If the user doesn't have access to learning path.</response>
        /// <response code="404">The learning path or the re-order/removal request courses do not exist.</response>
        /// <response code="409">If the request is for adding an already existing course.</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/admin/learningpath/{learningPathId:int}/courses")]
        [Authorize(Roles = Roles.LearningPathAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        [Consumes(Constants.ApplicationJson)]
        public async Task<IActionResult> UpdateLearningPathCoursesAsync([FromRoute] int learningPathId, [FromBody] LearningPathCourseUpdateRequest courseMapUpdateRequest)
        {
            var currentUser = this.HttpContext.GetCurrentUser();
            if (!resourceValidator.DoesExistLearningPath(learningPathId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId));
            }

            if (!authorizationManager.CanPerformLearningPathAdminOperations(learningPathId, currentUser.Id, this.HttpContext.GetCurrentUserRoles()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId));
            }

            try
            {
                ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });
                await learningPathAdminService.UpdateLearningPathCoursesAsync(currentUser, learningPathId, courseMapUpdateRequest);
                return this.StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddUpdateLearningPathCourse);
            }
        }

        /// <summary>
        /// Remove a list of users from a learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="userIdList">user identifier list.</param>
        /// <returns>Response Message with HTTP status code.</returns>
        /// <response code="204">Users has been removed from Learning path successfully.</response>
        /// <response code="403">If the user doesn't have access to learning path.</response>
        /// <response code="404">The learning path does not exist.</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/learningpath/{learningPathId:int}/users")]
        [Authorize(Roles = Roles.LearningPathAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        [Consumes(Constants.ApplicationJson)]
        public IActionResult RemoveLearningPathUsers([FromRoute] int learningPathId, [FromBody] UserIdDataHolder userIdList)
        {
            var currentUser = this.HttpContext.GetCurrentUser();
            if (!resourceValidator.DoesExistLearningPath(learningPathId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId));
            }

            if (!authorizationManager.CanPerformLearningPathAdminOperations(learningPathId, currentUser.Id, this.HttpContext.GetCurrentUserRoles()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId));
            }

            try
            {
                this.learningPathAdminService.RemoveLearningPathUsers(currentUser, learningPathId, userIdList);
                return this.StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.RemoveLearningPathUser);
            }
        }

        /// <summary>
        /// Get the users of the Learning Path.
        /// </summary>
        /// <param name="learningPathId">Course identifier.</param>
        /// <param name="searchTerm">Search term.</param>
        /// <param name="skip">Number of rows to skip.</param>
        /// <param name="pageSize">Required page size.</param>
        /// <returns>Response Message with HTTP status code.</returns>
        /// <response code="204">Users has been removed from Learning path successfully.</response>
        /// <response code="400">If the search term is not proper.</response>
        /// <response code="403">If the user doesn't have access to learning path.</response>
        /// <response code="404">The learning path does not exist.</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/learningpath/{learningPathId:int}/users")]
        [Authorize(Roles = Roles.LearningPathAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(UsersModel), StatusCodes.Status200OK)]
        public IActionResult GetLearningPathUsers([FromRoute] int learningPathId, [FromQuery] string searchTerm, [FromQuery] int skip = 0, [FromQuery] int pageSize = LearningPathUsersPageSize)
        {
            var currentUser = this.HttpContext.GetCurrentUser();
            if (!resourceValidator.DoesExistLearningPath(learningPathId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId));
            }

            if (!authorizationManager.CanPerformLearningPathAdminOperations(learningPathId, currentUser.Id, this.HttpContext.GetCurrentUserRoles()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId));
            }

            if (searchTerm != null)
            {
                searchTerm.Trim();
            }

            // Make sure user search term length is MinimumSearchQueryLength or more and Less than MaximumSearchQueryLength
            if (searchTerm != null && (searchTerm.Length < SAL.Constants.MinimumSearchQueryLength || searchTerm.Length > SAL.Constants.MaximumSearchQueryLength))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorInvalidUserSearch);
            }

            try
            {
                return this.Ok(this.learningPathAdminService.GetLearningPathUsers(currentUser, learningPathId, searchTerm, skip, pageSize));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddGetLearningPathUser);
            }
        }

        /// <summary>
        /// Get groups for a learning path
        /// </summary>
        /// <param name="learningPathId">The learning path identifier</param>
        /// <returns>List of groups for a learning path</returns>
        /// <response code="200">Groups for learning path received successfully.</response>
        /// <response code="403">If the user doesn't have access to view groups for learning path.</response>
        /// <response code="404">If the learningPath Id is not proper.</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/learningpaths/{learningPathId:int}/groups")]
        [Authorize(Roles = Roles.Administrator + "," + Roles.GroupAdministrator + "," + Roles.LearningPathAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(List<GroupInfo>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLearningPathGroupsAsync([FromRoute] int learningPathId)
        {
            var currentUser = this.HttpContext.GetCurrentUser();
            if (!resourceValidator.DoesExistLearningPath(learningPathId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId));
            }

            if (!authorizationManager.CanPerformLearningPathAdminOperations(learningPathId, currentUser.Id, this.HttpContext.GetCurrentUserRoles()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId));
            }

            try
            {
                return Ok(await this.learningPathAdminService.GetLearningPathGroupsAsync(learningPathId));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetLearningPathGroups);
            }
        }

        /// <summary>
        /// Delete progress of a user from a learning path
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="userContact">User identifier whose progress is to be deleted</param>
        /// <returns>Response Message with HTTP status code.</returns>
        /// <response code="204">Learning path user progress deletion triggered asynchronously.</response>
        /// <response code="400">If the user contacts are not proper.</response>
        /// <response code="403">If the user doesn't have access to learning path.</response>
        /// <response code="404">The learning path does not exist.</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/learningpath/{learningPathId:int}/progress")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        [Consumes(Constants.ApplicationJson)]
        public async Task<IActionResult> DeleteProgressAsync([FromRoute] int learningPathId, [FromBody] ContactsDataHolder userContact)
        {
            var currentUser = this.HttpContext.GetCurrentUser();
            if (!resourceValidator.DoesExistLearningPath(learningPathId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId));
            }

            if (userContact.Contacts == null || userContact.Contacts.Count != 1 || string.IsNullOrWhiteSpace(userContact.Contacts.FirstOrDefault()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorInvalidRequestBodyAttribute, nameof(userContact)));
            }

            try
            {
                ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });
                await this.learningPathAdminService.DeleteLearningPathUserProgressAsync(currentUser.Id, learningPathId, userContact);
                return this.StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.DeleteLearningPathUserProgress);
            }
        }

        /// <summary>
        /// Get hierarchical list of categories and courses for the Learning Path
        /// </summary>
        /// <remarks>
        /// Category data is not localized.
        /// 
        /// Changes
        /// 1. This api will now depend on learning path id.
        /// 2. Returned courses will belong to categories which are in same organizations as the
        ///    learning path identified by 'learningPathId'.
        /// 3. In case the deployment type is 'IsMultiOrgDeployment' and 'IsGlobalContentEnabled' content is enabled,
        ///    response will also contain courses from common organization categories.
        /// 4. Only super admins, organization admins of the organization the selected learning path belongs to,
        ///    and learning path admin of the selected learning path can call this api.
        /// </remarks>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <returns>Response Message with HTTP status code and hierarchical list of categories and courses if retrieved successfully</returns>
        /// <response code="200">Categories and courses retrieved successfully</response>
        /// <response code="403">If the user doesn't have access to view groups for learning path.</response>
        /// <response code="404">If the learningPath Id is not proper.</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/learningpath/{learningPathId:int}/categoriesAndCourses")]
        [Authorize(Roles = Roles.SuperAdministrator + "," + Roles.LearningPathAdministrator)]
        [ProducesResponseType(typeof(HomeModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCategoriesAndCoursesAsync([FromRoute] int learningPathId)
        {
            var currentUser = this.HttpContext.GetCurrentUser();
            if (!resourceValidator.DoesExistLearningPath(learningPathId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId));
            }

            if (!authorizationManager.CanPerformLearningPathAdminOperations(learningPathId, currentUser.Id, this.HttpContext.GetCurrentUserRoles()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId));
            }

            string contentLanguage = CommonHelper.GetLangaugeCodeFromRequestHeader(this.HttpContext.Request.Headers[HeaderNames.AcceptLanguage]);
            return Ok(await this.learningPathAdminService.GetCategoriesAndCoursesAsync(learningPathId, contentLanguage));
        }

        /// <summary>
        /// Assign learning path to users.
        /// </summary>
        /// <remarks>
        /// Accepts
        /// 
        ///    - Json array of user contacts.
        ///      
        ///      Sample format: 
        /// <code>
        ///      {"Contacts":["abc1@somemail.com", "abc2@somemail.com", "abc3@somemail.com"]}
        /// </code>
        /// Changes
        /// 
        ///   1. Create/Update user flows are now blocked. User can not be created/updated by this api call.
        ///   2. This api will only assign lp to users in case
        ///   
        ///      a. User already exists.
        ///      
        ///      b. Learning path org id and same as user org id.
        ///      
        ///   3. Only exception to 2.b is 'IsGlobalContentEnabled'. In case the deployment type is 'IsMultiOrgDeployment' and
        ///      'IsGlobalContentEnabled' content is enabled. learning paths belonging to 'common' organization can be assigned to a
        ///      user in any organization.
        ///   4. This api now accepts 2 additional query parameter
        ///   
        ///      a. 'isAsync': Default value is isAsync is set to true. Which indicates actual learning path assignment will be done asynchronously.
        ///         Explicitly pass isAsync=false to call learning path assignment synchronously.
        ///         
        ///      b. 'errorLimit': Pass this parameter to stop further processing, if number of exception encountered by the system is equal to 'errorLimit'.
        ///         'errorLimit' default to 10.
        ///         
        ///   5. Error response has been updated to new format.
        ///   6. Only super admins, organization admins of the organization the learning path belong to,
        ///      and learning path admin of current learning path can call this api.
        /// </remarks>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="userContactList">user contact list.</param>
        /// <param name="isAsync">Flag to indicate whether the operation should be done asynchronously or not. Defaults to true.</param>
        /// <param name="errorLimit">After encountering 'errorLimit' number of errors. Stop processing.</param>
        /// <returns>Response Message with HTTP status code.</returns>
        /// <response code="204">Users has been added to Learning path successfully.</response>
        /// <response code="400">If the user details aren't proper.</response>
        /// <response code="403">If the user doesn't have access to view groups for learning path.</response>
        /// <response code="404">If the learningPath Id is not proper.</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/learningpath/{learningPathId:int}/users")]
        [Authorize(Roles = Roles.LearningPathAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        [Consumes(Constants.ApplicationJson)]
        public async Task<IActionResult> AssignLearningPathToUsersAsync(
            [FromRoute] int learningPathId,
            [FromBody] ContactsDataHolder userContactList,
            [FromQuery] bool isAsync = true,
            [FromQuery] int errorLimit = 10)
        {
            var currentUser = this.HttpContext.GetCurrentUser();
            if (!resourceValidator.DoesExistLearningPath(learningPathId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId));
            }

            if (!authorizationManager.CanPerformLearningPathAdminOperations(learningPathId, currentUser.Id, this.HttpContext.GetCurrentUserRoles()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId));
            }

            List<UserDto> userDtos;
            try
            {
                userDtos = userMapper.ToUserDtos(userContactList.Contacts, errorLimit);
            }
            catch (Exception exp)
            {
                throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.ErrorUserDataRead,
                        innerException: exp);
            }

            if (userDtos.Count == 0)
            {
                throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.ErrorEmptyUserList);
            }

            ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });

            await this.learningPathAdminService.AssignLearningPathToUsersAsync(
                learningPathId,
                userDtos,
                currentUser,
                isAsync,
                errorLimit);
            return this.StatusCode(StatusCodes.Status204NoContent);
        }
        #endregion Public APIs
    }
}
