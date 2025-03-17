// ***********************************************************************
// <copyright file="LearningPathLearnerController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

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
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Net.Http.Headers;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class LessonController.
    /// </summary>
    /// <seealso cref="BaseController" />
    [ApiController]
    [Authorize]
    [ApiVersion("1.0")]
    public class LearningPathLearnerController : BaseController
    {
        /// <summary>
        /// Injected in the constructor.
        /// </summary>
        private readonly ILearningPathLearnerServiceInternal learningPathLearnerService;

        /// <summary>
        /// ResourceValidationHelper instance used for validating resources.
        /// </summary>
        private readonly ResourceValidator resourceValidator;

        /// <summary>
        /// AuthorizationManager instance used for authorization.
        /// </summary>
        private readonly AuthorizationManager authorizationManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="LearningPathLearnerController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="learningPathLearnerService">Learning path Learner service object injected by DI.</param>
        /// <param name="resourceValidator">ResourceValidationHelper instance used for validating resources.</param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        public LearningPathLearnerController(
            ILogger<LearningPathLearnerController> logger, 
            ILearningPathLearnerServiceInternal learningPathLearnerService,
            ResourceValidator resourceValidator,
            AuthorizationManager authorizationManager)
            : base(logger)
        {
            this.learningPathLearnerService = learningPathLearnerService;
            this.resourceValidator = resourceValidator;
            this.authorizationManager = authorizationManager;
        }

        /// <summary>
        /// Get Courses of a learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <returns>Response Message with HTTP status code.</returns>
        /// <response code="200">Learning path courses received successfully.</response>
        /// <response code="404">The learning path does not contain any course or the learning path doesn't exist.</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/learner/learningpath/{learningPathId:int}/courses")]
        [ProducesResponseType(typeof(LearningPathResponseEntity), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLearningPathCoursesAsync([FromRoute] int learningPathId)
        {
            var currentUser = this.HttpContext.GetCurrentUser();
            if (!resourceValidator.DoesExistLearningPath(learningPathId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId));
            }

            if (!(await authorizationManager.CanPerformLearningPathLearnerOperationsAsync(learningPathId, currentUser.Id, this.HttpContext.GetCurrentUserRoles())))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId));
            }

            // TODO-Mayukh: Add learning path learner access check
            // If language is null, set it to the empty so all the parent courses will be returned.
            string contentLanguage = string.IsNullOrEmpty(HttpContext.Request.Headers[HeaderNames.AcceptLanguage]) ? string.Empty
                : HttpContext.Request.Headers[HeaderNames.AcceptLanguage].ToString();
            try
            {
                LearningPathResponseEntity learningPathResponseEntity = await this.learningPathLearnerService.GetLearningPathCoursesAsync(this.HttpContext.GetCurrentUser(), learningPathId, contentLanguage);
                return this.Ok(learningPathResponseEntity);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetLearningPathCourse);
            }
        }

        /// <summary>
        /// Generate and get certificate URL for the learning path
        /// </summary>
        /// <param name="learningPathId">Learning Path identifier</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful generation of certificate URL</response>  
        /// <response code="204">No certificate generated</response> 
        /// <response code="404">Learning Path not found</response>  
        [HttpGet]
        [Route("api/v{version:apiVersion}/learner/learningpath/{learningPathId:int}/Certificate")]
        [Authorize]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCertificateAsync([FromRoute] int learningPathId)
        {
            string contentLanguage = string.Empty;
            if (HttpContext.Request.Headers.ContainsKey(HeaderNames.AcceptLanguage))
            {
                contentLanguage = string.IsNullOrWhiteSpace(HttpContext.Request.Headers[HeaderNames.AcceptLanguage]) ? string.Empty : HttpContext.Request.Headers[HeaderNames.AcceptLanguage].ToString();
            }

            if (!resourceValidator.DoesExistLearningPath(learningPathId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId));
            }

            try
            {
                var user = HttpContext.GetCurrentUser();

                ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });

                string certificateURL = (await this.learningPathLearnerService.EnsureAndGetCertificateIfApplicableAsync(user.Id, user.EmailAddress, learningPathId, contentLanguage)).CertificateUrl;
               
                if (!string.IsNullOrWhiteSpace(certificateURL))
                {
                    return Ok(certificateURL);
                }

                return this.NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetCertificate);
            }
        }
    }
}
