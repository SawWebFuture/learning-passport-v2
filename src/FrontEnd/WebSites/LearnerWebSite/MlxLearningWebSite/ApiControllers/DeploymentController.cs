// ***********************************************************************
// <copyright file="DeploymentController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.API
{
    using System;
    using System.Globalization;
    using System.Net;
    using System.Text;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class Deployment Controller.
    /// </summary>
    /// <seealso cref="DeploymentController" />
    [ApiController]
    [ApiVersion("1.0")]
    public class DeploymentController : BaseController
    {
        /// <summary>
        /// Private reference to the injected <see cref="IDeploymentServiceInternal"/> instance.
        /// </summary>
        private readonly IDeploymentServiceInternal deploymentServiceInternal;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeploymentController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="deploymentServiceInternal">Injected instance of <see cref="IDeploymentServiceInternal"/> interface.</param>
        public DeploymentController(ILogger<DeploymentController> logger, IDeploymentServiceInternal deploymentServiceInternal)
            : base(logger)
        {
            this.deploymentServiceInternal = deploymentServiceInternal;
        }

        /// <summary>
        /// Get deployment information
        /// </summary>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Returns deployment version information</response>
        [HttpGet]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/deployment/info")]
        [ProducesResponseType(typeof(DeploymentInfo), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDeploymentInfoAsync()
        {
            Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "getting deployment info", Constants.March23ReleaseAPIExpiryDate));
            try
            {
                return Ok(await this.deploymentServiceInternal.GetDeploymentInfoAsync());
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: "Fetching deployment info failed",
                    innerException: ex);
            }
        }

        /// <summary>
        /// Get deployment information with Seprate App and DB Version
        /// </summary>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Returns deployment version information</response>
        [HttpGet]
        [MapToApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/deployment/info")]
        [ProducesResponseType(typeof(DeploymentInfo), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDeploymentInfoV2Async()
        {
            try
            {
                return Ok(await this.deploymentServiceInternal.GetDeploymentInfoV2Async());
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: "Fetching deployment info failed",
                    innerException: ex);
            }
        }

        /// <summary>
        /// Get current Organization mismatch information.
        /// </summary>
        /// <returns>HttpResponseMessage indicating operation status</returns>
        /// <response code="200">Updatation successful</response>
        /// <response code="401">Operation Unauthorized</response>
        [HttpGet]
        [ApiExplorerSettings(IgnoreApi = true)]
        [Route("api/v{version:apiVersion}/OrganizationSanitizationStats")]
        [ProducesResponseType(typeof(OrganizationMismatchInfo), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOrgSanitizationStatsAsync()
        {
            try
            {
                return Ok(await this.deploymentServiceInternal.GetOrganizationMismatchInfoAsync());
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.OrganizationMismatchInfoRetrieval);
            }
        }

        /// <summary>
        /// Remove relationship between course, learning path, group and users, 
        /// where there's a mismatch in organization ID for non-default organizations.
        /// </summary>
        /// <returns>HttpResponseMessage indicating operation status</returns>
        /// <response code="200">Updatation successful</response>
        /// <response code="401">Operation Unauthorized</response>
        [HttpGet]
        [ApiExplorerSettings(IgnoreApi = true)]
        [Route("api/v{version:apiVersion}/OrganizationSanitization")]
        [ProducesResponseType(typeof(OkResult), StatusCodes.Status200OK)]
        public IActionResult SanitizeOrganizationRelationship()
        {
            try
            {
                if (IsMigrationTokenValid())
                {
                    _ = Task.Run(() => this.deploymentServiceInternal.SanitizeOrganizationRelationshipAsync());
                    return Ok();
                }
                else
                {
                    return Unauthorized();
                }
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.OrganizationSanitization);
            }
        }

        /// <summary>
        /// Validates migration token.
        /// </summary>
        /// <returns>True, if validation of token is successful, false otherwise.</returns>
        private bool IsMigrationTokenValid()
        {
            string migrationVerificationToken = HttpContext.Request.Headers["MigrationHeader"];
            byte[] migrationVerificationTokenBytes = Convert.FromBase64String(migrationVerificationToken);
            string decryptedToken = EncryptionHelper.DecryptStringFromBytesAes(migrationVerificationTokenBytes, Encoding.UTF8.GetBytes(Secrets.GetAssessmentsMigrationEncryptionKey()), new byte[16]);
            string migrationToken = Secrets.GetAssessmentsMigrationToken();
            string timestamp = decryptedToken[(decryptedToken.IndexOf('_') + 1) ..];
            string token = decryptedToken.Substring(0, decryptedToken.IndexOf('_'));

            if (Math.Abs((DateTime.Parse(timestamp, CultureInfo.InvariantCulture) - DateTime.UtcNow).TotalSeconds) > 60)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(token) && !string.IsNullOrWhiteSpace(migrationToken) && migrationToken.Equals(token))
            {
                return true;
            }

            return false;
        }
    }
}
