// ***********************************************************************
// <copyright file="QuizController.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.FrontEnd.CustomFilter;
    using Microsoft.Learning.Mlx.FrontEnd.Helpers;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Net.Http.Headers;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Quiz controller
    /// </summary>
    [ApiController]
    [Authorize]
    [ApiVersion("1.0")]
    public class QuizController : BaseController
    {
        /// <summary>
        /// Quiz service injected in the constructor
        /// </summary>
        private readonly IQuizServiceInternal quizService;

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
        /// Initializes a new instance of the <see cref="QuizController"/> class
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="quizService">Quiz service object injected by DI</param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        /// <param name="resourceValidator">ResourceValidationHelper instance used for validating resources.</param>
        public QuizController(
            ILogger<QuizController> logger, 
            IQuizServiceInternal quizService,
            AuthorizationManager authorizationManager,
            ResourceValidator resourceValidator)
            : base(logger)
        {
            this.quizService = quizService;
            this.authorizationManager = authorizationManager;
            this.resourceValidator = resourceValidator;
        }
        #endregion

        #region Public APIs

        /// <summary>
        /// Submit answers to quiz identified by the quiz id
        /// </summary>
        /// <param name="quizId">Quiz identifier</param>
        /// <param name="answer">User's answer to the question</param>
        /// <returns>IActionResult indicating the quiz submission status</returns>
        /// <response code="200">Successful submission of quiz answer</response>
        /// <response code="400">Provided quiz answer data isn't valid</response>
        /// <response code="404">Quiz not found</response>
        [HttpPost]
        [ConditionalAntiForgeryCheck]
        [Route("api/v{version:apiVersion}/quizzes/{quizId:int}/answer")]
        public async Task<IActionResult> SubmitAnswersToQuizV1Async([FromRoute] int quizId, [FromBody] UserQuestionAnswerModel answer)
        {
            string contentLanguage = CommonHelper.GetLangaugeCodeFromRequestHeader(this.HttpContext.Request.Headers[HeaderNames.AcceptLanguage]);
            
            // TODO-Mayukh : If this is used by learners and will impact performance until it uses cache
            /*if (!(await resourceValidator.DoesExistQuizAsync(quizId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(quizId), quizId));
            }*/

            try
            {
                QuizSubmissionResponse quizSubmitResponse = await this.quizService.SubmitAnswersToQuizAsync(answer, HttpContext.GetCurrentUser(), contentLanguage, quizId);
                return Ok(quizSubmitResponse);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.SubmitQuiz);
            }
        }

        /// <summary>
        /// Uploads user images for quiz
        /// </summary>
        /// <param name="quizId">Quiz identifier</param>
        /// <returns>
        /// Http Response Message indicating status
        /// </returns>
        /// <response code="200">Successful submission of quiz images</response>
        /// <response code="400">File not provided or not supported</response>
        /// <response code="404">Quiz not found</response>
        [HttpPost]
        [Consumes(Constants.MultipartFormData)]
        [Route("api/v{version:apiVersion}/quizzes/{quizId:int}/userImages")]
        public async Task<IActionResult> SubmitUserImagesV1Async([FromRoute] int quizId)
        {
            if (!(await resourceValidator.DoesExistQuizAsync(quizId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(quizId), quizId));
            }

            try
            {
                await this.quizService.SubmitUserImagesForQuizAsync(HttpContext.Request.Form.Files, HttpContext.GetCurrentUser(), quizId);
                return Ok(Status.Success.ToString());
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.SubmitUserQuizImage);
            }
        }

        /// <summary>
        /// Import progress of quizzes
        /// </summary>
        /// <param name="courseId">The course identifier</param>
        /// <param name="quizProgress">Progress of quizzes in the course</param>
        /// <returns>List of progress import status</returns>
        /// <response code="200">List of quizzes with progress import status.</response>
        /// <response code="400">Quiz progress data is invalid.</response>
        /// <response code="404">If the course id is not proper, user contact is not proper and quiz ids not proper</response>
        /// <response code="403">If the user doesn't have access to import progress</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/courses/{courseId:int}/quiz/importprogress")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(QuizSubmissionStatusResponseList), StatusCodes.Status200OK)]
        public async Task<IActionResult> ImportCourseQuizProgressAsync([FromRoute] int courseId, [FromBody] ImportQuizProgressHolder quizProgress)
        {
            string contentLanguage = CommonHelper.GetLangaugeCodeFromRequestHeader(this.HttpContext.Request.Headers[HeaderNames.AcceptLanguage]);
            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            if (!(await resourceValidator.DoesExistUserAsync(quizProgress.UserContact)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(quizProgress.UserContact), quizProgress.UserContact));
            }

            List<int> quizIds = quizProgress.QuizProgress.Select(quiz => quiz.Id).ToList();
            if (!(await resourceValidator.AreValidAssessmentsAsync(courseId, quizIds)))
            {
                throw new HttpException(
                       httpStatus: HttpStatusCode.BadRequest,
                       code: ErrorCode.InvalidRequest.ToString(),
                       message: string.Format(ErrorResource.ErrorAbsentQuizzes, courseId));
            }

            foreach (QuizData quiz in quizProgress.QuizProgress)
            {
                List<int> questionIds = quiz.QuestionProgress.Select(question => question.Id).ToList();
                if (!(await resourceValidator.AreValidQuestionsAsync(courseId, quiz.Id, questionIds)))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorInvalidRequestBodyAttribute, nameof(questionIds)));
                }
            }

            try
            {
                QuizSubmissionStatusResponseList response = await this.quizService.ImportQuizProgressAsync(courseId, quizProgress, contentLanguage);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.QuizProgressImport);
            }
        }
        #endregion
    }
}
