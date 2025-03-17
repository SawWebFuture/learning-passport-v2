// <copyright file="UserEnrollmentController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.ApiControllers
{
    using System.Net;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Authorization;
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

    /// <summary>
    /// Controller for 
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    public class UserEnrollmentController : BaseController
    {
        /// <summary>
        /// Readonly instance of <see cref="IUserEnrollmentsService"/> from DI
        /// </summary>
        private readonly IUserEnrollmentsService userCourseEnrollmentsService;

        /// <summary>
        /// AuthorizationManager instance used for authorization.
        /// </summary>
        private readonly AuthorizationManager authorizationManager;

        /// <summary>
        /// ResourceValidationHelper instance used for validating resources.
        /// </summary>
        private readonly ResourceValidator resourceValidator;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserEnrollmentController"/>
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="userCourseEnrollmentsService">User Course Enrollment Service.</param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        /// <param name="resourceValidator">ResourceValidationHelper instance used for validating resources.</param>
        public UserEnrollmentController(
            ILogger<UserEnrollmentController> logger,
            IUserEnrollmentsService userCourseEnrollmentsService,
            AuthorizationManager authorizationManager,
            ResourceValidator resourceValidator)
            : base(logger)
        {
            this.userCourseEnrollmentsService = userCourseEnrollmentsService;
            this.authorizationManager = authorizationManager;
            this.resourceValidator = resourceValidator;
        }

        /// <summary>
        /// Endpoint for removing user enrollment from a course
        /// </summary>
        /// <response code="204">If course enrollment for user has been removed successfully</response>
        /// <response code="400">If course specified is of type auto-enroll</response>
        /// <response code="400">If user is enrolled to course specified via groups</response>
        /// <response code="403">If user doesn't have access to the specified course</response>
        /// <response code="404">If course specified doesn't exist</response>
        /// <response code="404">If user specified doesn't exist</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/courses/{courseId:int}/users/{userId:int}/enrollments")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> RemoveUserCourseEnrollmentAsync(
            [FromRoute] int courseId,
            [FromRoute] int userId)
        {
            var currentRequestContextUserId = HttpContext.GetCurrentUser().Id;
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

            if (!authorizationManager.CanPerformCourseAdminOperations(courseId, currentRequestContextUserId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId));
            }

            await userCourseEnrollmentsService.RemoveUserCourseEnrollmentAsync(courseId, userId, currentRequestContextUserId);

            return NoContent();
        }

        /// <summary>
        /// Endpoint for removing user enrollment from a learning path
        /// </summary>
        /// <response code="204">If learning path enrollment for user has been removed successfully</response>
        /// <response code="400">If user is enrolled to learning path specified via groups</response>
        /// <response code="403">
        ///     If the user initiating the operation is not a global administrator
        ///     or learning path administrator with administrative priviledges for the specified course
        /// </response>
        /// <response code="403">If user doesn't have access to the specified learning path</response>
        /// <response code="404">If learning path specified doesn't exist</response>
        /// <response code="404">If user specified doesn't exist</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/learningpaths/{learningPathId:int}/users/{userId:int}/enrollments")]
        [Authorize(Roles = Roles.LearningPathAdministrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> RemoveUserLearningPathEnrollmentAsync(
            [FromRoute] int learningPathId,
            [FromRoute] int userId)
        {
            var currentRequestContextUserId = HttpContext.GetCurrentUser().Id;
            if (!resourceValidator.DoesExistUser(userId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(userId), userId));
            }

            if (!resourceValidator.DoesExistLearningPath(learningPathId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(learningPathId), learningPathId));
            }

            if (!authorizationManager.CanPerformLearningPathAdminOperations(learningPathId, currentRequestContextUserId, HttpContext.GetCurrentUserRoles()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(learningPathId), learningPathId));
            }

            await userCourseEnrollmentsService.RemoveUserLearningPathEnrollmentAsync(learningPathId, userId, currentRequestContextUserId);

            return NoContent();
        }

        /// <summary>
        /// Endpoint for enrolling the calling user to a course
        /// </summary>
        /// <response code="200">If course has been successfully enrolled for the user</response>
        /// <response code="400">If course specified does not have enrollment type of self-enroll</response>
        /// <response code="404">If course specified does not exist</response>
        [HttpPost]
        [Authorize]
        [Route("api/v{version:apiVersion}/courses/{courseId:int}/register")]
        public async Task<IActionResult> SelfEnrollToCourseAsync(
            [FromRoute] int courseId)
        {
            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            await userCourseEnrollmentsService.SelfEnrollmentToCourseAsync(HttpContext.GetCurrentUser().Id, courseId);

            return Ok();
        }
    }
}
