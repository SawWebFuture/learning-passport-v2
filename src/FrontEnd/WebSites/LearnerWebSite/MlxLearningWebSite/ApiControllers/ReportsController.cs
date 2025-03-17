// ***********************************************************************
// <copyright file="ReportsController.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;

    using static System.Net.Mime.MediaTypeNames;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class ReportsController
    /// </summary>
    /// <seealso cref="BaseController" />
    [ApiController]
    [ApiVersion("1.0")]
    public class ReportsController : BaseController
    {
        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly IReportsServiceInternal reportsService;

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
        /// Initializes a new instance of the <see cref="ReportsController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="reportsService">The reports service</param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        /// <param name="resourceValidator">ResourceValidator instance used for validating resources.</param>
        public ReportsController(
            ILogger<ReportsController> logger,
            IReportsServiceInternal reportsService,
            AuthorizationManager authorizationManager,
            ResourceValidator resourceValidator)
            : base(logger)
        {
            this.reportsService = reportsService;
            this.authorizationManager = authorizationManager;
            this.resourceValidator = resourceValidator;
        }
        #endregion

        #region Public APIs

        /// <summary>
        /// Download categories in overview analytics
        /// </summary>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful download of categories in overview analytics</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Reports/Overview/Categories")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        public IActionResult DownloadCategoriesInOverviewAnalytics()
        {
            try
            {
                return this.reportsService.DownloadCategoriesInOverviewAnalytics(this.HttpContext.GetCurrentUser().Id);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.DownloadReports);
            }
        }

        /// <summary>
        /// Download courses in category analytics
        /// </summary>
        /// <param name="categoryId">Category identifier</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful download of courses in category analytics</response>
        /// <response code="404">Category not found</response>
        /// <response code="403">Access not allowed</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Reports/Category/{categoryId:int}/Courses")]
        [Authorize(Roles = Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> DownloadCoursesInCategoryAnalyticsAsync([FromRoute] int categoryId)
        {
            var userId = this.HttpContext.GetCurrentUser().Id;
            if (!(await resourceValidator.DoesExistCategoryAsync(categoryId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryId), categoryId));
            }

            if (!authorizationManager.CanPerformCategoryAdminOperations(categoryId, userId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(categoryId), categoryId));
            }

            try
            {
                return this.reportsService.DownloadCoursesInCategoryAnalytics(categoryId, userId);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.DownloadReports);
            }
        }

        /// <summary>
        /// Download lessons in course analytics
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful download of lessons in course analytics</response>
        /// <response code="404">Course not found</response>
        /// <response code="403">Access not allowed</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Reports/Course/{courseId:int}/Lessons")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> DownloadLessonsInCourseAnalyticsAsync([FromRoute] int courseId)
        {
            var userId = this.HttpContext.GetCurrentUser().Id;
            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            if (!authorizationManager.CanPerformCourseAdminOperations(courseId, userId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId));
            }

            try
            {
                return this.reportsService.DownloadLessonsInCourseAnalytics(courseId, userId);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.DownloadReports);
            }
        }

        /// <summary>
        /// Download quizzes in course analytics
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful download of quizzes in course analytics</response>
        /// <response code="404">Course not found</response>
        /// <response code="403">Access not allowed</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Reports/Course/{courseId:int}/Quizzes")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> DownloadQuizzesInCourseAnalyticsAsync([FromRoute] int courseId)
        {
            var userId = this.HttpContext.GetCurrentUser().Id;
            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            if (!authorizationManager.CanPerformCourseAdminOperations(courseId, userId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId));
            }

            try
            {
                return this.reportsService.DownloadQuizzesInCourseAnalytics(courseId, userId);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.DownloadReports);
            }
        }

        /// <summary>
        /// Download learners in course analytics
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful download of learner information in course analytics</response>
        /// <response code="404">Course not found</response>
        /// <response code="403">Access not allowed</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Reports/Course/{courseId:int}/Learners")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> DownloadLearnersInCourseAnalyticsAsync([FromRoute] int courseId)
        {
            var userId = this.HttpContext.GetCurrentUser().Id;
            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            if (!authorizationManager.CanPerformCourseAdminOperations(courseId, userId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId));
            }

            try
            {
                return this.reportsService.DownloadLearnersInCourseAnalytics(courseId, userId);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.DownloadReports);
            }
        }

        /// <summary>
        /// Download learner report card data
        /// </summary>
        /// <param name="userId">User identifier</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful download of learner report card data</response>
        /// <response code="404">Invalid user id</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Reports/Learner/{userId:int}/ReportCard")]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> DownloadLearnerReportCardDataAsync([FromRoute] int userId)
        {
            if (!resourceValidator.DoesExistUser(userId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(userId), userId));
            }

            try
            {
                return await this.reportsService.DownloadLearnerReportCardDataAsync(userId);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.DownloadReports);
            }
        }

        /// <summary>
        /// Download user information for administrator.
        /// </summary>
        /// <remarks>
        /// This api is now deprecated for downloading user csv please use the latest version.
        /// </remarks>
        /// <param name="courseId">Course identifier</param>
        /// <param name="groupId">Group identifier</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful download of learner report card data</response>
        /// <response code="400">Invalid course id or group id</response>
        [HttpGet]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/Reports/Users")]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator + "," + Roles.Instructor + "," + Roles.Administrator)]
        public async Task DownloadUserInfoForAdminAsync([FromQuery] int courseId = 0, [FromQuery] int groupId = 0)
        {
            Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "getting user analytics report", Constants.June23ReleaseAPIExpiryDate));
            var user = this.HttpContext.GetCurrentUser();

            if (courseId != 0)
            {
                if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.NotFound,
                        code: ErrorCode.ResourseNotFound.ToString(),
                        message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
                }

                if (!authorizationManager.CanPerformCourseAdminOperations(courseId, user.Id))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.Forbidden,
                        code: ErrorCode.Forbidden.ToString(),
                        message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId));
                }
            }

            if (groupId != 0)
            {
                if (!(await resourceValidator.DoesExistGroupAsync(groupId)))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.NotFound,
                        code: ErrorCode.ResourseNotFound.ToString(),
                        message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(groupId), groupId));
                }

                if (!authorizationManager.CanPerformGroupAdminOperations(user.Id, groupId, HttpContext.GetCurrentUserRoles()))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.Forbidden,
                        code: ErrorCode.Forbidden.ToString(),
                        message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(groupId), groupId));
                }
            }

            try
            {
                await this.reportsService.DownloadUserInfoForAdminHelperAsync(this.HttpContext.Response, groupId, courseId, user.EmailAddress, user.RoleBitmask);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, RequestHelper.GetRequestData(this.Request), null, ScenarioTags.DownloadUserAnalytics));
                Response.StatusCode = (int)ExceptionHandlingUtils.GetStatusCode(ex);
            }
        }

        /// <summary>
        /// Download user information for administrator.
        /// </summary>
        /// <remarks>
        /// 1. Accepts 3 query optional parameters.
        /// 
        ///     a. 'courseId': If only 'courseId' is passed.
        ///     
        ///         A csv will be downloaded with name '{course_name}_{date_of_download}'. With following details:
        ///             1. Contact/Country Code and Phone Number/Email depending upon idp selected.
        ///             2. First Name
        ///             3. Last Name
        ///         Only super admin, organization admin to which the course belong, category admin to which the course belong
        ///         and course admin of the course identified by the 'courseId' can call this api.
        ///         
        ///     b. 'groupId': If only 'groupId' is passed. 
        ///         
        ///         A csv will be downloaded with name '{group_name}_{date_of_download}'. With following details.
        ///             1. Contact/Country Code and Phone Number/Email depending upon idp selected.
        ///             2. First Name
        ///             3. Last Name
        ///             4. All custom profile fields for each user
        ///             5. CourseCompletionPercentage
        ///             6. CoursesCompleted
        ///             7. AverageAssessmentScore
        ///             8. CoursesRegistered
        ///             9. CertificatesReceived
        ///         Only super admin, organization admin to which the group belong
        ///         and group admin of the group identified by the 'groupId' can call this api.
        ///         
        ///     c. 'groupId' and 'courseId': If 'groupId' and 'courseId' are passed
        ///   
        ///         A csv will be downloaded with name '{group_name}_{course_name}_{date_of_download}'. With following details.
        ///             1. Contact/Country Code and Phone Number/Email depending upon idp selected.
        ///             2. First Name
        ///             3. Last Name
        ///             4. All custom profile fields for each user
        ///             5. CourseCompletionPercentage
        ///             6. CourseItemsCompleted
        ///             7. TotalCourseItems
        ///             8. AverageAssessmentScore
        ///             9. Completion Date
        ///         
        ///     d. 'orgId': If only 'orgId' is passed. A csv will be downloaded with the following details
        ///   
        ///         A csv will be downloaded with name '{organization_name}_{date_of_download}'. With following details.
        ///             1. Contact/Country Code and Phone Number/Email depending upon idp selected.
        ///             2. First Name
        ///             3. Last Name
        ///             4. List of ';' separated group names which user is part of.
        ///             5. All custom profile fields for each user
        ///         Only super admin, organization admin identified by the 'orgId' can call this api.
        ///      
        ///     e. If none of the above 3 parameters are passed. 
        ///      
        ///         A zip file is downloaded with name 'UserDetails_{date_of_download}'. 
        ///         It contains a csv files, for each organizations. Name of each file is in format '{organization_name}_{date_of_download}' containing following details
        ///             1. Contact/Country Code and Phone Number/Email depending upon idp selected.
        ///             2. First Name
        ///             3. Last Name
        ///             4. List of ';' separated group names which user is part of.
        ///             5. All custom profile fields for each user
        ///         Only super admin can make this api call.
        ///     
        /// 2. Error response has been updated to new format.     
        /// </remarks>
        /// <param name="courseId">Course identifier</param>
        /// <param name="groupId">Group identifier</param>
        /// <param name="orgId">Organization identifier</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful download of learner report card data</response>
        /// <response code="403">User doesn't have access to the course/group/organization</response>
        /// <response code="404">Invalid course/group/organization id</response>
        [HttpGet]
        [ApiVersion("2.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/Reports/Users")]
        public async Task<IActionResult> DownloadUsersAsync(
            [FromQuery] int? courseId,
            [FromQuery] int? groupId,
            [FromQuery] int? orgId)
        {
            var callingUser = HttpContext.GetCurrentUser();
            var userRoles = HttpContext.GetCurrentUserRoles();
            Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "getting user analytics report", Constants.June23ReleaseAPIExpiryDate));

            // 5 Cases to handle.
            // 1. Only course id.
            // 2. Only group id is passed.
            // 3. Group id and course id are passed.
            // 4. Only organization id is passed.
            // 5. No id is passed. Download all users.
            if ((!groupId.HasValue || groupId.Value <= 0) && (courseId.HasValue && courseId.Value > 0))
            {
                // If only course id is passed. User is trying to fetch course user list.
                // Check if api caller is course admin.
                if (!(await resourceValidator.DoesExistCourseAsync(courseId.Value)))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.NotFound,
                        code: ErrorCode.ResourseNotFound.ToString(),
                        message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId.Value));
                }

                if (!authorizationManager.CanPerformCourseAdminOperations(courseId.Value, callingUser.Id))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.Forbidden,
                        code: ErrorCode.Forbidden.ToString(),
                        message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId.Value));
                }

                // Note: This flow can be further optimized by passing response body(stream)
                // Which can be used to replace memory stream we are creating to store the csv file.
                // I could not get a significant performance improvement using the above approach.
                // So for sake of simplicity I have decided to go with current implementation.
                // This comment is valid for all 4 cases.
                FileDto courseUsersCsv = await reportsService.GetCourseUsersCsvAsync(courseId.Value);
                return File(
                    courseUsersCsv.Bytes,
                    Application.Octet,
                    courseUsersCsv.FileName);
            }

            if (groupId.HasValue && groupId.Value > 0 && (!courseId.HasValue || courseId.Value <= 0))
            {
                // If only group id is passed. User is trying to fetch group user list.
                // Check if api caller is group admin. 
                if (!(await resourceValidator.DoesExistGroupAsync(groupId.Value)))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.NotFound,
                        code: ErrorCode.ResourseNotFound.ToString(),
                        message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(groupId), groupId.Value));
                }

                if (!authorizationManager.CanPerformGroupAdminOperations(callingUser.Id, groupId.Value, userRoles))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.Forbidden,
                        code: ErrorCode.Forbidden.ToString(),
                        message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(groupId), groupId.Value));
                }

                FileDto groupUsersCsv = await reportsService.GetGroupUsersCsvAsync(groupId.Value);
                return File(
                    groupUsersCsv.Bytes,
                    Application.Octet,
                    groupUsersCsv.FileName);
            }

            if ((groupId.HasValue && groupId.Value > 0) && (courseId.HasValue && courseId.Value > 0))
            {
                // If group id and course id is passed. User is trying to fetch group course user list.
                // Check if api caller is group admin.
                if (!(await resourceValidator.DoesExistCourseAsync(courseId.Value)))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.NotFound,
                        code: ErrorCode.ResourseNotFound.ToString(),
                        message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId.Value));
                }

                if (!authorizationManager.CanPerformCourseAdminOperations(courseId.Value, callingUser.Id))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.Forbidden,
                        code: ErrorCode.Forbidden.ToString(),
                        message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId.Value));
                }

                if (!(await resourceValidator.DoesExistGroupAsync(groupId.Value)))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.NotFound,
                        code: ErrorCode.ResourseNotFound.ToString(),
                        message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(groupId), groupId));
                }

                if (!authorizationManager.CanPerformGroupAdminOperations(callingUser.Id, groupId.Value, userRoles))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.Forbidden,
                        code: ErrorCode.Forbidden.ToString(),
                        message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(groupId), groupId.Value));
                }

                FileDto groupCourseUsersCsv = await reportsService.GetGroupCourseUsersCsvAsync(groupId.Value, courseId.Value);
                return File(
                    groupCourseUsersCsv.Bytes,
                    Application.Octet,
                    groupCourseUsersCsv.FileName);
            }

            if (orgId.HasValue && orgId.Value > 0)
            {
                // If only org id is passed. User is trying to fetch organization user list.
                // Check if api caller is organization admin.
                if (!resourceValidator.DoesExistOrganization(orgId.Value))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.NotFound,
                        code: ErrorCode.ResourseNotFound.ToString(),
                        message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(orgId), orgId.Value));
                }

                if (!await authorizationManager.CanPerformOrganizationAdminOperationsAsync(orgId.Value, callingUser.EmailAddress, userRoles))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.Forbidden,
                        code: ErrorCode.Forbidden.ToString(),
                        message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(orgId), orgId.Value));
                }

                FileDto orgUsersCsv = await reportsService.GetOrganizationUsersCsvAsync(orgId.Value);
                return File(
                    orgUsersCsv.Bytes,
                    Application.Octet,
                    orgUsersCsv.FileName);
            }

            // If no id is passed. Download user flow is triggered.
            // Check if api caller is super admin.
            if (!userRoles.Contains(Roles.SuperAdministrator))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: ErrorResource.ErrorPermissionDeniedForOperation);
            }
            
            FileDto allUsersZip = await reportsService.GetUsersZipAsync();
            return File(
                allUsersZip.Bytes,
                Application.Octet,
                allUsersZip.FileName);
        }

        /// <summary>
        /// Download user information for administrator.
        /// </summary>
        /// <remarks>
        /// A csv will be downloaded with name '{organization_name}_{date_of_download}' with the following details:
        /// 
        ///     1. Contact/Country Code and Phone Number/Email depending upon idp selected.
        ///     2. First Name
        ///     3. Last Name
        ///     4. List of ';' separated group names which user is part of.
        ///     5. All custom profile fields for each user
        /// Only super admin, organization admin identified by the 'orgId' can call this api.
        /// </remarks>
        /// <param name="orgId">Organization identifier</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful download of learner report card data</response>
        /// <response code="403">User doesn't have access to the organization</response>
        /// <response code="404">Invalid organization id</response>
        [HttpGet]
        [MapToApiVersion("3.0")]
        [Route("api/v{version:apiVersion}/organization/{orgId:int}/reports/users")]
        public async Task<IActionResult> DownloadOrganizationUsersAsync([FromRoute] int orgId)
        {
            if (!resourceValidator.DoesExistOrganization(orgId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(orgId), orgId));
            }

            if (!await authorizationManager.CanPerformOrganizationAdminOperationsAsync(orgId, HttpContext.GetCurrentUser().EmailAddress, HttpContext.GetCurrentUserRoles()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(orgId), orgId));
            }

            FileDto orgUsersCsv = await reportsService.GetOrganizationUsersCsvAsync(orgId);
            return File(
                orgUsersCsv.Bytes,
                Application.Octet,
                orgUsersCsv.FileName);
        }

        /// <summary>
        /// Download user information for administrator.
        /// </summary>
        /// <remarks>
        /// A csv will be downloaded with name '{group_name}_{date_of_download}' with the following details:
        /// 
        ///      1. Contact/Country Code and Phone Number/Email depending upon idp selected.
        ///      2. First Name
        ///      3. Last Name
        ///      4. All custom profile fields for each user
        ///      5. CourseCompletionPercentage
        ///      6. CoursesCompleted
        ///      7. AverageAssessmentScore
        ///      8. CoursesRegistered
        ///      9. CertificatesReceived
        /// Only super admin, organization admin to which the group belong
        /// and group admin of the group identified by the 'groupId' can call this api.
        /// </remarks>
        /// <param name="groupId">Group identifier</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful download of learner report card data</response>
        /// <response code="404">Invalid group id</response>
        [HttpGet]
        [MapToApiVersion("3.0")]
        [Route("api/v{version:apiVersion}/group/{groupId:int}/reports/users")]
        public async Task<IActionResult> DownloadGroupUsersAsync([FromRoute] int groupId)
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

            FileDto groupUsersCsv = await reportsService.GetGroupUsersCsvAsync(groupId);
            return File(
                groupUsersCsv.Bytes,
                Application.Octet,
                groupUsersCsv.FileName);
        }

        /// <summary>
        /// Download user information for administrator.
        /// </summary>
        /// <remarks>
        /// A csv will be downloaded with name '{course_name}_{date_of_download}' with the following details:
        /// 
        ///     1. Contact/Country Code and Phone Number/Email depending upon idp selected.
        ///     2. First Name
        ///     3. Last Name
        /// Only super admin, organization admin to which the course belong, category admin to which the course belong
        /// and course admin of the course identified by the 'courseId' can call this api.
        /// </remarks>
        /// <param name="courseId">Course identifier</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful download of learner report card data</response>
        /// <response code="403">User doesn't have permission course</response>
        /// <response code="404">Invalid course id</response>
        [HttpGet]
        [MapToApiVersion("3.0")]
        [Route("api/v{version:apiVersion}/course/{courseId:int}/Reports/Users")]
        public async Task<IActionResult> DownloadCourseUsersAsync([FromRoute] int courseId)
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

            // Note: This flow can be further optimized by passing response body(stream)
            // Which can be used to replace memory stream we are creating to store the csv file.
            // I could not get a significant performance improvement using the above approach.
            // So for sake of simplicity I have decided to go with current implementation.
            // This comment is valid for all 4 cases.
            FileDto courseUsersCsv = await reportsService.GetCourseUsersCsvAsync(courseId);
            return File(
                courseUsersCsv.Bytes,
                Application.Octet,
                courseUsersCsv.FileName);
        }

        /// <summary>
        /// Download user information for administrator.
        /// </summary>
        /// <remarks>
        /// A zip file is downloaded with name 'UserDetails_{date_of_download}'. 
        /// 
        /// It contains a csv files, for each organizations. 
        /// 
        /// Name of each file is in format '{organization_name}_{date_of_download}' containing following details
        /// 
        ///      1. Contact/Country Code and Phone Number/Email depending upon idp selected.
        ///      2. First Name
        ///      3. Last Name
        ///      4. List of ';' separated group names which user is part of.
        ///      5. All custom profile fields for each user
        /// Only super admin can make this api call.  
        /// </remarks>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful download of learner report card data</response>
        [HttpGet]
        [MapToApiVersion("3.0")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [Route("api/v{version:apiVersion}/Reports/Users")]
        public async Task<IActionResult> DownloadUsersForSuperAdminAsync()
        {
            FileDto allUsersZip = await reportsService.GetUsersZipAsync();
            return File(
                allUsersZip.Bytes,
                Application.Octet,
                allUsersZip.FileName);
        }

        /// <summary>
        /// Download list of selected user in an organization.
        /// </summary>
        /// <remarks>
        ///         
        /// 1. Body: List of selected user contacts. 
        ///     Sample format (Json array of user contacts):
        ///     
        ///         ["abc1@somemail.com", "abc2@somemail.com", "abc3@somemail.com"]
        ///         
        /// 2. Accepts optional query parameters 'orgId'.
        /// 
        ///    If 'orgId' is passed a csv will be downloaded with name '{organization_name}_{date_of_download}'. 
        ///    Containing all the selected users which were found withing the selected organization, with the following details:
        ///    
        ///         a. Contact/Country Code and Phone Number/Email depending upon idp selected.
        ///         b. First Name
        ///         c. Last Name
        ///         d. List of ';' separated group names which user is part of.
        ///         e. All custom profile fields for each user
        ///    Only super admin, organization admin identified by the 'orgId' can call this api.
        /// 3. In case 'orgId' is not passed. A csv file named 'UserDetails_{date_of_download}' is downloaded.
        /// 
        ///    Containing selected users across organizations, with following details.
        ///    
        ///         a. Contact/Country Code and Phone Number/Email depending upon idp selected.
        ///         b. First Name
        ///         c. Last Name
        ///         d. List of ';' separated group names which user is part of.
        ///         e. All custom profile fields for each user
        /// Note: Only super admin can call this api.
        /// </remarks>
        /// <param name="orgId">Organization identifier.</param>
        /// <param name="contacts">List of user contacts.</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful download of learner report card data</response>
        /// <response code="400">Invalid contacts</response>
        /// <response code="403">User doesn't have access to the organization or the user isn't super admin and orgID isn't provided</response>
        /// <response code="404">Invalid organization ID</response>
        [HttpPost]
        [MapToApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/Reports/SelectedUsers")]
        public async Task<IActionResult> DownloadSelectedUsersAsync(
            [FromQuery] int? orgId,
            [FromBody] List<string> contacts)
        {
            var userRoles = HttpContext.GetCurrentUserRoles();
            if (contacts?.Any() != true)
            {
                throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(contacts)));
            }

            // If org id is passed.
            // Make sure api caller is org admin.
            // Download selected user from the org.
            if (orgId.HasValue && orgId.Value > 0)
            {
                if (!resourceValidator.DoesExistOrganization(orgId.Value))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.NotFound,
                        code: ErrorCode.ResourseNotFound.ToString(),
                        message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(orgId), orgId.Value));
                }

                if (!await authorizationManager.CanPerformOrganizationAdminOperationsAsync(orgId.Value, HttpContext.GetCurrentUser().EmailAddress, userRoles))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.Forbidden,
                        code: ErrorCode.Forbidden.ToString(),
                        message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(orgId), orgId.Value));
                }

                FileDto orgUsersCsv = await reportsService.GetOrganizationSelectedUsersCsvAsync(orgId.Value, contacts);
                return File(
                    orgUsersCsv.Bytes,
                    Application.Octet,
                    orgUsersCsv.FileName);
            }

            // Check if the user is super admin.
            if (!userRoles.Contains(Roles.SuperAdministrator))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: ErrorResource.ErrorPermissionDeniedForOperation);
            }

            FileDto usersCsv = await reportsService.GetSelectedUsersCsvAsync(contacts);
            return File(
                usersCsv.Bytes,
                Application.Octet,
                usersCsv.FileName);
        }
        #endregion
    }
}
