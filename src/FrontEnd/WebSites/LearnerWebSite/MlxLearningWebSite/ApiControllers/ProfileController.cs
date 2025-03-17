// ***********************************************************************
// <copyright file="ProfileController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.API
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;

    using LocResources;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Azure.KeyVault.Models;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.FrontEnd.Models.ProfileFields.UiV2;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class ProfileController.
    /// </summary>
    /// <seealso cref="BaseController" />
    [ApiController]
    [Authorize]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    public class ProfileController : BaseController
    {
        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly IProfileServiceInternal profileService;

        /// <summary>
        /// New profile field service.
        /// </summary>
        private readonly IProfileService profileServiceV2;

        /// <summary>
        /// AuthorizationManager instance used for authorization.
        /// </summary>
        private readonly AuthorizationManager authorizationManager;

        /// <summary>
        /// Instance of CommonImageHelper class.
        /// </summary>
        private readonly CommonImageHelper imageHelper;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="ProfileController" /> class
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="profileService">Profile service object</param>
        /// <param name="profileServiceV2">New profile field service.</param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        /// <param name="imageHelper">CommonImageHelper object.</param>
        public ProfileController(
            ILogger<ProfileController> logger, 
            IProfileServiceInternal profileService, 
            IProfileService profileServiceV2, 
            AuthorizationManager authorizationManager,
            CommonImageHelper imageHelper)
            : base(logger)
        {
            this.profileService = profileService;
            this.profileServiceV2 = profileServiceV2;
            this.authorizationManager = authorizationManager;
            this.imageHelper = imageHelper;
        }

        #endregion Constructor

        #region Public APIs

        /// <summary>
        /// Update profile picture
        /// </summary>
        /// <returns>IActionResult indicating status of uploaded user profile picture</returns>
        /// <response code="200">Successful update of user profile picture</response>
        /// <response code="400">Unsupported profile picture</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/Profile/Picture")]
        [Consumes(Constants.MultipartFormData)]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public IActionResult UpdateProfilePictureV1()
        {
            IFormFile profileImage = GetFile("profileImageKey");
            if (!imageHelper.IsValidPictureForUpload(profileImage))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorInvalidPicture);
            }

            try
            {
                return Ok(this.profileService.UpdateProfilePicture(HttpContext.GetCurrentUser(), profileImage));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.UpdateUserProfile);
            }
        }

        /// <summary>
        /// Get user profile details
        /// </summary>
        /// <returns>User profile details</returns>
        /// <response code="200">Successful retrieval of user profile details</response>
        [HttpGet]
        [ApiVersion("2.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/Profile")]
        [ProducesResponseType(typeof(ProfileData), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyProfileV2Async()
        {
            try
            {
                Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 2, "getting profile details of a user", Constants.March23ReleaseAPIExpiryDate));

                var callingUser = HttpContext.GetCurrentUser();
                var isSuperAdminOrGroupAdmin = authorizationManager.IsUserInRole(callingUser.RoleBitmask, Roles.SuperAdministrator) || authorizationManager.IsUserInRole(callingUser.RoleBitmask, Roles.GroupAdministrator);
                return Ok(
                    await profileService.GetProfileFieldsValuesUserAsync(
                        HttpContext.GetCurrentUser(),
                        profileServiceV2,
                        isSuperAdminOrGroupAdmin));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetUserProfile);
            }
        }

        /// <summary>
        /// Update user profile details
        /// </summary>
        /// <remarks>
        /// Request sample format -
        /// <code>
        /// {
        ///     "department": "engineering",
        ///     "specialization": "back-end engineering",
        ///     "preferred programming language": "c#"
        /// }
        /// </code>
        /// The keys in the above JSON are the profile field default names
        /// 
        /// The values are the user specified values
        /// </remarks>
        /// 
        /// <returns>IActionResult indicating the update status</returns>
        /// <response code="200">Successful update of user profile details</response>
        /// <response code="400">If any of the validation checks fail</response>
        [HttpPut]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/Profile")]
        public async Task<IActionResult> UpdateAsync()
        {
            try
            {
                ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });

                // TODO: sanray Automatic type conversion JObject is not happening
                string updatedProfileFields = string.Empty;
                using (StreamReader reader = new StreamReader(HttpContext.Request.Body))
                {
                    updatedProfileFields = await reader.ReadToEndAsync();
                }

                var callingUser = HttpContext.GetCurrentUser();
                var isSuperAdminOrGroupAdmin = authorizationManager.IsUserInRole(callingUser.RoleBitmask, Roles.SuperAdministrator) || authorizationManager.IsUserInRole(callingUser.RoleBitmask, Roles.GroupAdministrator);

                await this.profileService.UpdateProfileUserAsync(callingUser, JObject.Parse(updatedProfileFields), profileServiceV2, isSuperAdminOrGroupAdmin);
                Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "updating profile details of a user", Constants.March23ReleaseAPIExpiryDate));
                return Ok(GlobalResource.VB_SuccessMsg);
            }
            catch (JsonReaderException ex)
            {
                return this.HandleFaultResponse(ex, HttpStatusCode.BadRequest, ScenarioTags.UpdateUserProfile);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.UpdateUserProfile);
            }
        }

        /// <summary>
        /// Get user role to decide whether to show the user a control to switch between learner and administrator views
        /// </summary>
        /// <returns>User role</returns>
        /// <response code="412">Precondition failed, if user is not existing</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Profile/Role")]
        [ProducesResponseType(typeof(UserRole), StatusCodes.Status200OK)]
        public IActionResult GetUserRole()
        {
            try
            {
                return Ok(this.profileService.GetUserRole(
                    HttpContext.GetCurrentUser().Id,
                    HttpContext.GetCurrentUserRole()));
            }
            catch (Exception ex)
            {
                // log exception
                return this.HandleFaultResponse(ex, ScenarioTags.GetUserProfile);
            }
        }

        /// <summary>
        /// Gets user profile.
        /// User profile => List of ProfileFiledUnits or ProfileFields + their respective values.
        /// </summary>
        /// <param name="organizationId">Organization id.</param>
        /// <param name="userId">The userId.</param>
        /// <param name="optionsLimit">Number of possible values to be returned for 'SelectTypes'.</param>
        /// <returns>User profile.</returns>
        /// <response code="200">Successful retrieval of user profile.</response>
        /// <response code="403">If user doesn't have access.</response>
        [HttpGet]
        [MapToApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/Organizations/{organizationId:int}/UserProfiles/{userId:int}")]
        [ProducesResponseType(typeof(List<ProfileField>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUserProfileV2Async(
            [Required][FromRoute] int organizationId,
            [Required][FromRoute] int userId,
            [FromQuery] int optionsLimit = 10)
        {
            var callingUser = HttpContext.GetCurrentUser();
            if (!authorizationManager.CanAccessUserProfile(userId, callingUser.Id, callingUser.RoleBitmask))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(userId), userId));
            }

            // TODO Remove hardcoding once org id changes are done.
            organizationId = Constants.DefaultOrganizationId;

            try
            {
                var isSuperAdminOrGroupAdmin = authorizationManager.IsUserInRole(callingUser.RoleBitmask, Roles.SuperAdministrator) || authorizationManager.IsUserInRole(callingUser.RoleBitmask, Roles.GroupAdministrator);
                string userContact = callingUser.Id == userId ? callingUser.EmailAddress : string.Empty;
                var profileFields = await this.profileServiceV2.GetUserProfileAsync(organizationId, userId, callingUser, isSuperAdminOrGroupAdmin, userContact);
                return Ok(Convertor.ToUiProfileFields(logger, profileFields, optionsLimit));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetUserProfile);
            }
        }

        /// <summary>
        /// Update user profile.
        /// User profile => List of ProfileFiledUnits or ProfileFields + their respective values.
        /// </summary>
        /// <param name="organizationId">Organization id.</param>
        /// <param name="userId">The userId.</param>
        /// <param name="profileFieldUnits">User profile.</param>
        /// <param name="optionsLimit">Number of possible values to be returned for 'SelectTypes'.</param>
        /// <returns>User profile.</returns>
        /// <response code="200">Successful update of user profile.</response>
        /// <response code="403">If user doesn't have access.</response>
        [HttpPost]
        [MapToApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/Organizations/{organizationId:int}/UserProfiles/{userId:int}")]
        [ProducesResponseType(typeof(List<ProfileField>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateUserProfileV2Async(
            [FromRoute] int organizationId,
            [FromRoute] int userId,
            [Required][FromBody] List<UiProfileField> profileFieldUnits,
            [FromQuery] int optionsLimit = 10)
        {
            var callingUser = HttpContext.GetCurrentUser();
            if (!authorizationManager.CanAccessUserProfile(userId, callingUser.Id, callingUser.RoleBitmask))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(userId), userId));
            }

            string languageCode = HttpContext.Request.GetTypedHeaders().AcceptLanguage.ToString().Split(',').FirstOrDefault();

            // TODO Remove hardcoding once org id changes are done.
            organizationId = Constants.DefaultOrganizationId;

            try
            {
                var isSuperAdminOrGroupAdmin = authorizationManager.IsUserInRole(callingUser.RoleBitmask, Roles.SuperAdministrator) || authorizationManager.IsUserInRole(callingUser.RoleBitmask, Roles.GroupAdministrator);

                ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });
                var profileFields = await this.profileServiceV2.UpdateUserProfileAsync(
                    organizationId,
                    languageCode,
                    userId,
                    Convertor.ToProfileFields(logger, profileFieldUnits),
                    callingUser,
                    isSuperAdminOrGroupAdmin);

                return Ok(Convertor.ToUiProfileFields(logger, profileFields, optionsLimit));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.UpdateUserProfile);
            }
        }

        /// <summary>
        /// List custom ProfileFields.
        /// </summary>
        /// <param name="organizationId">Organization id.</param>
        /// <param name="optionsLimit">Number of possible values to be returned for 'SelectTypes'.</param>
        /// <returns>List of custom ProfileFields.</returns>
        /// <response code="200">Successful retrieval of custom ProfileFields.</response>
        [HttpGet]
        [MapToApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/Organizations/{organizationId:int}/CustomProfileFields")]
        [ProducesResponseType(typeof(List<ProfileField>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ListCustomProfileFieldsAsync(
            [Required][FromRoute] int organizationId,
            [FromQuery] int optionsLimit = 10)
        {
            // TODO Remove hardcoding once org id changes are done.
            organizationId = Constants.DefaultOrganizationId;

            try
            {
                var profileFields = await this.profileServiceV2.GetCustomProfileFieldsAsync(organizationId);
                return Ok(Convertor.ToUiProfileFields(logger, profileFields, optionsLimit));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetUserProfile);
            }
        }

        /// <summary>
        /// Update custom profile.
        /// </summary>
        /// <param name="organizationId">Organization id.</param>
        /// <param name="uiProfileFields">List of custom UiProfileFiled.</param>
        /// <param name="optionsLimit">Number of possible values to be returned for 'SelectTypes'.</param>
        /// <returns>User profile.</returns>
        /// <response code="200">Successful update of custom ProfileFields.</response>
        [HttpPost]
        [MapToApiVersion("2.0")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [Route("api/v{version:apiVersion}/Organizations/{organizationId:int}/CustomProfileFields")]
        [ProducesResponseType(typeof(List<ProfileField>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpsertCustomProfileFieldsAsync(
            [Required][FromRoute] int organizationId,
            [Required][FromBody] List<UiProfileField> uiProfileFields,
            [FromQuery] int optionsLimit = 10)
        {
            // TODO Remove hardcoding once org id changes are done.
            organizationId = Constants.DefaultOrganizationId;

            try
            {
                var profileFields = await this.profileServiceV2.UpsertCustomProfileFieldsAsync(organizationId, Convertor.ToProfileFields(logger, uiProfileFields), HttpContext.GetCurrentUser(), HttpContext.GetCurrentUserRoles());
                return Ok(Convertor.ToUiProfileFields(logger, profileFields, optionsLimit));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.CustomProfileAdminUpdate);
            }
        }

        /// <summary>
        /// List custom ProfileFields options.
        /// </summary>
        /// <param name="organizationId">Organization id.</param>
        /// <param name="mappingId">ProfileField unique identifier.</param>
        /// <param name="skipToken">Number of options to skip.</param>
        /// <param name="pageSize">Number of options to return.</param>
        /// <param name="associationValue">The value selected for top level profile field if profile field at 'mappingId' is AssociatedSelectType.</param>
        /// <returns>List of string.</returns>
        /// <response code="200">Successful retrieval custom ProfileFields options.</response>
        [HttpGet]
        [MapToApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/Organizations/{organizationId:int}/CustomProfileFields/{mappingId:int}/Options")]
        [ProducesResponseType(typeof(ListOptions), StatusCodes.Status200OK)]
        public async Task<IActionResult> ListCustomProfileFieldsOptionsAsync(
            [Required][FromRoute] int organizationId,
            [Required][FromRoute] int mappingId,
            [Required][FromQuery] int skipToken,
            [Required][FromQuery] int pageSize,
            [FromQuery] string associationValue = default)
        {
            // TODO Remove hardcoding once org id changes are done.
            organizationId = Constants.DefaultOrganizationId;

            try
            {
                return Ok(await this.profileServiceV2.ListCustomProfileFieldsOptionsAsync(organizationId, mappingId, skipToken, pageSize, associationValue));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetUserProfile);
            }
        }

        /// <summary>
        /// Return custom profile field options values in a csv file.
        /// </summary>
        /// <param name="organizationId">Organization id.</param>
        /// <param name="mappingId">ProfileField unique identifier.</param>
        /// <returns>List of string.</returns>
        /// <response code="200">Successful retrieval custom ProfileFields options.</response>
        [HttpGet]
        [MapToApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/Organizations/{organizationId:int}/CustomProfileFields/{mappingId:int}/OptionsFile")]
        [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CustomProfileFieldsOptionsCsvFileAsync(
            [Required][FromRoute] int organizationId,
            [Required][FromRoute] int mappingId)
        {
            // TODO Remove hardcoding once org id changes are done.
            organizationId = Constants.DefaultOrganizationId;

            try
            {
                (string fileName, byte[] content) = await this.profileServiceV2.CustomProfileFieldsOptionsCsvFileAsync(organizationId, mappingId);

                return new FileContentResult(content, "text/csv")
                {
                    FileDownloadName = fileName,
                };
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetUserProfile);
            }
        }

        /// <summary>
        /// Search custom ProfileFields options for a given term.
        /// </summary>
        /// <param name="organizationId">Organization id.</param>
        /// <param name="mappingId">ProfileField unique identifier.</param>
        /// <param name="searchTerm">Search term</param>
        /// <param name="resultCount">Number of search results to return.</param>
        /// <param name="associationValue">The value selected for top level profile field if profile field at 'mappingId' is AssociatedSelectType</param>
        /// <returns>List of string.</returns>
        /// <response code="200">Successful retrieval custom ProfileFields options.</response>
        [HttpGet]
        [MapToApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/Organizations/{organizationId:int}/CustomProfileFields/{mappingId:int}/Search")]
        [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
        public async Task<IActionResult> SearchCustomProfileFieldsOptionsAsync(
            [Required][FromRoute] int organizationId,
            [Required][FromRoute] int mappingId,
            [Required][FromQuery] string searchTerm,
            [FromQuery] int resultCount = 10,
            [FromQuery] string associationValue = default)
        {
            // TODO Remove hardcoding once org id changes are done.
            organizationId = Constants.DefaultOrganizationId;
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(searchTerm)));
            }

            try
            {
                return Ok(await this.profileServiceV2.SearchSelectTypeProfileFieldOptionsAsync(organizationId, mappingId, searchTerm, resultCount, associationValue));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetUserProfile);
            }
        }

        /// <summary>
        /// Get data type standard formats and their validation regex.
        /// </summary>
        /// <param name="dataType">Supported data types.</param>
        /// <returns>List of string.</returns>
        /// <response code="200">Successful retrieval custom ProfileFields options.</response>
        [HttpGet]
        [MapToApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/TextfieldDataType/{dataType}/StandardFormat")]
        [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
        public IActionResult GetStandardFormats(
            [Required][FromRoute] string dataType)
        {
            try
            {
                return Ok(this.profileServiceV2.DataTypeStandardFormats(dataType));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetUserProfile);
            }
        }

        #endregion Public APIs
    }
}
