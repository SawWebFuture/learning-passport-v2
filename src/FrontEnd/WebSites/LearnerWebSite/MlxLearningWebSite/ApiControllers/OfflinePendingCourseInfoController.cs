// ***************************************************************************
// <copyright file="OfflinePendingCourseInfoController.cs" company="Microsoft Corporation">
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
    /// Class Offline Course Sync Notification API Controller
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    public class OfflinePendingCourseInfoController : BaseController
    {
        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly IOfflinePendingCourseInfoServiceInternal offlinePendingCourseInfoServiceInternal;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="OfflinePendingCourseInfoController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="offlinePendingCourseInfoServiceInternal">Offline devices service to manage user creation/updation.</param>
        public OfflinePendingCourseInfoController(ILogger<OfflinePendingCourseInfoController> logger, IOfflinePendingCourseInfoServiceInternal offlinePendingCourseInfoServiceInternal)
            : base(logger)
        {
            this.offlinePendingCourseInfoServiceInternal = offlinePendingCourseInfoServiceInternal;
        }

        #endregion

        /// <summary>
        /// Get details of the pending courses to be synced on the edge device
        /// </summary>
        /// <returns>Response Message with HTTP status code and paginated list of edge devices if retrieved successfully</returns>
        /// <response code="200">Pending Course Sync Details retrieved successfully</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/device/{deviceId:int}/syncinfo")]
        [ProducesResponseType(typeof(EdgeDeviceListModel), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.SuperAdministrator)]
        public async Task<IActionResult> GetPendingCourseSyncCountAsync([FromRoute] int deviceId)
        {
            try
            {
                return Ok(await this.offlinePendingCourseInfoServiceInternal.GetPendingCourseSyncCountAsync(deviceId));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetEdgeDevices);
            }
        }
    }
}
