// ***********************************************************************
// <copyright file="GroupController.cs" company="Microsoft Corporation">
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
    using System.Net;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.FrontEnd.Helpers;
    using Microsoft.Learning.Mlx.FrontEnd.Models.Users.V1;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.Models.Users;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using Microsoft.Net.Http.Headers;

    using Newtonsoft.Json;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class GroupController
    /// </summary>
    /// <seealso cref="BaseController" />
    [ApiController]
    [ApiVersion("1.0")]
    public class GroupController : BaseController
    {
        /// <summary>
        /// class for user csv file
        /// </summary>
        public class GroupUsersCsvFile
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
        private readonly IGroupServiceInternal groupService;

        /// <summary>
        /// Organization service.
        /// </summary>
        private readonly IOrganizationServiceInternal organizationService;

        /// <summary>
        /// Injected in the constructor.
        /// </summary>
        private readonly ILearningPathAdminServiceInternal learningPathAdminService;

        /// <summary>
        /// User view model to user dto mapper.
        /// </summary>
        private readonly UpsertUserMapper userMapper;

        /// <summary>
        /// AuthorizationManager instance used for authorization.
        /// </summary>
        private readonly AuthorizationManager authorizationManager;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupController" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="groupService">The group service</param>
        /// <param name="organizationService">DI: Organization service.</param>
        /// <param name="learningPathAdminService">Instance of ILearningPathAdminServiceInternal</param>
        /// <param name="userMapper">User view model to user dto mapper.</param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        public GroupController(
            ILogger<GroupController> logger,
            IGroupServiceInternal groupService,
            IOrganizationServiceInternal organizationService,
            ILearningPathAdminServiceInternal learningPathAdminService,
            UpsertUserMapper userMapper,
            AuthorizationManager authorizationManager)
            : base(logger)
        {
            this.groupService = groupService;
            this.organizationService = organizationService;
            this.learningPathAdminService = learningPathAdminService;
            this.userMapper = userMapper;
            this.authorizationManager = authorizationManager;
        }
        #endregion

        #region Public APIs

        /// <summary>
        /// Get the groups belonging to administrator
        /// </summary>
        /// <returns>Http Response Message</returns>
        /// <response code="200">Successful retrieval of groups belonging to administrator</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Groups")]
        [ProducesResponseType(typeof(List<GroupInfo>), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public IActionResult GetGroupsBelongingToAdmin()
        {
            try
            {
                return Ok(this.groupService.GetGroupsBelongingToAdmin());
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetAdminGroups);
            }
        }

        /// <summary>
        /// Get the groups belonging to administrator
        /// </summary>
        /// <param name="searchTerm">Optional search term</param>
        /// <returns>Http Response Message</returns>
        /// <response code="200">Successful retrieval of groups belonging to administrator</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Groups/Search")]
        [ProducesResponseType(typeof(List<GroupInfo>), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> SearchGroupsForAdminAsync([FromQuery] string searchTerm)
        {
            try
            {
                List<GroupInfo> groupInfo = await this.groupService.GetSearchGroupsForAdminAsync(this.HttpContext.GetCurrentUser(), searchTerm);
                return Ok(groupInfo);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetAdminGroups);
            }
        }

        /// <summary>
        /// Get learners performance data for specified group and provide optional search among those learners
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <param name="offset">The offset</param>
        /// <param name="searchTerm">Optional search term</param>
        /// <returns>Return grid of learners performance for specified group</returns>
        /// <response code="200">Successful retrieval of learners performance data for specified group</response>
        /// <response code="403">User don't have permission to perform operation</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Groups/{groupId}/learners")]
        [ProducesResponseType(typeof(UserInfoModel), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public IActionResult GetGroupLearnersWithSearch(int groupId, int offset, string searchTerm = null)
        {
            try
            {
                searchTerm = searchTerm?.Trim();
                if (!string.IsNullOrWhiteSpace(searchTerm) && (searchTerm.Length < SAL.Constants.MinimumSearchQueryLength || searchTerm.Length > SAL.Constants.MaximumSearchQueryLength))
                {
                    throw new SangamException(ErrorResource.ErrorInvalidUserSearch, ErrorResourceCode.ErrorInvalidUserSearch, HttpStatusCode.PreconditionFailed, Severity.Minor);
                }

                return Ok(this.groupService.GetGroupLearnerPerformanceGrid(groupId, searchTerm, offset));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetGroupLearners);
            }
        }

        /// <summary>
        /// Get learners performance data for specified group and course and provide optional search among those learners
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <param name="courseId">Course identifier</param>
        /// <param name="offset">The offset</param>
        /// <param name="searchTerm">Optional search term</param>
        /// <returns>Return grid of learners performance for specified group and course</returns>
        /// <response code="200">Successful retrieval of learners performance data for specified group and course</response>
        /// <response code="403">User don't have permission to perform operation</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/groups/{groupId}/courses/{courseId}/learners")]
        [ProducesResponseType(typeof(UserInfoModel), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public IActionResult GetGroupLearnersInCourseWithSearch(int groupId, int courseId, int offset, string searchTerm = null)
        {
            try
            {
                searchTerm = searchTerm?.Trim();
                if (!string.IsNullOrWhiteSpace(searchTerm) && (searchTerm.Length < SAL.Constants.MinimumSearchQueryLength || searchTerm.Length > SAL.Constants.MaximumSearchQueryLength))
                {
                    throw new SangamException(ErrorResource.ErrorInvalidUserSearch, ErrorResourceCode.ErrorInvalidUserSearch, HttpStatusCode.PreconditionFailed, Severity.Minor);
                }

                return Ok(this.groupService.GetGroupLearnerPerformanceGridInCourse(groupId, courseId, searchTerm, offset));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetGroupLearners);
            }
        }

        /// <summary>
        /// Add the group
        /// </summary>
        /// <param name="groupData">Group meta data</param>
        /// <returns>Return group info of added group</returns>
        /// <response code="201">Successful creation of the group</response>
        /// <response code="400">Invalid group data</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/Groups")]
        [ProducesResponseType(typeof(GroupInfo), StatusCodes.Status201Created)]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public IActionResult AddGroup(GroupMetadata groupData)
        {
            try
            {
                return StatusCode(StatusCodes.Status201Created, this.groupService.AddGroup(groupData));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddGroup);
            }
        }

        /// <summary>
        /// Update the group
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <param name="groupData">Group meta data</param>
        /// <returns>Http Response Message</returns>
        /// <response code="204">Successful update</response>
        /// <response code="403">User don't have permission to perform operation</response>
        [HttpPut]
        [Route("api/v{version:apiVersion}/Groups/{groupId}")]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public IActionResult UpdateGroup(int groupId, GroupMetadata groupData)
        {
            try
            {
                this.groupService.UpdateGroup(groupId, groupData);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.UpdateGroup);
            }
        }

        /// <summary>
        /// Delete the group
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <returns>Http Response Message</returns>
        /// <response code="204">Successful delete</response>
        /// <response code="403">User don't have permission to perform operation</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/Groups/{groupId}")]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> DeleteGroupAsync(int groupId)
        {
            try
            {
                await this.groupService.DeleteGroupAsync(groupId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.DeleteGroup);
            }
        }

        /// <summary>
        /// Remove the users from a group
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <param name="usersToRemove">List of user identifiers to be removed</param>
        /// <returns>Http Response Message</returns>
        /// <response code="204">Successful delete</response>
        /// <response code="403">User don't have permission to perform operation</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/Groups/{groupId}/Users")]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public IActionResult RemoveUsersFromGroup(int groupId, UserIdDataHolder usersToRemove)
        {
            try
            {
                ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });
                this.groupService.RemoveUsersFromGroup(groupId, usersToRemove, this.HttpContext.GetCurrentUser().Id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.RemoveUsersFromGroup);
            }
        }

        /// <summary>
        /// Get the group administrators
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <returns>Return list of group administrators</returns>
        /// <response code="200">Successful retrieval of learners performance data for specified group and course</response>
        /// <response code="403">User don't have permission to perform operation</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Groups/{groupId}/Administrators")]
        [ProducesResponseType(typeof(List<GroupAdminInfo>), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public IActionResult GetGroupAdmins(int groupId)
        {
            try
            {
                return Ok(this.groupService.GetGroupAdmins(groupId));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetGroupAdmins);
            }
        }

        /// <summary>
        /// Add the group administrator
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <param name="adminsToAdd">Administrator contacts to be added in the group</param>
        /// <returns>Http Response Message</returns>
        /// <response code="204">Successful addition</response>
        /// <response code="403">User don't have permission to perform operation</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/Groups/{groupId}/Administrators")]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public IActionResult AddGroupAdmins(int groupId, ContactsDataHolder adminsToAdd)
        {
            try
            {
                this.groupService.AddGroupAdmins(groupId, adminsToAdd);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddGroupAdmins);
            }
        }

        /// <summary>
        /// Remove administrators from a group
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <param name="adminsToRemove">List of administrator identifiers to be removed</param>
        /// <returns>Http Response Message</returns>
        /// <response code="204">Successful deletion</response>
        /// <response code="403">User don't have permission to perform operation</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/Groups/{groupId}/Administrators")]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> RemoveAdminsFromGroupAsync(int groupId, UserIdDataHolder adminsToRemove)
        {
            try
            {
                await this.groupService.RemoveAdminsFromGroupAsync(groupId, adminsToRemove, this.HttpContext.GetCurrentUser().Id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.RemoveAdminsFromGroup);
            }
        }

        /// <summary>
        /// Get the categories and courses
        /// Category data is not localized
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <returns>Return lists of categories and courses</returns>
        /// <response code="200">Successful retrieval of categories and courses</response>
        /// <response code="403">User don't have permission to perform operation</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Groups/{groupId}/Courses")]
        [ProducesResponseType(typeof(CategoryCourseInfo), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public IActionResult GetCategoriesAndCourses(int groupId)
        {
            string contentLanguage = CommonHelper.GetLangaugeCodeFromRequestHeader(this.HttpContext.Request.Headers[HeaderNames.AcceptLanguage]);

            try
            {
                return Ok(this.groupService.GetCategoriesAndCoursesInGroup(groupId, contentLanguage));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetCoursesForGroup);
            }
        }

        /// <summary>
        /// Add courses to group
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <param name="courses">List of Course identifiers with their priority in the user group.</param>
        /// <returns>Http Response Message</returns>
        /// <response code="204">Successful addition</response>
        /// <response code="403">User don't have permission to perform operation</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/Groups/{groupId}/Courses")]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public IActionResult AddCoursesToGroup(int groupId, [FromBody] List<CoursePriorityDataHolder> courses)
        {
            try
            {
                ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });
                this.groupService.AddCoursesToGroup(groupId, courses, this.HttpContext.GetCurrentUser());
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddCoursesToGroup);
            }
        }

        /// <summary>
        /// Add courses to group
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <param name="learningPathAssignmentRequest">List of Course and Learning path identifiers with their priority in the user group along with operation type.</param>
        /// <returns>Http Response Message</returns>
        /// <response code="204">Successful addition</response>
        /// <response code="403">User don't have permission to perform operation</response>
        /// <response code="415">Request content-type should be 'application/json'</response>
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        [Consumes(Commons.Constants.ApplicationJson)]
        [HttpPost]
        [Route("api/v{version:apiVersion}/Groups/{groupId}/LearningPathCourses")]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public IActionResult AssignLearningPathCoursesToGroup(int groupId, LearningPathGroupAssigmentRequest learningPathAssignmentRequest)
        {
            try
            {
                ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });
                this.groupService.AssignLearningPathCoursesToGroup(this.HttpContext.GetCurrentUser(), groupId, learningPathAssignmentRequest);
                return this.NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddUpdateLearningPathCoursesToGroup);
            }
        }

        /// <summary>
        /// Remove courses from group
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <param name="coursesToRemove">Course identifiers</param>
        /// <returns>Http Response Message</returns>
        /// <response code="204">Successful deletion</response>
        /// <response code="403">User don't have permission to perform operation</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/Groups/{groupId}/Courses")]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public IActionResult RemoveCoursesFromGroup(int groupId, CourseIdDataHolder coursesToRemove)
        {
            try
            {
                ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });
                this.groupService.RemoveCoursesFromGroup(this.HttpContext.GetCurrentUser(), groupId, coursesToRemove.CourseIds);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.RemoveCoursesFromGroup);
            }
        }

        /// <summary>
        /// Get the group rules
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <returns>Return group rules</returns>
        /// <response code="200">Successful retrieval of group rules</response>
        /// <response code="403">User don't have permission to perform operation</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Groups/{groupId}/Rules")]
        [ProducesResponseType(typeof(RulesObject), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public IActionResult GetGroupRules(int groupId)
        {
            try
            {
                return Ok(this.groupService.GetGroupRules(groupId));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetGroupRules);
            }
        }

        /// <summary>
        /// Update the group rules
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <param name="updateRulesObject">Rules data to be updated</param>
        /// <returns>Http Response Message</returns>
        /// <response code="204">Successful updation</response>
        /// <response code="403">User don't have permission to perform operation</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/Groups/{groupId}/Rules")]
        [Authorize(Roles = Roles.SuperAdministrator + "," + Roles.GroupAdministrator)]
        public async Task<IActionResult> UpdateGroupRulesAsync(int groupId, UpdateRulesObject updateRulesObject)
        {
            try
            {
                if (!this.groupService.CanCreateOrEditSmartGroup())
                {
                    return Forbid();
                }

                bool isEditRules = false;

                if ((UpdateSmartGroupRulesScenario)Enum.Parse(typeof(UpdateSmartGroupRulesScenario), updateRulesObject.Scenario) == UpdateSmartGroupRulesScenario.EDIT_RULES)
                {
                    isEditRules = true;
                }

                ConfigureAsyncJobOrchestrator(new AsyncJobConfigurationDetails { TrackingId = Guid.TryParse(HttpContext.TraceIdentifier, out var trackingId) ? trackingId : Guid.NewGuid() });
                await this.groupService.UpdateGroupRulesAsync(groupId, updateRulesObject.RulesObject, isEditRules);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.UpdateGroupRules);
            }
        }

        /// <summary>
        /// Get groups synchronize status
        /// </summary>
        /// <returns>Return group synchronize status (Started, InProgress, Done)</returns>
        /// <response code="200">Successful retrieval of groups synchronize status</response>
        /// <response code="403">User don't have permission to perform operation</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Groups/SyncStatus")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public IActionResult GetGroupsSyncStatus()
        {
            try
            {
                return Ok(this.groupService.GetGroupsSyncStatus().ToString());
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetGroupsSyncStatus);
            }
        }

        /// <summary>
        /// Synchronizes groups for administrator
        /// </summary>
        /// <returns>Return group synchronize status (Started, InProgress, Done)</returns>
        /// <response code="200">Successful retrieval of groups synchronize status</response>
        /// <response code="403">User don't have permission to perform operation</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/Groups/Sync")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public IActionResult SyncGroupsForAdmin()
        {
            try
            {
                return Ok(this.groupService.SyncGroupsForAdmin().ToString());
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.SyncGroupsForAdmin);
            }
        }

        /// <summary>
        /// Get the group users synchronize status
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <returns>Return group synchronize status (Started, InProgress, Done)</returns>
        /// <response code="200">Successful retrieval of groups synchronize status</response>
        /// <response code="403">User don't have permission to perform operation</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/Groups/{groupId}/Users/SyncStatus")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public IActionResult GetGroupUsersSyncStatus(int groupId)
        {
            try
            {
                return Ok(this.groupService.GetGroupUsersSyncStatus(groupId).ToString());
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetGroupUsersSyncStatus);
            }
        }

        /// <summary>
        /// Synchronizes users for a group
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <returns>Return group synchronize status (Started, InProgress, Done)</returns>
        /// <response code="200">Successful retrieval of groups synchronize status</response>
        /// <response code="403">User don't have permission to perform operation</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/Groups/{groupId}/Users/Sync")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public IActionResult SyncUsersForGroup(int groupId)
        {
            try
            {
                return Ok(this.groupService.SyncUsersForGroup(groupId).ToString());
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.SyncUsersForGroup);
            }
        }

        /// <summary>
        /// Adds the courses to restrictedCourseGroup.
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <param name="coursesToAdd">List of Course identifiers</param>
        /// <returns>Http Response Message</returns>
        /// <response code="201">Successful addition</response>
        /// <response code="403">User don't have permission to perform operation</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/Groups/{groupId}/RestrictedCourses")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        public async Task<IActionResult> AddCoursesToRestrictedCourseGroupAsync(int groupId, CourseIdDataHolder coursesToAdd)
        {
            try
            {
                await this.groupService.AddCoursesToRestrictedCourseGroupAsync(groupId, coursesToAdd, this.HttpContext.GetCurrentUser());
                return StatusCode(StatusCodes.Status201Created);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddCoursesToRestrictedCourseGroup);
            }
        }

        /// <summary>
        /// Removes the courses from restrictedCourseGroup and courseGroup.
        /// </summary>
        /// <param name="groupId">Group identifier</param>
        /// <param name="coursesToRemove">Course identifiers</param>
        /// <returns>Http Response Message</returns>
        /// <response code="204">Successful deletion</response>
        /// <response code="403">User don't have permission to perform operation</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/Groups/{groupId}/RestrictedCourses")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        public IActionResult RemoveCoursesFromRestrictedCourseGroup(int groupId, CourseIdDataHolder coursesToRemove)
        {
            try
            {
                this.groupService.RemoveCoursesFromRestrictedCourseGroup(groupId, coursesToRemove);
                return NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.RemoveCoursesFromRestrictedCourseGroup);
            }
        }

        /// <summary>
        /// Get all the learning paths and their courses assignable to the current group.
        /// </summary>
        /// <remarks>
        /// Changes
        /// 1. Query parameter 'groupId' is now mandatory.
        /// 2. Returned courses will belong to learning paths which are in same organizations as the group identified by 'groupId'.
        /// 3. In case the deployment type is 'IsMultiOrgDeployment' and 'IsGlobalContentEnabled' content is enabled, 
        ///    response will also contain courses from common organization learning paths.
        /// 4. Only super admins, organization admins of the organization the selected group belong to,
        ///    and group admin of the selected group can call this api.
        /// </remarks>
        /// <param name="groupId">Group identifier.</param>
        /// <returns>Response Message with HTTP status code.</returns>
        /// <response code="200">Learning path courses received successfully.</response>
        /// <response code="400">If the user Id is not proper.</response>
        /// <response code="403">If the user doesn't have access to view learning paths.</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/learningpath/courses")]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.LearningPathAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(LearningPathGroupAssignmentResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAssignableAndAssignedLearningPathsAsync([Required][FromQuery] int groupId)
        {
            string contentLanguage = CommonHelper.GetLangaugeCodeFromRequestHeader(this.HttpContext.Request.Headers[HeaderNames.AcceptLanguage]);

            OrganizationDTO org = ValidateGroupAndOrg(groupId);
            await GetAllAssignableAndAssignedLearningPathsAccessCheckAsync(org, groupId);

            return this.Ok(this.learningPathAdminService.GetAllAssignableAndAssignedLearningPathsForAGroup(org, groupId, contentLanguage));
        }

        /// <summary>
        /// Get hierarchical list of categories and courses for the Group Admin
        /// </summary>
        /// <remarks>
        /// Category data is not localized.
        /// 
        /// Changes
        ///  1. Returned courses will belong to categories which are in same organizations as the group identified by 'groupId'.
        ///  2. In case the deployment type is 'IsMultiOrgDeployment' and 'IsGlobalContentEnabled' content is enabled, 
        ///     response will also contain courses from common organization categories as well.
        ///  3. Only super admins, organization admins of the organization the selected group belong to,
        ///     and group admin of the selected group can call this api.
        /// </remarks>
        /// <param name="groupId">Optional group identifier for getting categories and courses assigned to a group</param>
        /// <param name="restrictCourse">When the flag is enabled, response is required for the "Restrict Course" tab, else for "Assign Course" tab</param>
        /// <returns>Response Message with HTTP status code and hierarchical list of categories and courses if retrieved successfully</returns>
        /// <response code="200">Categories and courses retrieved successfully</response>
        /// <response code="404">Invalid group identifier</response>
        [HttpGet]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/admin/group/{groupId:int}/categoriesAndCourses")]
        [Authorize(Roles = Roles.SuperAdministrator + "," + Roles.GroupAdministrator)]
        [ProducesResponseType(typeof(HomeModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetGroupCategoriesAndCoursesAsync(
            [System.ComponentModel.DataAnnotations.Required][FromRoute] int groupId,
            [FromQuery] bool restrictCourse = false)
        {
            string contentLanguage = CommonHelper.GetLangaugeCodeFromRequestHeader(this.HttpContext.Request.Headers[HeaderNames.AcceptLanguage]);

            OrganizationDTO org = ValidateGroupAndOrg(groupId);
            await GetGroupCategoriesAndCoursesAccessCheckAsync(org, groupId);

            HomeModel modelEntity = await this.groupService.GetGroupCategoriesAndCoursesAsync(org, groupId, contentLanguage);
            Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "retrieving administrable categories & courses for a Group Administrator", Constants.March23ReleaseAPIExpiryDate));
            return Ok(this.groupService.PrepareCategoryCourseInfoResponse(modelEntity, restrictCourse));
        }

        /// <summary>
        /// Get hierarchical list of categories and courses for the Group Admin
        /// Category data is localized
        /// Changes
        ///  1. Returned courses will belong to categories which are in same organizations as the group identified by 'groupId'.
        ///  2. In case the deployment type is 'IsMultiOrgDeployment' and 'IsGlobalContentEnabled' content is enabled, 
        ///     response will also contain courses from common organization categories as well.
        ///  3. Only super admins, organization admins of the organization the selected group belong to,
        ///     and group admin of the selected group can call this api.
        /// </summary>
        /// <param name="groupId">Optional group identifier for getting categories and courses assigned to a group</param>
        /// <param name="restrictCourse">When the flag is enabled, response is required for the "Restrict Course" tab, else for "Assign Course" tab</param>
        /// <returns>Response Message with HTTP status code and hierarchical list of categories and courses if retrieved successfully</returns>
        /// <response code="200">Categories and courses retrieved successfully</response>
        /// <response code="404">Invalid group identifier</response>
        [HttpGet]
        [MapToApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/admin/group/{groupId:int}/categoriesAndCourses")]
        [Authorize(Roles = Roles.SuperAdministrator + "," + Roles.GroupAdministrator)]
        [ProducesResponseType(typeof(HomeModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCategoriesAndCoursesV2Async(int groupId, bool restrictCourse = false)
        {
            string contentLanguage = CommonHelper.GetLangaugeCodeFromRequestHeader(this.HttpContext.Request.Headers[HeaderNames.AcceptLanguage]);

            OrganizationDTO org = ValidateGroupAndOrg(groupId);
            await GetGroupCategoriesAndCoursesAccessCheckAsync(org, groupId);
            HomeModel modelEntity = await this.groupService.GetGroupCategoriesAndCoursesAsync(org, groupId, contentLanguage);

            return Ok(this.groupService.PrepareCategoryCourseInfoResponse(modelEntity, restrictCourse));
        }

        #endregion

        #region Add/Update users in a group

        /// <summary>
        /// Add users to a group.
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
        /// 1. This api now accepts 2 additional query parameters
        ///     
        ///     1.1. errorLimit
        ///   
        ///       1.1.1. Pass the parameter to stop further processing if number of exception encountered by the system is equal to ‘errorLimit’. 
        ///              errorLimit default to 10
        ///        
        ///     1.2. 'isAsync'
        ///   
        ///       1.2.1. Default value is isAsync is set to true. Which indicates actual user addition and updation will be done asynchronously.
        ///              Users data validation is done synchronously, actual users creation and updation is done asynchronously.
        ///              Explicitly pass isAsync=false to call user addition and updation synchronously.
        ///
        /// 2. For existing user passed, if user's organization id is not same as group's organization id. User addition is blocked.
        /// 3. Error response has been updated to new format.
        /// 4. Only super admins, organization admins of the organization the selected group belongs to,
        ///    and group admin of the selected group can call this api.
        /// </remarks>
        /// <param name="groupUsersCsvFile">Optional Parameter: UserCsvFile which needs to be uploaded.</param>
        /// <param name="groupId">Group identifier</param>
        /// <param name="isAsync">Flag to indicate whether the operation should be done asynchronously or not</param>
        /// <param name = "errorLimit" > After encountering 'errorLimit' number of errors.Stop processing.</param>
        /// <returns>Http Response Message</returns>
        /// <response code="204">Successful addition</response>
        /// <response code="403">User don't have permission to perform operation</response>
        [HttpPost]
        [Route("api/v{version:apiVersion}/Groups/{groupId}/Users")]
        [Authorize(Roles = Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        public async Task<IActionResult> AddUsersToGroupAsync(
            [FromForm] GroupUsersCsvFile groupUsersCsvFile,
            [System.ComponentModel.DataAnnotations.Required][FromRoute] int groupId,
            [FromQuery] bool isAsync = false,
            [FromQuery] int errorLimit = 10)
        {
            // TODO: Content type should be required header and must be enforced by the framework. 
            if (string.IsNullOrEmpty(Request.ContentType))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: "Content-Type header is required.");
            }

            OrganizationDTO org = ValidateGroupAndOrg(groupId);
            await AddUsersToGroupAccessCheckAsync(org, groupId);

            var userDtos = new List<UserDto>();
            switch (Request.ContentType)
            {
                case string cType when cType.Contains(Constants.MultipartFormData):
                    //// MultipartFormData can be passed as
                    ////    List of contacts.
                    ////    Csv file.

                    // Reading list of contacts and convert to user dtos.
                    userDtos.AddRange(ContactsToListOfUserDtos(errorLimit));

                    // Read csv file and convert to user dtos.
                    userDtos.AddRange(await CsvToListOfUserDtoAsync(groupUsersCsvFile, org, errorLimit));

                    break;
                case Constants.ApplicationJson:

                    // Read json vm and convert to user dtos.
                    userDtos.AddRange(await VmToListOfUserDtosAsync(org, errorLimit));

                    break;
                default:
                    throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorUnsupportedMediaType);
            }

            if (userDtos.Count == 0)
            {
                throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: "Empty user list passed.");
            }

            await this.groupService.UpsertUsersAsync(
                org,
                groupId,
                userDtos,
                HttpContext.GetCurrentUser().Id,
                errorLimit,
                isAsync);

            return this.NoContent();
        }
        #endregion

        /// <summary>
        /// Check if group and group organization exists.
        /// </summary>
        /// <param name="groupId">Group id.</param>
        /// <returns>Organization</returns>
        private OrganizationDTO ValidateGroupAndOrg(int groupId)
        {
            OrganizationDTO org;
            try
            {
                GroupInfo group = this.groupService.FindGroupById(groupId);
                org = this.organizationService.FindOrganizationById(group.OrganizationId);
            }
            catch (Exception exp)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: "Group validation failed.",
                    innerException: exp);
            }

            return org;
        }

        /// <summary>
        /// Check if user has access to call the api.
        /// </summary>
        /// <param name="org">Organization.</param>
        /// <param name="groupId">Group id.</param>
        private async Task GetAllAssignableAndAssignedLearningPathsAccessCheckAsync(OrganizationDTO org, int groupId)
        {
            // If api calling user is super admin.
            // Or organization admin.
            // Or current learning path admin.
            var currentUser = HttpContext.GetCurrentUser();
            var userRoles = HttpContext.GetCurrentUserRoles();

            if (!await authorizationManager.CanPerformOrganizationAdminOperationsAsync(org.Id, currentUser.EmailAddress, userRoles) &&
                !authorizationManager.CanPerformGroupAdminOperations(currentUser.Id, groupId, userRoles))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Unauthorized,
                    code: ErrorCode.Unauthorized.ToString(),
                    message: string.Format("Current user role can not fetch learning paths for group '{0}'.", groupId));
            }
        }

        /// <summary>
        /// Check if user has access to call the api.
        /// </summary>
        /// <param name="org">Organization.</param>
        /// <param name="groupId">Group id.</param>
        private async Task GetGroupCategoriesAndCoursesAccessCheckAsync(OrganizationDTO org, int groupId)
        {
            // If api calling user is super admin.
            // Or organization admin.
            // Or current learning path admin.
            var currentUser = HttpContext.GetCurrentUser();
            var userRoles = HttpContext.GetCurrentUserRoles();
            if (!await authorizationManager.CanPerformOrganizationAdminOperationsAsync(org.Id, currentUser.EmailAddress, userRoles) &&
                !authorizationManager.CanPerformGroupAdminOperations(currentUser.Id, groupId, userRoles))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Unauthorized,
                    code: ErrorCode.Unauthorized.ToString(),
                    message: string.Format("Current user role can not fetch categories and courses for group '{0}'.", groupId));
            }
        }

        #region Add/Update users in a group: Private

        /// <summary>
        /// Check if user has access to call the api.
        /// </summary>
        /// <param name="org">Organization.</param>
        /// <param name="groupId">Group id.</param>
        private async Task AddUsersToGroupAccessCheckAsync(OrganizationDTO org, int groupId)
        {
            // If api calling user is super admin.
            // Or organization admin.
            // Or current learning path admin.
            var currentUser = HttpContext.GetCurrentUser();
            var userRoles = HttpContext.GetCurrentUserRoles();
            if (!await authorizationManager.CanPerformOrganizationAdminOperationsAsync(org.Id, currentUser.EmailAddress, userRoles) &&
                !authorizationManager.CanPerformGroupAdminOperations(currentUser.Id, groupId, userRoles))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Unauthorized,
                    code: ErrorCode.Unauthorized.ToString(),
                    message: "Current user role can not create/update group users.");
            }
        }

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
                        message: "Failed to read user data.",
                        innerException: exp);
            }
        }

        private async Task<List<UserDto>> CsvToListOfUserDtoAsync(GroupUsersCsvFile inputFile, OrganizationDTO org, int errorLimit)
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
                    return await userMapper.ToUserDtosAsync(org.Id, usersCsvFile, errorLimit);
                }
                catch (Exception exp)
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: "Failed to read user data.",
                        innerException: exp);
                }
            }

            return new List<UserDto>();
        }

        private async Task<List<UserDto>> VmToListOfUserDtosAsync(OrganizationDTO org, int errorLimit)
        {
            string usersJson = string.Empty;
            using (StreamReader reader = new StreamReader(this.HttpContext.Request.Body))
            {
                usersJson = await reader.ReadToEndAsync();
            }

            if (string.IsNullOrEmpty(usersJson))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: "Empty request body.",
                    target: "RequestBody");
            }

            try
            {
                return await userMapper.ToUserDtosAsync(
                    org.Id, JsonConvert.DeserializeObject<UpsertUserVm>(usersJson), errorLimit);
            }
            catch (Exception exp)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: "Failed to read user data.",
                    innerException: exp);
            }
        }
    }
    #endregion
}
