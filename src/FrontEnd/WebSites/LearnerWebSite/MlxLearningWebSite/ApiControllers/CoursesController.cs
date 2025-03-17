// ***********************************************************************
// <copyright file="CoursesController.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.FrontEnd.CustomFilter;
    using Microsoft.Learning.Mlx.FrontEnd.Helpers;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Helpers.Entities;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;

    using Microsoft.Net.Http.Headers;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class CoursesController.
    /// </summary>
    /// <seealso cref="BaseController" />
    [ApiController]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [ApiVersion("3.0")]
    [ApiVersion("4.0")]
    public class CoursesController : BaseController
    {
        /// <summary>
        /// Page Size for Course Users page in admin view
        /// </summary>
        private const int CourseUsersPageSize = 1000;

        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly ICourseServiceInternal courseService;

        /// <summary>
        /// AuthorizationManager instance used for authorization.
        /// </summary>
        private readonly AuthorizationManager authorizationManager;

        /// <summary>
        /// ResourceValidator instance used for validating resources.
        /// </summary>
        private readonly ResourceValidator resourceValidator;

        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly IUserProgressService userProgressService;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="CoursesController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="courseService">Course service object by DI</param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        /// <param name="resourceValidator">ResourceValidationHelper instance used for validating resources.</param>
        /// <param name="userProgressService">User Porgess service object by DI</param>
        public CoursesController(
            ILogger<CoursesController> logger, 
            ICourseServiceInternal courseService, 
            AuthorizationManager authorizationManager,
            ResourceValidator resourceValidator,
            IUserProgressService userProgressService)
            : base(logger)
        {
            this.courseService = courseService;
            this.authorizationManager = authorizationManager;
            this.resourceValidator = resourceValidator;
            this.userProgressService = userProgressService;
        }
        #endregion

        #region Public APIs

        /// <summary>
        /// Get all self and auto-enrolled courses for the user when registration Status is null 
        /// Get all registered courses for the user based on registration status
        /// </summary>
        /// <param name="registrationStatus">Registration status</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful retrieval of course information</response>  
        /// <response code="204">No course exists for the user</response>  
        /// <response code="400">Invalid registration status</response>  
        [HttpGet]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/Courses")]
        [Authorize]
        [ProducesResponseType(typeof(ContentEntity), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyCoursesAsync([FromQuery] string registrationStatus)
        {
            // If language is null, set it to the empty so all the parent courses will be returned.
            string contentLanguage = string.IsNullOrWhiteSpace(HttpContext.Request.Headers[HeaderNames.AcceptLanguage]) ? string.Empty
                : HttpContext.Request.Headers[HeaderNames.AcceptLanguage].ToString();
            
            Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "getting all registered courses for the user", Constants.March23ReleaseAPIExpiryDate));

            if (string.IsNullOrWhiteSpace(registrationStatus))
            {
                try
                {
                    ContentEntity contentEntity = await this.courseService.GetAllCoursesAsync(HttpContext.GetCurrentUser().Id, contentLanguage, HttpContext.GetCurrentUser().OrganizationId);
                    if (contentEntity != null && contentEntity.CategoryEntityList != null && contentEntity.CategoryEntityList.Count() > 0)
                    {
                        contentEntity.LearningPaths = null;
                        return Ok(contentEntity);
                    }

                    return NoContent();
                }
                catch (Exception ex)
                {
                    return this.HandleFaultResponse(ex, ScenarioTags.GetAllCourses);
                }
            }
            else
            {
                if (!this.ValidateInputRegistrationStatus(registrationStatus))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(registrationStatus)));
                }

                try
                {
                    ContentEntity contentEntity = await this.courseService.GetMyCoursesAsync(HttpContext.GetCurrentUser().Id, registrationStatus, contentLanguage);

                    if (contentEntity != null && contentEntity.CategoryEntityList != null && contentEntity.CategoryEntityList.Count() > 0)
                    {
                        //// Sending these two attributes null to keep the V1 API response backward compatible with older client versions
                        foreach (var category in contentEntity.CategoryEntityList)
                        {
                            if (category.Courses?.Any() == true)
                            {
                                category.Courses.ForEach(course =>
                                {
                                    course.IsCertificateEnabled = null;
                                    course.CourseCompletionDate = null;
                                });
                            }
                        }

                        contentEntity.LearningPaths = null;
                        return this.Ok(contentEntity);
                    }

                    return this.NoContent();
                }
                catch (Exception ex)
                {
                    return this.HandleFaultResponse(ex, ScenarioTags.GetMyCourses);
                }
            }
        }

        /// <summary>
        /// Get all self and auto-enrolled courses for the user when registration Status is null 
        /// Get all registered courses for the user based on registration status
        /// </summary>
        /// <param name="registrationStatus">Registration status</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful retrieval of course information</response>  
        /// <response code="204">No course exists for the user</response>  
        /// <response code="400">Invalid registration status</response>  
        [HttpGet]
        [ApiVersion("2.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/Courses")]
        [Authorize]
        [ProducesResponseType(typeof(ContentEntity), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyCoursesV2Async([FromQuery] string registrationStatus)
        {
            // If language is null, set it to the empty so all the parent courses will be returned.
            string contentLanguage = string.IsNullOrWhiteSpace(HttpContext.Request.Headers[HeaderNames.AcceptLanguage]) ? string.Empty
                : HttpContext.Request.Headers[HeaderNames.AcceptLanguage].ToString();

            Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 2, "getting all registered courses for the user", Constants.March23ReleaseAPIExpiryDate));

            if (string.IsNullOrWhiteSpace(registrationStatus))
            {
                try
                {
                    ContentEntity contentEntity = await this.courseService.GetAllCoursesAsync(HttpContext.GetCurrentUser().Id, contentLanguage, HttpContext.GetCurrentUser().OrganizationId);
                    return Ok(contentEntity);
                }
                catch (Exception ex)
                {
                    return this.HandleFaultResponse(ex, ScenarioTags.GetAllCourses);
                }
            }
            else
            {
                if (!this.ValidateInputRegistrationStatus(registrationStatus))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(registrationStatus)));
                }

                try
                {
                    ContentEntity contentEntity = await this.courseService.GetMyCoursesAsync(HttpContext.GetCurrentUser().Id, registrationStatus, contentLanguage);

                    return Ok(contentEntity);
                }
                catch (Exception ex)
                {
                    return this.HandleFaultResponse(ex, ScenarioTags.GetMyCourses);
                }
            }
        }

        /// <summary>
        /// Get all registered courses for the user
        /// </summary>
        /// <param name="registrationStatus">Registration status</param>
        /// <returns>List of all courses grouped by their parent category with priority and list of all learning paths</returns>
        /// <response code="200">Successful retrieval of registered courses and learning paths information</response>          
        /// <response code="400">Invalid registration status</response>
        [HttpGet]
        [Authorize]
        [MapToApiVersion("3.0")]
        [Route("api/v{version:apiVersion}/Courses")]
        [ProducesResponseType(typeof(ContentEntity), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyCoursesV3Async([FromQuery] string registrationStatus)
        {
            var contentLanguage = HttpContext.Request.Headers[HeaderNames.AcceptLanguage].ToString() ?? string.Empty;
            if (!Enum.TryParse(registrationStatus, true, out CourseRegistrationStatus _))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorInvalidRegistrationStatus, registrationStatus));
            }

            return Ok(await this.courseService.ListRegisteredCoursesAsync(HttpContext.GetCurrentUser().Id, contentLanguage));
        }

        /// <summary>
        /// Search users in the course
        /// </summary>
        /// <param name="searchTerm">Search term</param>
        /// <param name="courseId">Course identifier</param>
        /// <returns>List of users as Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful retrieval of users for the courseId</response>
        /// <response code="400">Invalid search term</response>
        /// <response code="403">User doesn't have permission</response>
        /// <response code="404">Course not found</response>  
        [HttpGet]
        [Route("api/v{version:apiVersion}/Course/{courseId:int}/users")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(List<Mlx.Models.User>), StatusCodes.Status200OK)]
        public async Task<IActionResult> SearchUsersAsync([FromQuery][Required] string searchTerm, [FromRoute] int courseId)
        {
            searchTerm.Trim();

            // Make sure user search term length is MinimumSearchQueryLength or more and Less than MaximumSearchQueryLength
            if (searchTerm.Length < SAL.Constants.MinimumSearchQueryLength || searchTerm.Length > SAL.Constants.MaximumSearchQueryLength)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorInvalidUserSearch);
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

            return Ok(this.courseService.SearchUsers(searchTerm, courseId));
        }

        /// <summary>
        /// Generate and get certificate URL for the course
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful generation of certificate URL</response>  
        /// <response code="204">No certificate generated</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Courses/{courseId:int}/Certificate")]
        [Authorize]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCertificateV1Async([FromRoute] int courseId)
        {
            string contentLanguage = string.Empty;
            if (HttpContext.Request.Headers.ContainsKey(HeaderNames.AcceptLanguage))
            {
                contentLanguage = string.IsNullOrWhiteSpace(HttpContext.Request.Headers[HeaderNames.AcceptLanguage]) ? string.Empty
               : HttpContext.Request.Headers[HeaderNames.AcceptLanguage].ToString();
            }

            try
            {
                ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });

                string certificateURL = (await userProgressService.EnsureCompletionAndGetCertificateIfApplicableAsync(HttpContext.GetCurrentUser(), courseId, contentLanguage, false /*log course completion*/)).CertificateUrl;
                if (!string.IsNullOrWhiteSpace(certificateURL))
                {
                    return Ok(certificateURL);
                }
                else
                {
                    return NoContent();
                }
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetCertificate);
            }
        }

        /// <summary>
        /// Update lesson completion status of the course
        /// </summary>
        /// <param name="modulesList">List of modules to be updated</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful updation of course modules</response>    
        /// <response code="400">Invalid course module</response>
        /// <response code="403">User doesn't have permission</response>  
        [HttpPut]
        [Route("api/v{version:apiVersion}/Courses/Status")]
        [Authorize]
        [ConditionalAntiForgeryCheck]
        [ProducesResponseType(typeof(CourseModuleResponseList), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateCourseModuleStatusV1Async([FromBody] ModulesList modulesList)
        {
            string contentLanguage = string.Empty;
            if (HttpContext.Request.Headers.ContainsKey(HeaderNames.AcceptLanguage))
            {
                contentLanguage = string.IsNullOrWhiteSpace(HttpContext.Request.Headers[HeaderNames.AcceptLanguage]) ? string.Empty
               : HttpContext.Request.Headers[HeaderNames.AcceptLanguage].ToString();
            }

            foreach (var module in modulesList.CourseModules)
            {
                if (!(await authorizationManager.CanPerformCourseItemLearnerOperationsAsync(module.Id, false, HttpContext.GetCurrentUser().Id)))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.Forbidden,
                        code: ErrorCode.Forbidden.ToString(),
                        message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(module.Id), module.Id));
                }
            }

            try
            {
                CourseModuleResponseList response = await this.courseService.UpdateCourseModuleStatusAsync(modulesList, HttpContext.GetCurrentUser(), contentLanguage);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.StatusUpdate);
            }
        }

        /// <summary>
        /// Get the course lesson(s) URL
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful retrieval of lesson urls</response>  
        /// <response code="403">User doesn't have permission</response>    
        /// <response code="404">Course not found</response>    
        [HttpGet]
        [Route("api/v{version:apiVersion}/Courses/{courseId:int}/Lesson")]
        [Authorize]
        [ProducesResponseType(typeof(List<SecureLessonEntity>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCourseLessonUrlsV1Async([FromRoute] int courseId)
        {
            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            if (!(await authorizationManager.CanPerformCourseLearnerOperationsAsync(courseId, HttpContext.GetCurrentUser().Id)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId));
            }

            try
            {
                List<SecureLessonEntity> lessons = await this.courseService.GetCourseValidLessonUrlsAsync(HttpContext.GetCurrentUser().Id, courseId, string.Concat(HttpContext.Request.Scheme, Uri.SchemeDelimiter, HttpContext.Request.Host.Value));
                return Ok(lessons);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetLessonUrls);
            }
        }

        /// <summary>
        /// Get the content of the course
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <returns>Http Response Message with status OK if no exception occurred</returns>
        /// <response code="200">Successful retrieval of list of content items with sequential learning status</response>
        /// <response code="403">User doesn't have permission</response>    
        /// <response code="404">Course not found</response>   
        [HttpGet]
        [ApiVersion("2.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/Courses/{courseId:int}/Content")]
        [Authorize]
        [ProducesResponseType(typeof(List<CourseContentItem>), StatusCodes.Status200OK)]
        public Task<IActionResult> GetContentV2Async([FromRoute] int courseId)
        {
            string contentLanguage = string.IsNullOrWhiteSpace(HttpContext.Request.Headers[HeaderNames.AcceptLanguage]) ? string.Empty
                : HttpContext.Request.Headers[HeaderNames.AcceptLanguage].ToString();
            Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 2, "getting content of a course", Constants.March23ReleaseAPIExpiryDate));
            return this.DoGetContentAsync(courseId, contentLanguage, true, 2);
        }

        /// <summary>
        /// Gets course content and relevant metadata for the specified course identifier.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>Http Response Message with status OK and appropriate response body if no exception occurred.</returns>
        /// <response code="200">Successful retrieval of course content and relevant metadata.</response>
        /// <response code="403">Invalid or forbidden user.</response>    
        /// <response code="404">Course with the specified identifier not found.</response>   
        [HttpGet]
        [ApiVersion("3.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/Courses/{courseId:int}/Content")]
        [Authorize]
        [ProducesResponseType(typeof(CourseContent), StatusCodes.Status200OK)]
        public Task<IActionResult> GetContentV3Async([FromRoute] int courseId)
        {
            string contentLanguage = string.IsNullOrWhiteSpace(HttpContext.Request.Headers[HeaderNames.AcceptLanguage]) ? string.Empty
                : HttpContext.Request.Headers[HeaderNames.AcceptLanguage].ToString();
            Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 3, "getting content of a course", Constants.March23ReleaseAPIExpiryDate));
            return this.DoGetContentAsync(courseId, contentLanguage, false, 3);
        }

        /// <summary>
        /// Gets course content and relevant metadata for the specified course identifier.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>Http Response Message with status OK and appropriate response body if no exception occurred.</returns>
        /// <response code="200">Successful retrieval of course content and relevant metadata.</response>
        /// <response code="403">Invalid or forbidden user.</response>    
        /// <response code="404">Course with the specified identifier not found.</response>   
        [HttpGet]
        [MapToApiVersion("4.0")]
        [Route("api/v{version:apiVersion}/Courses/{courseId:int}/Content")]
        [Authorize]
        [ProducesResponseType(typeof(CourseContent), StatusCodes.Status200OK)]
        public Task<IActionResult> GetContentV4Async([FromRoute] int courseId)
        {
            string contentLanguage = string.IsNullOrWhiteSpace(HttpContext.Request.Headers[HeaderNames.AcceptLanguage]) ? string.Empty
                : HttpContext.Request.Headers[HeaderNames.AcceptLanguage].ToString();
            return this.DoGetContentAsync(courseId, contentLanguage, false, 4);
        }

        /// <summary>
        /// Get token to access lesson's content
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful generation of token for accessing lesson content</response>
        /// <response code="403">Invalid or forbidden user.</response>
        /// <response code="404">Course with the specified identifier not found.</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Courses/{courseId:int}/Token")]
        [Authorize]
        [ProducesResponseType(typeof(MediaServicesToken), StatusCodes.Status200OK)]
        public async Task<IActionResult> GenerateTokenAsync([FromRoute] int courseId)
        {
            MlxUser user = HttpContext.GetCurrentUser();
            string contentLanguage = string.IsNullOrWhiteSpace(HttpContext.Request.Headers[HeaderNames.AcceptLanguage]) ? string.Empty
                : HttpContext.Request.Headers[HeaderNames.AcceptLanguage].ToString();
            Enum.TryParse(contentLanguage.Replace("-", "_").ToUpper(), true, out ContentLanguage contentLanguageEnum);

            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            if (!(await authorizationManager.CanPerformCourseLearnerOperationsAsync(courseId, HttpContext.GetCurrentUser().Id)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId));
            }

            try
            {
                return Ok(await courseService.CreateTokenAsync(user.Id, courseId, contentLanguageEnum));
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorMediaServiceAuthToken,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Get the meta data for the course
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful retrieval of CourseOutlineMode</response>
        /// <response code="404">Course with the specified identifier not found.</response>
        [HttpGet]
        [AllowAnonymous]
        [Route("api/v{version:apiVersion}/Courses/{courseId:int}/Metadata")]
        [ProducesResponseType(typeof(CourseOutlineModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCourseMetadataAsync([FromRoute] int courseId)
        {
            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            try
            {
                return Ok(this.courseService.GetCourseMetaData(courseId));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetCourseContent);
            }
        }

        /// <summary>
        /// Get the course administrator(s)
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <param name="skip">Number of rows to skip</param>
        /// <param name="pageSize">Required page size</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful retrieval of Administrator(s)</response>
        /// <response code="403">Invalid or forbidden user.</response>
        /// <response code="404">Course with the specified identifier not found.</response>
        [HttpGet]
        [MapToApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/Courses/{courseId:int}/administrators")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(CourseOfferEntity), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCourseAdminsV2Async([FromRoute] int courseId, [FromQuery] int skip = 0, [FromQuery] int pageSize = CourseUsersPageSize)
        {
            MlxUser currentUser = HttpContext.GetCurrentUser();
            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            if (!authorizationManager.CanPerformCourseAdminOperations(courseId, currentUser.Id))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId));
            }

            CourseOfferEntity courseOfferEntity = this.courseService.GetCourseAdmins(courseId, Math.Max(0, skip), pageSize, currentUser.RoleBitmask);
            return Ok(courseOfferEntity);
        }

        /// <summary>
        /// Get the course administrator(s)
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <param name="skip">Number of rows to skip</param>
        /// <param name="pageSize">Required page size</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful retrieval of Administrator(s)</response>
        /// <response code="403">Invalid or forbidden user.</response>
        /// <response code="404">Course with the specified identifier not found.</response> 
        [HttpGet]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/course/administrators")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(CourseOfferEntity), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCourseAdminsAsync([FromQuery][Required] int courseId, [FromQuery] int skip = 0, [FromQuery] int pageSize = CourseUsersPageSize)
        {
            Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "getting course administrators", Constants.June23ReleaseAPIExpiryDate));
            MlxUser currentUser = HttpContext.GetCurrentUser();
            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            if (!authorizationManager.CanPerformCourseAdminOperations(courseId, currentUser.Id))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId));
            }

            CourseOfferEntity courseOfferEntity = this.courseService.GetCourseAdmins(courseId, Math.Max(0, skip), pageSize, currentUser.RoleBitmask);
            return Ok(courseOfferEntity);
        }

        /// <summary>
        /// Delete progress of a user from a course.
        /// </summary>
        /// <param name="courseId">The course identifier</param>
        /// <param name="userContact">User's contact whose progress is to be deleted</param>
        /// <returns>Response Message with HTTP status code.</returns>
        /// <response code="204">Course user progress deletion successfully triggered asynchronously.</response>
        /// <response code="404">The course does not exist.</response>
        [HttpDelete]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/admin/deleteCourseUserProgress")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        [Consumes(Commons.Constants.ApplicationJson)]
        public async Task<IActionResult> DeleteCourseUserProgressAsync([FromQuery] int courseId, [FromQuery][Required] string userContact)
        {
            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            try
            {
                ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });
                await this.courseService.DeleteCourseUserProgressAsync(this.HttpContext.GetCurrentUser().Id, courseId, userContact);

                Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "deleting a course's progress of an user", Constants.June23ReleaseAPIExpiryDate));
                return this.StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.DeleteCourseUserProgress);
            }
        }

        /// <summary>
        /// Delete progress of a user from a course.
        /// This is the new version of the API "api/v{version:apiVersion}/admin/deleteCourseUserProgress"
        /// </summary>
        /// <param name="courseId">The course identifier</param>
        /// <param name="userContact">User's contact whose progress is to be deleted</param>
        /// <returns>Response Message with HTTP status code.</returns>
        /// <response code="204">Course user progress deletion successfully triggered asynchronously.</response>
        /// <response code="404">The course does not exist.</response>
        [HttpDelete]
        [MapToApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/courses/{courseId:int}/userProgress")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        [Consumes(Commons.Constants.ApplicationJson)]
        public async Task<IActionResult> DeleteCourseUserProgressV2Async([FromRoute] int courseId, [FromQuery][Required] string userContact)
        {
            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            try
            {
                ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });
                await this.courseService.DeleteCourseUserProgressAsync(this.HttpContext.GetCurrentUser().Id, courseId, userContact);
                return this.StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.DeleteCourseUserProgress);
            }
        }

        /// <summary>
        /// Marks a course as complete for the provided list of users
        /// </summary>
        /// <returns>IActionResult indicating success or error status and relevant data</returns>
        /// <response code="200">Successfully marked completion status for all users</response>
        /// <response code="206">Successfully marked completion status for some users</response>
        /// <response code="400">Specified course or part of user data doesn't exist and/or is invalid</response>
        /// <response code="404">The course does not exist.</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/courses/{courseId:int}/users/completeprogress")]
        [Consumes(Constants.ApplicationJson)]
        [Authorize(Roles = Roles.SuperAdministrator)]
        public async Task<IActionResult> CompleteUsersProgressAsync([FromRoute] int courseId, [FromBody] UserContactsDataHolder userContacts)
        {
            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            try
            {
                List<string> errorMessages = (await this.courseService.CompleteUsersProgressAsync(
                    courseId, HttpContext.GetCurrentUser().Id, userContacts, string.Concat(HttpContext.Request.Scheme, Uri.SchemeDelimiter, HttpContext.Request.Host.Value))).ToList();

                if (errorMessages.Count > 0)
                {
                    int statusCode = errorMessages.Count == userContacts.UserContacts.Count ? StatusCodes.Status500InternalServerError : StatusCodes.Status206PartialContent;
                    return StatusCode(statusCode, errorMessages);
                }

                return Ok();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.ImportProgress);
            }
        }

        /// <summary>
        /// Marks course complete for user, if course is external course, for now it is just for MS learn courses.
        /// </summary>
        /// <returns>IActionResult indicating success or error status and relevant data.</returns>
        /// <response code="200">Successfully marked completion status for given user.</response>
        /// <response code="400">Specified course or part of user data doesn't exist and/or is invalid.</response>
        /// <response code="403">The user doesn't have permission.</response>
        /// <response code="404">The course does not exist.</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/courses/{courseId:int}/completeprogress")]
        [Consumes(Constants.ApplicationJson)]
        [Authorize]
        public async Task<IActionResult> CompleteUsersProgressAsync([FromRoute] int courseId)
        {
            string contentLanguage = CommonHelper.GetLangaugeCodeFromRequestHeader(this.HttpContext.Request.Headers[HeaderNames.AcceptLanguage]);
            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            if (!(await authorizationManager.CanPerformCourseLearnerOperationsAsync(courseId, HttpContext.GetCurrentUser().Id)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId));
            }

            try
            {
                await this.courseService.CompleteCourseForUserAsync(courseId, HttpContext.GetCurrentUser(), contentLanguage, string.Concat(HttpContext.Request.Scheme, Uri.SchemeDelimiter, HttpContext.Request.Host.Value));
                return Ok();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.CompleteUserProgress);
            }
        }

        /// <summary>
        /// Get groups for a course
        /// </summary>
        /// <param name="courseId">The course identifier</param>
        /// <returns>List of groups for a course</returns>
        /// <response code="200">Groups for course received successfully.</response>
        /// <response code="403">If the user doesn't have access to view groups for course.</response>
        /// <response code="404">If the course Id is not proper.</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/courses/{courseId:int}/groups")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.GroupAdministrator + "," + Roles.LearningPathAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(List<GroupInfo>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCourseGroupsAsync([FromRoute] int courseId)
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
                return Ok(await this.courseService.GetCourseGroupsAsync(courseId));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetCourseGroups);
            }
        }

        /// <summary>
        /// Import progress of lessons
        /// </summary>
        /// <param name="courseId">The course identifier</param>
        /// <param name="lessonProgress">Progress of lessons in the course</param>
        /// <returns>List of progress import status</returns>
        /// <response code="200">List of lesson with progress import status</response>
        /// <response code="403">If the user doesn't have access to import progress</response>
        /// <response code="404">If the course id is not proper, user id is not proper and lesson ids not proper</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/courses/{courseId:int}/lessons/importprogress")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(CourseModuleResponseList), StatusCodes.Status200OK)]
        public async Task<IActionResult> ImportCourseLessonsProgressAsync([FromRoute] int courseId, [FromBody] ImportLessonProgressHolder lessonProgress)
        {
            string contentLanguage = CommonHelper.GetLangaugeCodeFromRequestHeader(this.HttpContext.Request.Headers[HeaderNames.AcceptLanguage]);

            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            if (!(await resourceValidator.AreValidLessonsAsync(courseId, lessonProgress.LessonProgress.Select(lesson => lesson.Id).ToList())))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorAbsentLessons, courseId));
            }

            try
            {
                CourseModuleResponseList response = await this.courseService.ImportLessonProgressAsync(courseId, lessonProgress, contentLanguage);
                return Ok(response);
            }
            catch (Exception ex)
            {
                throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.ErrorLessonProgressImport,
                        innerException: ex);
            }
        }

        /// <summary>
        /// Handles the POST request for studyBuddyLearnerBot endpoint
        /// </summary>
        /// <param name="request">Request body model</param>
        /// <returns>HTTP response</returns>
        /// <response code="200">Success response</response>
        /// <response code="400">Bad request</response>
        /// <response code="500">Internal server error</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/courses/{courseId:int}/studyBuddyLearnerBot")]
        [Consumes(Constants.ApplicationJson)]
        public async Task<IActionResult> StudyBuddyLearnerBotAsync([FromRoute][Required] int courseId, [Required][FromBody] StudyBuddyLearnerBotRequest request)
        {
            try
            {
                var answer = await this.courseService.GetConversationalBotAnswersAsync(request, courseId, HttpContext.GetCurrentUser().Id);

                return Ok(answer);
            }
            catch (Exception ex)
            {
                throw new HttpException(
                        httpStatus: HttpStatusCode.InternalServerError,
                        code: ErrorCode.InternalServerError.ToString(),
                        message: ErrorResource.StudyBuddyLearnerBotError,
                        innerException: ex);
            }
        }

        /// <summary>
        /// Updates the video duration progress for a specific course item at a given progress time.
        /// TODO: Remove course ID from the path.
        /// </summary>
        /// <param name="courseId">The identifier of the course.</param>
        /// <param name="lessonId">The identifier of the course item. TODO: Make this course item ID.</param>
        /// <param name="courseModuleProgress">Last viewed progress checkpoint.</param>
        /// <returns>An IActionResult representing the result of the update operation.</returns>
        /// <response code="200">IActionResult representing result of updation</response>
        /// <response code="400">Bad request when either coursemoduleprogress in absent or IntermediateCourseModuleProgress is invalid </response>
        [HttpPut]
        [Route("api/v{version:apiVersion}/courses/{courseId:int}/lessons/{lessonId:int}/progress")]
        [Authorize]
        public async Task<IActionResult> UpdateLessonProgressDurationForUserAsync([FromRoute][Required] int courseId, [FromRoute][Required] int lessonId, [FromBody][Required] CourseModuleProgress courseModuleProgress)
        {
           await this.courseService.UpdateCourseModuleProgressAsync(lessonId, courseModuleProgress, HttpContext.GetCurrentUser());
           return Ok();
        }

        #endregion

        #region Private methods

        /// <summary>
        /// Checks if Registration Status is valid
        /// </summary>
        /// <param name="registrationStatus">Registration Status</param>
        /// <returns>True, if valid registration status, false otherwise</returns>
        private bool ValidateInputRegistrationStatus(string registrationStatus)
        {
            if (string.IsNullOrWhiteSpace(registrationStatus))
            {
                return false;
            }
            else
            {
                CourseRegistrationStatus role;
                try
                {
                    role = (CourseRegistrationStatus)Enum.Parse(typeof(CourseRegistrationStatus), registrationStatus);
                }
                catch (Exception)
                {
                    return false;
                }

                return true;
            }
        }

        /// <summary>
        /// Get the content of the course
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <param name="contentLanguage">Content language</param>
        /// <param name="removeCourseName">True, if the course name should be removed, false otherwise</param>
        /// <param name="apiVersion">API Version</param>
        /// <returns>Http Response Message</returns>
        private async Task<IActionResult> DoGetContentAsync(int courseId, string contentLanguage, bool removeCourseName = false, int apiVersion = 4)
        {
            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            if (!(await authorizationManager.CanPerformCourseLearnerOperationsAsync(courseId, HttpContext.GetCurrentUser().Id)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId));
            }

            try
            {
                CourseContent courseInfo = await this.courseService.GetCourseContentAsync(HttpContext.GetCurrentUser(), courseId, contentLanguage, string.Concat(HttpContext.Request.Scheme, Uri.SchemeDelimiter, HttpContext.Request.Host.Value), removeCourseName, apiVersion);
                return Ok(courseInfo);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetCourseContent);
            }
        }

        #endregion
    }
}
