// ***********************************************************************
// <copyright file="OfflineLogController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.API
{
    using System;
    using System.Net.Mime;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Offline;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class Offline Logs API Controller.
    /// </summary>
    /// <seealso cref="OfflineLogController" />
    [ApiController]
    [ApiVersion("1.0")]
    public class OfflineLogController : BaseController
    {
        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly IOfflineLogServiceInternal offlineLogServiceInternal;

        /// <summary>
        /// OfflineDeviceDetails instance.
        /// </summary>
        private readonly OfflineDeviceDetails offlineDeviceDetails;

        private readonly string LogsZipFilename = "logs.zip";

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="OfflineLogController" /> class.
        /// </summary>
        /// <param name="logger">ILogger instance</param>
        /// <param name="offlineLogServiceInternal">Instance of IOfflineLogServiceInternal using DI</param>
        /// <param name="offlineDeviceDetails">OfflineDeviceDetails instance.</param>
        public OfflineLogController(
            ILogger<OfflineLogController> logger,
            IOfflineLogServiceInternal offlineLogServiceInternal,
            OfflineDeviceDetails offlineDeviceDetails)
            : base(logger)
        {
            this.offlineLogServiceInternal = offlineLogServiceInternal;
            this.offlineDeviceDetails = offlineDeviceDetails;
        }
        #endregion

        #region Public APIs

        /// <summary>
        /// Get zip file containing MCT logs
        /// </summary>
        /// <returns>Response Message with HTTP status code and </returns>
        /// <response code="200"></response>
        [HttpGet]
        [ApiVersion("1.0")]
        [Route("api/v{version:apiVersion}/logs/mct")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMctLogsAsync()
        {
            try
            {
                string LogzZipFilepath = await offlineLogServiceInternal.GenerateLogsZipAsync();
                return PhysicalFile(LogzZipFilepath, MediaTypeNames.Application.Zip, string.Concat(await offlineDeviceDetails.GetDevicePrefixAsync(), LogsZipFilename));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GenerateOfflineLogsZip);
            }
        }
        #endregion
    }
}
