// ***********************************************************************
// <copyright file="UserController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Implementation of all rest API's related to user</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.API
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Text;
    using System.Threading.Tasks;
    using CsvHelper.Configuration;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.FrontEnd.CustomFilter;
    using Microsoft.Learning.Mlx.FrontEnd.Models.Users.V1;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Users;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;

    using Newtonsoft.Json;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class UserController. Has all API's related to user.
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    public class UserController : BaseController
    {
        /// <summary>
        /// class for user csv file
        /// </summary>
        public class UsersCsvFile
        {
            /// <summary>
            /// For uploading users csv file
            /// </summary>
            public IFormFile formFile { get; set; }
        }

        /// <summary>
        /// Csv document attachment name
        /// </summary>
        private const string CsvDoc = "CsvDoc";

        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly IUserServiceInternal userService;

        /// <summary>
        /// Organization service.
        /// </summary>
        private readonly IOrganizationServiceInternal organizationService;

        /// <summary>
        /// User view model to user dto mapper.
        /// </summary>
        private readonly UpsertUserMapper userMapper;

        /// <summary>
        /// User contact migration mapper.
        /// </summary>
        private readonly UserContactMigrationCsvMapper userContactMigrationMapper;        

        /// <summary>
        /// AuthorizationManager instance used for authorization.
        /// </summary>
        private readonly AuthorizationManager authorizationManager;

        /// <summary>
        /// ResourceValidationHelper instance used for validating resources.
        /// </summary>
        private readonly ResourceValidator resourceValidator;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="UserController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="userService">User service object injected by DI</param>
        /// <param name="organizationService">DI: Organization service.</param>
        /// <param name="userMapper">User view model to user dto mapper.</param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        /// <param name="resourceValidator">ResourceValidationHelper instance used for validating resources.</param>
        /// <param name="userContactMigrationMapper">UserContactMigrationCsvMapper instance used for migrating users.</param>
        public UserController(
            ILogger<UserController> logger, 
            IUserServiceInternal userService, 
            IOrganizationServiceInternal organizationService, 
            UpsertUserMapper userMapper, 
            AuthorizationManager authorizationManager,
            ResourceValidator resourceValidator,
            UserContactMigrationCsvMapper userContactMigrationMapper)
            : base(logger)
        {
            this.userService = userService;
            this.organizationService = organizationService;
            this.userMapper = userMapper;
            this.authorizationManager = authorizationManager;
            this.resourceValidator = resourceValidator;
            this.userContactMigrationMapper = userContactMigrationMapper;
        }
        #endregion

        #region Public APIs

        /// <summary>
        /// Update user's contact.
        /// </summary>
        /// <remarks>
        /// Sample json:
        /// <code>
        ///     POST
        ///     {
        ///         currentContact: "test@gmail.com",
        ///         newContact: "janedoe@gmail.com"
        ///     }
        /// </code>
        /// </remarks>
        /// <param name="userContacts">Current contact and the contact which is supposed to replace the current contact of the user.</param>
        /// <returns>IActionResult indicating status for user contact update.</returns>
        /// <response code="204">Successful addition/updation of users.</response>
        /// <response code="400">Bad Request.</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/users/contact")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        [Consumes(Commons.Constants.ApplicationJson)]
        [ValidateModel]
        public async Task<IActionResult> UpdateUserContactAsync([FromBody] UserContactDataHolder userContacts)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userContacts.CurrentContact))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorInvalidRequestBodyAttribute, nameof(userContacts.CurrentContact)));
                }

                if (string.IsNullOrWhiteSpace(userContacts.NewContact))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorInvalidRequestBodyAttribute, nameof(userContacts.NewContact)));
                }

                // Convert the user contacts to lower case
                userContacts.CurrentContact = userContacts.CurrentContact.ToLower();
                userContacts.NewContact = userContacts.NewContact.ToLower();

                if (!(await resourceValidator.DoesExistUserAsync(userContacts.CurrentContact)))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.NotFound,
                        code: ErrorCode.ResourseNotFound.ToString(),
                        message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(userContacts.CurrentContact), userContacts.CurrentContact));
                }

                if (await resourceValidator.DoesExistUserAsync(userContacts.NewContact))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.Conflict,
                        code: ErrorCode.Conflict.ToString(),
                        message: ErrorResource.ErrorUserContactPreexists);
                }

                this.userService.UpdateUserContact(userContacts);
                return this.NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.UpdateUserContact);
            }
        }

        /// <summary>
        /// Get list of users with email address, first name or last name matching the search term.
        /// </summary>
        /// <remarks>
        /// Changes
        /// 1. This api now accepts 1 additional query parameters 'orgId'
        /// 
        ///     a. Pass this parameter to search users in the organization identified by orgId.
        ///      
        ///     b. In case users already exist.They will move to the selected organization.
        ///      
        /// 2. Only super admins can get/search users from any organization.
        /// 3. Organization admin can get/search users only on those organization where they have admin rights.
        /// </remarks>
        /// <param name="orgId">Identifier of organization in which user needs to be searched.</param>
        /// <param name="searchTerm">Search term</param>
        /// <returns>IActionResult with list of users</returns>
        /// <response code="200">Successful retrieval of user search result(s) that matches search term</response>
        /// <response code="400">If user search term is less than 3</response>
        /// <response code="403">If user doesn't have required permission</response>
        /// <response code="404">The organization doesn't exist</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/users")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.LearningPathAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(List<MlxUser>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAsync(
            [FromQuery] int? orgId,
            [FromQuery] [Required] string searchTerm)
        {
            var callingUser = this.HttpContext.GetCurrentUser();
            searchTerm = searchTerm.Trim();

            // Make sure user search term length is 3 or more
            if (searchTerm.Length < SAL.Constants.MinimumSearchQueryLength)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorInvalidUserSearch);
            }

            // Check if org exists by given org id.
            if (orgId.HasValue)
            {
                if (!resourceValidator.DoesExistOrganization(orgId.Value))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.NotFound,
                        code: ErrorCode.ResourseNotFound.ToString(),
                        message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(orgId), orgId.Value));
                }

                if (!(await authorizationManager.CanPerformOrganizationAdminOperationsAsync(orgId.Value, callingUser.EmailAddress, HttpContext.GetCurrentUserRoles())))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.Forbidden,
                        code: ErrorCode.Forbidden.ToString(),
                        message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(orgId), orgId.Value));
                }

                return Ok(this.userService.SearchUsersInAnOrganization(orgId.Value, searchTerm));
            }

            // If org id is not passed search in all organizations.
            // Check if api caller is super admin. Only super admin can search for users in all the organizations.
            if (!authorizationManager.IsUserInRole(callingUser.RoleBitmask, Roles.SuperAdministrator))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: ErrorResource.ErrorPermissionDeniedForOperation);
            }

            return Ok(this.userService.SearchUsers(searchTerm, callingUser));
        }

        /// <summary>
        /// Delete users with the Ids specified in the request body
        /// </summary>
        /// <remarks>
        /// Sample request:
        ///     DELETE
        /// <code>
        ///     {
        ///        "Ids": [
        ///           1045
        ///        ]
        ///     }
        /// </code>
        /// </remarks>
        /// <param name="usersToDelete">Data holder for user identifiers</param>
        /// <returns>IActionResult indicating status for users deletion</returns>
        /// <response code="204">Successful deletion</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/users")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        public async Task<IActionResult> DeleteUsersAsync([FromBody] UserIdDataHolder usersToDelete)
        {
            try
            {
                ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });
                await this.userService.DeleteUsersAsync(HttpContext.GetCurrentUser().Id, usersToDelete.Ids);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.DeleteUsers);
            }
        }

        /// <summary>
        /// Get progress details for all users
        /// </summary>
        /// <returns>IActionResult with user progress JSON file download</returns>
        /// <response code="200">Successful download of user progress json file</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/users/progress")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        public IActionResult ExportProgress()
        {
            try
            {
                string content = JsonConvert.SerializeObject(this.userService.ExportAllUsersProgress());
                return File(Encoding.UTF8.GetBytes(content), "application/octet-stream", "users-progress.json");
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.ExportProgress);
            }
        }

        /// <summary>
        /// Upload file containing progress details, validate data and import the same
        /// </summary>
        /// <returns>IActionResult indicating status for uploading user progress JSON file</returns>
        /// <response code="202">Successfully uploaded progress details file</response>
        /// <response code="400">Invalid file MIME type or JSON data format</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/users/progress")]
        [Consumes(Constants.MultipartFormData)]
        [Authorize(Roles = Roles.SuperAdministrator)]
        public async Task<IActionResult> ImportProgressAsync()
        {
            try
            {
                ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });
                await this.userService.ImportUsersProgressAsync(Request.Form.Files, HttpContext.GetCurrentUser().Id);
                return Accepted();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.ImportProgress);
            }
        }

        /// <summary>
        /// Update the Organization Identifier for the user.
        /// </summary>
        /// <remarks>
        /// Sample request Body
        /// <code>
        /// {
        ///     "userContact":"+91 1048523706",
        ///     "organizationName": "Drivers | Laos"
        /// }
        /// </code>
        /// </remarks>
        /// <param name="organizationDataHolder">Data holder for organizations name and user contact.</param>
        /// <returns>Response Message with HTTP status code.</returns>
        /// <response code="204">the organization identifier has been updated successfully.</response>
        /// <response code="403">If the admin user doesn't have access to update organization identifier of the user.</response>
        /// <response code="404">The user or the organization does not exist.</response>
        [HttpPut]
        [Route("api/v{version:apiVersion}/user/organization")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        [Consumes(Commons.Constants.ApplicationJson)]
        public async Task<IActionResult> UpdateUserOrganizationAsync([FromBody] UserOrganizationDataHolder organizationDataHolder)
        {
            if (!(await resourceValidator.DoesExistUserAsync(organizationDataHolder.UserContact)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(organizationDataHolder.UserContact), organizationDataHolder.UserContact));
            }

            if (!resourceValidator.DoesExistOrganization(organizationDataHolder.OrganizationName))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(organizationDataHolder.OrganizationName), organizationDataHolder.OrganizationName));
            }

            try
            {
                await this.userService.UpdateUserOrganizationAsync(organizationDataHolder.UserContact, organizationDataHolder.OrganizationName, HttpContext.GetCurrentUser().Id);
                return this.StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.ErrorUpdatingUserOrganization);
            }
        }

        /// <summary>
        /// Get groups for the user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns groups for the user</returns>
        /// <response code="200">Groups for a user received successfully.</response>
        /// <response code="404">If the user Identifier is not proper.</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/users/{userId:int}/groups")]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> GetUserGroupsAsync([FromRoute] int userId)
        {
            if (!resourceValidator.DoesExistUser(userId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(userId), userId));
            }

            try
            {
                return Ok(await this.userService.GetUserGroupsAsync(userId));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetUserGroups);
            }
        }

        /// <summary>
        /// Get learning paths for the user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns learning paths for the user</returns>
        /// <response code="200">Learning paths for a user received successfully.</response>
        /// <response code="404">If the user Identifier is not proper.</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/users/{userId:int}/learningpaths")]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> GetUserLearningPathsAsync([FromRoute] int userId)
        {
            if (!resourceValidator.DoesExistUser(userId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(userId), userId));
            }

            try
            {
                return Ok(await this.userService.GetUserLearningPathsAsync(userId));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetLearningPaths);
            }
        }
        #endregion

        #region API Get user by contact

        /// <summary>
        /// Fetches details for the user with the given contact details.
        /// </summary>
        /// <remarks>
        /// All admins can call the api.
        /// </remarks>
        /// <param name="contact">Contact detail for the user.</param>
        /// <returns>User detail for the user with the given contact detail</returns>
        /// <response code="200">Groups for a user received successfully.</response>
        /// <response code="404">If the user with given contact details is not present.</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/users/GetByContact")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.LearningPathAdministrator + "," + Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(MlxUser), StatusCodes.Status200OK)]
        [Consumes(Constants.ApplicationJson)]
        public async Task<IActionResult> GetUserByContactAsync([FromBody][Required] string contact)
        {
            if (!(await resourceValidator.DoesExistUserAsync(contact)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(contact), contact));
            }

            try
            {
                return Ok(await this.userService.GetUserByContactAsync(contact));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetUserByContact);
            }
        }
        #endregion

        #region API to verify if user exists by contact

        /// <summary>
        /// Fetches if the user with the given contact exists.
        /// </summary>
        /// <remarks>
        /// Any authorized user of CT can call this API.
        /// </remarks>
        /// <param name="contact">Contact detail for the user.</param>
        /// <returns>User detail for the user with the given contact detail</returns>
        /// <response code="200">Groups for a user received successfully.</response>
        /// <response code="404">If the user with given contact details is not present.</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/users/VerifyByContact")]
        [Authorize]
        [ProducesResponseType(typeof(MlxUser), StatusCodes.Status200OK)]
        [Consumes(Constants.ApplicationJson)]
        public async Task<IActionResult> VerifyByContactAsync([FromBody][Required] string contact)
        {
            if (!(await resourceValidator.DoesExistUserAsync(contact)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(contact), contact));
            }

            return Ok(true);
        }
        #endregion

        #region API to check user's migration status

        /// <summary>
        /// Check if the user is migrated
        /// </summary>
        /// <param name="contact">The contact of user</param>
        /// <returns>Migration status of the user</returns>
        /// <response code="200">The migration status of the user</response>
        /// <response code="404">If the user with given email address is not present.</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/users/{contact}/migrated")]
        [Authorize]
        public async Task<IActionResult> GetUsersMigrationStatusAsync([FromRoute] string contact)
        {
            if (!await resourceValidator.DoesExistUserAsync(contact))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(contact), contact));
            }

            return Ok(await this.userService.GetUsersMigrationStatusAsync(contact));
        }     

        #endregion

        #region API to migrate user's contact

        /// <summary>
        /// Migrate user's contact from phone auth to email based
        /// </summary>
        /// <param name="contactMigrationMapping">The contact migration details of user</param>
        /// <returns>Migration status of the user</returns>
        /// <response code="200">Successfull migration of user.</response>
        /// <response code="404">user with oldcontact is not present.</response>
        /// <response code="409">user is already migrated.</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/users/migrate")]
        [Authorize]
        public async Task<IActionResult> MigrateUsersContactAsync([FromBody] ContactMigrationMapping contactMigrationMapping)
        {
            if (!await resourceValidator.DoesExistUserAsync(contactMigrationMapping.OldContact))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(contactMigrationMapping.OldContact), contactMigrationMapping.OldContact));
            }

            ContactMigrationMapping mapping = await this.userService.GetUsersMigrationStatusAsync(contactMigrationMapping.NewContact);

            if (mapping != null)
            {
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.Conflict,
                        code: ErrorCode.Conflict.ToString(),
                        message: string.Format(ErrorResource.ErrorUserContactPreexists, nameof(contactMigrationMapping.OldContact), contactMigrationMapping.OldContact));
                }
            }
            else
            {
                int userId = this.HttpContext.GetCurrentUser().Id;
                return Ok(await this.userService.MigrateUsersContactAsync(contactMigrationMapping, userId));
            }
        }

        #endregion

        #region API Bulk add/update users

        /// <summary>
        /// Add/Update users.
        /// </summary>
        /// <remarks>
        /// Accepts
        ///   
        /// Multi part form data
        /// <para>
        ///   
        ///     - Json array of user contacts.
        ///       Sample format: ["user_contact", "user_contact", "user_contact"]
        /// </para>
        /// <para>
        /// 
        ///     - Csv file of users. CSV file should be attached to request with filename as "CsvDoc".
        ///       Sample format can be downloaded from 'Bulk upload Users' pop up.
        /// </para>
        /// 
        /// <para>
        ///   Json
        ///   
        ///     - List of user view models.
        ///     
        ///       Sample format:
        ///       
        ///       {
        ///         "users": [
        ///           {
        ///             "countryCode": "91",
        ///             "contact": "4321000007",
        ///             "firstName": "FN-07",
        ///             "lastName": "LN-07",
        ///             "customProfilefields": {
        ///               "Textfield": "1",
        ///               "Multiselect": "MS01"
        ///             }
        ///           },
        ///           {
        ///             "countryCode": "91",
        ///             "contact": "4321000008",
        ///             "firstName": "FN-08",
        ///             "lastName": "LN-08",
        ///             "customProfilefields": {
        ///               "Dropdown": "DD01",
        ///               "Multiselect": "MS01;MS02"
        ///             }
        ///           },
        ///           {
        ///             "countryCode": "91",
        ///             "contact": "4321000009",
        ///             "firstName": "FN-08",
        ///             "lastName": "LN-08",
        ///             "customProfilefields": {
        ///               "Textfield": "1",
        ///               "Dropdown": "DD01",
        ///               "Multiselect": ["MS01","MS02","MS03"]
        ///             }
        ///           }
        ///         ]
        ///       }
        /// </para>
        /// Changes
        /// 1. This api now accepts 4 additional query parameters
        /// 
        ///     1.1. orgId
        ///     
        ///       1.1.1. Pass this parameter to create users in the organization identified by orgId.
        ///       
        ///       1.1.2. In case users already exist.They will move to the selected organization.
        ///     
        ///     1.2. orgName
        ///     
        ///       1.2.1. Pass this parameter to create users in the organization identified by orgName.
        ///       
        ///       1.2.2. In case users already exist.They will move to the selected organization.
        ///     
        ///     1.3. errorLimit
        ///   
        ///       1.3.1. Pass the parameter to stop further processing if number of exception encountered by the system is equal to ‘errorLimit’. 
        ///              errorLimit default to 10
        ///        
        ///     1.4. 'isAsync'
        ///   
        ///       1.4.1. Default value is isAsync is set to true. Which indicates actual user addition and updation will be done asynchronously.
        ///              Users data validation is done synchronously, actual users creation and updation is done asynchronously.
        ///              Explicitly pass isAsync=false to call user addition and updation synchronously.
        ///      
        /// 2. In case both orgId and orgName are missing. It is assumed that users are being added to default organization.Organization id = 1.
        /// 3. In case both orgId and orgName are passed preference will be given to orgId.
        /// 4. Error response has been updated to new format.
        /// 5. Only super admins can create/update users in any organization.
        /// 6. Organization admin can create/updated users only on those organization where they have admin rights.
        /// </remarks>
        /// /// <param name="usersCsvFile">Optional Parameter: UserCsvFile which needs to be uploaded.</param>
        /// <param name="orgId">Optional Parameter: Organization id to which user is being moved.</param>
        /// <param name="orgName">Optional Parameter: Organization name to which user is being moved.</param>
        /// <param name="isAsync">Optional Parameter: Flag to indicate whether the operation should be done asynchronously or not. Defaults to true.</param>
        /// <param name = "errorLimit" >Optional Parameter: After encountering 'errorLimit' number of errors. Stop processing. Defaults to 10.</param>
        /// <returns>IActionResult indicating status for user addition/updation.</returns>
        /// <response code="204">Successful addition/updation of users.</response>
        /// <response code="400">If content type isn't provided.</response>
        /// <response code="404">The organization doesn't exists.</response>
        /// <response code="403">The user doesn't have required permissions.</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/users")]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        [Consumes(Constants.MultipartFormData, Constants.ApplicationJson)]
        public async Task<IActionResult> AddOrUpdateUsersAsync(
            [FromForm] UsersCsvFile usersCsvFile,
            [FromQuery] int? orgId,
            [FromQuery] string orgName,
            [FromQuery] bool isAsync = true,
            [FromQuery] int errorLimit = 10)
        {
            var currentUser = HttpContext.GetCurrentUser();

            // TODO: Content type should be required header and must be enforced by the framework. 
            if (string.IsNullOrWhiteSpace(Request.ContentType))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorContentHeaderRequired);
            }

            if (orgId.HasValue && !resourceValidator.DoesExistOrganization(orgId.Value))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(orgId), orgId.Value));
            }

            if (!orgId.HasValue && !string.IsNullOrWhiteSpace(orgName) && !resourceValidator.DoesExistOrganization(orgName))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(orgName), orgName));
            }

            // Check if user can call this api.
            // Allowed roles: SuperAdmin or OrgAdmin
            if (orgId.HasValue && !(await authorizationManager.CanPerformOrganizationAdminOperationsAsync(orgId.Value, currentUser.EmailAddress, HttpContext.GetCurrentUserRoles())))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(orgId), orgId.Value));
            }

            if (!orgId.HasValue && !string.IsNullOrWhiteSpace(orgName) && !(await authorizationManager.CanPerformOrganizationAdminOperationsAsync(orgName, currentUser.EmailAddress, HttpContext.GetCurrentUserRoles())))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(orgName), orgName));
            }

            var organizationId = orgId.HasValue ? orgId.Value : -1;
            if (organizationId == -1)
            {
                if (string.IsNullOrWhiteSpace(orgName)) 
                {
                    organizationId = Constants.DefaultOrganizationId;
                }
                else
                {
                    organizationId = this.organizationService.FindOrganizationByName(orgName).Id;
                }
            }

            var userDtos = new List<UserDto>();
            switch (Request.ContentType)
            {
                // MultipartFormData can be passed as
                //   List of contacts.
                //   Csv file.
                case string cType when cType.Contains(Constants.MultipartFormData):
                    // Reading list of contacts and convert to user dtos.
                    userDtos.AddRange(ContactsToListOfUserDtos(errorLimit));
          
                    // Read csv file and convert to user dtos.
                    userDtos.AddRange(await CsvToListOfUserDtoAsync(usersCsvFile, organizationId, errorLimit));

                    break;
                case Constants.ApplicationJson:

                    // Read json view model and convert to user dtos.
                    userDtos.AddRange(await VmToListOfUserDtosAsync(organizationId, errorLimit));

                    break;
                default:
                    throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorUnsupportedMediaType);
            }

            if (!userDtos.Any())
            {
                throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.ErrorEmptyUserList);
            }

            ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });
            //// This is either through form data or csv file.
            await this.userService.UpsertUsersAsync(
               organizationId,
               userDtos,
               currentUser.Id,
               isAsync,
               errorLimit);

            return NoContent();
        }

        /// <summary>
        /// Migrate user contacts.
        /// </summary>
        /// <remarks>
        /// Accepts
        ///   
        /// Multi part form data
        /// <para>
        /// 
        ///     - Csv file of user contact mapping. CSV file should be attached to request with filename as "CsvDoc".
        /// </para>
        /// </remarks>
        /// /// <param name="usersCsvFile">Optional Parameter: UserCsvFile which needs to be uploaded.</param>
        /// <param name = "errorLimit" >Optional Parameter: After encountering 'errorLimit' number of errors. Stop processing. Defaults to 10.</param>
        /// <returns>IActionResult indicating status for user contact migration.</returns>
        /// <response code="204">Successful migration of users.</response>
        /// <response code="400">If content type isn't provided.</response>
        /// <response code="403">The user doesn't have required permissions.</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/users/migrateContacts")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [Consumes(Constants.MultipartFormData, Constants.ApplicationJson)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> MigrateUserContactsAsync(
            [FromForm] UsersCsvFile usersCsvFile,
            [FromQuery] int errorLimit = 10)
        {
            if (string.IsNullOrWhiteSpace(Request.ContentType) || !Request.ContentType.Contains(Constants.MultipartFormData))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorInvalidContentTypeHeader);
            }

            var userContactMigrationDtos = new List<UserContactMigrationDto>();
            userContactMigrationDtos.AddRange(await CsvToListOfUserContactMigrationDtoAsync(usersCsvFile, errorLimit));
            if (!userContactMigrationDtos.Any())
            {
                throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.ErrorEmptyUserList);
            }
    
            ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });
            await this.userService.MigrateUserContactsAsync(userContactMigrationDtos, HttpContext.GetCurrentUser().Id, errorLimit);
            return NoContent();
        }
        #endregion
        #region Bulk add/update users - Private

        private List<UserDto> ContactsToListOfUserDtos(int errorLimit)
        {
            // TODO deprecate and promote using create user through json.
            var contacts = this.HttpContext.Request.Form["Contacts"].ToString();

            try
            {
                return userMapper.ToUserDtos(contacts, errorLimit);
            }
            catch (Exception exp)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.UserContactsValidationFailed,
                    innerException: exp);
            }
        }

        private async Task<List<UserDto>> CsvToListOfUserDtoAsync(UsersCsvFile inputFile, int orgId, int errorLimit)
        {
            // Read file in memory.
            // Pass the memory stream to application layer.
            // In application layer validate and convert csv file to user dtos.
            IFormFile usersCsvFile = null;
            if (inputFile.formFile == null)
            {
                usersCsvFile = this.GetFile(CsvDoc);
            }
            else
            {
                usersCsvFile = inputFile.formFile;
            }

            // IFormFile usersCsvFile = inputFile?.formFile ?? this.GetFile(CsvDoc);

            // If file exists than if should not be empty.
            // Note sure if we are going to encounter this case.
            // Keeping original check.
            if (usersCsvFile != null && usersCsvFile.Length <= 0)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: LocResources.GlobalResource.Serv_Impl_CsvParser_ErNoContent,
                    target: "CsvFile");
            }
            else if (usersCsvFile != null)
            {
                try
                {
                    return await userMapper.ToUserDtosAsync(orgId, usersCsvFile, errorLimit);
                }
                catch (Exception exp)
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.UserCsvValidationFailed,
                        innerException: exp);
                }
            }

            return new List<UserDto>();
        }

        private async Task<List<UserDto>> VmToListOfUserDtosAsync(int orgId, int errorLimit)
        {
            string usersJson = string.Empty;
            using (StreamReader reader = new StreamReader(this.HttpContext.Request.Body))
            {
                usersJson = await reader.ReadToEndAsync();
            }

            if (string.IsNullOrWhiteSpace(usersJson))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.EmptyRequestBody,
                    target: "RequestBody");
            }

            try
            {
                return await userMapper.ToUserDtosAsync(
                    orgId, JsonConvert.DeserializeObject<UpsertUserVm>(usersJson), errorLimit);
            }
            catch (Exception exp)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.UserJsonValidationFailed,
                    innerException: exp);
            }
        }

        private async Task<List<UserContactMigrationDto>> CsvToListOfUserContactMigrationDtoAsync(UsersCsvFile inputFile, int errorLimit)
        {
            // Read file in memory & pass the memory stream to application layer.
            // In application layer validate and convert csv file to dtos.
            IFormFile usersCsvFile = inputFile?.formFile ?? this.GetFile(CsvDoc);

            // If file exists than if should not be empty.
            if (usersCsvFile != null && usersCsvFile.Length <= 0)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: LocResources.GlobalResource.Serv_Impl_CsvParser_ErNoContent,
                    target: "CsvFile");
            }
            else if (usersCsvFile != null)
            {
                try
                {
                    return await userContactMigrationMapper.ToUserContactMigrationDtosAsync(usersCsvFile, errorLimit);
                }
                catch (Exception exp)
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.UserCsvValidationFailed,
                        innerException: exp);
                }
            }

            return new List<UserContactMigrationDto>();
        }
        #endregion
    }
}
