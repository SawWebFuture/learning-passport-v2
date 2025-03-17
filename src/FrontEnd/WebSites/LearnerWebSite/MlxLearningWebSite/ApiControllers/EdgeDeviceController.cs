// ***************************************************************************
// <copyright file="EdgeDeviceController.cs" company="Microsoft Corporation">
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
    /// Exposes offline edge devices related APIs
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    public class EdgeDeviceController : BaseController
    {
        /// <summary>
        /// Page size listing Edge Devices
        /// </summary>
        private const int EdgeDevicesPageSize = 100;

        /// <summary>
        /// Offline devices class for offline devices management.
        /// </summary>
        private readonly IEdgeDeviceServiceInternal edgeDeviceServiceInternal;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="EdgeDeviceController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="edgeDeviceServiceInternal">Offline devices service to manage user creation/updation.</param>
        public EdgeDeviceController(ILogger<EdgeDeviceController> logger, IEdgeDeviceServiceInternal edgeDeviceServiceInternal)
            : base(logger)
        {
            this.edgeDeviceServiceInternal = edgeDeviceServiceInternal;
        }
        #endregion

        /// <summary>
        /// Get paginated list of edge devices
        /// </summary>
        /// <param name="skip">Number of user entries to skip</param>
        /// <param name="pageSize">Number of user entries to retrieve after the skipped entries</param>
        /// <returns>Response Message with HTTP status code and paginated list of edge devices if retrieved successfully</returns>
        /// <response code="200">Edge Devices retrieved successfully</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/offline/devices")]
        [ProducesResponseType(typeof(EdgeDeviceListModel), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.SuperAdministrator)]
        public async Task<IActionResult> GetEdgeDevicesAsync(
            [FromQuery] int skip = 0, 
            [FromQuery] int pageSize = EdgeDevicesPageSize)
        {
            try
            {
                return Ok(await this.edgeDeviceServiceInternal.GetEdgeDevicesAsync(skip, pageSize));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetEdgeDevices);
            }
        }
    }
}
