// ***********************************************************************
// <copyright file="ManifestProxyController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.API
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Globalization;
    using System.Net;
    using System.Text;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class ManifestProxyController
    /// </summary>
    /// <seealso cref="BaseController" />
    [ApiController]
    [Authorize]
    [ApiVersion("1.0")]
    public class ManifestProxyController : BaseController
    {
        /// <summary>
        /// Content type header value for HLS streaming.
        /// </summary>
        private const string HLSStreamContentType = "application/vnd.apple.mpegurl";

        /// <summary>
        /// Name of the Azure storage container used for storing user contact migration status data.
        /// </summary>
        private const string ContactMigrationContainerName = "usercontactmigration";

        /// <summary>
        /// The manifest proxy service
        /// </summary>
        private readonly IManifestProxyServiceInternal manifestProxyService;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="ManifestProxyController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="manifestProxyService">Manifest proxy service DI</param>
        public ManifestProxyController(ILogger<ManifestProxyController> logger, IManifestProxyServiceInternal manifestProxyService)
            : base(logger)
        {
            this.manifestProxyService = manifestProxyService;
        }
        #endregion

        #region Public APIs

        /// <summary>
        /// Get top level HTTP Live Stream (HLS) playlist
        /// </summary>
        /// <param name="playbackUrl">The playback URL</param>
        /// <param name="token">The video authorization token</param>
        /// <returns>Top level HTTP Live Stream playlist</returns>
        /// <response code="200">Top level HLS playlist has been fetched successfully</response>
        /// <response code="400">Token and/or playback URL isn't valid</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Manifest/TopLevel")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTopLevelHlsPlaylistAsync(
            [FromQuery][Required] string playbackUrl,
            [FromQuery][Required] string token)
        {
            if (!CommonsHelper.IsValidUrl(playbackUrl))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorInvalidUrlFormat, nameof(playbackUrl)));
            }

            try
            {
                return Content(await this.manifestProxyService.GetTopLevelHlsPlaylistAsync(playbackUrl, token, HttpContext.Request), HLSStreamContentType, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.VideoPlayback);
            }
        }

        /// <summary>
        /// Get second level HTTP Live Stream (HLS) playlist
        /// </summary>
        /// <param name="playbackUrl">The playback URL</param>
        /// <param name="token">The video authorization token</param>
        /// <returns>Second level HTTP Live Stream playlist</returns>
        /// <response code="200">Second level HLS playlist has been fetched successfully</response>
        /// <response code="400">Token and/or playback URL isn't valid</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Manifest/SecondLevel")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSecondLevelHlsPlaylistAsync(
            [FromQuery][Required] string playbackUrl,
            [FromQuery][Required] string token)
        {
            if (!CommonsHelper.IsValidUrl(playbackUrl))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorInvalidUrlFormat, nameof(playbackUrl)));
            }

            try
            {
                return Content(await this.manifestProxyService.GetSecondLevelHlsPlaylistAsync(playbackUrl, token), HLSStreamContentType, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.VideoPlayback);
            }
        }

        /// <summary>
        /// Update HLS manifest to add SAS tokens to fragments
        /// </summary>
        /// <param name="playbackUrl">URL of the manifest to update</param>
        /// <returns>Updated HLS manifest</returns>
        /// <response code="200">Manifest returned successfully</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/proxy/{**playbackUrl}")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUpdatedHlsManifestAsync([FromRoute] string playbackUrl)
        {
            var sasToken = Request.QueryString;

            if (sasToken.Value == string.Empty)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: ErrorResource.SASTokenValidationFailed);
            }

            if (!playbackUrl.Contains(".m3u8"))
            {
                throw new HttpException(
                   httpStatus: HttpStatusCode.Forbidden,
                   code: ErrorCode.Forbidden.ToString(),
                   message: ErrorResource.HLSManifestValidation);
            }

            try
            {
                var manifest = await this.manifestProxyService.GetUpdatedHlsManifestAsync(playbackUrl, sasToken.Value);
                return Content(manifest, HLSStreamContentType);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.UpdateVideoManifest);
            }
        }

        /// <summary>
        /// Gets the blob content from azure storage account.
        /// </summary>
        /// <remarks>
        /// Gets the blob content from azure storage account only for configured extensions
        /// 
        /// Otherwise, Redirect to blob url with SAS(Shared access signature)
        /// 
        /// Sample Request URL: /api/v1/manifest/storage/htmllessoncontent/3295/oq3xg/js/local_storage_manager.js
        /// 
        /// Redirect URl: {ContentEndPoint}/storage/htmllessoncontent/3295/oq3xg/js/local_storage_manager.js?sasToken
        /// </remarks>
        /// <returns>Blob content or redirect URL.</returns>
        /// <response code="200">Successful retrieval of blob content.</response>
        [HttpGet]
        [MapToApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/Manifest/storage/{*path}")]
        public async Task<IActionResult> GetBlobContentAsync([FromRoute][Required] string path)
        {
            if (Constants.SupportedManifestBlobContentExtension.Contains(System.IO.Path.GetExtension(path).ToLower(CultureInfo.InvariantCulture)) || ConfigHelper.AdditionalExtensionsForBlobDownload.Contains(System.IO.Path.GetExtension(path).ToLower(CultureInfo.InvariantCulture)))
            { 
                return Content(await manifestProxyService.GetBlobContentAsync(path), manifestProxyService.GetBlobContentType(path));
            }

            return Redirect(manifestProxyService.GetSecureBlobUrl(path)); // lgtm [cs/web/unvalidated-url-redirection] The request is coming from the client, and it is random path, so it is not validated.
        }

        /// <summary>
        /// Lists all blobs in the specified container.
        /// </summary>
        /// <param name="containerName">The name of the container whose blobs are to be listed.</param>
        /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
        [HttpGet]
        [MapToApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/Manifest/container/{*containerName}")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> ListContainerBlobsAsync([FromRoute][Required] string containerName)
        {
            if (string.IsNullOrWhiteSpace(containerName))
            {
                throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: "Container name cannot be empty");
            }

            // Checking only for this container as there is no other requirement for this functionality currently.
            if (containerName != ContactMigrationContainerName)
            {
                throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: "Invalid container name");
            }

            var blobs = await manifestProxyService.ListBlobsInContainerAsync(containerName);
            return Ok(blobs);
        }
        #endregion

    }
}