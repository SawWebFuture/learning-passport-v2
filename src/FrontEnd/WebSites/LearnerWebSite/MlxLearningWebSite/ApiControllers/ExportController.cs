// ***********************************************************************
// <copyright file="ExportController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.API
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text;
    using System.Threading.Tasks;

    using ICSharpCode.SharpZipLib.Zip;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Http.Features;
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
    using Microsoft.Learning.Mlx.SAL.Models.BulkContent;

    using Newtonsoft.Json;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class Admin Courses controller
    /// </summary>
    [ApiController]
    [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
    [ApiVersion("1.0")]
    public class ExportController : BaseController
    {
        /// <summary>
        /// The key for comma separated course IDs
        /// </summary>
        private const string CourseIdsKey = "commaSeparatedIds";

        /// <summary>
        /// The admin courses services instance injected in the constructor
        /// </summary>
        private readonly IExportServiceInternal exportService;

        /// <summary>
        /// AuthorizationManager instance used for authorization.
        /// </summary>
        private readonly AuthorizationManager authorizationManager;

        /// <summary>
        /// ResourceValidator instance used for validating resources.
        /// </summary>
        private readonly ResourceValidator resourceValidator;

        /// <summary>
        /// Local instance of an Http Client for asynchronously getting content download streams
        /// </summary>
        private readonly HttpClient httpClient;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="adminCoursesService">Courses service object injected via DI</param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        /// <param name="resourceValidator">ResourceValidator instance used for validating resources.</param>
        public ExportController(
            ILogger<ExportController> logger, 
            IExportServiceInternal adminCoursesService,
            AuthorizationManager authorizationManager,
            ResourceValidator resourceValidator)
            : base(logger)
        {
            this.exportService = adminCoursesService;
            this.authorizationManager = authorizationManager;
            this.resourceValidator = resourceValidator;

            if (ConfigHelper.HubDevice)
            {
                // ignoring server certificate validation in case of edge device
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; }; //// codeql [SM02184]: Certificate validation is disabled intentionally for offline.
                this.httpClient = new HttpClient(clientHandler);
            }
            else
            {
                this.httpClient = new HttpClient();
            }
        }
        #endregion

        #region Public APIs

        /// <summary>
        /// Download entire content for the specified courses
        /// </summary>
        /// <returns>Http Response Message containing content for specified courses in zip package</returns>
        /// <response code="200">Successful archival of course content</response>
        /// <response code="400">Invalid request body.</response>
        /// <response code="404">Any of the provided course ID is invalid</response>
        /// <response code="403">Administrator doesn't have access to any of the provided course</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/export/courses")]
        public async Task ExportCoursesAsync()
        {
            string commaSeparatedCourseIds = HttpContext.Request.Form[CourseIdsKey].ToString();
            List<int> courseIds = new ();
            var userId = HttpContext.GetCurrentUser().Id;

            if (string.IsNullOrWhiteSpace(commaSeparatedCourseIds))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorInvalidRequestBodyAttribute, CourseIdsKey));
            }

            try
            {
                courseIds.AddRange(commaSeparatedCourseIds.Split(',').Select(x => int.Parse(x)));
            }
            catch (Exception)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorInvalidRequestBodyAttribute, CourseIdsKey));
            }

            foreach (int courseId in courseIds)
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
            }

            try
            {
                // ZipOutStream used below internally uses some sync operation which fails in the default ASP.Core implementation.
                // So, allowing synchronous calls for this operation. A future [ToDo] would be to change this library altogether.
                // https://docs.microsoft.com/en-us/dotnet/core/compatibility/aspnetcore#http-synchronous-io-disabled-in-all-servers
                IHttpBodyControlFeature bodyControlFeature = HttpContext.Features.Get<IHttpBodyControlFeature>();
                if (bodyControlFeature != null)
                {
                    bodyControlFeature.AllowSynchronousIO = true;
                }

                CategoryBulk categoryBulk = await this.exportService.ExportCoursesAsync(courseIds, userId, string.Concat(HttpContext.Request.Scheme, Uri.SchemeDelimiter, HttpContext.Request.Host.Value));
                Dictionary<string, string> filenamesAndUrls = ContentExchangeHelper.GetContentAddressMap(categoryBulk);
                string jsonFileContent = JsonConvert.SerializeObject(categoryBulk);

                Response.ContentType = "application/octet-stream";
                Response.Headers["content-disposition"] = "attachment; filename=\"courses-content.zip\"";
                Response.StatusCode = StatusCodes.Status200OK;

                // Once the response stream has started, the response code cannot be changed anymore.
                // And even if some exception occurs, the response code would be 200.
                // If an exception occurs before this step, the catch block is relevant and the Response code would be set.

                // Adding compressed files to the request output stream using Push Stream Content callbacks
                using (ZipOutputStream zipStream = new ZipOutputStream(Response.Body))
                {
                    // Adding json file containing all metadata
                    zipStream.PutNextEntry(new ZipEntry("content-metadata.json"));
                    using (MemoryStream jsonFileStream = new MemoryStream(Encoding.UTF8.GetBytes(jsonFileContent)))
                    {
                        await jsonFileStream.CopyToAsync(zipStream);
                    }

                    // Adding all other content files
                    foreach (KeyValuePair<string, string> keyValuePair in filenamesAndUrls)
                    {
                        ZipEntry zipEntry = new ZipEntry(keyValuePair.Key);
                        zipEntry.IsUnicodeText = true;

                        zipStream.PutNextEntry(zipEntry);

                        string downloadUrl = keyValuePair.Value;

                        if (ConfigHelper.HubDevice)
                        {
                            downloadUrl = keyValuePair.Value.Replace(ConfigHelper.ContentEndpoint, ConfigHelper.HubDeviceContentDownloadEndpoint);
                        }

                        using (Stream stream = await httpClient.GetStreamAsync(downloadUrl))
                        {
                            await stream.CopyToAsync(zipStream);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                this.HandleFaultResponse(ex, ScenarioTags.ExportCourses);
            }
        }
        #endregion
    }
}
