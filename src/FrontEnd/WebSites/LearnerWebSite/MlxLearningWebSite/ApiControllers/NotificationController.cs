// ***********************************************************************
// <copyright file="NotificationController.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// All APIs related to notification functionality for Mobile clients. Will work only with a bearer token
    /// </summary>
    /// <seealso cref="BaseController" />
    [ApiController]
    [ApiVersion("1.0")]
    public class NotificationController : BaseController
    {
        /// <summary>
        /// Get or set the page size for each API page
        /// </summary>
        private const int PageSize = 50;

        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly INotificationServiceInternal notificationService;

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
        /// Initializes a new instance of the <see cref="NotificationController" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="notificationService">The notification service</param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        /// <param name="resourceValidator">ResourceValidationHelper instance used for validating resources.</param>
        /// <param name="configHelper">ConfigHelper instance.</param>
        public NotificationController(
            ILogger<NotificationController> logger, 
            INotificationServiceInternal notificationService,
            AuthorizationManager authorizationManager,
            ResourceValidator resourceValidator,
            ConfigHelper configHelper)
            : base(logger)
        {
            this.notificationService = notificationService;
            this.authorizationManager = authorizationManager;
            this.resourceValidator = resourceValidator;
            this.configHelper = configHelper;
        }

        #endregion Constructor

        #region Public APIs

        /// <summary>
        /// Get all notifications for the current user
        /// </summary>
        /// <param name="createdBefore">Created timestamp</param>
        /// <param name="adminNotificationOnly">Fetch administrator only notifications</param>
        /// <param name="retrieveOnlyAnnouncements">Fetch announcements only or all notifications</param>
        /// <returns>Returns all notification for the current user</returns>
        /// <response code="200">Successful retrieval of notification</response>
        /// <response code="204">If there is no notification for the user or notification is disabled</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Notifications")]
        [ProducesResponseType(typeof(NotificationResponseEntity), StatusCodes.Status200OK)]
        [Authorize]
        public IActionResult MyNotifications(
            [FromQuery] string createdBefore = null,
            [FromQuery] bool adminNotificationOnly = false, 
            [FromQuery] bool retrieveOnlyAnnouncements = false)
        {
            if (configHelper.IsNotificationDisabled())
            {
                return NoContent();
            }

            try
            {
                NotificationResponseEntity notificationsForUser = this.notificationService.GetNotificationsForUser(HttpContext.GetCurrentUser().Id, createdBefore, adminNotificationOnly, PageSize, retrieveOnlyAnnouncements);
                if (notificationsForUser.Notifications?.Any() == true)
                {
                    return Ok(notificationsForUser);
                }
                else
                {
                    return NoContent();
                }
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetUserNotifications);
            }
        }

        /// <summary>
        /// Update the notification status of a particular notification for a user
        /// </summary>
        /// <param name="notificationUpdate">Notification data to be updated</param>
        /// <returns>List of updated notifications</returns>
        /// <response code="200" >Successful update of notifications</response>
        /// <response code="204">If notification is disabled</response>
        /// <response code="206" >Partial update of notifications</response>
        /// <response code="400" >If notifications provided is empty</response>
        [HttpPut]
        [Route("api/v{version:apiVersion}/Notifications")]
        [ProducesResponseType(typeof(List<UpdateNotificationResponseEntity>), StatusCodes.Status200OK)]
        [Authorize]
        public IActionResult UpdateNotificationStatusV1([FromBody] UpdateNotificationEntityList notificationUpdate)
        {
            if (configHelper.IsNotificationDisabled())
            {
                return NoContent();
            }

            if (notificationUpdate?.NotificationList?.Any() != true)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorInvalidRequestBodyAttribute, "NotificationList"));
            }

            foreach (UpdateNotificationEntity entity in notificationUpdate.NotificationList)
            {
                if (!Enum.TryParse(entity.Status, out NotificationDataStructures.Status notificationStatus))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.ErrorProvidedValueOutOfValidFields);
                }
            }

            try
            {
                List<UpdateNotificationResponseEntity> updateStatuses = this.notificationService.UpdateNotificationStatus(HttpContext.GetCurrentUser().Id, notificationUpdate);
                foreach (UpdateNotificationResponseEntity updateStatus in updateStatuses)
                {
                    if (updateStatus.Status == false)
                    {
                        return StatusCode(StatusCodes.Status206PartialContent, updateStatuses);
                    }
                }

                return Ok(updateStatuses);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.UpdateNotificationStatus);
            }
        }

        /// <summary>
        /// Get the group announcements created before a date
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <param name="createdBefore">Ths date before which group announcements are required</param>
        /// <returns>Http Response Message</returns>
        /// <response code="200">Successful retrieval of group announcements</response>
        /// <response code="204">If there is no group announcements to return</response>
        /// <response code="400">If invalid group identifier is provided</response>
        [HttpGet]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/Notifications/GroupAnnouncement")]
        [ProducesResponseType(typeof(NotificationResponseEntity), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> GetGroupAnnouncementsV1Async(
            [FromQuery][Required] int groupId,
            [FromQuery] string createdBefore = null)
        {
            Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "getting group announcements", Constants.June23ReleaseAPIExpiryDate));
            return await this.GetAllGroupAnnouncementsAsync(groupId, createdBefore);
        }

        /// <summary>
        /// Get the group announcements created before a date
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <param name="createdBefore">Ths date before which group announcements are required</param>
        /// <returns>Http Response Message</returns>
        /// <response code="200">Successful retrieval of group announcements</response>
        /// <response code="204">If there is no group announcements to return</response>
        /// <response code="400">If invalid group identifier is provided</response>
        [HttpGet]
        [MapToApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/Groups/{groupId:int}/Notifications/GroupAnnouncement")]
        [ProducesResponseType(typeof(NotificationResponseEntity), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> GetGroupAnnouncementsV2Async(
            [FromRoute] int groupId,
            [FromQuery] string createdBefore = null)
        {
            return await this.GetAllGroupAnnouncementsAsync(groupId, createdBefore);
        }

        /// <summary>
        /// Send the group announcement
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <param name="groupAnnouncement">Group announcement content</param>
        /// <returns>Empty body response message</returns>
        /// <response code="204">Successful notification send</response>
        /// <response code="400">Wrong group identifier is provided</response>
        [HttpPost]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/Notifications/GroupAnnouncement")]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> SendGroupAnnouncementV1Async(
            [FromQuery][Required] int groupId,
            [FromBody] GroupAnnouncementModel groupAnnouncement)
        {
            Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "sending group announcement", Constants.June23ReleaseAPIExpiryDate));
            return await this.SendGroupAnnouncementAsync(groupId, groupAnnouncement);
        }

        /// <summary>
        /// Send the group announcement
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <param name="groupAnnouncement">Group announcement content</param>
        /// <returns>Empty body response message</returns>
        /// <response code="204">Successful notification send</response>
        /// <response code="400">Wrong group identifier is provided</response>
        [HttpPost]
        [MapToApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/Groups/{groupId:int}/Notifications/GroupAnnouncement")]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> SendGroupAnnouncementV2Async(
            [FromRoute] int groupId,
            [FromBody] GroupAnnouncementModel groupAnnouncement)
        {
            return await this.SendGroupAnnouncementAsync(groupId, groupAnnouncement);
        }

        /// <summary>
        /// Get async job statuses by tracking IDs
        /// </summary>
        /// <param name="trackingIds">List of tracking IDs of the jobs</param>
        /// <returns>List of updated job progress statuses mapped to the ID</returns>
        /// <response code="200" >Successfully procured job statuses for the tracking Ids provided</response>
        /// <response code="400">Wrong tracking identifier is provided in the request</response>
        /// <response code="204">Notifications disabled by the user</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Notifications/AsyncJobsProgress")]
        [Authorize]
        public async Task<IActionResult> GetJobStatusesAsync([FromQuery] string trackingIds)
        {
            if (configHelper.IsAdminNotificationDisabled())
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorNotificationDisabled);
            }

            try
            {
                var jobStatuses = await this.notificationService.GetAsyncJobStatusesForTrackingIdsAsync(trackingIds.Split(',').ToList());
                return Ok(jobStatuses);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetAsyncJobStatus);
            }
        }

        #endregion Public APIs

        /// <summary>
        /// Get the group announcements created before a date
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <param name="createdBefore">Ths date before which group announcements are required</param>
        private async Task<IActionResult> GetAllGroupAnnouncementsAsync(int groupId, string createdBefore = null)
        {
            if (configHelper.IsNotificationDisabled())
            {
                return NoContent();
            }

            if (!(await resourceValidator.DoesExistGroupAsync(groupId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(groupId), groupId));
            }

            if (!authorizationManager.CanPerformGroupAdminOperations(HttpContext.GetCurrentUser().Id, groupId, HttpContext.GetCurrentUserRoles()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(groupId), groupId));
            }

            try
            {
                NotificationResponseEntity groupAnnouncements = this.notificationService.GetGroupAnnouncements(groupId, createdBefore);
                if (groupAnnouncements.Notifications?.Any() == true)
                {
                    return Ok(groupAnnouncements);
                }
                else
                {
                    return NoContent();
                }
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetGroupAnnouncements);
            }
        }

        /// <summary>
        /// Send the group announcement
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <param name="groupAnnouncement">Group announcement content</param>
        private async Task<IActionResult> SendGroupAnnouncementAsync(int groupId, GroupAnnouncementModel groupAnnouncement)
        {
            if (!(await resourceValidator.DoesExistGroupAsync(groupId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(groupId), groupId));
            }

            if (!authorizationManager.CanPerformGroupAdminOperations(HttpContext.GetCurrentUser().Id, groupId, HttpContext.GetCurrentUserRoles()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(groupId), groupId));
            }

            try
            {
                this.notificationService.SendGroupAnnouncement(groupId, HttpContext.GetCurrentUser(), groupAnnouncement);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.SendGroupAnnouncement);
            }
        }
    }
}