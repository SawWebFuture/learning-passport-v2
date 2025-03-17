// ***************************************************************************
// <copyright file="ContentSyncController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***************************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.API
{
    using System;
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
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Offline;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Exposes offline edge devices related APIs
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    public class ContentSyncController : BaseController
    {
        /// <summary>
        /// Offline devices class for offline devices management.
        /// </summary>
        private readonly IContentSyncServiceInternal contentSyncServiceInternal;

        /// <summary>
        /// AuthorizationManager instance used for authorization.
        /// </summary>
        private readonly AuthorizationManager authorizationManager;

        /// <summary>
        /// ResourceValidator instance used for validating resources.
        /// </summary>
        private readonly ResourceValidator resourceValidator;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="ContentSyncController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="contentSyncServiceInternal">Content Sync service to manage content on Edge Devices.</param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        /// <param name="resourceValidator">ResourceValidator instance used for validating resources.</param>
        public ContentSyncController(
            ILogger<ContentSyncController> logger, 
            IContentSyncServiceInternal contentSyncServiceInternal,
            AuthorizationManager authorizationManager,
            ResourceValidator resourceValidator)
            : base(logger)
        {
            this.contentSyncServiceInternal = contentSyncServiceInternal;
            this.authorizationManager = authorizationManager;
            this.resourceValidator = resourceValidator;
        }
        #endregion

        /// <summary>
        /// Publishes message to IoT Hub to delete course on edge devices.
        /// </summary>
        /// <param name="courseId">The course identifier</param>
        /// <returns>Response Message with HTTP status code</returns>
        /// <response code="200">Course delete message posted to IoT Hub successfully</response>
        /// <response code="404">Provided course ID is invalid</response>
        /// <response code="403">Administrator doesn't have access to that course</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/offline/synchronize/courses/{courseId:int}")]
        [ProducesResponseType(typeof(EdgeDeviceListModel), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> DeleteCourseOnEdgeDevicesAsync([FromRoute] int courseId)
        {
            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            if (!authorizationManager.CanPerformCourseAdminOperations(courseId, HttpContext.GetCurrentUser().Id))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId));
            }

            try
            {
                ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });
                await this.contentSyncServiceInternal.DeleteCourseOnEdgeDevicesAsync(courseId, HttpContext.GetCurrentUser().Id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.ContentSyncCourseDelete);
            }
        }
    }
}
