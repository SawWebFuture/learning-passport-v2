// <copyright file="BaseController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.Controllers
{
    using System;
    using System.Net;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Models;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Base controller for all the API controllers
    /// </summary>
    /// <seealso cref="ControllerBase"/>
    public class BaseController : ControllerBase
    {
        /// <summary>
        /// Logger.
        /// </summary>
#pragma warning disable SA1307 // Accessible fields should begin with upper-case letter
        public readonly ILogger logger;
#pragma warning restore SA1307 // Accessible fields should begin with upper-case letter

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        public BaseController(ILogger logger)
        {
            this.logger = logger;
        }

        /// <summary>
        /// This function can be used to handle generic exceptions.
        /// </summary>
        /// <param name="e">The exception</param>
        /// <param name="tags">Optional set of tags</param>
        /// <returns>Http Response Message</returns>
        protected IActionResult HandleFaultResponse(Exception e, params ScenarioTags[] tags)
        {
            HttpStatusCode statusCode = ExceptionHandlingUtils.GetStatusCode(e);

            if (e is HttpException httpEx)
            {
                throw httpEx;
            }
            else
            {
                return this.HandleFaultResponse(e, statusCode, tags);
            }
        }

        /// <summary>
        /// This function can be used to handle generic exceptions.
        /// </summary>
        /// <param name="e">The exception</param>
        /// <param name="statusCode">Http status code</param>
        /// <param name="tags">Optional set of tags</param>
        /// <returns>Http Response Message</returns>
        protected IActionResult HandleFaultResponse(Exception e, HttpStatusCode statusCode, params ScenarioTags[] tags)
        {
            logger.LogError(e, LoggerHelper.PrepareLogMessage(e, RequestHelper.GetRequestData(this.Request), null, tags));
            DataContractFault fault = new DataContractFault
            {
                ErrorCode = ExceptionHandlingUtils.GetErrorCode(e, statusCode),
                Reason = e.Message,
                Level = DataContractFaultLevel.Error
            };

            return this.StatusCode((int)statusCode, fault);
        }

        /// <summary>
        /// Get file(s) in request
        /// </summary>
        /// <param name="fileKey">Name of the file</param>
        /// <returns>Requested file</returns>
        protected IFormFile GetFile(string fileKey)
        {
            var files = HttpContext.Request.Form.Files;
            for (int i = 0; i < files.Count; i++)
            {
                if (files[i].Name.Equals(fileKey))
                {
                    return files[i];
                }
            }

            return null;
        }

        /// <summary>
        /// Method to set configurations for the async web job
        /// Currently used for generating a unique tracking ID to be used for consolidating multiple jobs initiated by a user action.
        /// </summary>
        protected void ConfigureAsyncJobOrchestrator(AsyncJobConfigurationDetails asyncJobConfigurationDetails)
        {
            AsyncOperationOrchestrator.TrackingId = asyncJobConfigurationDetails.TrackingId;
        }
    }
}