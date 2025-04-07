// ***********************************************************************
// <copyright file="GroupServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Net.Mime;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Triggers.GroupAction;
    using Microsoft.Learning.Mlx.DAL.Triggers.UserLogin;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.Models.Users;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using Microsoft.Learning.Mlx.StAL;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    using ProtoBuf;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class GroupServiceInternal
    /// </summary>
    /// <seealso cref="IGroupServiceInternal" />
    public class GroupServiceInternal : IGroupServiceInternal
    {
        /// [TODO] :: refactor this class.
        /// <summary>
        /// Page Size for group analytics page in admin view
        /// </summary>
        private const int GroupAnalyticsPageSize = 1000;

        // Current identity provider.
        private static readonly AuthenticationIdentity IdpType = (AuthenticationIdentity)Enum.ToObject(typeof(AuthenticationIdentity), ConfigHelper.IdpSelection);

        /// <summary>
        /// Batch size of users.
        /// </summary>
        private static int pageSize = 5000;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly ILogger<GroupServiceInternal> logger;

        /// <summary>
        /// The HTTP context accessor
        /// </summary>
        private readonly IHttpContextAccessor httpContextAccessor;

        /// <summary>
        /// The data accessor factory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// factory class for fetching group action trigger.
        /// </summary>
        private readonly GroupActionTriggerServiceProvider groupActionTriggerServiceProvider;

        /// <summary>
        /// Instance of IUserLoginService.
        /// </summary>
        private readonly IUserLoginService userLoginService;

        /// <summary>
        /// Instance of UserDataImportHelper
        /// </summary>
        private readonly UserDataImportHelper userDataImportHelper;

        /// <summary>
        /// AuthorizationManager instance used for authorization.
        /// </summary>
        private readonly AuthorizationManager authorizationManager;

        /// <summary>
        /// NotificationHelper class instance, for publishing change notifications.
        /// </summary>
        private readonly NotificationHelper notificationHelper;

        /// <summary>
        /// Private instance of the injected AsyncOperationOrchestrator
        /// </summary>
        private readonly AsyncOperationOrchestrator asyncOrchestrator;

        /// <summary>
        /// The common task helper
        /// </summary>
        private readonly CommonTaskHelper commonTaskHelper;

        /// <summary>
        /// Instance of SecureAccessHelper
        /// </summary>
        private readonly SecureAccessHelper secureAccessHelper;

        /// <summary>
        /// Instance of ConfigHelper
        /// </summary>
        private readonly ConfigHelper configHelper;

        /// <summary>
        /// Instance of MaskingHelper
        /// </summary>
        private readonly MaskingHelper maskingHelper;

        /// <summary>
        /// Private instance of the injected groupUserRemovalAsyncProcessor
        /// </summary>
        private readonly GroupUserRemovalAsyncProcessor groupUserRemovalAsyncProcessor;

        /// <summary>
        /// Private instance of the injected groupCourseAdditionAsyncProcessor
        /// </summary>
        private readonly GroupCourseUserAdditionAsyncProcessor groupCourseAdditionAsyncProcessor;

        /// <summary>
        /// Private instance of the injected groupCourseRemovalAsyncProcessor
        /// </summary>
        private readonly GroupCourseRemovalAsyncProcessor groupCourseRemovalAsyncProcessor;

        /// <summary>
        /// Private instance of the injected GroupLearningPathUpdationAsyncProcessor
        /// </summary>
        private readonly GroupLearningPathUpdationAsyncProcessor groupLearningPathUpdationAsyncProcessor;

        /// <summary>
        /// Private instance of the injected smartGroupUserUpdationAsyncProcessor
        /// </summary>
        private readonly SmartGroupUserUpdationAsyncProcessor smartGroupUserUpdationAsyncProcessor;

        /// <summary>
        /// Private instance of the injected AddUsersToAGroupAsyncProcessor
        /// </summary>
        private readonly AddUsersToAGroupAsyncProcessor addUsersToAGroupAsyncProcessor;

        /// <summary>
        /// Instance of BlobStore.
        /// </summary>
        private readonly CloudStorageHelper cloudStorage;

        /// <summary>
        /// Private instance of UserManagerService.
        /// </summary>
        private readonly IManageUserService userManagerService;

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupServiceInternal" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="httpContextAccessor">The HTTP context accessor.</param>
        /// <param name="dataAccessFactory">The data accessor factory.</param>
        /// <param name="groupActionTriggerServiceProvider">Group Action Trigger service Provider</param>
        /// <param name="userLoginService">Instance of IUserLoginService.</param>
        /// <param name="userDataImportHelper">UserDataImportHelper instance.</param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        /// <param name="notificationHelper">NotificationHelper class instance, for publishing change notifications.</param>
        /// <param name="asyncOrchestrator">Async Operation Orchestrator</param>
        /// <param name="commonTaskHelper">The common task helper.</param>
        /// <param name="secureAccessHelper">The secure access helper.</param>
        /// <param name="configHelper">The configuration helper.</param>
        /// <param name="maskingHelper">The masking helper.</param>
        /// <param name="groupUserRemovalAsyncProcessor">Instance of GroupUserRemovalAsyncProcessor.</param>
        /// <param name="groupCourseAdditionAsyncProcessor">Instance of GroupCourseAdditionAsyncProcessor.</param>
        /// <param name="groupCourseRemovalAsyncProcessor">Instance of GroupCourseRemovalAsyncProcessor.</param>
        /// <param name="groupLearningPathUpdationAsyncProcessor">Instance of GroupLearningPathUpdationAsyncProcessor.</param>
        /// <param name="smartGroupUserUpdationAsyncProcessor">Instance of SmartGroupUserUpdationAsyncProcessor.</param>
        /// <param name="addUsersToAGroupAsyncProcessor">Instance of AddUsersToAGroupAsyncProcessor.</param>
        /// <param name="cloudStorage">Cloud storage helper.</param>
        /// <param name="userManagerService">User manager service instance.</param>
        public GroupServiceInternal(
            ILogger<GroupServiceInternal> logger,
            IHttpContextAccessor httpContextAccessor,
            IDataAccessFactory dataAccessFactory,
            GroupActionTriggerServiceProvider groupActionTriggerServiceProvider,
            IUserLoginService userLoginService,
            UserDataImportHelper userDataImportHelper,
            AuthorizationManager authorizationManager,
            NotificationHelper notificationHelper,
            AsyncOperationOrchestrator asyncOrchestrator,
            CommonTaskHelper commonTaskHelper,
            SecureAccessHelper secureAccessHelper,
            ConfigHelper configHelper,
            MaskingHelper maskingHelper,
            GroupUserRemovalAsyncProcessor groupUserRemovalAsyncProcessor,
            GroupCourseUserAdditionAsyncProcessor groupCourseAdditionAsyncProcessor,
            GroupCourseRemovalAsyncProcessor groupCourseRemovalAsyncProcessor,
            GroupLearningPathUpdationAsyncProcessor groupLearningPathUpdationAsyncProcessor,
            SmartGroupUserUpdationAsyncProcessor smartGroupUserUpdationAsyncProcessor,
            AddUsersToAGroupAsyncProcessor addUsersToAGroupAsyncProcessor,
            CloudStorageHelper cloudStorage,
            IManageUserService userManagerService = null)
        {
            this.logger = logger;
            this.httpContextAccessor = httpContextAccessor;
            this.dataAccessFactory = dataAccessFactory;
            this.groupActionTriggerServiceProvider = groupActionTriggerServiceProvider;
            this.userLoginService = userLoginService;
            this.userDataImportHelper = userDataImportHelper;
            this.authorizationManager = authorizationManager;
            this.notificationHelper = notificationHelper;
            this.asyncOrchestrator = asyncOrchestrator;
            this.commonTaskHelper = commonTaskHelper;
            this.secureAccessHelper = secureAccessHelper;
            this.configHelper = configHelper;
            this.maskingHelper = maskingHelper;
            this.groupUserRemovalAsyncProcessor = groupUserRemovalAsyncProcessor;
            this.groupCourseAdditionAsyncProcessor = groupCourseAdditionAsyncProcessor;
            this.groupCourseRemovalAsyncProcessor = groupCourseRemovalAsyncProcessor;
            this.groupLearningPathUpdationAsyncProcessor = groupLearningPathUpdationAsyncProcessor;
            this.smartGroupUserUpdationAsyncProcessor = smartGroupUserUpdationAsyncProcessor;
            this.addUsersToAGroupAsyncProcessor = addUsersToAGroupAsyncProcessor;
            this.cloudStorage = cloudStorage;
            this.userManagerService = userManagerService;
        }

        /// <inheritdoc/>
        public GroupInfo Get(int groupId)
        {
            return dataAccessFactory.GetGroupInstance().Get(groupId);
        }

        /// <inheritdoc/>
        public GroupInfo FindGroupById(int groupId)
        {
            GroupInfo group = this.Get(groupId);
            if (group == null)
            {
                throw new HttpException(
                    HttpStatusCode.BadRequest,
                    ErrorResourceCode.ErrorOrganizationNotFound.ToString(),
                    string.Format("Group by group id: {0} does not exists.", groupId),
                    "groupId");
            }

            return group;
        }

        /// <summary>
        /// Gets the groups belonging to admin.
        /// </summary>
        /// <returns>List of Groups</returns>
        public List<GroupInfo> GetGroupsBelongingToAdmin()
        {
            return dataAccessFactory.GetGroupInstance().GetGroupsBelongingToAdmin(httpContextAccessor.HttpContext.GetCurrentUser().Id, httpContextAccessor.HttpContext.User.IsInRole(Roles.SuperAdministrator));
        }

        /// <summary>
        /// Gets the groups belonging to admin based on search term.
        /// </summary>
        /// <param name="currentUser">The current user object.</param>
        /// <param name="searchTerm">The Search Query.</param>
        /// <returns>List of Groups</returns>
        public async Task<List<GroupInfo>> GetSearchGroupsForAdminAsync(MlxUser currentUser, string searchTerm)
        {
            if (currentUser.Id <= 0)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(currentUser.Id)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm.Trim();
            }

            // Make sure user search term length is MinimumSearchQueryLength or more and Less than MaximumSearchQueryLength
            if (searchTerm != null && (searchTerm.Length < SAL.Constants.MinimumSearchQueryLength || searchTerm.Length > SAL.Constants.MaximumSearchQueryLength))
            {
                throw new SangamException(ErrorResource.ErrorInvalidUserSearch, ErrorResourceCode.ErrorInvalidUserSearch, HttpStatusCode.PreconditionFailed, Severity.Minor);
            }

            var searchGroupDetails = await dataAccessFactory.GetGroupInstance().SearchGroupsAsync(currentUser.Id, authorizationManager.IsUserInRole(currentUser.RoleBitmask, Roles.SuperAdministrator), searchTerm);

            if (searchGroupDetails != null && searchGroupDetails.Any())
            {
                return searchGroupDetails
               .Select(x => new GroupInfo()
               {
                   GroupId = x.GroupId,
                   GroupName = x.GroupName,
                   GroupType = x.GroupType.ToString(),
                   OrganizationId = x.OrgId,
                   OrganizationName = x.OrganizationName
               }).ToList();
            }

            return new List<GroupInfo>();
        }

        /// <summary>
        /// Gets the group learner performance grid.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="offset">The offset.</param>
        /// <returns>User Info Model</returns>
        public UserInfoModel GetGroupLearnerPerformanceGrid(int groupId, string searchTerm, int offset = 0)
        {
            int pageSize = GroupAnalyticsPageSize;

            offset = Math.Max(0, offset);

            if (groupId <= 0)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            if (!authorizationManager.CanPerformGroupAdminOperations(httpContextAccessor.HttpContext.GetCurrentUser().Id, groupId, httpContextAccessor.HttpContext.GetCurrentUserRoles()))
            {
                throw new SangamException(ErrorResource.ErrorPermissionDeniedForOperation, ErrorResourceCode.ErrorPermissionDeniedForOperation, HttpStatusCode.Forbidden, Severity.Significant);
            }

            IGroup groupDAO = dataAccessFactory.GetGroupInstance();

            int totalUsers = groupDAO.GetTotalUsersInGroup(groupId);
            List<UserInfo> usersList = groupDAO.GetGroupLearnerPerformanceGrid(groupId, offset, pageSize, searchTerm);

            if (usersList != null)
            {
                foreach (UserInfo mlxUser in usersList)
                {
                    mlxUser.ProfilePicUrl = secureAccessHelper.GetBlobSasUri(mlxUser.ProfilePicUrl);
                }
            }

            if (ConfigHelper.IsProfileFieldsMaskEnabled)
            {
                maskingHelper.Mask(usersList, typeof(Mlx.Models.UserInfo));
            }

            var usersModel = new UserInfoModel
            {
                UserList = usersList ?? new List<UserInfo>(),
                TotalUsers = totalUsers,
                IsSuperAdminLogin = authorizationManager.IsUserInRole(httpContextAccessor.HttpContext.GetCurrentUser().RoleBitmask, Roles.SuperAdministrator)
            };

            if (offset + pageSize < totalUsers)
            {
                usersModel.NextPageLink = "?offset=" + (offset + pageSize) + "&pageSize=" + pageSize;
            }

            return usersModel;
        }

        /// <summary>
        /// Gets the group learner performance grid in course.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="courseId">the course identifier.</param>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="offset">The offset.</param>
        /// <returns>User Info Model</returns>
        public UserInfoModel GetGroupLearnerPerformanceGridInCourse(int groupId, int courseId, string searchTerm, int offset = 0)
        {
            int pageSize = GroupAnalyticsPageSize;

            offset = Math.Max(0, offset);

            if (groupId <= 0)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            if (courseId <= 0)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(courseId)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            if (!authorizationManager.CanPerformGroupAdminOperations(httpContextAccessor.HttpContext.GetCurrentUser().Id, groupId, httpContextAccessor.HttpContext.GetCurrentUserRoles()))
            {
                throw new SangamException(ErrorResource.ErrorPermissionDeniedForOperation, ErrorResourceCode.ErrorPermissionDeniedForOperation, HttpStatusCode.Forbidden, Severity.Significant);
            }

            IGroup groupDAO = dataAccessFactory.GetGroupInstance();

            int totalUsers = groupDAO.GetTotalUsersInGroup(groupId);
            GroupCourseUserAnalytics groupCourseUserAnalytics = groupDAO.GetGroupLearnerPerformanceGridInCourse(groupId, courseId, offset, pageSize, searchTerm);

            if (groupCourseUserAnalytics != null && groupCourseUserAnalytics.UserList != null)
            {
                foreach (UserInfo user in groupCourseUserAnalytics.UserList)
                {
                    user.ProfilePicUrl = secureAccessHelper.GetBlobSasUri(user.ProfilePicUrl);
                }
            }

            var usersModel = new UserInfoModel
            {
                UserList = groupCourseUserAnalytics.UserList,
                AverageGroupCompletionPercentage = groupCourseUserAnalytics.AverageGroupCompletionPercentage,
                TotalUsers = totalUsers,
                IsSuperAdminLogin = authorizationManager.IsUserInRole(httpContextAccessor.HttpContext.GetCurrentUser().RoleBitmask, Roles.SuperAdministrator)
            };

            if (offset + pageSize < totalUsers)
            {
                usersModel.NextPageLink = "?offset=" + (offset + pageSize) + "&pageSize=" + pageSize;
            }

            return usersModel;
        }

        /// <summary>
        /// Adds the group.
        /// </summary>
        /// <param name="groupMeta">The group data.</param>
        /// <returns>Group Info</returns>
        public GroupInfo AddGroup(GroupMetadata groupMeta)
        {
            if (string.IsNullOrWhiteSpace(groupMeta.GroupName))
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupMeta.GroupName)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            if (groupMeta.OrganizationId <= 0)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupMeta.OrganizationId)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            IGroup groupDAO = this.dataAccessFactory.GetGroupInstance();
            GroupInfo group = groupDAO.AddGroup(groupMeta.GroupName, this.httpContextAccessor.HttpContext.GetCurrentUser().EmailAddress, groupMeta.GroupDescription, this.httpContextAccessor.HttpContext.GetCurrentUser().Id, groupMeta.OrganizationId);

            if (!string.IsNullOrWhiteSpace(groupMeta.AdminContact))
            {
                groupDAO.AddGroupAdmin(groupMeta.AdminContact, group.GroupId, this.httpContextAccessor.HttpContext.GetCurrentUser().Id);
            }

            return group;
        }

        /// <summary>
        /// Updates the group.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="groupMeta">The group data.</param>
        public void UpdateGroup(int groupId, GroupMetadata groupMeta)
        {
            if (groupId <= 0)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            if (!authorizationManager.CanPerformGroupAdminOperations(httpContextAccessor.HttpContext.GetCurrentUser().Id, groupId, httpContextAccessor.HttpContext.GetCurrentUserRoles()))
            {
                throw new SangamException(ErrorResource.ErrorPermissionDeniedForOperation, ErrorResourceCode.ErrorPermissionDeniedForOperation, HttpStatusCode.Forbidden, Severity.Significant);
            }

            if (string.IsNullOrWhiteSpace(groupMeta.GroupName))
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupMeta.GroupName)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            dataAccessFactory.GetGroupInstance().EditGroupDetails(groupMeta.GroupName, groupMeta.GroupDescription, groupId, groupMeta.OrganizationId);
        }

        /// <summary>
        /// Deletes the group.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        public async Task DeleteGroupAsync(int groupId)
        {
            if (groupId <= 0)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            int currentUserId = httpContextAccessor.HttpContext.GetCurrentUser().Id;

            if (!authorizationManager.CanPerformGroupAdminOperations(currentUserId, groupId, httpContextAccessor.HttpContext.GetCurrentUserRoles()))
            {
                throw new SangamException(ErrorResource.ErrorPermissionDeniedForOperation, ErrorResourceCode.ErrorPermissionDeniedForOperation, HttpStatusCode.Forbidden, Severity.Significant);
            }

            IGroup groupInstance = dataAccessFactory.GetGroupInstance();
            int numUsersInGroup = groupInstance.GetTotalUsersInGroup(groupId);

            if (numUsersInGroup > 0)
            {
                throw new SangamException(ErrorResource.ErrorDeleteGroupUsersNotAllowed, ErrorResourceCode.ErrorDeleteGroupUsersNotAllowed, HttpStatusCode.PreconditionFailed, Severity.Minor);
            }

            await dataAccessFactory.GetGroupInstance().DeleteGroupAsync(groupId, httpContextAccessor.HttpContext.User.IsInRole(Roles.SuperAdministrator));
        }

        /// <summary>
        /// Removes the users from group.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="usersToRemove">The users to remove.</param>
        /// <param name="currentUserId">The current logged in user's identifier.</param>
        public void RemoveUsersFromGroup(int groupId, UserIdDataHolder usersToRemove, int currentUserId)
        {
            if (groupId <= 0)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            if (!authorizationManager.CanPerformGroupAdminOperations(httpContextAccessor.HttpContext.GetCurrentUser().Id, groupId, httpContextAccessor.HttpContext.GetCurrentUserRoles()))
            {
                throw new SangamException(ErrorResource.ErrorPermissionDeniedForOperation, ErrorResourceCode.ErrorPermissionDeniedForOperation, HttpStatusCode.Forbidden, Severity.Significant);
            }

            if (usersToRemove.Ids.Count() > GroupAnalyticsPageSize)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorRemoveUsersFromGroupLimitExceeded, GroupAnalyticsPageSize), ErrorResourceCode.ErrorRemoveUsersFromGroupLimitExceeded, HttpStatusCode.PreconditionFailed, Severity.Minor);
            }

            dataAccessFactory.GetGroupInstance().DeleteUsersInGroup(usersToRemove.Ids, groupId);
            commonTaskHelper.LogOperationInAuditLog(httpContextAccessor.HttpContext.GetCurrentUser().Id, 0, "RemoveUsersFromGroup", "usersToRemove", string.Join(",", usersToRemove.Ids), "GroupId", Convert.ToString(groupId));

            //// Deassign each user from admin managed and self enroll courses associated to the group from which the user was removed
            //// These are courses which are not associated to any other groups that the user is enrolled in
            GroupUserRemovalMessage usersRemovedFromGroupMessage = new GroupUserRemovalMessage
            {
                UserIds = usersToRemove.Ids,
                CurrentUserId = currentUserId,
                GroupId = groupId
            };

            asyncOrchestrator.ProcessAsync(groupUserRemovalAsyncProcessor, usersRemovedFromGroupMessage, AsyncTaskActionType.RemoveUsersFromGroup).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Gets the group admins.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <returns>List of Admins of Group</returns>
        public List<GroupAdminInfo> GetGroupAdmins(int groupId)
        {
            if (groupId <= 0)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            if (!authorizationManager.CanPerformGroupAdminOperations(httpContextAccessor.HttpContext.GetCurrentUser().Id, groupId, httpContextAccessor.HttpContext.GetCurrentUserRoles()))
            {
                throw new SangamException(ErrorResource.ErrorPermissionDeniedForOperation, ErrorResourceCode.ErrorPermissionDeniedForOperation, HttpStatusCode.Forbidden, Severity.Significant);
            }

            List<GroupAdminInfo> admins = dataAccessFactory.GetGroupInstance().GetAdminsOfGroup(groupId);

            if (ConfigHelper.IsProfileFieldsMaskEnabled)
            {
                maskingHelper.Mask(admins, typeof(GroupAdminInfo));
            }

            return admins;
        }

        /// <summary>
        /// Adds group admins.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="adminsToAdd">The admins to add.</param>
        public void AddGroupAdmins(int groupId, ContactsDataHolder adminsToAdd)
        {
            if (groupId <= 0)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            if (!authorizationManager.CanPerformGroupAdminOperations(httpContextAccessor.HttpContext.GetCurrentUser().Id, groupId, httpContextAccessor.HttpContext.GetCurrentUserRoles()))
            {
                throw new SangamException(ErrorResource.ErrorPermissionDeniedForOperation, ErrorResourceCode.ErrorPermissionDeniedForOperation, HttpStatusCode.Forbidden, Severity.Significant);
            }

            var userInstance = dataAccessFactory.GetUserInstance();
            foreach (string adminContact in adminsToAdd.Contacts)
            {
                ServiceHelper.ValidateIdentityFormat(logger, adminContact);

                if (ConfigHelper.HubDevice && !userInstance.IsUserRegisteredOnDevice(adminContact))
                {
                    throw new SangamException(ErrorResource.ErrorInvalidUser, ErrorResourceCode.ErrorInvalidUser, HttpStatusCode.BadRequest, Severity.Minor);
                }

                dataAccessFactory.GetGroupInstance().AddGroupAdmin(adminContact, groupId, httpContextAccessor.HttpContext.GetCurrentUser().Id);
            }
        }

        /// <summary>
        /// Removes admins from group.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="adminsToRemove">The admins to remove.</param>
        /// <param name="userId">The user identifier.</param>
        public async Task RemoveAdminsFromGroupAsync(int groupId, UserIdDataHolder adminsToRemove, int userId)
        {
            if (groupId <= 0)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            if (!authorizationManager.CanPerformGroupAdminOperations(httpContextAccessor.HttpContext.GetCurrentUser().Id, groupId, httpContextAccessor.HttpContext.GetCurrentUserRoles()))
            {
                throw new SangamException(ErrorResource.ErrorPermissionDeniedForOperation, ErrorResourceCode.ErrorPermissionDeniedForOperation, HttpStatusCode.Forbidden, Severity.Significant);
            }

            foreach (int adminId in adminsToRemove.Ids)
            {
                bool del = dataAccessFactory.GetGroupInstance().DeleteGroupAdmin(adminId, groupId);

                //// Remove roletype of group admin only if he is no longer an admin of any group
                if (!del)
                {
                    IUser userDataAccess = dataAccessFactory.GetUserInstance();
                    await userDataAccess.RevokeSpecificRolePermissionsAsync(adminId, Roles.GroupAdministrator);
                }
            }

            commonTaskHelper.LogOperationInAuditLog(userId, 0, "Remove Admin from Group", "AdminsToRemove", string.Join(",", adminsToRemove.Ids), "GroupId", Convert.ToString(groupId));
        }

        /// <summary>
        /// Gets the categories and courses in group.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="currentLanguageCode">Current Language Code</param>
        /// <returns>
        /// Categories and Courses in Group
        /// </returns>
        public CategoryCourseInfo GetCategoriesAndCoursesInGroup(int groupId, string currentLanguageCode = "")
        {
            if (groupId <= 0)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            if (!authorizationManager.CanPerformGroupAdminOperations(httpContextAccessor.HttpContext.GetCurrentUser().Id, groupId, httpContextAccessor.HttpContext.GetCurrentUserRoles()))
            {
                throw new SangamException(ErrorResource.ErrorPermissionDeniedForOperation, ErrorResourceCode.ErrorPermissionDeniedForOperation, HttpStatusCode.Forbidden, Severity.Significant);
            }

            IGroup group = dataAccessFactory.GetGroupInstance();

            List<CategoryLocalizedInfo> categories = group.GetCategoriesInGroup(groupId);
            List<CategoryInfo> categoryInfoList = new List<CategoryInfo>();

            foreach (CategoryLocalizedInfo category in categories)
            {
                string name = category.CategoryName;

                if (!string.IsNullOrWhiteSpace(currentLanguageCode) && !string.IsNullOrWhiteSpace(category.CategoryNames))
                {
                    List<LocalizedData> localizedNames = JsonConvert.DeserializeObject<List<LocalizedData>>(category.CategoryNames);
                    if (localizedNames.Exists((item) => string.Equals(item.LanguageCode, currentLanguageCode)))
                    {
                        name = localizedNames.Find((item) => string.Equals(item.LanguageCode, currentLanguageCode)).Value;
                    }
                }

                CategoryInfo categoryInfo = new CategoryInfo
                {
                    CategoryIdKey = category.CategoryIdKey,
                    CategoryName = name,
                    CategoryNames = null,
                    DefaultLanguageCode = null
                };
                categoryInfoList.Add(categoryInfo);
            }

            CategoryCourseInfo ccinfo = new CategoryCourseInfo()
            {
                CategoryList = categoryInfoList,
                CourseList = group.GetCoursesInGroup(groupId)
            };

            return ccinfo;
        }

        /// <summary>
        /// Adds the courses to group.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="courses">The course Ids with their priority in user group.</param>
        /// <param name="currentUser">The current user object.</param>
        public void AddCoursesToGroup(int groupId, List<CoursePriorityDataHolder> courses, MlxUser currentUser)
        {
            if (groupId <= 0)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            HashSet<string> roles = authorizationManager.ListRoles(currentUser);
            if (!authorizationManager.CanPerformGroupAdminOperations(currentUser.Id, groupId, roles))
            {
                throw new SangamException(ErrorResource.ErrorPermissionDeniedForOperation, ErrorResourceCode.ErrorPermissionDeniedForOperation, HttpStatusCode.Forbidden, Severity.Significant);
            }

            List<int> courseIds = courses.ConvertAll(course => course.CourseId);
            IGroup group = dataAccessFactory.GetGroupInstance();

            string userContact = currentUser.EmailAddress;
            courseIds = group.FilterCoursesInCourseIds(courseIds, groupId, userContact, roles);

            // Filter Course priority data accordingly
            HashSet<int> courseIdSet = new HashSet<int>(courseIds);
            courses = courses.Where(course => courseIdSet.Contains(course.CourseId)).ToList();
            if (courseIds.Count() > 0)
            {
                int currentUserId = currentUser.Id;

                _ = Task.Run(() =>
                {
                    IGroupActionPerformedService groupActionPerformedService = groupActionTriggerServiceProvider.GetGroupActionTriggerService(ConfigHelper.DeploymentType);
                    groupActionPerformedService.ProcessGroupActionPerformed(groupId);
                });

                group.AddCourseGroupMapping(currentUserId, CommonHelper.GetXMLFromObject(courses), groupId);

                GroupCourseUserAdditionMessage groupCourseAdditionMessage = new GroupCourseUserAdditionMessage
                {
                    GroupId = groupId,
                    AdminUserId = currentUserId,
                    CourseIds = courseIds
                };

                asyncOrchestrator.ProcessAsync(groupCourseAdditionAsyncProcessor, groupCourseAdditionMessage, AsyncTaskActionType.AddCoursesToGroup).GetAwaiter().GetResult();

                ICourse courseDataAccess = dataAccessFactory.GetCourseInstance();
                IGroup groupDataAccess = dataAccessFactory.GetGroupInstance();

                // Split the comma separated list of course Ids to get a list of courses.
                List<CourseInfo> courseList = courseDataAccess.GetCourseList(courseIds);

                //// Generate notification for courses added to the group. No explicit check for publish as only published courses can be added to group.
                _ = Task.Run(() => this.GenerateGroupNotifications(groupId, courseList, currentUserId));
            }
        }

        /// <summary>
        /// Adds Learning path's courses to group.
        /// </summary>
        /// <param name="currentUser">The current user object.</param>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="learningPathAssignmentRequest">The learning path's course assignment request.</param>
        public void AssignLearningPathCoursesToGroup(MlxUser currentUser, int groupId, LearningPathGroupAssigmentRequest learningPathAssignmentRequest)
        {
            int orgId = this.dataAccessFactory.GetGroupInstance().GetGroupOrganizationId(groupId);
            ILearningPathGroup learningPathGroupDAO = dataAccessFactory.GetLearningPathGroupInstance(dataAccessFactory);

            //// Add learning paths to group mapping for the learning paths added to the group.
            if (learningPathAssignmentRequest.AddedLearningPathIds.Count > 0)
            {
                learningPathGroupDAO.AddLearningPathToGroupMapping(orgId, currentUser.Id, groupId, learningPathAssignmentRequest.AddedLearningPathIds);
            }

            //// Remove learning paths to group mapping for the learning paths removed from the group.
            if (learningPathAssignmentRequest.RemovedLearningPathIds.Count > 0)
            {
                learningPathGroupDAO.RemoveLearningPathsFromGroup(orgId, currentUser.Id, groupId, learningPathAssignmentRequest.RemovedLearningPathIds);
            }

            if (learningPathAssignmentRequest.AddedCoursePriorities.Count > 0)
            {
                this.AddCoursesToGroup(groupId, learningPathAssignmentRequest.AddedCoursePriorities, currentUser);
            }

            if (learningPathAssignmentRequest.UpdatedCoursePriorities.Count > 0)
            {
                this.AddCoursesToGroup(groupId, learningPathAssignmentRequest.UpdatedCoursePriorities, currentUser);
            }

            bool asyncUpdation = learningPathAssignmentRequest.RemovedCourseIds.Count > 0 ||
                                 learningPathAssignmentRequest.AddedLearningPathIds.Count > 0 ||
                                 learningPathAssignmentRequest.RemovedLearningPathIds.Count > 0;
            if (asyncUpdation)
            {
                List<int> courseIdsToRemove = learningPathAssignmentRequest.RemovedCourseIds;

                if (learningPathAssignmentRequest.RemovedCourseIds.Count > 0)
                {
                    IGroup group = dataAccessFactory.GetGroupInstance();
                    ILearningPathCourse learningPathCourseDAO = dataAccessFactory.GetLearningPathCourseInstance(dataAccessFactory);

                    //// Minus those course ids that continue to remain assigned to this group via
                    //// any other learning paths from the course ids to be removed from the group.
                    HashSet<int> learningPathsInGroup = learningPathGroupDAO.GetAssignedLearningPaths(groupId).ToHashSet();
                    if (learningPathsInGroup != null && learningPathsInGroup.Any())
                    {
                        List<int> coursesInLearningPaths = learningPathCourseDAO.GetLearningPathCourses(learningPathsInGroup).ToList();

                        if (coursesInLearningPaths != null && coursesInLearningPaths.Any())
                        {
                            courseIdsToRemove = courseIdsToRemove.Except(coursesInLearningPaths).ToList();
                        }
                    }

                    //// Remove courses to group mapping
                    group.DeleteCoursesFromRestrictedCourseGroup(courseIdsToRemove, groupId);
                    group.DeleteCoursesInGroup(courseIdsToRemove, groupId);
                }

                GroupLearningPathUpdationMessage groupLearningPathUpdationMessage = new GroupLearningPathUpdationMessage
                {
                    GroupId = groupId,
                    AdminUserId = currentUser.Id,
                    OrganizationId = orgId,
                    LearningPathIdsAdded = learningPathAssignmentRequest.AddedLearningPathIds,
                    LearningPathIdsRemoved = learningPathAssignmentRequest.RemovedLearningPathIds,
                    CourseIdsToRemove = courseIdsToRemove
                };

                asyncOrchestrator.ProcessAsync(groupLearningPathUpdationAsyncProcessor, groupLearningPathUpdationMessage, AsyncTaskActionType.UpdateLearningPathsInGroup).GetAwaiter().GetResult();
            }
        }

        /// <summary>
        /// Removes the courses from group.
        /// </summary>
        /// <param name="currentUser">The current user object.</param>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="courseIdsToRemove">The course identifiers to remove.</param>
        public void RemoveCoursesFromGroup(MlxUser currentUser, int groupId, List<int> courseIdsToRemove)
        {
            if (groupId <= 0)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            if (!authorizationManager.CanPerformGroupAdminOperations(currentUser.Id, groupId, authorizationManager.ListRoles(currentUser)))
            {
                throw new SangamException(ErrorResource.ErrorPermissionDeniedForOperation, ErrorResourceCode.ErrorPermissionDeniedForOperation, HttpStatusCode.Forbidden, Severity.Significant);
            }

            if (courseIdsToRemove.Count() > 0)
            {
                IGroup group = dataAccessFactory.GetGroupInstance();

                HashSet<string> roles = authorizationManager.ListRoles(currentUser);
                courseIdsToRemove = group.FilterCoursesInCourseIds(courseIdsToRemove, groupId, currentUser.EmailAddress, roles);

                //// Filter out courses that are a part of one/ more learning path(s) assigned to the group.
                ILearningPathGroup learningPathGroupDAO = dataAccessFactory.GetLearningPathGroupInstance(dataAccessFactory);
                ILearningPathCourse learningPathCourseDAO = dataAccessFactory.GetLearningPathCourseInstance(dataAccessFactory);

                HashSet<int> learningPathsInGroup = learningPathGroupDAO.GetAssignedLearningPaths(groupId).ToHashSet();
                if (learningPathsInGroup != null && learningPathsInGroup.Any())
                {
                    List<int> coursesInLearningPaths = learningPathCourseDAO.GetLearningPathCourses(learningPathsInGroup).ToList();
                    if (coursesInLearningPaths != null && coursesInLearningPaths.Any())
                    {
                        courseIdsToRemove = courseIdsToRemove.Except(coursesInLearningPaths).ToList();
                    }
                }

                //// Remove courses to group mapping.
                group.DeleteCoursesFromRestrictedCourseGroup(courseIdsToRemove, groupId);
                group.DeleteCoursesInGroup(courseIdsToRemove, groupId);
                commonTaskHelper.LogOperationInAuditLog(currentUser.Id, 0, "Remove Courses From Group", "CourseIdsToRemove", string.Join(",", courseIdsToRemove), "GroupId", Convert.ToString(groupId));

                GroupCourseRemovalMessage groupCourseRemovalMessage = new GroupCourseRemovalMessage
                {
                    GroupId = groupId,
                    CourseIdsToRemove = courseIdsToRemove,
                    CurrentUserId = currentUser.Id
                };

                asyncOrchestrator.ProcessAsync(groupCourseRemovalAsyncProcessor, groupCourseRemovalMessage, AsyncTaskActionType.RemoveCoursesFromGroup).GetAwaiter().GetResult();
            }
        }

        /// <summary>
        /// Gets the group rules.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <returns>Rules Object</returns>
        public RulesObject GetGroupRules(int groupId)
        {
            if (groupId <= 0)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            if (!authorizationManager.CanPerformGroupAdminOperations(httpContextAccessor.HttpContext.GetCurrentUser().Id, groupId, httpContextAccessor.HttpContext.GetCurrentUserRoles()))
            {
                throw new SangamException(ErrorResource.ErrorPermissionDeniedForOperation, ErrorResourceCode.ErrorPermissionDeniedForOperation, HttpStatusCode.Forbidden, Severity.Significant);
            }

            IGroup group = dataAccessFactory.GetGroupInstance();

            string rules = group.GetGroupRules(groupId);

            if (!string.IsNullOrWhiteSpace(rules))
            {
                RulesObject rulesObj = JsonConvert.DeserializeObject<RulesObject>(rules);
                return rulesObj;
            }
            else
            {
                throw new SangamException(ErrorResource.ErrorInvalidGroup, ErrorResourceCode.ErrorInvalidGroup, HttpStatusCode.NotFound, Severity.Significant);
            }
        }

        /// <summary>
        /// Updates the group rules.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="rules">The rules.</param>
        /// <param name="isEditRules">True, if rules of the group need to be edited, false otherwise.</param>
        public async Task UpdateGroupRulesAsync(int groupId, RulesObject rules, bool isEditRules)
        {
            IGroup groupDao = dataAccessFactory.GetGroupInstance();

            if (groupId <= 0)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            // Validate if rules are based on valid profile fields.
            var organizationConfig = dataAccessFactory.GetOrganizationConfigNewInstance();

            // TODO Remove hardcoding once org id changes are done.
            var profileFields = await organizationConfig.GetCustomProfileFieldsAsync(Constants.DefaultOrganizationId);

            // Return error response if no custom profile fields exist in the system.
            if (profileFields == null)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(rules)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            if (rules == null || rules.Query == null || !rules.Query.Any())
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(rules)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            foreach (var queryItem in rules.Query)
            {
                if (queryItem == null || queryItem.Expr == null || string.IsNullOrWhiteSpace(queryItem.Field) || string.IsNullOrWhiteSpace(queryItem.FieldKey))
                {
                    throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(rules)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
                }

                if (queryItem.Expr.Operands == null || !queryItem.Expr.Operands.Any())
                {
                    throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(rules)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
                }

                var profileField = profileFields.FirstOrDefault(pf => pf.MappingId.Equals(Convert.ToInt32(queryItem.FieldKey)));

                if (profileField == null)
                {
                    throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(rules)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
                }

                // if pf is dependent pf
                // check if top level pf is also part of the rules query
                if (profileField.TopLevelMappingId != 0)
                {
                    if (!rules.Query.Any(q => profileField.TopLevelMappingId.Equals(Convert.ToInt32(q.FieldKey))))
                    {
                        throw new SangamException(
                            string.Format(ErrorResource.ErrorSGRTopLevelFieldNotSpecified, profileField.MappingId),
                            ErrorResourceCode.ErrorSGRTopLevelFieldNotSpecified,
                            HttpStatusCode.PreconditionFailed,
                            Severity.Minor);
                    }

                    if (profileField is SelectType selectTypePF)
                    {
                        // [TODO] :: Add unit test to verify the method ValidateAssociationValuesCheck is called.
                        List<string> associationValues = rules.Query.Where(q => selectTypePF.TopLevelMappingId.Equals(Convert.ToInt32(q.FieldKey))).FirstOrDefault().Expr.Operands;
                        ProfileServiceValidationHelper.ValidateAssociationValuesCheck(selectTypePF.OptionsTrieMap, queryItem.Expr.Operands, associationValues);
                        ProfileServiceValidationHelper.ValidValuesCheck(selectTypePF.OptionsTrieMap, queryItem.Expr.Operands);
                    }
                }
            }

            int groupID = Convert.ToInt32(groupId);
            int creatorId = httpContextAccessor.HttpContext.GetCurrentUser().Id;

            // Associate rules to the group
            groupDao.UpdateRulesInGroup(groupID, JsonConvert.SerializeObject(rules));

            this.RuleBasedImportToGroup(groupDao, creatorId, JsonConvert.SerializeObject(rules).ToString(), groupID, isEditRules);
        }

        /// <summary>
        /// Gets the groups synchronize status.
        /// </summary>
        /// <returns>Processing Status</returns>
        public ProcessingStatus GetGroupsSyncStatus()
        {
            IUserStatus userStatus = dataAccessFactory.GetUserStatusInstance();
            DataAccess.Entities.UserStatus user = userStatus.GetUserStatus(httpContextAccessor.HttpContext.GetCurrentUser().Id);
            if (user != null && user.Status == (byte)GroupStatus.Processing)
            {
                return ProcessingStatus.InProgress;
            }
            else
            {
                return ProcessingStatus.Done;
            }
        }

        /// <summary>
        /// Synchronizes the groups for admin.
        /// </summary>
        /// <returns>Processing Status</returns>
        public ProcessingStatus SyncGroupsForAdmin()
        {
            if (ConfigHelper.DeploymentType == DeploymentType.MicrosoftTeams)
            {
                return userLoginService.ProcessUserGroupsSyncAction(httpContextAccessor.HttpContext.GetCurrentUser().Id);
            }

            return ProcessingStatus.Done;
        }

        /// <summary>
        /// Gets the group users synchronize status.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <returns>Processing Status</returns>
        public ProcessingStatus GetGroupUsersSyncStatus(int groupId)
        {
            if (groupId <= 0)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            if (!authorizationManager.CanPerformGroupAdminOperations(httpContextAccessor.HttpContext.GetCurrentUser().Id, groupId, httpContextAccessor.HttpContext.GetCurrentUserRoles()))
            {
                throw new SangamException(ErrorResource.ErrorPermissionDeniedForOperation, ErrorResourceCode.ErrorPermissionDeniedForOperation, HttpStatusCode.Forbidden, Severity.Significant);
            }

            IGroupMapping groupMapping = dataAccessFactory.GetGroupMappingInstance();
            GroupMapping group = groupMapping.GetGroupMapping(groupId);
            if (group != null && group.Status == (byte)GroupStatus.Processing)
            {
                return ProcessingStatus.InProgress;
            }
            else
            {
                return ProcessingStatus.Done;
            }
        }

        /// <summary>
        /// Synchronizes the users for group.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <returns>Processing Status</returns>
        public ProcessingStatus SyncUsersForGroup(int groupId)
        {
            if (groupId <= 0)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            if (!authorizationManager.CanPerformGroupAdminOperations(httpContextAccessor.HttpContext.GetCurrentUser().Id, groupId, httpContextAccessor.HttpContext.GetCurrentUserRoles()))
            {
                throw new SangamException(ErrorResource.ErrorPermissionDeniedForOperation, ErrorResourceCode.ErrorPermissionDeniedForOperation, HttpStatusCode.Forbidden, Severity.Significant);
            }

            IGroupActionPerformedService groupActionPerformedService = groupActionTriggerServiceProvider.GetGroupActionTriggerService(ConfigHelper.DeploymentType);
            return groupActionPerformedService.ProcessGroupActionPerformed(groupId);
        }

        /// <summary>
        /// Adds the courses to restrictedCourseGroup.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="coursesToAdd">The courses to add.</param>
        /// <param name="currentUser">The current user.</param>
        public async Task AddCoursesToRestrictedCourseGroupAsync(int groupId, CourseIdDataHolder coursesToAdd, MlxUser currentUser)
        {
            if (groupId <= 0)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            var userRoles = authorizationManager.ListRoles(currentUser);
            if (!authorizationManager.CanPerformRestrictedCourseGroupAdminOperations(userRoles) || !authorizationManager.CanPerformGroupAdminOperations(currentUser.Id, groupId, userRoles))
            {
                throw new SangamException(ErrorResource.ErrorPermissionDeniedForOperation, ErrorResourceCode.ErrorPermissionDeniedForOperation, HttpStatusCode.Forbidden, Severity.Significant);
            }

            IGroup group = dataAccessFactory.GetGroupInstance();

            if (!await group.IsValidGroupAsync(groupId))
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            List<int> courseIds = coursesToAdd.CourseIds;

            if (courseIds.Count() > 0)
            {
                group.AddCoursesToRestrictedCourseGroup(httpContextAccessor.HttpContext.GetCurrentUser().Id, courseIds, groupId);
            }
        }

        /// <summary>
        /// Removes the courses from restrictedCourseGroup and courseGroup.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="coursesToRemove">The courses to remove.</param>
        public void RemoveCoursesFromRestrictedCourseGroup(int groupId, CourseIdDataHolder coursesToRemove)
        {
            if (groupId <= 0)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(groupId)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            if (!authorizationManager.CanPerformRestrictedCourseGroupAdminOperations(httpContextAccessor.HttpContext.GetCurrentUserRoles()))
            {
                throw new SangamException(ErrorResource.ErrorPermissionDeniedForOperation, ErrorResourceCode.ErrorPermissionDeniedForOperation, HttpStatusCode.Forbidden, Severity.Significant);
            }

            List<int> courseIds = coursesToRemove.CourseIds;

            if (courseIds.Count() > 0)
            {
                IGroup group = dataAccessFactory.GetGroupInstance();
                group.DeleteCoursesFromRestrictedCourseGroup(courseIds, groupId);
                group.DeleteCoursesInGroup(courseIds, groupId);
            }
        }

        /// <summary>
        /// Checks whether current user has access to update group rules.
        /// </summary>
        /// <returns>Whether current admin has access to update group rules.</returns>
        public bool CanCreateOrEditSmartGroup()
        {
            var currentUser = this.httpContextAccessor.HttpContext.GetCurrentUser();
            if (authorizationManager.IsUserInRole(currentUser.RoleBitmask, Roles.SuperAdministrator) ||
                authorizationManager.IsUserInRole(currentUser.RoleBitmask, Roles.GroupAdministrator))
            {
                return true;
            }

            return this.dataAccessFactory.GetOrgAdminInstance().IsUserOrganizationAdmin(this.httpContextAccessor.HttpContext.GetCurrentUser().EmailAddress);
        }

        /// <inheritdoc/>
        public async Task<HomeModel> GetGroupCategoriesAndCoursesAsync(OrganizationDTO org, int groupId, string currentLanguageCode = "")
        {
            // Group admins can be restricted from assigning any course in the group org
            // or default org (in case global content is switched on) to the group by super admins.
            // RestrictGroupCourseFlag can be switched on from settings UI.
            // RestrictGroupCourseFlag enables super admin to select from a list of courses which group admin can see
            // while assigning courses to group.
            // Interestingly this api is used for both of the above flows.
            // UI uses 'restrictCourse' flag to switch between, restricting the assignable courses and assign courses.
            RestrictedGroupType restrictedGroupType = dataAccessFactory.GetGlobalConfigInstance().IsRestrictGroupCourseFlagEnabled();
            bool isRestrictGroupCourseFlagEnabled = RestrictedGroupType.Enabled.Equals(restrictedGroupType);

            // Fetch all the assignable categories and courses to the group.
            HomeModelLocalized orgCategoriesAndCourses = await dataAccessFactory.GetOfferAdminInstance().GetOrganizationCategoriesAndCoursesAsync(org);

            // If course restriction is switched on.
            // Fetch all the courses in restricted list which can be assigned to the group.
            if (isRestrictGroupCourseFlagEnabled)
            {
                orgCategoriesAndCourses.RestrictedCourseItems = await dataAccessFactory.GetOfferAdminInstance().GetRestrictedCoursesAsync(groupId);
            }

            // Fetch all course & category in Default Org, when the deployment is multi-org and IsGlobalContentEnabled flag is enabled.
            if (org.Id != Constants.DefaultOrganizationId && (configHelper.GetMultiOrgDeployment() && configHelper.GetGlobalContent()))
            {
                // Get default org categories and courses.
                HomeModelLocalized defaultOrgCategoriesAndCourses = await dataAccessFactory.GetOfferAdminInstance().GetOrganizationCategoriesAndCoursesAsync(
                    new OrganizationDTO
                    {
                        Id = Constants.DefaultOrganizationId,
                        Name = Constants.DefaultOrganizationName
                    },
                    true);

                // Add default org
                if (defaultOrgCategoriesAndCourses.Offers != null)
                {
                    orgCategoriesAndCourses.Offers.AddRange(defaultOrgCategoriesAndCourses.Offers);
                }

                if (defaultOrgCategoriesAndCourses.CourseItems != null)
                {
                    orgCategoriesAndCourses.CourseItems.AddRange(defaultOrgCategoriesAndCourses.CourseItems);
                }
            }

            // update blob api path for logo and image urls
            orgCategoriesAndCourses.Offers?.ForEach(x => x.Logo = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(x.Logo)));
            orgCategoriesAndCourses.CourseItems?.ForEach(x => x.Logo = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(x.Logo)));
            orgCategoriesAndCourses.RestrictedCourseItems?.ForEach(x => x.Logo = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(x.Logo)));

            // Note: We should not include the representation in service layer.
            // Representation should be separate from business logic.
            List<CategoryListInfo> categories = new List<CategoryListInfo>();
            List<CourseCategoryInfo> courses = new List<CourseCategoryInfo>();
            List<CourseCategoryInfo> restrictedCourses = new List<CourseCategoryInfo>();

            orgCategoriesAndCourses.Offers?.ForEach(category =>
            {
                string name = category.Name;
                if (!string.IsNullOrWhiteSpace(category.LocalizedNames))
                {
                    List<LocalizedData> localizedNames = JsonConvert.DeserializeObject<List<LocalizedData>>(category.LocalizedNames);
                    if (localizedNames.Exists((item) => string.Equals(item.LanguageCode, currentLanguageCode)))
                    {
                        name = localizedNames.Find((item) => string.Equals(item.LanguageCode, currentLanguageCode)).Value;
                    }
                }

                CategoryListInfo offer = new CategoryListInfo
                {
                    Id = category.Id,
                    Name = name,
                    Names = null,
                    DefaultLanguageCode = null,
                    Logo = category.Logo,
                    OrganizationId = category.OrganizationId,
                    OrganizationName = category.OrganizationName,
                };

                categories.Add(offer);
            });

            orgCategoriesAndCourses.CourseItems?.ForEach(course =>
            {
                string name = course.ParentName;
                if (!string.IsNullOrWhiteSpace(course.LocalizedParentNames))
                {
                    List<LocalizedData> localizedNames = JsonConvert.DeserializeObject<List<LocalizedData>>(course.LocalizedParentNames);
                    if (localizedNames.Exists((item) => string.Equals(item.LanguageCode, currentLanguageCode)))
                    {
                        name = localizedNames.Find((item) => string.Equals(item.LanguageCode, currentLanguageCode)).Value;
                    }
                }

                CourseCategoryInfo courseItem = new CourseCategoryInfo
                {
                    Id = course.Id,
                    ParentId = course.ParentId,
                    Name = course.Name,
                    ParentName = name,
                    ParentNames = null,
                    ParentDefaultLanguageCode = null,
                    Description = course.Description,
                    Logo = course.Logo,
                    OrganizationId = course.OrganizationId,
                    OrganizationName = course.OrganizationName,
                    EnrollmentType = course.EnrollmentType,
                    IsCertificate = course.IsCertificate,
                    ContentLanguage = course.ContentLanguage,
                    ParentCourseId = course.ParentCourseId,
                    LearningFlowType = course.LearningFlowType,
                    CertificateTemplateId = course.CertificateTemplateId,
                    NumPublishedLessons = course.NumPublishedLessons,
                    NumPublishedKCs = course.NumPublishedKCs,
                    FeedbackFormUrl = course.FeedbackFormUrl,
                    ImportContentType = (ImportContentType)course.ImportContentType,
                    ImportContentURL = course.ImportContentURL,
                    OfflineSync = course.OfflineSync,
                };
                courses.Add(courseItem);
            });

            orgCategoriesAndCourses.RestrictedCourseItems?.ForEach(restrictedCourse =>
            {
                string name = restrictedCourse.ParentName;
                if (!string.IsNullOrWhiteSpace(restrictedCourse.LocalizedParentNames))
                {
                    List<LocalizedData> localizedNames = JsonConvert.DeserializeObject<List<LocalizedData>>(restrictedCourse.LocalizedParentNames);
                    if (localizedNames.Exists((item) => string.Equals(item.LanguageCode, currentLanguageCode)))
                    {
                        name = localizedNames.Find((item) => string.Equals(item.LanguageCode, currentLanguageCode)).Value;
                    }
                }

                CourseCategoryInfo courseItem = new CourseCategoryInfo
                {
                    Id = restrictedCourse.Id,
                    ParentId = restrictedCourse.ParentId,
                    Name = restrictedCourse.Name,
                    ParentName = name,
                    ParentNames = null,
                    ParentDefaultLanguageCode = null,
                    Description = restrictedCourse.Description,
                    Logo = restrictedCourse.Logo,
                    OrganizationId = restrictedCourse.OrganizationId,
                    OrganizationName = restrictedCourse.OrganizationName,
                    EnrollmentType = restrictedCourse.EnrollmentType,
                    IsCertificate = restrictedCourse.IsCertificate,
                    ContentLanguage = restrictedCourse.ContentLanguage,
                    ParentCourseId = restrictedCourse.ParentCourseId,
                    LearningFlowType = restrictedCourse.LearningFlowType,
                    CertificateTemplateId = restrictedCourse.CertificateTemplateId,
                    NumPublishedLessons = restrictedCourse.NumPublishedLessons,
                    NumPublishedKCs = restrictedCourse.NumPublishedKCs,
                    FeedbackFormUrl = restrictedCourse.FeedbackFormUrl,
                    ImportContentType = (ImportContentType)restrictedCourse.ImportContentType,
                    ImportContentURL = restrictedCourse.ImportContentURL,
                    OfflineSync = restrictedCourse.OfflineSync,
                };
                restrictedCourses.Add(courseItem);
            });

            return new HomeModel
            {
                Offers = categories,
                CourseItems = courses,
                RestrictedCourseItems = restrictedCourses,
            };
        }

        /// <summary>
        /// Prepares the category course information response.
        /// </summary>
        /// <param name="modelEntity">The model entity.</param>
        /// <param name="restrictCourse">if set to <c>true</c> [restrict course].</param>
        /// <returns>
        /// The CategoryCourseInfo
        /// </returns>
        public CategoryCourseInfo PrepareCategoryCourseInfoResponse(HomeModel modelEntity, bool restrictCourse)
        {
            // Prepare response for Restrict Course tab in UI
            if (restrictCourse)
            {
                if (!authorizationManager.CanPerformRestrictedCourseGroupAdminOperations(httpContextAccessor.HttpContext.GetCurrentUserRoles()))
                {
                    throw new SangamException(ErrorResource.ErrorPermissionDeniedForOperation, ErrorResourceCode.ErrorPermissionDeniedForOperation, HttpStatusCode.Forbidden, Severity.Significant);
                }

                var categoryList = new List<CategoryInfo>();
                categoryList = modelEntity.Offers.ConvertAll(x => new CategoryInfo
                {
                    CategoryIdKey = x.Id,
                    CategoryName = x.Name,
                    CategoryNames = null,
                    DefaultLanguageCode = null
                }).OrderBy(x => x.CategoryName).ToList();

                return new CategoryCourseInfo()
                {
                    CategoryList = categoryList,
                    RestrictedCourseList = modelEntity.RestrictedCourseItems.ConvertAll(x => new CourseInfo { CourseIdKey = x.Id, CourseName = x.Name, ParentId = x.ParentId }).OrderBy(x => x.CourseName).ToList(),
                    CourseList = modelEntity.CourseItems.ConvertAll(x => new CourseInfo { CourseIdKey = x.Id, CourseName = x.Name, ParentId = x.ParentId }).OrderBy(x => x.CourseName).ToList()
                };
            }
            else
            {
                // Prepare response for Assign Course tab in UI
                RestrictedGroupType restrictedGroupType = dataAccessFactory.GetGlobalConfigInstance().IsRestrictGroupCourseFlagEnabled();
                bool isRestrictGroupCourseFlagEnabled = RestrictedGroupType.Enabled.Equals(restrictedGroupType);
                List<CourseInfo> courseList = null;
                if (isRestrictGroupCourseFlagEnabled)
                {
                    courseList = modelEntity.RestrictedCourseItems.ConvertAll(x => new CourseInfo { CourseIdKey = x.Id, CourseName = x.Name, ParentId = x.ParentId }).OrderBy(x => x.CourseName).ToList();
                }
                else
                {
                    courseList = modelEntity.CourseItems.ConvertAll(x => new CourseInfo { CourseIdKey = x.Id, CourseName = x.Name, ParentId = x.ParentId }).OrderBy(x => x.CourseName).ToList();
                }

                var categoryList = new List<CategoryInfo>();
                categoryList = modelEntity.Offers.ConvertAll(x => new CategoryInfo
                {
                    CategoryIdKey = x.Id,
                    CategoryName = x.Name,
                    CategoryNames = null,
                    DefaultLanguageCode = null
                }).OrderBy(x => x.CategoryName).ToList();

                return new CategoryCourseInfo()
                {
                    CategoryList = categoryList,
                    CourseList = courseList
                };
            }
        }

        /// <inheritdoc/>
        public async Task UpsertUsersAsync(
            OrganizationDTO org,
            int groupId,
            List<UserDto> users,
            int apiCaller,
            int errorLimit,
            bool isAsync = false)
        {
            (List<UserDto> newUsers, List<MLXUser> existingUsers) = await NewAndExistingUsersAsync(users);

            // Blocking existing user organization.
            CanUserBeAddedToGroup(org, existingUsers, errorLimit);

            // validate offline new username and password
            // we are validating all users, so that we can aggregate the
            // validation exception and will start registration only if all user details are valid
            await ValidateOfflineUserDetailsAsync(newUsers, errorLimit);

            var id = Guid.NewGuid().ToString();
            await UploadUsersToBlobAsync(id, users);

            var addUsersToAGroupMsg = new AddUsersToAGroupMessage
            {
                Id = id,
                ContainerName = Constants.UsersBulkOperationsContainerName,
                GroupId = groupId,
                ApiCaller = apiCaller,
            };

            logger.LogInformation($"Pushing : {nameof(AddUsersToAGroupMessage)} message. Id : {id}.");
            await AddOfflineApplicationUsersAsync(newUsers);
            await asyncOrchestrator.ProcessV2Async(addUsersToAGroupAsyncProcessor, addUsersToAGroupMsg, AsyncTaskActionType.AddUsersToAGroup, !isAsync);
        }

        /// <summary>
        /// Uploads users to blob storage.
        /// </summary>
        internal async Task UploadUsersToBlobAsync(string id, List<UserDto> users)
        {
            var ms = new MemoryStream();
            Serializer.Serialize(ms, users);
            ms.Position = 0;

            await cloudStorage.UploadBlobAsync(
                id,
                MediaTypeNames.Application.Octet,
                ms,
                Constants.UsersBulkOperationsContainerName,
                false);
        }

        /// <summary>
        /// Create 2 separate list of users
        /// 1. New users to be added.
        /// 2. Existing users to be updated.
        /// </summary>
        internal async Task<(List<UserDto>, List<MLXUser>)> NewAndExistingUsersAsync(List<UserDto> users)
        {
            var newUsers = new List<UserDto>();
            var existingUsers = new List<MLXUser>();

            var userIdentities = users.Select(u => u.Identity).ToList();

            IUser userInstance = dataAccessFactory.GetUserInstance();

            // Existing users.
            List<MLXUser> mlxUsers = await userInstance.ListUsersAsync(userIdentities);

            var usersMap = new Dictionary<string, MLXUser>();
            foreach (var mlxUser in mlxUsers)
            {
                usersMap.Add(mlxUser.EmailAddress, mlxUser);
            }

            foreach (var user in users)
            {
                // Check if user existed.
                usersMap.TryGetValue(user.Identity, out MLXUser existingUser);
                if (existingUser == null)
                {
                    newUsers.Add(user);
                }
                else
                {
                    existingUsers.Add(existingUser);
                }
            }

            return (newUsers, existingUsers);
        }

        /// <summary>
        /// Checking is user organization updated is triggered from add user to group flow.
        /// </summary>
        internal void CanUserBeAddedToGroup(OrganizationDTO org, List<MLXUser> existingUsers, int errorLimit)
        {
            var exceptions = new List<Exception>();

            foreach (var existingUser in existingUsers)
            {
                if (existingUser.OrganizationID != org.Id)
                {
                    exceptions.Add(new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: "UserOrganizationUpdateNotAllowed",
                            message: string.Format("User '{0} {1}' already exists in a different org.", existingUser.FirstName, existingUser.LastName)));

                    // Error limit encountered check.
                    // In case of 'errorLimit' is touched return.
                    if (exceptions.Count >= errorLimit)
                    {
                        throw new HttpAggregateException(
                            string.Format(
                                "Multiple errors encountered. Returning first '{0}' errors and stopping further processing. There can be more errors.",
                                errorLimit),
                            exceptions);
                    }
                }
            }

            if (exceptions.Count > 0)
            {
                throw new HttpAggregateException(exceptions);
            }
        }

        /// <summary>
        /// Fetches users in batches, filters based on rules and imports to group.
        /// </summary>
        /// <param name="groupDao">Data accessor object to fetch group details.</param>
        /// <param name="creatorId">The id of group creator.</param>
        /// <param name="rulesJsonString">The rules JSON string.</param>
        /// <param name="groupId">The group Id.</param>
        /// <param name="isEditRules">True, if rules of the group need to be edited, false otherwise.</param>
        /// <returns>Whether success was complete or partial.</returns>
        internal bool RuleBasedImportToGroup(IGroup groupDao, int creatorId, string rulesJsonString, int groupId, bool isEditRules = false)
        {
            int totalUsers = this.dataAccessFactory.GetUserInstance().GetUsersCount();
            bool success = true;

            int orgId = groupDao.GetGroupOrganizationId(groupId);

            ////First row index of page.
            int firstRowIndex = 0;

            while (firstRowIndex < totalUsers)
            {
                // Add the user to the smart group async
                SmartGroupUserAdditionDeletionMessage smartGroupUserAdditionMessage = new SmartGroupUserAdditionDeletionMessage
                {
                    GroupId = groupId,
                    CreatorId = creatorId,
                    RulesJsonString = rulesJsonString,
                    OrgId = orgId,
                    FirstRowIndex = firstRowIndex,
                    PageSize = pageSize,
                    UserAdditionScenario = isEditRules ? UpdateSmartGroupRulesScenario.EDIT_RULES.ToString() : UpdateSmartGroupRulesScenario.CREATE_GROUP.ToString()
                };

                asyncOrchestrator.ProcessAsync(smartGroupUserUpdationAsyncProcessor, smartGroupUserAdditionMessage, AsyncTaskActionType.SmartGroupUserUpdation).GetAwaiter().GetResult();

                //// Increment index in order to fetch next batch of users.
                firstRowIndex += pageSize;
            }

            return success;
        }

        /// <summary>
        /// Generate group notification.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <param name="courseList">The course list.</param>
        /// <param name="currentUserId">The current user Id.</param>
        internal void GenerateGroupNotifications(int groupId, List<CourseInfo> courseList, int currentUserId)
        {
            // Generate notification for courses added to the group. No explicit check for publish as only published courses can be added to group.
            IGroup groupDataAccess = dataAccessFactory.GetGroupInstance();

            List<int> userIdList = groupDataAccess.GetUsersInGroup(groupId);
            notificationHelper.GenerateCourseNotification(courseList, currentUserId, userIdList, LocResources.GlobalResource.NotificationMessage2, (byte)CourseRegistrationFlow.AdminManaged);
        }

        /// <summary>
        /// Adding users to identity database.
        /// </summary>
        /// <param name="userList">List of users.</param>
        /// <returns>Add to the identity database.</returns>
        internal async Task AddOfflineApplicationUsersAsync(List<UserDto> userList)
        {
            if (ConfigHelper.HubDevice)
            {
                foreach (var user in userList)
                {
                    if (user.OfflineIdentity != null)
                    {
                        await userManagerService.AddUserAsync(user.Identity, user.Password, user.FirstName, user.LastName, true);
                    }
                    else
                    {
                        logger.LogInformation(string.Format("Offline user not found. User identity {0}", LoggerHelper.ScrubLog(user.Identity)));
                    }
                }
            }
        }

        /// <summary>
        /// Method for validating new offline username and password
        /// </summary>
        /// <param name="userList">UserList for validation</param>
        /// <param name="errorLimit">Error limit</param>
        /// <returns>A <see cref="Task"/> representing the result of the asynchronous operation.</returns>
        internal async Task ValidateOfflineUserDetailsAsync(List<UserDto> userList, int errorLimit)
        {
            var exceptions = new List<Exception>();

            if (ConfigHelper.HubDevice)
            {
                foreach (var user in userList)
                {
                    if (user.OfflineIdentity != null)
                    {
                        try
                        {
                            await userManagerService.ValidateUserAsync(user.Identity, user.Password);
                        }
                        catch (Exception ex)
                        {
                            exceptions.Add(ex);

                            // Error limit encountered check.
                            // In case of 'errorLimit' is touched return.
                            if (exceptions.Count >= errorLimit)
                            {
                                throw new HttpAggregateException(
                                    string.Format(
                                        "Multiple errors encountered. Returning first '{0}' errors and stopping further processing. There can be more errors.",
                                        errorLimit),
                                    exceptions);
                            }
                        }
                    }
                    else
                    {
                        logger.LogInformation(string.Format("Offline user not found. User identity {0}", LoggerHelper.ScrubLog(user.Identity)));
                    }
                }
            }

            if (exceptions.Count > 0)
            {
                throw new HttpAggregateException(exceptions);
            }
        }
    }
}
