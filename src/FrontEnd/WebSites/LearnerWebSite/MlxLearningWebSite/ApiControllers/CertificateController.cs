// ***********************************************************************
// <copyright file="CertificateController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>All rest API for certificate template related activities</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.API
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Net.Http.Headers;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Certificate Controller
    /// </summary>
    /// <seealso cref="CertificateController"/>
    [ApiController]
    [ApiVersion("1.0")]
    public class CertificateController : BaseController
    {
        /// <summary>
        /// The service layer object for certificate template activities
        /// </summary>
        private readonly ICertificateServiceInternal certificateService;

        /// <summary>
        /// ResourceValidator instance used for validating resources.
        /// </summary>
        private readonly ResourceValidator resourceValidator;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="CertificateController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="certificateService">Certificate service object by DI</param>
        /// <param name="resourceValidator">ResourceValidator instance used for validating resources.</param>
        public CertificateController(
            ILogger<CertificateController> logger, 
            ICertificateServiceInternal certificateService,
            ResourceValidator resourceValidator)
            : base(logger)
        {
            this.certificateService = certificateService;
            this.resourceValidator = resourceValidator;
        }
        #endregion

        #region Public APIs

        /// <summary>
        /// Get all Certificate Templates
        /// </summary>
        /// <returns>List of all certificate templates</returns>
        /// <response code="200">Successful retrieval of all certificate templates</response>
        /// <response code="204">No certificate templates uploaded</response>
        [HttpGet]        
        [Route("api/v{version:apiVersion}/Certificate/Templates")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator + "," + Roles.LearningPathAdministrator)]
        [ProducesResponseType(typeof(List<CertificateTemplate>), StatusCodes.Status200OK)]
        public IActionResult GetAllTemplates()
        {
            try
            {
                List<CertificateTemplate> certificateTemplatesList = this.certificateService.GetAllTemplates();
                if (certificateTemplatesList.Any())
                {
                    return Ok(certificateTemplatesList);
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetAllCertificateTemplates);
            }
        }

        /// <summary>
        /// Get Certificate Template corresponding to provided identifier
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <returns>The required certificate template data</returns>
        /// <response code="200">Successfully retrieval of certificate template metadata</response>
        /// <response code="404">Incorrect template identifier</response>
        [HttpGet]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/Certificate/Template/{templateId:int}")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(CertificateTemplate), StatusCodes.Status200OK)]
        public IActionResult GetTemplate([FromRoute] int templateId)
        {
            Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "get certificate template", Constants.June23ReleaseAPIExpiryDate));
            try
            {
                if (!resourceValidator.DoesExistCertificateTemplate(templateId))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.NotFound,
                        code: ErrorCode.ResourseNotFound.ToString(),
                        message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(templateId), templateId));
                }

                CertificateTemplate certificateTemplate = this.certificateService.GetTemplate(templateId);
                return Ok(certificateTemplate);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetCertificateTemplate);
            }
        }

        /// <summary>
        /// Add a new certificate template
        /// </summary>
        /// <param name="templateData">The template data</param>
        /// <returns>The template identifier of the newly created template</returns>
        /// <response code="201">Successful creation of new template</response>        
        /// <response code="409">Certificate template name is not unique</response>
        [HttpPost]        
        [Route("api/v{version:apiVersion}/Certificate/Template")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
        public IActionResult AddTemplate([FromBody] CertificateTemplate templateData)
        {
            try
            {
                int templateId = this.certificateService.AddTemplate(templateData, HttpContext.GetCurrentUser().Id);
                return StatusCode(StatusCodes.Status201Created, templateId);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddCertificateTemplate);
            }
        }

        /// <summary>
        /// Update a certificate template
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <param name="templateData">The template data</param>
        /// <returns>Response Message with HTTP Status Code</returns>        
        /// <response code="204">Successful update of existing template</response>
        /// <response code="404">Template with given template identifier does not exist</response>
        /// <response code="409">Certificate template name is not unique</response>
        [HttpPut]
        [Route("api/v{version:apiVersion}/Certificate/Template/{templateId:int}")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        public IActionResult UpdateTemplate([FromRoute] int templateId, [FromBody] CertificateTemplate templateData)
        {
            try
            {
                if (!resourceValidator.DoesExistCertificateTemplate(templateId))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.NotFound,
                        code: ErrorCode.ResourseNotFound.ToString(),
                        message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(templateId), templateId));
                }

                templateData.Name = templateData.Name?.Trim();
                this.certificateService.UpdateTemplate(templateId, templateData, HttpContext.GetCurrentUser().Id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.UpdateCertificateTemplate);
            }
        }

        /// <summary>
        /// Delete a certificate template
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <returns>Response message with HTTP Status Code</returns>
        /// <response code="204">Successful deletion of certificate template</response>
        /// <response code="404">Template with given template identifier does not exist</response>
        [HttpDelete]        
        [Route("api/v{version:apiVersion}/Certificate/Template/{templateId:int}")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        public IActionResult DeleteTemplate([FromRoute] int templateId)
        {
            try
            {
                if (!resourceValidator.DoesExistCertificateTemplate(templateId))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.NotFound,
                        code: ErrorCode.ResourseNotFound.ToString(),
                        message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(templateId), templateId));
                }

                this.certificateService.DeleteTemplate(templateId, HttpContext.GetCurrentUser().Id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.DeleteCertificateTemplate);
            }
        }

        /// <summary>
        /// Get preview certificate
        /// </summary>
        /// <param name="templateData">The template data</param>
        /// <returns>The preview certificate url</returns>
        /// <response code="200">Successfully generate certificate preview Url</response>
        /// <response code="400">Invalid template Url or language</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/Certificate/Template/Preview")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPreviewCertificateAsync([FromBody] CertificateTemplate templateData)
        {
            try
            {
                return Ok(await this.certificateService.GetPreviewCertificateAsync(templateData));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetPreviewCertificate);
            }
        }

        /// <summary>
        /// Get all certificates for a user
        /// </summary>
        /// <returns>The list of course and learning path certificates</returns>
        /// <response code="200">Successfully received all certificates</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Certificates")]
        [Authorize]
        [ProducesResponseType(typeof(CertificatesResponseModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCertificatesAsync()
        {
            string contentLanguage = string.Empty;
            if (HttpContext.Request.Headers.ContainsKey(HeaderNames.AcceptLanguage) && !string.IsNullOrWhiteSpace(HttpContext.Request.Headers[HeaderNames.AcceptLanguage]))
            {
                contentLanguage = HttpContext.Request.Headers[HeaderNames.AcceptLanguage].ToString();
            }

            try
            {
                return Ok(await this.certificateService.GetAllCertificatesAsync(HttpContext.GetCurrentUser().Id, contentLanguage));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetAllCertificates);
            }
        }
        #endregion
    }
}
