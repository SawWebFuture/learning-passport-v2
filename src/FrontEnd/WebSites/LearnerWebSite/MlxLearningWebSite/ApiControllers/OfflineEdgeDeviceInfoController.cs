// ***************************************************************************
// <copyright file="OfflineEdgeDeviceInfoController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***************************************************************************
namespace Microsoft.Learning.Mlx.FrontEnd.API
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Offline;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class Offline Hub Device API Controller
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    public class OfflineEdgeDeviceInfoController : BaseController
    {
        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly IOfflineEdgeDeviceInfoServiceInternal offlineEdgeDeviceInfoServiceInternal;
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="OfflineEdgeDeviceInfoController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="offlineEdgeDeviceInfoServiceInternal">Offline devices service to manage user creation/updation.</param>
        public OfflineEdgeDeviceInfoController(ILogger<OfflineEdgeDeviceInfoController> logger, IOfflineEdgeDeviceInfoServiceInternal offlineEdgeDeviceInfoServiceInternal)
            : base(logger)
        {
            this.offlineEdgeDeviceInfoServiceInternal = offlineEdgeDeviceInfoServiceInternal;
        }
        #endregion

        /// <summary>
        /// Get the space information for the offline Edge device
        /// </summary>
        /// <returns>Response Message with HTTP status code and space related information if retrieved successfully</returns>
        /// <response code="200">Space Information of the Edge Device retrieved successfully</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/space")]
        [ProducesResponseType(typeof(EdgeDeviceInfoModel), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.SuperAdministrator)]
        public async Task<IActionResult> GetEdgeDeviceSpaceInfoAsync()
        {
            return Ok(await this.offlineEdgeDeviceInfoServiceInternal.GetEdgeDeviceSpaceInfoAsync());
        }

        /// <summary>
        /// Get the space information for the offline Edge device
        /// </summary>
        /// <returns>Response Message with HTTP status code and space related information if retrieved successfully</returns>
        /// <response code="200">Space Information of the Edge Device retrieved successfully</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/device/{deviceId:int}/space")]
        [ProducesResponseType(typeof(EdgeDeviceInfoModel), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> GetOfflineDeviceSpaceInfoAsync([FromRoute] int deviceId)
        {
            return Ok(await this.offlineEdgeDeviceInfoServiceInternal.GetOfflineDeviceSpaceInfoAsync(deviceId));
        }
    }
}