// ***********************************************************************
// <copyright file="ExternalContentController.cs" company="Microsoft Corporation">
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
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class Admin API Controller.
    /// </summary>
    /// <seealso cref="AdminApiController" />
    [ApiController]
    [ApiVersion("1.0")]
    public class ExternalContentController : BaseController
    {
        /// <summary>
        /// External content service instance.
        /// </summary>
        private readonly IExternalContentService externalContentService;

        /// <summary>
        /// ResourceValidator instance used for validating resources.
        /// </summary>
        private readonly ResourceValidator resourceValidator;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExternalContentController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="externalContentService">administrator service object by DI</param>
        /// <param name="resourceValidator">ResourceValidator instance used for validating resources.</param>
        public ExternalContentController(
            ILogger<ExternalContentController> logger, 
            IExternalContentService externalContentService,
            ResourceValidator resourceValidator)
            : base(logger)
        {
            this.externalContentService = externalContentService;
            this.resourceValidator = resourceValidator;
        }

        /// <summary>
        /// Get list of all content providers.
        /// </summary>
        /// <returns>Response Message with HTTP status code and list of content providers if retrieved successfully</returns>
        /// <response code="200">Organization administrators retrieved successfully</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/externalContent/contentProviders")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public IActionResult GetExternalContentProvidersList()
        {
            try
            {
                List<ContentProviderModel> contentProviderModels = this.externalContentService.GetContentProviders();
                return Ok(contentProviderModels);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.ExternalContentProviderDataFetch);
            }
        }

        /// <summary>
        /// Get external course by content provider Id.
        /// </summary>
        /// <param name="contentProviderId">Content provider Id.</param>
        /// <param name="pageSize">Number of record to fetch.</param>
        /// <param name="skip">Number of record to skip.</param>
        /// <returns>Response Message with HTTP status code and list of external courses if retrieved successfully</returns>
        /// <response code="200">Organization administrators retrieved successfully</response>
        /// <response code="404">Provided content provider ID is invalid</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/externalContent/contentProvider/{contentProviderId:int}/content")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> GetExternalCoursesByContentProviderIdAsync(
            [FromRoute] int contentProviderId,
            [FromQuery] int pageSize,
            [FromQuery] int skip)
        {
            if (!resourceValidator.DoesExistContentProvider(contentProviderId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(contentProviderId), contentProviderId));
            }

            try
            {
                return Ok(await this.externalContentService.GetExternalContentProvidersAsync(contentProviderId, pageSize, skip));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.ExternalContentProviderDataFetch);
            }
        }

        /// <summary>
        /// Search external course by search term.
        /// </summary>
        /// <param name="contentProviderId">Content provider Id.</param>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="pageSize">Number of record to fetch.</param>
        /// <param name="skip">Number of record to skip.</param>
        /// <returns>
        /// Response Message with HTTP status code and list of external courses if retrieved successfully
        /// </returns>
        /// <response code="200">Organization administrators retrieved successfully</response>
        /// <response code="404">Provided content provider ID is invalid</response>
        /// <response code="400">Search Term hasn't been provided</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/externalContent/contentProvider/{contentProviderId:int}/search")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> SearchExternalCoursesByContentProviderIdAsync(
            [FromRoute] int contentProviderId,
            [FromQuery][Required] string searchTerm,
            [FromQuery] int pageSize, 
            [FromQuery] int skip)
        {
            if (!resourceValidator.DoesExistContentProvider(contentProviderId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(contentProviderId), contentProviderId));
            }

            try
            {
                return Ok(await this.externalContentService.SearchExternalContentProvidersAsync(searchTerm, contentProviderId, pageSize, skip));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.ExternalContentProviderDataFetch);
            }
        }
    }
}