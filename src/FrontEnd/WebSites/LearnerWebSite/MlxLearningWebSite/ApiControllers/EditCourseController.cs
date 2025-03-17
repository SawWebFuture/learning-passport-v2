// ***********************************************************************
// <copyright file="EditCourseController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.API
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.IO;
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
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.FrontEnd.Models.Courses.V1;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.Models.Users;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;

    using Newtonsoft.Json;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class Edit Course Controller
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    public class EditCourseController : BaseController
    {
        /// <summary>
        /// Csv document attachment name
        /// </summary>
        private const string CsvDoc = "CsvDoc";

        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly IEditCourseServiceInternal editCourseService;

        /// <summary>
        /// User view model to user dto mapper.
        /// </summary>
        private readonly AssignCourseToUserMapper userMapper;

        /// <summary>
        /// AuthorizationManager instance used for authorization.
        /// </summary>
        private readonly AuthorizationManager authorizationManager;

        /// <summary>
        /// ResourceValidator instance used for validating resources.
        /// </summary>
        private readonly ResourceValidator resourceValidator;

        /// <summary>
        /// ConfigHelper instance.
        /// </summary>
        private readonly ConfigHelper configHelper;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="EditCourseController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="editCourseServiceInstance">Instance of IEditCourseServiceInternal</param>
        /// <param name="userMapper">User view model to user dto mapper.</param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        /// <param name="resourceValidator">ResourceValidationHelper instance used for validating resources.</param>
        /// <param name="configHelper">ConfigHelper instance.</param>
        public EditCourseController(
            ILogger<EditCourseController> logger, 
            IEditCourseServiceInternal editCourseServiceInstance,
            AssignCourseToUserMapper userMapper,
            AuthorizationManager authorizationManager,
            ResourceValidator resourceValidator,
            ConfigHelper configHelper)
            : base(logger)
        {
            this.editCourseService = editCourseServiceInstance;
            this.userMapper = userMapper;
            this.authorizationManager = authorizationManager;
            this.resourceValidator = resourceValidator;
            this.configHelper = configHelper;
        }
        #endregion

        #region Public APIs

        /// <summary>
        /// Get the upload and encoding status of all video lessons for a course
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <returns>Response Message with HTTP status code and list of video lesson and their encoding progress</returns>
        /// <response code="200">list of video lesson and their encoding progress status received successfully</response>
        /// <response code="403">This user doesn't have access to the specified course</response>
        /// <response code="404">No course found with this course identifier</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/EditCourse/{courseId:int}/uploadsprogress")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(List<LessonStatus>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLessonsStatusAsync([FromRoute] int courseId)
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
                return Ok(this.editCourseService.GetLessonsStatus(courseId, HttpContext.GetCurrentUser().Id));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddUpdateLesson);
            }
        }

        /// <summary>
        /// Add or update lesson to a course
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <param name="lessonContent">Content data for the lesson</param>
        /// <returns>Response Message with HTTP status code and lesson identifier</returns>
        /// <response code="204">Lesson got updated successfully</response>
        /// <response code="403">This user doesn't have access to the specified course</response>
        /// <response code="404">No course found with this course identifier</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/EditCourse/{courseId:int}/Lesson")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        public async Task<IActionResult> AddUpdateLessonAsync([FromRoute] int courseId, [FromBody] Lesson lessonContent)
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
                int lessonId = await this.editCourseService.AddUpdateLessonAsync(courseId, lessonContent, HttpContext.GetCurrentUser().Id);
                return Ok(lessonId);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddUpdateLesson);
            }
        }

        /// <summary>
        /// Bulk upload course items inside an already existing course
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <returns>Response Message with HTTP status code</returns>
        /// <response code="202">Successful upload</response>
        /// <response code="400">The request is not a multipart request
        /// or the zip doesn't contain a valid JSON file</response>
        /// <response code="403">This user doesn't have access to the specified course</response>
        /// <response code="404">No course found with this course identifier</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/EditCourse/{courseId:int}/CourseItems")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> AddCourseItemsAsync([FromRoute] int courseId)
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

            if (string.IsNullOrWhiteSpace(HttpContext.Request.Form["fileNames"].ToString()))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorInvalidFile);
            }

            try
            {
                List<string> fileNames = HttpContext.Request.Form["fileNames"].ToString().Split(',').ToList();
                await this.editCourseService.AddCourseItemsAsync(courseId, HttpContext.GetCurrentUser().Id, fileNames);
                return Accepted();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.BulkUploadContent);
            }
        }

        /// <summary>
        /// Add or update quiz to a course
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <param name="quizContent">Quiz content</param>
        /// <returns>Response Message with HTTP status code and quiz identifier</returns>
        /// <response code="200">Quiz addition/updation is successful</response>
        /// <response code="403">This user doesn't have access to the specified course</response>
        /// <response code="404">No course found with this course identifier</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/EditCourse/{courseId:int}/KC")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> AddUpdateKCAsync([FromRoute] int courseId, [FromBody] KC quizContent)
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
                int quizId = this.editCourseService.AddUpdateKC(courseId, quizContent, HttpContext.GetCurrentUser().Id);
                return Ok(quizId);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddUpdateKC);
            }
        }

        /// <summary>
        /// Remove lessons or quizes from a course
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <param name="courseItemContent">Course item content to be removed</param>
        /// <returns>Response Message with HTTP status code</returns>
        /// <response code="204">Course item got deleted successfully</response>
        /// <response code="403">This user doesn't have access to the specified course</response>
        /// <response code="404">No course found with this course identifier</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/EditCourse/{courseId:int}/CourseItem")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> RemoveCourseItemAsync([FromRoute] int courseId, [FromBody] RemoveCourseItem courseItemContent)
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
                await this.editCourseService.RemoveCourseItemAsync(courseId, courseItemContent, HttpContext.GetCurrentUser().Id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.RemoveCourseItem);
            }
        }

        /// <summary>
        /// Add or update text tracks to a video lesson
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <param name="lessonId">Lesson identifier</param>
        /// <param name="language">The language</param>
        /// <returns>Response Message with HTTP status code</returns>
        /// <response code="201">Text track added successfully</response>
        /// <response code="400">The request is not a supported lesson type</response>
        /// <response code="403">The user does not have access to the course</response>
        /// <response code="404">The course/lesson doesn't exist</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/editCourse/{courseId:int}/lesson/{lessonId:int}/textTracks")]
        [Consumes(Constants.MultipartFormData)]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> AddUpdateTextTracksToLessonAsync([FromRoute] int courseId, [FromRoute] int lessonId, [FromQuery][Required] string language)
        {
            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            if (!(await resourceValidator.DoesExistLessonAsync(lessonId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(lessonId), lessonId));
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
                IFormFile textTrackFile = GetFile("TextTrack");
                if (textTrackFile == null)
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(textTrackFile)));
                }

                await this.editCourseService.AddUpdateTextTracksToLessonAsync(
                    courseId, lessonId, language, textTrackFile, HttpContext.GetCurrentUser().Id);
                return StatusCode(StatusCodes.Status201Created);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddTextTracksToLesson);
            }
        }

        /// <summary>
        /// Remove the text tracks from a video lesson
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <param name="lessonId">Lesson identifier</param>
        /// <param name="language">The language</param>
        /// <returns>Response Message with HTTP status code</returns>
        /// <response code="204">The text track got deleted successfully</response>
        /// <response code="403">The user does not have access to the course</response>
        /// <response code="404">The course/lesson doesn't exist</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/editCourse/{courseId:int}/lesson/{lessonId:int}/textTracks")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> RemoveTextTracksFromLessonAsync([FromRoute] int courseId, [FromRoute] int lessonId, [FromQuery][Required] string language)
        {
            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            if (!(await resourceValidator.DoesExistLessonAsync(lessonId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(lessonId), lessonId));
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
                await this.editCourseService.RemoveTextTracksFromLessonAsync(courseId, lessonId, language, HttpContext.GetCurrentUser().Id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.RemoveTextTracksFromLesson);
            }
        }

        /// <summary>
        /// Add questions to a quiz
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <param name="knowledgeCheckId">Knowledge check identifier</param>
        /// <param name="addKCQuestions">Question content to be added</param>
        /// <returns>Response Message with HTTP status code</returns>
        /// <response code="204">Question got added successfully</response>
        /// <response code="403">The user does not have access to the course</response>
        /// <response code="404">The course/quiz doesn't exist</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/EditCourse/{courseId:int}/KC/{knowledgeCheckId:int}/Questions")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> AddQuestionsToKCAsync([FromRoute] int courseId, [FromRoute] int knowledgeCheckId, [FromBody] AddKCQuestions addKCQuestions)
        {
            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            if (!(await resourceValidator.DoesExistQuizAsync(knowledgeCheckId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(knowledgeCheckId), knowledgeCheckId));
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
                this.editCourseService.AddQuestionsToKC(courseId, knowledgeCheckId, addKCQuestions, HttpContext.GetCurrentUser().Id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddUpdateKC);
            }
        }

        /// <summary>
        /// Add or update question to a quiz
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <param name="questionId">Question identifier</param>
        /// <param name="questionContent">Question content for add or update</param>
        /// <returns>Response Message with HTTP status code and question identifier</returns>
        /// <response code="204">Question got added/updated successfully</response>
        /// <response code="400">The question validation fails</response>
        /// <response code="403">The user does not have access to the course</response>
        /// <response code="404">The course doesn't exist</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/EditCourse/{courseId:int}/Question/{questionId:int}")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> AddUpdateQuestionAsync([FromRoute] int courseId, [FromRoute] int questionId, [FromBody] AddUpdateQuestion questionContent)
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
                int qId = this.editCourseService.AddUpdateQuestion(courseId, questionId, questionContent, HttpContext.GetCurrentUser().Id);
                return Ok(qId);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddUpdateKC);
            }
        }

        /// <summary>
        /// Import questions from csv
        /// </summary>
        /// <param name="source">Source type</param>
        /// <returns>Response Message with HTTP status code and imported questions</returns>
        /// <response code="200">Questions imported successfully</response>
        /// <response code="400">CSV file is not provided
        /// or provided CSV file is not valid</response>
        /// <response code="415">Not a Multi-part request</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/EditCourse/Questions")]
        [ProducesResponseType(typeof(StringResult), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public IActionResult ImportQuestionsFromCsv([FromQuery] string source)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Request.ContentType) || !Request.ContentType.Contains(Constants.MultipartFormData))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.UnsupportedMediaType,
                        code: ErrorCode.UnsupportedFileType.ToString(),
                        message: ErrorResource.ErrorInvalidFile);
                }

                var questions = this.editCourseService.ImportQuestions(HttpContext.Request, source, HttpContext.GetCurrentUser().Id, GetFile("CsvDoc"));
                return Ok(questions);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddUpdateKC);
            }
        }

        /// <summary>
        /// Publish a course
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <returns>Response Message with HTTP status code and specific error messages n case of failure</returns>
        /// <response code="200">Course published successfully</response>
        /// <response code="400">Video encoding fails</response>
        /// <response code="403">The user does not have access to the course</response>
        /// <response code="404">The course doesn't exist</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/EditCourse/{courseId:int}/Publish")]
        [ProducesResponseType(typeof(StringResult), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> PublishCourseAsync([FromRoute] int courseId)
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
                return Ok(await this.editCourseService.PublishCourseAsync(courseId, HttpContext.GetCurrentUser().Id, string.Concat(HttpContext.Request.Scheme, Uri.SchemeDelimiter, HttpContext.Request.Host.Value)));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.PublishCourse);
            }
        }

        /// <summary>
        /// Get course item information along with their publish status
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <returns>Response Message with HTTP status code and course item information</returns>
        /// <response code="200">Course item information retrieved successfully</response>
        /// <response code="403">The user does not have access to the course</response>
        /// <response code="404">The course doesn't exist</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/EditCourse/{courseId:int}/content")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCourseContentAsync([FromRoute] int courseId)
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
                return Ok(await this.editCourseService.GetCourseContentAsync(courseId, HttpContext.GetCurrentUser().Id, string.Concat(HttpContext.Request.Scheme, Uri.SchemeDelimiter, HttpContext.Request.Host.Value)));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetUnpublishedCourseContent);
            }
        }

        /// <summary>
        /// Update course items order
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <param name="itemsOrder">Items to be updated</param>
        /// <returns>Response Message with HTTP status code</returns>
        /// <response code="204">Course item order updated successfully</response>
        /// <response code="403">The user does not have access to the course</response>
        /// <response code="404">The course doesn't exist</response>
        [HttpPut]
        [Route("api/v{version:apiVersion}/EditCourse/{courseId:int}/ItemsOrder")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> UpdateItemsOrderAsync([FromRoute] int courseId, [FromBody] UpdateItemsOrder itemsOrder)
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
                this.editCourseService.UpdateItemsOrder(courseId, itemsOrder, HttpContext.GetCurrentUser().Id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.ChangeCourseItemsOrder);
            }
        }

        /// <summary>
        /// Upload course metadata
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <param name="courseMetadata">Course meta data</param>
        /// <returns>Response Message with HTTP status code and error message in case of failure</returns>
        /// <response code="200">Course metadata updated successfully</response>
        /// <response code="400">Language/course data validation fails</response>
        /// <response code="403">The user does not have access to the course</response>
        /// <response code="404">The course doesn't exist</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/EditCourse/{courseId:int}/CourseMetadata")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> UploadCourseMetadataAsync([FromRoute] int courseId, [FromBody] CourseMetadata courseMetadata)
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

            Enum.TryParse(courseMetadata.ContentLanguage.Replace("-", "_").ToUpper(), out ContentLanguage contentLanguage);
            if (contentLanguage == 0)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(contentLanguage)));
            }

            try
            {
                ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });
                return Ok(await this.editCourseService.UploadCourseMetadataAsync(courseId, courseMetadata, HttpContext.GetCurrentUser().Id));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.UploadCourse);
            }
        }

        /// <summary>
        /// Get all child courses.
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <returns>Response Message with HTTP status code and error message in case of failure</returns>
        /// <response code="200">Course child list fetched successfully.</response>
        /// <response code="403">The user does not have access to the course</response>
        /// <response code="404">The course doesn't exist</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/EditCourse/{courseId:int}/ChildCourses")]
        [ProducesResponseType(typeof(List<CourseCategoryInfo>), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> GetChildCoursesAsync([FromRoute] int courseId)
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
                return Ok(this.editCourseService.GetChildCourses(courseId));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.UploadCourse);
            }
        }

        /// <summary>
        /// Delete a course
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <returns>Response Message with HTTP status code</returns>
        /// <response code="204">Course deleted successfully</response>
        /// <response code="403">The user does not have access to the course</response>
        /// <response code="404">The course doesn't exist</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/EditCourse/{courseId:int}")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> DeleteCourseAsync([FromRoute] int courseId)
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
                await this.editCourseService.DeleteCourseAsync(courseId, HttpContext.GetCurrentUser().Id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.DeleteCourse);
            }
        }

        /// <summary>
        /// Remove users from course
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <param name="userIds">User identifiers to be removed</param>
        /// <returns>Response Message with HTTP status code</returns>
        /// <response code="204">Users have been removed from the course successfully</response>
        /// <response code="400">Course user validation fails</response>
        /// <response code="403">The user does not have access to the course</response>
        /// <response code="404">The course doesn't exist</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/EditCourse/{courseId:int}/Users")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> RemoveUsersFromCourseAsync([FromRoute] int courseId, [FromBody] UserIdDataHolder userIds)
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
                this.editCourseService.RemoveUsersFromCourse(courseId, userIds, HttpContext.GetCurrentUser().Id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.RemoveUsersFromCourse);
            }
        }

        /// <summary>
        /// Add course administrators
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <param name="adminContacts">Administrator contacts to be added</param>
        /// <returns>Response Message with HTTP status code</returns>
        /// <response code="204">Course administrator has been added successfully</response>
        /// <response code="403">The user does not have access to the course</response>
        /// <response code="404">The course/user doesn't exist</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/EditCourse/{courseId:int}/Administrators")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> AddCourseAdminsAsync([FromRoute] int courseId, [FromBody] ContactsDataHolder adminContacts)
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

            foreach (string adminContact in adminContacts.Contacts)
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
                this.editCourseService.AddCourseAdmins(courseId, adminContacts, HttpContext.GetCurrentUser().Id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddCourseAdmins);
            }
        }

        /// <summary>
        /// Remove specified users from list of administrators of a course
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <param name="adminContacts">Administrator contacts to be removed</param>
        /// <returns>Response Message with HTTP status code</returns>
        /// <response code="204">Course administrator has been removed successfully</response>
        /// <response code="403">The user does not have access to the course</response>
        /// <response code="404">The course doesn't exist</response>
        [HttpDelete]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/EditCourse/{courseId:int}/Administrators")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> RemoveCourseAdminsAsync([FromRoute] int courseId, [FromBody] ContactsDataHolder adminContacts)
        {
            Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "removing course administrators", Constants.March23ReleaseAPIExpiryDate));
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
                this.editCourseService.RemoveCourseAdmins(courseId, adminContacts, HttpContext.GetCurrentUser().Id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.RemoveCourseAdmins);
            }
        }

        /// <summary>
        /// Remove specified user from list of administrators of a course
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <param name="adminUserId">User Id of the administrator to be removed</param>
        /// <returns>Response Message with HTTP status code</returns>
        /// <response code="204">Course administrator has been removed successfully</response>
        /// <response code="403">The user does not have access to the course</response>
        /// <response code="404">The course doesn't exist</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/editCourse/{courseId:int}/administrator/{adminUserId:int}")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> RemoveCourseAdminAsync([FromRoute] int courseId, [FromRoute] int adminUserId)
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

            this.editCourseService.RemoveCourseAdmin(courseId, adminUserId, HttpContext.GetCurrentUser().Id);
            return NoContent();
        }
        #endregion

        #region API: Assign course to users.

        /// <summary>
        /// Assign course to users.
        /// Accepts
        ///   Multi part form data
        ///     - Json array of user contacts.
        ///       Sample format: ["user_contact", "user_contact", "user_contact"]
        ///     - Csv file of users. CSV file should be attached to request with filename as "CsvDoc".
        ///       Sample format can be downloaded from 'Bulk upload Users' pop up.
        ///   Json
        ///     - List of user view models.
        ///     Sample format:
        ///     {
        ///       "users": [
        ///         {
        ///           "countryCode": "91",
        ///           "contact": "4321000007"
        ///         }
        ///       ]
        ///     }
        /// Changes
        ///   1. Create/Update user flows are now blocked.User can not be created/updated by this api call.
        ///   2. This api will only assign course to users in case
        ///     a. User already exists.
        ///     b. Course org id and same as user org id.
        ///   3. Only exception to 2.b is 'IsGlobalContentEnabled'. In case the deployment type is 'IsMultiOrgDeployment' and
        ///      'IsGlobalContentEnabled' content is enabled.Courses belonging to 'common' organization can be assigned to a
        ///      user in any organization.
        ///   4. This api now accepts 2 additional query parameter
        ///      a. 'isAsync': Default value is isAsync is set to true. Which indicates actual course assignment will be done asynchronously.
        ///         Explicitly pass isAsync=false to call course assignment synchronously.
        ///      b. 'errorLimit': Pass this parameter to stop further processing, if number of exception encountered by the system is equal to ‘errorLimit’.
        ///         'errorLimit' default to 10.
        ///   5. Error response has been updated to new format.
        ///   6. Only super admins, organization admins of the organization the course belong to, 
        ///      category admin the course belong to and course admin of current course can call this api.
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <param name="isAsync">Flag to indicate whether the operation should be done asynchronously or not. Defaults to true.</param>
        /// <param name="errorLimit">After encountering 'errorLimit' number of errors. Stop processing.</param>
        /// <returns>Http Response message</returns>
        /// <returns>Response Message with HTTP status code</returns>
        /// <response code="204">User has been added to course successfully</response>
        /// <response code="403">The user does not have access to the course</response>
        /// <response code="404">The course doesn't exist</response>
        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost]
        [Route("api/v{version:apiVersion}/EditCourse/{courseId:int}/Users")]
        [Consumes(Constants.MultipartFormData, new string[] { Constants.ApplicationJson })]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(DataContractFault), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddUsersToCourseAsync(
            [FromRoute] int courseId,
            [FromQuery] bool isAsync = true,
            [FromQuery] int errorLimit = 10)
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

            // TODO: Content type should be required header and must be enforced by the framework. 
            if (string.IsNullOrWhiteSpace(Request.ContentType))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorContentHeaderRequired);
            }

            List<UserDto> userDtos = new List<UserDto>();
            switch (Request.ContentType)
            {
                case string cType when cType.Contains(Constants.MultipartFormData):
                    //// MultipartFormData can be passed as
                    ////    List of contacts.
                    ////    Csv file.

                    // Reading list of contacts and convert to user dtos.
                    userDtos.AddRange(ContactsToListOfUserDtos(errorLimit));

                    // Read csv file and convert to user dtos.
                    userDtos.AddRange(await CsvToListOfUserDtoAsync(errorLimit));

                    break;
                case Constants.ApplicationJson:

                    // Read json view model and convert to user dtos.
                    userDtos.AddRange(await VmToListOfUserDtosAsync(errorLimit));

                    break;
                default:
                    throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorUnsupportedMediaType);
            }

            await this.editCourseService.AssignCourseToUsersAsync(
                courseId,
                userDtos,
                HttpContext.GetCurrentUser().Id,
                isAsync,
                errorLimit);

            return NoContent();
        }

        #endregion

        #region Content Summarization APIs

        /// <summary>
        /// Summarize the contents of provided course
        /// </summary>
        /// <param name="courseId">Id of the course for which summary should be generated.</param>
        /// <param name="forceGenerate">Flag to consider the generation should be forced or not</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful summarization of contents of provided course</response>
        /// <response code="403">User doesn't have access to the course</response>
        /// <response code="404">Provided course not found</response>
        /// <response code="503">Summarization of contents feature is not enabled</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/courses/{courseId:int}/summary")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(SummarizeContentResponse), StatusCodes.Status200OK)]
        [Consumes(Constants.ApplicationJson)]
        public async Task<IActionResult> SummarizeCourseAsync([FromRoute] int courseId, [FromQuery] bool forceGenerate = false)
        {
            if (!configHelper.GetContentSummarizationEnabledFlag())
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.ServiceUnavailable,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorSummaryGenerationDisabled);
            }

            var currentUser = this.HttpContext.GetCurrentUser();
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

            try
            {
                ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });
                return Ok(await this.editCourseService.SummarizeContentAsync(HttpContext.GetCurrentUser().Id, courseId, forceGenerate));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.SummarizeContent);
            }
        }

        /// <summary>
        /// Get summary of contents for given course
        /// </summary>
        /// <param name="courseId">Id of the course for which summaries are requested for</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Summaries of the lessons that are part of the course provided</response>
        /// <response code="403">User doesn't have access to the course</response>
        /// <response code="404">Provided course not found</response>
        /// <response code="503">Summarization of contents feature is not enabled</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/courses/{courseId}/summary")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(List<SummaryResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCourseSummaryAsync([FromRoute] int courseId)
        {
            if (!configHelper.GetContentSummarizationEnabledFlag())
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.ServiceUnavailable,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorSummaryGenerationDisabled);
            }

            var currentUser = this.HttpContext.GetCurrentUser();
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

            try
            {
                return Ok(await this.editCourseService.GetSummariesAsync(courseId));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetSummary);
            }
        }

        /// <summary>
        /// Generates PDF on the provided course summaries
        /// </summary>
        /// <param name="request">Request with user modified summaries</param>
        /// <param name="courseId">Id of the course for which summaries are requested for</param>
        /// <returns>Memory stream of the PDF file generated</returns>
        /// <response code="200">Memory stream of the PDF file generated</response>
        /// <response code="403">User doesn't have access to the course</response>
        /// <response code="404">Provided course not found</response>
        /// <response code="503">Summarization of contents feature is not enabled</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/courses/{courseId}/summary/pdf")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(MemoryStream), StatusCodes.Status200OK)]
        [Consumes(Constants.ApplicationJson)]
        public async Task<IActionResult> GetPdfFromSummaryAsync([FromBody] SummaryRequest request, [FromRoute] int courseId)
        {
            if (!configHelper.GetContentSummarizationEnabledFlag())
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.ServiceUnavailable,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorSummaryGenerationDisabled);
            }

            var currentUser = this.HttpContext.GetCurrentUser();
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

            try
            {
                return Ok(await this.editCourseService.GetPdfFromSummaryAsync(HttpContext.GetCurrentUser().Id, courseId, request));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.SummarizeContent);
            }
        }
        #endregion

        #region Assign course to users. Private
        private List<UserDto> ContactsToListOfUserDtos(int errorLimit)
        {
            // TODO deprecate and promote using create user through json.
            var contacts = this.HttpContext.Request.Form["Contacts"].ToString();
            try
            {
                return userMapper.ToUserDtos(contacts, errorLimit);
            }
            catch (Exception exp)
            {
                throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.ErrorUserDataRead,
                        innerException: exp);
            }
        }

        private async Task<List<UserDto>> CsvToListOfUserDtoAsync(int errorLimit)
        {
            // Read file in memory.
            // Pass the memory stream to application layer.
            // In application layer validate and convert csv file to user dtos.
            IFormFile usersCsvFile = this.GetFile(CsvDoc);

            // If file exists than if should not be empty.
            // Note sure if we are going to encounter this case.
            // Keeping original check.
            if (usersCsvFile != null && usersCsvFile.Length <= 0)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorCSVNoContent,
                    target: CsvDoc);
            }
            else if (usersCsvFile != null)
            {
                try
                {
                    return await userMapper.ToUserDtosAsync(usersCsvFile, errorLimit);
                }
                catch (Exception exp)
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.ErrorUserDataRead,
                        innerException: exp);
                }
            }

            return new List<UserDto>();
        }

        private async Task<List<UserDto>> VmToListOfUserDtosAsync(int errorLimit)
        {
            string usersJson = string.Empty;
            using (StreamReader reader = new StreamReader(this.HttpContext.Request.Body))
            {
                usersJson = await reader.ReadToEndAsync();
            }

            if (string.IsNullOrWhiteSpace(usersJson))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorEmptyRequestBody,
                    target: "RequestBody");
            }

            try
            {
                return userMapper.ToUserDtos(JsonConvert.DeserializeObject<AssignCourseToUserVm>(usersJson), errorLimit);
            }
            catch (Exception exp)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorUserDataRead,
                    innerException: exp);
            }
        }
        #endregion
    }
}
