// <copyright file="UserDataAccessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.DataAccessors
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Extensions;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Users;

    /// <summary>
    /// Data accessor class for returning cached values when available for users table data
    /// </summary>
    public class UserDataAccessor : IUser
    {
        /// <summary>
        /// Instance of DB User service
        /// </summary>
        public virtual IDBUser DatabaseUser { get; private set; }

        /// <summary>
        /// Instance of Cache User service
        /// </summary>
        public virtual ICUser CacheUser { get; private set; }

        /// <summary>
        /// Delimiter used while passing users list for deletion
        /// </summary>
        public const char DeleteUsersDelimiter = ',';

        /// <summary>
        /// Instance of SecureAccessHelper
        /// </summary>
        private readonly SecureAccessHelper secureAccessHelper;

        /// <summary>
        /// Instance of ConfigHelper
        /// </summary>
        private readonly ConfigHelper configHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserDataAccessor"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="secureAccessHelper">Instance of secure access helper.</param>
        /// <param name="configHelper">Instance of config helper.</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Database type</param>
        public UserDataAccessor(
            ILogger<DataAccessFactory> logger,
            SecureAccessHelper secureAccessHelper,
            ConfigHelper configHelper,
            int? connectionTimeout = null,
            DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                this.DatabaseUser = new SqlUser(logger, connectionTimeout);
            }

            this.CacheUser = new CacheUser(logger, CacheFactory.GetCacheInstance());
            this.secureAccessHelper = secureAccessHelper;
            this.configHelper = configHelper;
        }

        /// <summary>
        /// Update the current contact of user.
        /// </summary>
        /// <param name="currentContact">Current contact of user.</param>
        /// <param name="newContact">Contact which is supposed to replace the current contact of the user.</param>
        /// <returns>The error code.</returns>
        public int UpdateUserContact(string currentContact, string newContact)
        {
            int errorCode = this.DatabaseUser.UpdateUserContact(currentContact, newContact);
            if (errorCode == 0)
            {
                this.CacheUser.RemoveUserBasedOnContact(currentContact);
            }

            return errorCode;
        }

        /// <summary>
        /// Manages the super administrators.
        /// </summary>
        /// <returns>Returns list of Super administrators</returns>
        public User[] GetSuperAdmins()
        {
            return this.DatabaseUser.GetSuperAdmins();
        }

        /// <inheritdoc/>
        public (List<MlxUser>, int) GetOrganizationUsers(int orgId, int skip, int pageSize)
        {
            (List<MlxUser> users, int totalUsers) = this.DatabaseUser.GetOrganizationUsers(orgId, skip, pageSize);

            if (users != null)
            {
                foreach (var user in users)
                {
                    // TODO: Qasim replace them with a single function. Ask Himanshu to add one.
                    user.ProfilePicUrl = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(user.ProfilePicUrl));
                }
            }

            return (users, totalUsers);
        }

        /// <inheritdoc/>
        public int GetOrganizationTotalUsers(int orgId)
        {
            return this.DatabaseUser.GetOrganizationUsersCount(orgId);
        }

        /// <inheritdoc/>
        public List<UserInfo> GetOrganizationSelectedUsersInfo(int orgId, List<string> contacts)
        {
            return this.DatabaseUser.GetOrganizationSelectedUsersInfo(orgId, contacts);
        }

        /// <inheritdoc/>
        public List<UserInfo> GetOrganizationUsersInfo(int orgId, int skip, int take)
        {
            return this.DatabaseUser.GetOrganizationUsersInfo(orgId, skip, take);
        }

        /// <inheritdoc/>
        public List<UserInfo> GetSelectedUsersInfo(List<string> contacts)
        {
            return this.DatabaseUser.GetSelectedUsersInfo(contacts);
        }

        /// <inheritdoc/>
        public (List<MlxUser>, int) GetAll(int skip, int pageSize)
        {
            (List<MlxUser> users, int totalUsers) = this.DatabaseUser.GetAllUsers(skip, pageSize);

            if (users != null)
            {
                foreach (var user in users)
                {
                    // TODO: Qasim replace them with a single function. Ask Himanshu to add one.
                    user.ProfilePicUrl = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(user.ProfilePicUrl));
                }
            }

            return (users, totalUsers);
        }

        /// <summary>
        /// Get an instance of the User
        /// </summary>
        /// <param name="uniqueIdentifier">Unique identifier</param>
        /// <returns>MLX User object</returns>
        public Task<MLXUser> GetAsync(string uniqueIdentifier)
        {
            return this.DatabaseUser.GetAsync(uniqueIdentifier);
        }

        /// <summary>
        /// Get an instance of the User
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <returns>MLX User object</returns>
        public MLXUser Get(int userId)
        {
            return this.DatabaseUser.Get(userId);
        }

        /// <inheritdoc/>
        public MLXUser Get(int orgId, int userId)
        {
            var user = this.DatabaseUser.Get(orgId, userId);

            if (user != null)
            {
                user.ProfilePicUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(user.ProfilePicUrl);
            }

            return user;
        }

        /// <inheritdoc/>
        public async Task<MLXUser> GetAsync(int orgId, string uniqueIdentifier)
        {
            var user = await this.DatabaseUser.GetAsync(orgId, uniqueIdentifier);
            if (user != null)
            {
                user.ProfilePicUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(user.ProfilePicUrl);
            }

            return user;
        }

        /// <summary>
        /// Gets ordered list of users.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <param name="firstRowIndex">The first row index.</param>
        /// <param name="pageSize">The page size.</param>
        /// <returns>Ordered list of users.</returns>
        public List<ExtendedGroupUser> GetOrderedUsers(int orgId, int firstRowIndex, int pageSize)
        {
            return this.DatabaseUser.GetOrderedUsers(orgId, firstRowIndex, pageSize);
        }

        /// <summary>
        /// Filters list of users based on rules.
        /// </summary>
        /// <param name="usersProfile">The user profile list.</param>
        /// <param name="rulesJsonString">The rules JSON string.</param>
        /// <returns>The filtered list of users.</returns>
        public List<ExtendedGroupUser> RuleBasedUserFiltration(List<ExtendedGroupUser> usersProfile, string rulesJsonString)
        {
            return this.DatabaseUser.RuleBasedUserFiltration(usersProfile, rulesJsonString);
        }

        /// <summary>
        /// Get list of the MLX Users.
        /// </summary>
        /// <param name="courseId">The course Id.</param>
        /// <param name="skip">The skip.</param>
        /// <param name="take">The take.</param>
        /// <param name="contact">Admin contact</param>
        /// <returns>
        /// List of MLXUser object
        /// </returns>
        public List<UserInfo> GetUsersReport(int courseId, int skip, int take, string contact = null)
        {
            return this.DatabaseUser.GetUsersReport(courseId, skip, take, contact);
        }

        /// <summary>
        /// Set an instance of the User
        /// </summary>
        /// <param name="user">User object</param>
        /// <returns>Whether updated successfully</returns>
        public bool Update(MlxUser user)
        {
            bool updatedSuccessfully = this.DatabaseUser.Update(user);
            if (updatedSuccessfully)
            {
                this.CacheUser.RemoveUserBasedOnContact(user.EmailAddress);
            }

            return updatedSuccessfully;
        }

        /// <inheritdoc/>
        public MLXUser UpdateProfileV2(string emailAddress, MlxUser newUser, string customProfileField)
        {
            MLXUser updatedUser = this.DatabaseUser.UpdateProfile(newUser, customProfileField);
            this.CacheUser.RemoveUserBasedOnContact(emailAddress);
            return updatedUser;
        }

        /// <inheritdoc/>
        public async Task<MLXUser> AddAsync(string emailAddress, string firstName, string lastName, int orgId, string customProfileField, int apiCaller)
        {
            return await this.DatabaseUser.AddAsync(emailAddress, firstName, lastName, orgId, customProfileField, apiCaller);
        }

        /// <inheritdoc/>
        public async Task<MLXUser> UpdateAsync(int userId, string emailAddress, string firstName, string lastName, string customProfileField)
        {
            this.CacheUser.RemoveUserBasedOnContact(emailAddress);
            return await this.DatabaseUser.UpdateAsync(userId, firstName, lastName, customProfileField);
        }

        /// <inheritdoc/>
        public async Task ChangeUsersOrganizationAsync(List<int> userIds, List<string> emails, int toOrgId, bool isGlobalContentEnabled)
        {
            try
            {
                await this.DatabaseUser.ChangeUsersOrganizationAsync(userIds, toOrgId, isGlobalContentEnabled);
            }
            finally
            {
                foreach (var email in emails)
                {
                    this.CacheUser.RemoveUserBasedOnContact(email);
                }
            }
        }

        /// <summary>
        /// Gets list of Users based on list of contacts.
        /// </summary>
        /// <param name="userContactList">List of user contacts.</param>
        /// <returns>List of Users</returns>
        public List<MLXUser> GetUsersList(List<string> userContactList)
        {
            return this.DatabaseUser.GetUsersList(userContactList);
        }

        /// <summary>
        /// Gets mapping of user ids with metadata unique to sync
        /// </summary>
        /// <returns>A list of tuples that represents this mapping</returns>
        public List<(int, string)> GetAllUsersMappingMetadata()
        {
            return this.DatabaseUser.GetAllUsersMappingMetadata();
        }

        /// <summary>
        /// Gets list of LARGE number of Users based on list of contacts.
        /// </summary>
        /// <param name="userContactList">List of user contacts.</param>
        /// <returns>List of Users</returns>
        public List<MLXUser> GetBulkUsersList(List<string> userContactList)
        {
            return this.DatabaseUser.GetBulkUsersList(userContactList);
        }

        /// <summary>
        /// Gets list of all UserIds in the system.
        /// </summary>
        /// <returns>List of UserIds of all users</returns>
        public List<int> GetAllUserIds()
        {
            return this.DatabaseUser.GetAllUserIds();
        }

        /// <summary>
        /// Get an instance of the MLX User
        /// </summary>
        /// <param name="uniqueIdentifier">Unique identifier</param>
        /// <returns>MLX User object</returns>
        public async Task<MLXUser> GetUserBasedOnContactAsync(string uniqueIdentifier)
        {
            MLXUser user = default;

            string applicationRuntimeContext = Environment.GetEnvironmentVariable(Constants.ApplicationRuntimeContext);
            if (string.IsNullOrWhiteSpace(applicationRuntimeContext) || applicationRuntimeContext.Equals(Constants.AppServiceApplicationEnvironment) || configHelper.IsDistributedCacheEnabled())
            {
                user = this.CacheUser.GetUserBasedOnContact(uniqueIdentifier);
            }

            if (user == null)
            {
                user = await this.DatabaseUser.GetUserBasedOnContactAsync(uniqueIdentifier);
                this.CacheUser.SetUserBasedOnContact(uniqueIdentifier, user);
            }

            return user;
        }

        /// <summary>
        /// Get an instance of the MLX User based on ObjectID
        /// </summary>
        /// <param name="objectID">Unique identifier</param>
        /// <param name="email">The email.</param>
        /// <returns>MLX User object</returns>
        public async Task<MLXUser> GetUserBasedOnObjectIDAsync(string objectID, string email)
        {
            MLXUser user = null;
            if (!string.IsNullOrWhiteSpace(objectID))
            {
                user = this.CacheUser.GetUserBasedOnContact(email);
                if (user == null)
                {
                    user = await this.DatabaseUser.GetUserBasedOnObjectIDAsync(objectID);
                    if (user != null)
                    {
                        this.CacheUser.SetUserBasedOnContact(email, user);
                    }
                }
            }

            return user;
        }

        /// <summary>
        /// Get an instance of the MLX User based on ObjectID,
        /// if no user exists for the user, we search the user based on email id.
        /// </summary>
        /// <param name="objectID">Unique identifier</param>
        /// <param name="email">The email.</param>
        /// <returns>MLX User object</returns>
        public async Task<MLXUser> GetUserBasedOnObjectIDorContactAsync(string objectID, string email)
        {
            MLXUser user = await GetUserBasedOnObjectIDAsync(objectID, email);

            // fall back to GetUserBasedOnContact, if objectID is not present or entry for objectID is not present
            if (user == null && !string.IsNullOrWhiteSpace(email))
            {
                user = await GetUserBasedOnContactAsync(email);
            }

            return user;
        }

        /// <summary>
        /// Updates the role type for the given user revoking the permissions for the given role
        /// </summary>
        /// <param name="userId">User identifier</param>
        /// <param name="roleType">Role type to revoke</param>
        /// <returns>Returns if the operation was successful</returns>
        public async Task<bool> RevokeSpecificRolePermissionsAsync(int userId, string roleType)
        {
            (bool revokeSuccessful, string uniqueIdentifier) = this.DatabaseUser.RevokeSpecificRolePermissions(userId, roleType);
            if (revokeSuccessful)
            {
                // TODO: Find a way to avoid this explicit call. Need to see why user cache object with ObjectID as key is being created in offline.
                if (ConfigHelper.HubDevice)
                {
                    MLXUser user = await this.GetUserBasedOnContactAsync(uniqueIdentifier);
                    this.CacheUser.RemoveUserBasedOnContact(user.ObjectID);
                }

                this.CacheUser.RemoveUserBasedOnContact(uniqueIdentifier);
            }

            return revokeSuccessful;
        }

        /// <summary>
        /// Searches the users based on email, first name or last name.
        /// </summary>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="user">The user object.</param>
        /// <returns>List of Users.</returns>
        public List<MlxUser> SearchUsers(string searchTerm, MlxUser user = null)
        {
            return this.DatabaseUser.SearchUsers(searchTerm, user);
        }

        /// <inheritdoc/>
        public List<MlxUser> SearchUsersInAnOrganization(int orgId, string searchTerm)
        {
            return this.DatabaseUser.SearchUsersInAnOrganization(orgId, searchTerm);
        }

        /// <summary>
        /// Searches the users based on email, first name or last name for a given course.
        /// </summary>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="courseId">Course id.</param>
        /// <returns>List of Users.</returns>
        public List<User> SearchCourseUsers(string searchTerm, int courseId)
        {
            return this.DatabaseUser.SearchCourseUsers(searchTerm, courseId);
        }

        /// <summary>
        /// Gets user profile image of all the users for which we have passed userIds
        /// </summary>
        /// <param name="userIds">User Ids</param>
        /// <returns>List of user profile image</returns>
        public List<UserProfileImage> GetUserProfilePic(List<int> userIds)
        {
            return this.DatabaseUser.GetUserProfilePic(userIds);
        }

        /// <summary>
        /// Get number of users
        /// </summary>
        /// <returns>Number of users</returns>
        public int GetUsersCount()
        {
            return this.DatabaseUser.GetUsersCount();
        }

        /// <summary>
        /// Gets the size of the MLX table.
        /// </summary>
        /// <returns>
        /// MLX Table size
        /// </returns>
        public int GetMLXUserTableSize()
        {
            return this.DatabaseUser.GetMLXUserTableSize();
        }

        /// <summary>
        /// Deletes the users.
        /// </summary>
        /// <param name="adminUserId">The admin user identifier.</param>
        /// <param name="usersToBeDeleted">The users to be deleted.</param>
        /// <param name="soft">Soft Delete flag. False by default.</param>
        public async Task DeleteUsersAsync(int adminUserId, string usersToBeDeleted, bool soft = false)
        {
            var batchSize = 1000;

            // creating batches of userIDs
            var userBatches = usersToBeDeleted.Split(DeleteUsersDelimiter)
                                .Select(id => int.Parse(id)).OrderBy(uid => uid)
                                .Batch(batchSize).ToList();

            foreach (var batch in userBatches)
            {
                var userContacts = await this.DatabaseUser.GetUserContactsFromUserIDsAsync(batch.ToList());

                // Removing users from cache
                foreach (string userContact in userContacts)
                {
                    this.CacheUser.RemoveUserBasedOnContact(userContact);
                }
            }

            // TODO: Need to update DeleteUsers API to accept user contact
            // instead of user id list.
            await this.DatabaseUser.DeleteUsersAsync(adminUserId, usersToBeDeleted, soft);
        }

        /// <summary>
        /// Adds the super admin.
        /// </summary>
        /// <param name="adminContact">The admin contact.</param>
        /// <param name="currentUserId">The current user identifier.</param>
        public async Task AddSuperAdminAsync(string adminContact, int currentUserId)
        {
            this.DatabaseUser.AddSuperAdmin(adminContact, currentUserId);
            
            // TODO: Find a way to avoid this explicit call. Need to see why user cache object with ObjectID as key is being created in offline.
            if (ConfigHelper.HubDevice)
            {
                MLXUser user = await this.GetUserBasedOnContactAsync(adminContact);
                this.CacheUser.RemoveUserBasedOnContact(user.ObjectID);
            }

            this.CacheUser.RemoveUserBasedOnContact(adminContact);
        }

        /// <summary>
        /// Deletes the super admin.
        /// </summary>
        /// <param name="adminContact">The admin contact.</param>
        /// <param name="currentUserId">The current user identifier.</param>
        public async Task DeleteSuperAdminAsync(string adminContact, int currentUserId)
        {
            this.DatabaseUser.DeleteSuperAdmin(adminContact, currentUserId);
            
            // TODO: Find a way to avoid this explicit call. Need to see why user cache object with ObjectID as key is being created in offline.
            if (ConfigHelper.HubDevice)
            {
                MLXUser user = await this.GetUserBasedOnContactAsync(adminContact);
                this.CacheUser.RemoveUserBasedOnContact(user.ObjectID);
            }

            this.CacheUser.RemoveUserBasedOnContact(adminContact);
        }

        /// <summary>
        /// Add or update bulk users
        /// </summary>
        /// <param name="userList">Bulk user data</param>
        /// <param name="currentUserId">User id who is doing the upload</param>
        public void AddOrUpdateUsers(List<CsvUserData> userList, int currentUserId)
        {
            // TODO : Used mostly for bulk user addition, however update flow is still applicable
            // Need to be revamp the update flow considering cache invalidation
            List<string> userContacts = userList.Select(user => user.Contact).ToList();
            this.DatabaseUser.AddOrUpdateUsers(CommonHelper.GetXMLFromObject(userList), currentUserId);
            foreach (string userContact in userContacts)
            {
                this.CacheUser.RemoveUserBasedOnContact(userContact);
            }
        }

        /// <summary>
        /// Add or update user from sign in claims
        /// </summary>
        /// <param name="email">The email address</param>
        /// <param name="firstName">The first name</param>
        /// <param name="lastName">The last name</param>
        /// <param name="objectID">The object id</param>
        /// <param name="profileImage">The profile picture URL</param>
        /// <param name="updateIfExists">Flag indicating whether to update existing entry</param>
        /// <param name="objectType">Object type of the entity being added</param>
        public void AddUpdateUser(string email, string firstName, string lastName, string objectID, string profileImage, bool updateIfExists, ObjectType objectType)
        {
            this.DatabaseUser.AddUpdateUser(email, firstName, lastName, objectID, profileImage, updateIfExists, objectType);
            this.CacheUser.RemoveUserBasedOnContact(email);
        }

        /// <summary>
        /// Update the Organization Identifier for the user
        /// </summary>
        /// <param name="userId">The User's identifier.</param>
        /// <param name="organizationId">The new organization's identifier.</param>
        /// <param name="userContact">The user's contact data for cache invalidation.</param>
        public void UpdateUserOrganization(int userId, int organizationId, string userContact)
        {
            this.DatabaseUser.UpdateUserOrganization(userId, organizationId);
            this.CacheUser.RemoveUserBasedOnContact(userContact);
        }

        /// <summary>
        /// Filter smart groups based on user's eligibility
        /// </summary>
        /// <param name="ruleBasedGroups">The list of smart groups.</param>
        /// <param name="customProfileFields">The user's custom profile field string</param>
        /// <returns>List of the eligible group Ids.</returns>
        public List<int> FilterSmartGroupsForUser(List<GroupInfo> ruleBasedGroups, string customProfileFields)
        {
            return this.DatabaseUser.FilterSmartGroupsForUser(ruleBasedGroups, customProfileFields);
        }

        /// <summary>
        /// Get groups for the user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns groups for the user.</returns>
        public Task<List<GroupInfo>> GetUserGroupsAsync(int userId)
        {
            return this.DatabaseUser.GetUserGroupsAsync(userId);
        }

        /// <summary>
        /// Get learning paths for the user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns learning paths for the user.</returns>
        public Task<List<LearningPathMetadataResponseEntity>> GetUserLearningPathsAsync(int userId)
        {
            return this.DatabaseUser.GetUserLearningPathsAsync(userId);
        }

        /// <inheritdoc/>
        public bool IsUserRegisteredOnDevice(string username)
        {
            return this.DatabaseUser.IsUserRegisteredOnDevice(username);
        }

        /// <inheritdoc/>
        public async Task<List<MLXUser>> ListUsersAsync(List<string> userContacts)
        {
            return await this.DatabaseUser.ListUsersAsync(userContacts);
        }

        /// <inheritdoc/>
        public async Task AddUsersAsync(List<MLXUser> users)
        {
            await this.DatabaseUser.AddUsersAsync(users);
        }

        /// <inheritdoc/>
        public async Task UpdateUsersAsync(List<MLXUser> users)
        {
            await this.DatabaseUser.UpdateUsersAsync(users);

            foreach (var user in users)
            {
                this.CacheUser.RemoveUserBasedOnContact(user.EmailAddress);
            }
        }

        /// <inheritdoc/>
        public async Task<List<ContactMigrationMapping>> GetContactMigrationMappingsAsync(int offset, int batchSize)
        {
            return await this.DatabaseUser.GetContactMigrationMappingsAsync(offset, batchSize);
        }

        /// <inheritdoc/>
        public async Task<int> GetContactsToBeMigratedCountAsync()
        {
            return await this.DatabaseUser.GetContactsToBeMigratedCountAsync();
        }

        /// <inheritdoc/>
        public async Task<int> MigrateUserContactAsync(string currentContact, string newContact)
        {
            int errorCode = await this.DatabaseUser.MigrateUserContactAsync(currentContact, newContact);
            if (errorCode == 0)
            {
                this.CacheUser.RemoveUserBasedOnContact(currentContact);
            }

            return errorCode;
        }

        /// <inheritdoc/>
        public async Task UpdateContactMigrationStatusAsync(ContactMigrationMapping contactMigrationMapping)
        {
            await this.DatabaseUser.UpdateContactMigrationStatusAsync(contactMigrationMapping);
        }

        /// <inheritdoc/>
        public async Task SubmitContactMigrationAsync(List<UserContactMigrationDto> contactMappings)
        {
            await this.DatabaseUser.SubmitContactMigrationAsync(contactMappings);
        }

        /// <inheritdoc/>
        public async Task<ContactMigrationMapping> GetContactMigrationStatusAsync(string email)
        {
            return await this.DatabaseUser.GetContactMigrationStatusAsync(email);
        }

        /// <inheritdoc/>        
        public async Task<ContactMigrationMapping> AddContactMigrationMappingAsync(ContactMigrationMapping mapping, int userId)
        {
            return await this.DatabaseUser.AddContactMigrationMappingAsync(mapping, userId);
        }
    }
}
