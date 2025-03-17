// <copyright file="GlobalConfigController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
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
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Global Config controller.
    /// </summary>
    /// <seealso cref="GlobalConfigController" />
    [ApiController]
    [ApiVersion("1.0")]
    public class GlobalConfigController : BaseController
    {
        private readonly IGlobalConfigServiceInternal globalConfigService;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="GlobalConfigController" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="globalConfigService">The GlobalConfig service.</param>
        public GlobalConfigController(ILogger<GlobalConfigController> logger, IGlobalConfigServiceInternal globalConfigService)
            : base(logger)
        {
            this.globalConfigService = globalConfigService;
        }
        #endregion

        #region Public APIs

        /// <summary>
        /// Get global config data.
        /// </summary>
        /// <returns>Returns global config data.</returns>
        /// <response code="200">Successful retrieval of Organization data.</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/globalSettings")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(GlobalSettings), StatusCodes.Status200OK)]
        public IActionResult GetGlobalSettings()
        {
            try 
            { 
                return this.Ok(this.globalConfigService.GetGlobalSettings());
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetGlobalSettings);
            }
        }

        /// <summary>
        /// Update global settings data.
        /// </summary>
        /// <returns>IActionResult with status code OK if no exception occurred.</returns>
        /// <response code="200">Successful updation of Global settings.</response>
        [HttpPut]
        [Route("api/v{version:apiVersion}/globalSettings")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateGlobalSettingsAsync([FromBody] GlobalSettings settings)
        {
            try
            {
                ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });
                return this.Ok(await this.globalConfigService.UpdateGlobalSettingsAsync(settings));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.UpdateGlobalSettings);
            }
        }

        #endregion
    }
}
