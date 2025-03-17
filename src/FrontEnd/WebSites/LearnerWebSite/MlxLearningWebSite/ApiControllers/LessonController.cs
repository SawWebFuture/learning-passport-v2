// ***********************************************************************
// <copyright file="LessonController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.API
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Net;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Authorization;    
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Auth.ExternalAuthProviders;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.SAL.Helpers.Entities;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Net.Http.Headers;

    using static System.Net.Mime.MediaTypeNames;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class LessonController.
    /// </summary>
    /// <seealso cref="BaseController" />
    [ApiController]
    [Authorize]
    [ApiVersion("1.0")]
    public class LessonController : BaseController
    {
        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly ILessonServiceInternal lessonService;

        /// <summary>
        /// Instance of SecureAccessHelper.
        /// </summary>
        private readonly SecureAccessHelper secureAccessHelper;

        /// <summary>
        /// AuthorizationManager instance used for authorization.
        /// </summary>
        private readonly AuthorizationManager authorizationManager;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="LessonController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="lessonService">Lesson service object injected by DI</param>
        /// <param name="secureAccessHelper">Instance of SecureAccessHelper</param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        public LessonController(
            ILogger<LessonController> logger, 
            ILessonServiceInternal lessonService, 
            SecureAccessHelper secureAccessHelper,
            AuthorizationManager authorizationManager)
            : base(logger)
        {
            this.lessonService = lessonService;
            this.secureAccessHelper = secureAccessHelper;
            this.authorizationManager = authorizationManager;
        }
        #endregion

        #region Public APIs

        /// <summary>
        /// Get lesson forum comments
        /// </summary>
        /// <param name="lessonId">Lesson identifier</param>
        /// <returns>List of lesson forum comments</returns>
        /// <response code="200">Successful retrieval of forum comments</response>
        /// <response code="403">If the user doesn't have access to the lesson</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/lessons/{lessonId}/forums")]
        [ProducesResponseType(typeof(List<ForumPost>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetForumsV1Async([FromRoute] int lessonId)
        {
            if (!(await authorizationManager.CanPerformCourseItemLearnerOperationsAsync(lessonId, false, HttpContext.GetCurrentUser().Id)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(lessonId), lessonId));
            }

            try
            {
                return Ok(await this.lessonService.GetLessonForumsAsync(HttpContext.GetCurrentUser().Id, lessonId));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetForums);
            }
        }

        /// <summary>
        /// Submit lesson forum post
        /// </summary>
        /// <param name="lessonId">Lesson identifier</param>
        /// <param name="forumComment">Forum comment</param>
        /// <returns>Returns forum comment</returns>
        /// <response code="200">Successful submission of forum comment</response>
        /// <response code="400">Forum comment validation failure</response>
        /// <response code="403">If the user doesn't have access to the lesson</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/lessons/{lessonId}/forums")]
        [ProducesResponseType(typeof(ForumPost), StatusCodes.Status200OK)]
        public async Task<IActionResult> SubmitForumPostV1Async([FromRoute] int lessonId, [FromBody] ForumComment forumComment)
        {
            if (string.IsNullOrWhiteSpace(forumComment.PostMessage))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.Forbidden.ToString(),
                    message: ErrorResource.ErrorForumMessageInvalid);
            }

            if (forumComment.PostMessage.Length > Constants.MaxForumPostLength)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorForumPostLengthTooLarge, Constants.MaxForumPostLength));
            }

            if (!(await authorizationManager.CanPerformCourseItemLearnerOperationsAsync(lessonId, false, HttpContext.GetCurrentUser().Id)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(lessonId), lessonId));
            }

            try
            {
                return Ok(await this.lessonService.SubmitLessonForumPostAsync(forumComment, HttpContext.GetCurrentUser(), lessonId));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.SubmitForumPost);
            }
        }

        /// <summary>
        /// Get valid blob URL given an expired blob URL
        /// </summary>
        /// <param name="lessonId">Lesson identifier for which we need SAS url</param>
        /// <param name="blobLink">Expired blob link</param>
        /// <returns>Valid Blob link if blob exists</returns>
        /// <response code="200">Successful retrieval of blob url</response>
        /// <response code="400">Invalid input blob link</response>
        [HttpPost]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/lessons/{lessonId}/sasurl")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public IActionResult GetValidBlobUrlV1([FromRoute] int lessonId, [FromBody] [Required] BlobLink blobLink)
        {
            // ToDo: Need to validate user has access to given blob
            // TODO: mayukh
            Response.Headers.Append(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "refreshing blob url", Constants.June23ReleaseAPIExpiryDate));

            if (string.IsNullOrWhiteSpace(blobLink.BlobUrl) || !Uri.TryCreate(blobLink.BlobUrl, UriKind.RelativeOrAbsolute, out _))
            {
                throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorInvalidRequestBodyAttribute, nameof(blobLink.BlobUrl)));
            }

            try
            {
                BlobLink validLink = null;
                if (ConfigHelper.SecureContent)
                {
                    validLink = new BlobLink(secureAccessHelper.GetBlobSasUri(blobLink.BlobUrl));
                }
                else
                {
                    validLink = new BlobLink(blobLink.BlobUrl);
                }

                return new JsonResult(validLink);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.RefreshBlobUrl);
            }
        }

        /// <summary>
        /// Get valid media blob URL given an expired blob URL
        /// </summary>
        /// <param name="lessonId">Lesson identifier for which we need SAS url</param>
        /// <param name="blobLink">Expired blob link</param>
        /// <returns>Valid Blob link if blob exists</returns>
        /// <response code="200">Successful retrieval of blob url</response>
        /// <response code="400">Invalid input blob link</response>
        [HttpPost]
        [ApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/lessons/{lessonId}/sasurl")]
        [ProducesResponseType(typeof(BlobLink), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetValidMediaBlobUrlAsync([FromRoute] int lessonId, [FromBody][Required] BlobLink blobLink)
        {
            if (string.IsNullOrWhiteSpace(blobLink.BlobUrl) || !Uri.TryCreate(blobLink.BlobUrl, UriKind.RelativeOrAbsolute, out _))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.Forbidden.ToString(),
                    message: ErrorResource.ErrorForumMessageInvalid);
            }

            if (!(await authorizationManager.CanPerformCourseItemLearnerOperationsAsync(lessonId, false, HttpContext.GetCurrentUser().Id)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(lessonId), lessonId));
            }

            try
            {
                BlobLink validLink = new BlobLink(secureAccessHelper.GetMediaBlobSasUri(blobLink.BlobUrl));
                return Ok(validLink);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.RefreshBlobUrl);
            }
        }
        #endregion
    }
}
