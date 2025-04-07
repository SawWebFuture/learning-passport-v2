// ***********************************************************************
// <copyright file="UserServiceInternal.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.DataAccessors;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.Models.Users;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using Microsoft.Learning.Mlx.StAL;

    using ProtoBuf;

    /// <summary>
    /// Class UserServiceInternal
    /// </summary>
    /// <seealso cref="IUserServiceInternal" />
    [SuppressMessage("StyleCop.CSharp.NamingRules", "SA1305:FieldNamesMustNotUseHungarianNotation", Justification = "Requires StyleCop Update.")]
    public sealed class UserServiceInternal : IUserServiceInternal
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<UserServiceInternal> logger;

        /// <summary>
        /// Instance of IDataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        ///  Instance of UserDataImportHelper
        /// </summary>
        private readonly UserDataImportHelper userDataImportHelper;

        /// <summary>
        /// Instance of BlobOperation class.
        /// </summary>
        private readonly BlobOperation blobOperation;

        /// <summary>
        /// Private instance of the injected AsyncOperationOrchestrator
        /// </summary>
        private readonly AsyncOperationOrchestrator asyncOrchestrator;

        /// <summary>
        /// Instance of DeviceDataSyncProcessor
        /// </summary>
        private readonly DeviceDataSyncProcessor deviceDataSyncProcessor;

        /// <summary>
        /// Instance of SecureAccessHelper
        /// </summary>
        private readonly SecureAccessHelper secureAccessHelper;

        /// <summary>
        /// Private instance of the injected userDeletionAsyncProcessor
        /// </summary>
        private readonly UserDeletionAsyncProcessor userDeletionAsyncProcessor;

        /// <summary>
        /// Private instance of the injected UpsertUserAsyncProcessor
        /// </summary>
        private readonly UpsertUsersAsyncProcessor upsertUsersAsyncProcessor;

        /// <summary>
        /// Private instance of the injected UserContactMigrationAsyncProcessor
        /// </summary>
        private readonly UserContactMigrationAsyncProcessor userContactMigrationAsyncProcessor;        

        /// <summary>
        /// Instance of BlobStore.
        /// </summary>
        private readonly CloudStorageHelper cloudStorage;

        /// <summary>
        /// Private instance of UserManagerService.
        /// </summary>
        private readonly IManageUserService userManagerService;

        /// <summary>
        /// AuthorizationManager instance used for authorization.
        /// </summary>
        private readonly AuthorizationManager authorizationManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserServiceInternal"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of IDataAcessFactory.</param>
        /// <param name="userDataImportHelper"> Instance of UserDataImportHelper</param>
        /// <param name="blobOperation">Instance of Blob operation.</param>
        /// <param name="asyncOrchestrator">Async Operation Orchestrator</param>
        /// <param name="deviceDataSyncProcessor">Instance of DeviceDataSyncProcessor.</param>
        /// <param name="secureAccessHelper">Secure Access Helper Instance</param>
        /// <param name="userDeletionAsyncProcessor">Instance of UserDeletionAsyncProvcessor.</param>
        /// <param name="upsertUsersAsyncProcessor">Instance of UpsertUsersAsyncProcessor.</param>
        /// <param name="userContactMigrationAsyncProcessor">Instance of UserContactMigrationAsyncProcessor.</param>
        /// <param name="cloudStorage">Cloud storage helper.</param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        /// <param name="userManagerService">User manager service instance.</param>
        public UserServiceInternal(
            ILogger<UserServiceInternal> logger,
            IDataAccessFactory dataAccessFactory,
            UserDataImportHelper userDataImportHelper,
            BlobOperation blobOperation,
            AsyncOperationOrchestrator asyncOrchestrator,
            DeviceDataSyncProcessor deviceDataSyncProcessor,
            SecureAccessHelper secureAccessHelper,
            UserDeletionAsyncProcessor userDeletionAsyncProcessor,
            UpsertUsersAsyncProcessor upsertUsersAsyncProcessor,
            UserContactMigrationAsyncProcessor userContactMigrationAsyncProcessor,
            CloudStorageHelper cloudStorage, 
            AuthorizationManager authorizationManager,
            IManageUserService userManagerService = null)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.userDataImportHelper = userDataImportHelper;
            this.blobOperation = blobOperation;
            this.asyncOrchestrator = asyncOrchestrator;
            this.deviceDataSyncProcessor = deviceDataSyncProcessor;
            this.secureAccessHelper = secureAccessHelper;
            this.userDeletionAsyncProcessor = userDeletionAsyncProcessor;
            this.upsertUsersAsyncProcessor = upsertUsersAsyncProcessor;
            this.userContactMigrationAsyncProcessor = userContactMigrationAsyncProcessor;
            this.cloudStorage = cloudStorage;
            this.authorizationManager = authorizationManager;
            this.userManagerService = userManagerService;
        }

        /// <summary>
        /// Updates a user's contact.
        /// </summary>
        /// [TODO] :: [kinsingh] This flow doesn't work for offline currently. Fix this.
        /// <param name="userContacts">Current contact and the contact which is supposed to replace the current contact of the user.</param>
        public void UpdateUserContact(UserContactDataHolder userContacts)
        {
            ServiceHelper.ValidateIdentityFormat(logger, userContacts.CurrentContact);
            ServiceHelper.ValidateIdentityFormat(logger, userContacts.NewContact);

            IUser userDAO = dataAccessFactory.GetUserInstance();
            int errorCode = userDAO.UpdateUserContact(userContacts.CurrentContact, userContacts.NewContact);

            if (errorCode != 0)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.ErrorUserContactUpdateGeneric);
            }
        }

        /// <summary>
        /// List of users with email Address or first name or last name matches the search term.
        /// </summary>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="user">The user object.</param>
        /// <returns>List of users</returns>
        public List<MlxUser> SearchUsers(string searchTerm, MlxUser user)
        {
            IUser userDAO = dataAccessFactory.GetUserInstance();
            bool isOrgAdmin = dataAccessFactory.GetOrgAdminInstance().IsUserOrganizationAdmin(user.EmailAddress) &&
                !authorizationManager.IsUserInRole(user.RoleBitmask, Roles.SuperAdministrator);
            List<MlxUser> usersList = userDAO.SearchUsers(searchTerm, isOrgAdmin ? user : null);

            if (usersList != null)
            {
                foreach (MlxUser mlxUser in usersList)
                {
                    mlxUser.ProfilePicUrl = secureAccessHelper.GetBlobSasUri(mlxUser.ProfilePicUrl);
                }
            }

            return usersList;
        }

        /// <inheritdoc/>
        public List<MlxUser> SearchUsersInAnOrganization(int orgId, string searchTerm)
        {
            List<MlxUser> usersList = dataAccessFactory.GetUserInstance().SearchUsersInAnOrganization(orgId, searchTerm);

            if (usersList != null)
            {
                foreach (MlxUser mlxUser in usersList)
                {
                    mlxUser.ProfilePicUrl = secureAccessHelper.GetBlobSasUri(mlxUser.ProfilePicUrl);
                }
            }

            return usersList;
        }

        /// <summary>
        /// Deletes the users.
        /// </summary>
        /// <param name="adminUserId">The admin user identifier.</param>
        /// <param name="userIds">The user ids to delete.</param>
        public async Task DeleteUsersAsync(int adminUserId, List<int> userIds)
        {
            if (userIds.Count() > 0)
            {
                IUser userDAO = dataAccessFactory.GetUserInstance();
                List<UserProfileImage> profilePics = userDAO.GetUserProfilePic(userIds);

                UserDeletionMessage userDeletionMessage = new UserDeletionMessage
                {
                    AdminUserId = adminUserId,
                    UserIds = userIds
                };

                List<string> userContacts = new List<string>();

                if (ConfigHelper.HubDevice)
                {
                    // User email IDs are needed to delete users in Identity database for offline, but the deletion flow should happen only after deleting users from MCT Db.
                    foreach (int userId in userIds)
                    {
                        userContacts.Add(userDAO.Get(userId).EmailAddress);
                    }
                }

                // Soft Deleting Users
                await userDAO.DeleteUsersAsync(adminUserId, string.Join(UserDataAccessor.DeleteUsersDelimiter, userIds), true);

                // Queueing users for hard delete
                await asyncOrchestrator.ProcessAsync(userDeletionAsyncProcessor, userDeletionMessage, AsyncTaskActionType.DeleteUsers);

                // Deletion of users from Identity database
                await this.DeleteOfflineApplicationUsersAsync(userContacts);

                foreach (UserProfileImage profilePic in profilePics)
                {
                    //// Asynchronous deletion of user profile images
                    await blobOperation.RemoveBlobDataAsync(profilePic.ProfileImage);
                }
            }
        }

        /// <summary>
        /// Gets progress details for all users
        /// </summary>
        /// <returns>Instance of users progress model</returns>
        [ExcludeFromCodeCoverage]
        public UsersProgress ExportAllUsersProgress()
        {
            return this.deviceDataSyncProcessor.ExportUserProgress();
        }

        /// <summary>
        /// Imports or uploads user progress exported by an offline hub into a cloud server
        /// </summary>
        /// <param name="files">Files exported by the offline hub device</param>
        /// <param name="userId">The user identifier.</param>
        [ExcludeFromCodeCoverage]
        public async Task ImportUsersProgressAsync(IFormFileCollection files, int userId)
        {
            for (int i = 0; i < files.Count; ++i)
            {
                IFormFile progressFile = files[i];
                await this.deviceDataSyncProcessor.UploadUserProgressDataAsync(progressFile.OpenReadStream(), userId);
            }
        }

        /// <summary>
        /// Update the Organization Identifier for the user
        /// </summary>
        /// <param name="userContact">The User's Contact.</param>
        /// <param name="organizationName">The name of the new organization.</param>
        /// <param name="callerId">The calling user identifier.</param>
        public async Task UpdateUserOrganizationAsync(string userContact, string organizationName, int callerId)
        {
            IUser userDAO = this.dataAccessFactory.GetUserInstance();
            MLXUser user = await userDAO.GetUserBasedOnContactAsync(userContact);
            OrganizationDTO organization = this.dataAccessFactory.GetOrganizationInstance().GetOrganizationByName(organizationName);

            userDAO.UpdateUserOrganization(user.UserID, organization.Id, user.EmailAddress);

            IGroup groupDAO = this.dataAccessFactory.GetGroupInstance();
            List<GroupInfo> ruleBasedGroupsInOrg = groupDAO.GetAllRuleBasedGroups(organization.Id);
            List<int> eligibleSmartGroups = userDAO.FilterSmartGroupsForUser(ruleBasedGroupsInOrg, user.CustomProfileFields);

            if (eligibleSmartGroups.Any())
            {
                string groupIds = string.Join<int>(',', eligibleSmartGroups);
                groupDAO.ImportUserIntoGroups(callerId, groupIds, user.UserID);
            }
        }

        /// <summary>
        /// Get groups for the user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns groups for the user.</returns>
        public Task<List<GroupInfo>> GetUserGroupsAsync(int userId)
        {
            return dataAccessFactory.GetUserInstance().GetUserGroupsAsync(userId);
        }

        /// <summary>
        /// Get learning paths for the user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns learning paths for the user.</returns>
        public async Task<List<LearningPathMetadataResponseEntity>> GetUserLearningPathsAsync(int userId)
        {
            List<LearningPathMetadataResponseEntity> learningPaths = await dataAccessFactory.GetUserInstance().GetUserLearningPathsAsync(userId);
            foreach (LearningPathMetadataResponseEntity learningPath in learningPaths)
            {
                learningPath.IconFileUrl = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(learningPath.IconFileUrl));
            }

            return learningPaths;
        }

        /// <summary>
        /// Returns User by contact details.
        /// </summary>
        /// <param name="contact">Contact details for the user</param>
        /// <returns>User details if a user exists for provided contact. </returns>
        public async Task<MlxUser> GetUserByContactAsync(string contact)
        {
            MLXUser user = await this.dataAccessFactory.GetUserInstance().GetUserBasedOnContactAsync(contact.ToLower());
            return new MlxUser
            {
                Id = user.UserID,
                FirstName = user.FirstName,
                LastName = user.LastName,
                EmailAddress = user.EmailAddress,
                ProfilePicUrl = secureAccessHelper.GetBlobSasUri(user.ProfilePicUrl),
                OrganizationId = user.OrganizationID
            };
        }

        /// <inheritdoc/>
        public async Task UpsertUsersAsync(
            int toOrgId,
            List<UserDto> users,
            int apiCaller,
            bool isAsync,
            int errorLimit)
        {
            try
            {
                // validate offline new username and password
                // we are validating all users, so that we can aggregate the
                // validation exception and will start registration only if all user details are valid
                await ValidateOfflineUserDetailsAsync(users, errorLimit);

                var id = Guid.NewGuid().ToString();
                await UploadUsersToBlobAsync(id, users);

                var upsertUsersMsg = new UpsertUsersMessage
                {
                    Id = id,
                    ContainerName = Constants.UsersBulkOperationsContainerName,
                    OrganizationId = toOrgId,
                    ApiCaller = apiCaller,
                };

                logger.LogInformation($"Pushing : {nameof(UpsertUsersMessage)} message. Id : {id}.");
                await AddOfflineApplicationUsersAsync(users);
                await asyncOrchestrator.ProcessV2Async(upsertUsersAsyncProcessor, upsertUsersMsg, AsyncTaskActionType.UpsertUsers, !isAsync);
            }
            catch (Exception exp)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.ErrorUpsertUser,
                    innerException: exp);
            }
        }

        /// <inheritdoc/>
        public async Task<ContactMigrationMapping> GetUsersMigrationStatusAsync(string email)
        {
            return await this.dataAccessFactory.GetUserInstance().GetContactMigrationStatusAsync(email);
        }

        /// <inheritdoc/>
        public async Task<ContactMigrationMapping> MigrateUsersContactAsync(ContactMigrationMapping mapping, int userId)
        {
            ContactMigrationMapping contactMigrationMapping = await this.dataAccessFactory.GetUserInstance().AddContactMigrationMappingAsync(mapping, userId);

            if (mapping.OldContact != mapping.NewContact)
            {
                int errorStatus = await this.dataAccessFactory.GetUserInstance().MigrateUserContactAsync(contactMigrationMapping.OldContact, contactMigrationMapping.NewContact);
                if (errorStatus == 0)
                {
                    contactMigrationMapping.MigrationStatus = (byte)1;
                }
                else if (errorStatus == ErrorResourceCode.ErrorUserContactPreexists || errorStatus == ErrorResourceCode.ErrorUserContactNotFound)
                {
                    contactMigrationMapping.ErrorMessage = errorStatus.ToString();
                    contactMigrationMapping.MigrationStatus = 2;
                }
            }

            return contactMigrationMapping;
        }

        /// <inheritdoc/>
        public async Task MigrateUserContactsAsync(List<UserContactMigrationDto> contactMappings, int apiCaller, int errorLimit)
        {
            try
            {
                var id = Guid.NewGuid().ToString();
                await UploadContactMappingsToBlobAsync(id, contactMappings);

                var contactMigrationMsg = new UserContactMigrationMessage
                {
                    Id = id,
                    ContainerName = Constants.ContactMigrationOperationsContainerName,
                    ApiCaller = apiCaller,
                    ErrorLimit = errorLimit
                };

                logger.LogInformation($"Pushing : {nameof(UserContactMigrationMessage)} message. Id : {id}.");
                await asyncOrchestrator.ProcessV2Async(userContactMigrationAsyncProcessor, contactMigrationMsg, AsyncTaskActionType.MigrateUserContact);
            }
            catch (Exception exp)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.ErrorUpsertUser,
                    innerException: exp);
            }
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
        /// Uploads users to blob storage.
        /// </summary>
        internal async Task UploadContactMappingsToBlobAsync(string id, List<UserContactMigrationDto> mappings)
        {
            var ms = new MemoryStream();
            Serializer.Serialize(ms, mappings);
            ms.Position = 0;

            await cloudStorage.UploadBlobAsync(
                id,
                MediaTypeNames.Application.Octet,
                ms,
                Constants.ContactMigrationOperationsContainerName,
                false);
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
        /// Delete users from identity database.
        /// </summary>
        /// <param name="userContacts">List of user email addresses</param>
        internal async Task DeleteOfflineApplicationUsersAsync(List<string> userContacts)
        {
            if (ConfigHelper.HubDevice)
            {
                foreach (string emailAddress in userContacts)
                {
                    await userManagerService.DeleteUserAsync(emailAddress);
                }
            }
        }

        /// <summary>
        /// Method for validating new offline username and password
        /// </summary>
        /// <param name="userList">UserList for validation</param>
        /// <param name="errorLimit">Error limit</param>
        /// <returns>A <see cref="Task"/> representing the result of the asynchronous operation.</returns>
        private async Task ValidateOfflineUserDetailsAsync(List<UserDto> userList, int errorLimit = 10)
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
                                    string.Format(ErrorResource.AggregateException, errorLimit),
                                    exceptions);
                            }
                        }
                    }
                }

                if (exceptions.Any())
                {
                    throw new HttpAggregateException(exceptions);
                }
            }
        }
    }
}
