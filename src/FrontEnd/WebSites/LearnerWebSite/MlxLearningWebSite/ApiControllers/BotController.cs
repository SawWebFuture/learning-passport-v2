// ***********************************************************************
// <copyright file="BotController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Implementation of all rest API's related to user</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.ApiControllers
{
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;

    /// <summary>
    /// Class BotController. Has all API's related to bot.
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    public class BotController : BaseController
    {
        /// <summary>
        /// Lesson service instance used for providing lesson related services
        /// </summary>
        private readonly ILessonServiceInternal lessonServiceInternal;

        /// <summary>
        /// Initializes a new instance of the <see cref="BotController"/> class.
        /// </summary>
        /// <param name="logger">logger</param>
        /// <param name="lessonServiceInternal">Lesson Service Internal</param>
        public BotController(ILogger<BotController> logger, ILessonServiceInternal lessonServiceInternal)
            : base(logger)
        {
            // this.logger = logger;
            this.lessonServiceInternal = lessonServiceInternal;
        }

        /// <summary>
        /// Gets the generated questions and answers for a lesson
        /// </summary>
        /// <param name="qaRequest">The request body parameters of the API</param>
        /// <returns>Response Message with HTTP status code and generated questions and answers if generated successfully</returns>
        /// <response code="200">Questions and Answers generated  successfully</response>
        [HttpPost]
        [Authorize]
        [Route("api/v{version:apiVersion}/qna")]
        [ProducesResponseType(typeof(QAResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GenerateQnAAsync([FromBody] QARequest qaRequest)
        {
            QAResponse qaResponse = await lessonServiceInternal.GetQAAsync(HttpContext.GetCurrentUser().Id, qaRequest.CourseItemId, qaRequest.CourseId);

            return Ok(qaResponse);
        }
    }
}
