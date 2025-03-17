// ***************************************************************************
// <copyright file="ManageUserController.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.FrontEnd.CustomFilter;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Exposes user management related APIs for offline usecase.
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    public class ManageUserController : BaseController
    {
        /// <summary>
        /// User manager class for user management.
        /// </summary>
        private readonly IManageUserService manageUserService;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="ManageUserController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="manageUserService">User manager service to manage user creation/updation.</param>
        public ManageUserController(ILogger<ManageUserController> logger, IManageUserService manageUserService)
            : base(logger)
        {
            this.manageUserService = manageUserService;
        }
        #endregion

        /// <summary>
        /// Add user with a random number and OTP
        /// </summary>
        /// <returns>IActionResult indicating status</returns>
        /// <response code="204">Successful addition or updation</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/offline/manage/addUser")]
        [Consumes(Constants.ApplicationJson)]
        [ValidateModel]
        [Authorize(Roles = Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(UserIdentityDetails), StatusCodes.Status200OK)]
        public async Task<IActionResult> AddUserAsync([FromBody] UserIdentityDetails request)
        {
            try
            {
                string password = await this.manageUserService.AddUserAsync(request.Username, request.Password, null, null, true);
                return Ok(new UserIdentityDetails { Username = request.Username, Password = password });
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddUserOffline);
            }
        }

        /// <summary>
        /// Allows admin to update user password.
        /// </summary>
        /// <returns>IActionResult indicating response for the API.</returns>
        /// <response code="204">Successfully updated the user password.</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/offline/manage/setPassword")]
        [Consumes(Constants.ApplicationJson)]
        [ValidateModel]
        [Authorize(Roles = Roles.Administrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> SetPasswordAsync([FromBody] UpdatePasswordRequest updateRequest)
        {
            try
            {
                await this.manageUserService.UpdateUserPasswordAsync(updateRequest.Username, updateRequest.NewPassword);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.UpdateUserOffline);
            }
        }

        /// <summary>
        /// Allows learners to update their passwords.
        /// </summary>
        /// <param name="resetRequest">Request of </param>
        /// <returns>IActionResult indicating response for the API.</returns>
        /// <response code="204">Successfully reset the user password.</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/offline/manage/resetPassword")]
        [Consumes(Constants.ApplicationJson)]
        [ValidateModel]
        public async Task<IActionResult> ResetPasswordAsync([FromBody] ResetPasswordRequest resetRequest)
        {
            try
            {
                await this.manageUserService.ResetUserPasswordAsync(HttpContext.User, resetRequest.OldPassword, resetRequest.NewPassword);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.ResetPassword);
            }
        }
    }   
}
