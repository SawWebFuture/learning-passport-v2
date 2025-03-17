// ***********************************************************************
// <copyright file="OTPController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.API
{
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Interfaces;

    /// <summary>
    /// Class OTPController.
    /// </summary>
    /// <seealso cref="BaseController" />
    [ApiController]
    [Authorize]
    [ApiVersion("1.0")]
    public class OTPController : BaseController
    {
        /// <summary>
        /// OTP service injected in the constructor
        /// </summary>
        private readonly IOTPServiceInternal otpService;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="OTPController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="otpService">OTP Service object injected by DI</param>
        public OTPController(ILogger<SearchController> logger, IOTPServiceInternal otpService)
    : base(logger)
        {
            this.otpService = otpService;
        }
        #endregion

        #region Public APIs

        /// <summary>
        /// Generate one time password
        /// </summary>
        /// <param name="payload">Request payload</param>
        /// <returns>Password generation status</returns>
        [HttpPost]
        [Route("api/v{version:apiVersion}/otp")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> GenerateOtpAsync([FromBody] OTPPayload payload)
        {
            if (string.IsNullOrWhiteSpace(payload.CountryCode) || string.IsNullOrWhiteSpace(payload.MobileNumber))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: "Country Code or Phone number cannot be Empty");
            }

            OTPResponse response = await otpService.GenerateOtpAsync(payload);
            if (response != null && response.Success)
            {
                return Ok(response);
            }
            else
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: string.Format(ErrorResource.InternalServerError, response.ErrorMessage));
            }
        }

        /// <summary>
        /// Validate one time password
        /// </summary>
        /// <param name="payload">Request payload</param>
        /// <returns>Password generation status</returns>
        [HttpPost]
        [Route("api/v{version:apiVersion}/validate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> ValidateOtpAsync([FromForm] OTPValidate payload)
        {
            if (string.IsNullOrWhiteSpace(payload.PhoneNumber) || string.IsNullOrWhiteSpace(payload.OTP) || payload.OTP.Length != Constants.OTPLength)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: "Invalid Phone Number or OTP");
            }

            OTPResponse response = await otpService.ValidateOtpAsync(payload);
            if (response != null && response.Success)
            {
                return Ok(response);
            }
            else
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: string.Format(ErrorResource.InternalServerError, response.ErrorMessage));
            }
        }
        #endregion
    }
}