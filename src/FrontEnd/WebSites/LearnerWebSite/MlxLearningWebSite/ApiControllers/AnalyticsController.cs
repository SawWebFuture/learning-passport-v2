// ***********************************************************************
// <copyright file="AnalyticsController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.API
{
    using System;
    using System.Collections.Generic;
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
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class Analytics Controller
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    public class AnalyticsController : BaseController
    {
        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly IAnalyticsServiceInternal analyticsService;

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
        /// Initializes a new instance of the <see cref="AnalyticsController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="analyticsService">Instance of IAnalyticsServiceInternal</param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        /// <param name="resourceValidator">ResourceValidator instance used for validating resources.</param>
        public AnalyticsController(
            ILogger<AnalyticsController> logger, 
            IAnalyticsServiceInternal analyticsService,
            AuthorizationManager authorizationManager,
            ResourceValidator resourceValidator)
            : base(logger)
        {
            this.analyticsService = analyticsService;
            this.authorizationManager = authorizationManager;
            this.resourceValidator = resourceValidator;
        }
        #endregion

        #region Public APIs

        /// <summary>
        /// Get course progress details for a learner
        /// </summary>
        /// <param name="courseId">Course identifier for which learner progress details are to be retrieved</param>
        /// <param name="userId">User identifier for which course progress details are to be retrieved</param>
        /// <returns>Response Message with HTTP status code and learner course progress details if retrieved successfully</returns>
        /// <response code="200">Learner course progress details retrieved successfully</response>
        /// <response code="403">Insufficient permissions to get learner course progress details for the provided course or user</response>
        /// <response code="404">Invalid course or user identifier</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Analytics/Course/{courseId:int}/Learner/{userId:int}")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(List<LearnerModulesProgressDetail>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLearnerCourseProgressDetailsAsync([FromRoute] int courseId, [FromRoute] int userId)
        {
            if (!resourceValidator.DoesExistUser(userId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(userId), userId));
            }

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
                return Ok(this.analyticsService.GetLearnerCourseProgressDetails(courseId, userId));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetAnalytics);
            }
        }

        /// <summary>
        /// Get quiz progress details report for a learner
        /// </summary>
        /// <param name="courseId">Course identifier for which learner progress details are to be retrieved</param>
        /// <param name="quizId">Quiz identifier for which learner progress details are to be retrieved</param>
        /// <param name="userId">User identifier for which quiz progress details are to be retrieved</param>
        /// <returns>Response Message with HTTP status code and learner quiz progress details if retrieved successfully</returns>
        /// <response code="200">Learner quiz progress details retrieved successfully</response>
        /// <response code="403">Insufficient permissions to get learner quiz progress details for the provided course or user</response>
        /// <response code="404">Invalid course, quiz or user identifier</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Analytics/Course/{courseId:int}/Quiz/{quizId:int}/Learner/{userId:int}")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(UserQuizProgressDetails), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLearnerQuizProgressDetailsAsync([FromRoute] int courseId, [FromRoute] int quizId, [FromRoute] int userId)
        {
            if (!resourceValidator.DoesExistUser(userId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(userId), userId));
            }

            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            if (!(await resourceValidator.DoesExistQuizAsync(quizId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(quizId), quizId));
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
                return Ok(this.analyticsService.GetLearnerQuizProgressDetails(courseId, quizId, userId));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetAnalytics);
            }
        }

        /// <summary>
        /// Get report card for a learner
        /// </summary>
        /// <param name="userId">User identifier for which the report card is to be retrieved</param>
        /// <returns>Response Message with HTTP status code and learner report card if retrieved successfully</returns>
        /// <response code="200">Learner report card retrieved successfully</response>
        /// <response code="404">Invalid user identifier</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Analytics/Learner/{userId:int}/ReportCard")]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(LearnerReportCard), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLearnerReportCardAsync([FromRoute] int userId)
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
                return Ok(await this.analyticsService.GetLearnerReportCardAsync(userId, HttpContext.GetCurrentUser().Id));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetAnalytics);
            }
        }
        #endregion
    }
}
