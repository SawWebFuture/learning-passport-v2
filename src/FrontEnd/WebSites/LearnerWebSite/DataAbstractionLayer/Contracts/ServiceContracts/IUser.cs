// ***********************************************************************
// <copyright file="IUser.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Users;

    /// <summary>
    /// Interface for user related functions
    /// </summary>
    public interface IUser
    {
        /// <summary>
        /// Update the current contact of user.
        /// </summary>
        /// <param name="currentContact">Current contact of user.</param>
        /// <param name="newContact">Contact which is supposed to replace the current contact of the user.</param>
        /// <returns>The error code.</returns>
        int UpdateUserContact(string currentContact, string newContact);

        /// <summary>
        /// Manages the super administrators.
        /// </summary>
        /// <returns>Returns array of Super administrators</returns>
        public User[] GetSuperAdmins();

        /// <summary>
        /// Gets all users in an org.
        /// Number of users returned are dependent on the page size value passed.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <param name="skip">Pick users from.</param>
        /// <param name="pageSize">Number of users to be returned.</param>
        /// <returns>List of users and total number of users.</returns>
        (List<MlxUser>, int) GetOrganizationUsers(int orgId, int skip, int pageSize);

        /// <summary>
        /// Gets total number of users in an organization.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        int GetOrganizationTotalUsers(int orgId);

        /// <summary>
        /// Gets selected users in an org.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <param name="contacts">List of user contacts.</param>
        /// <returns>List of users.</returns>
        List<UserInfo> GetOrganizationSelectedUsersInfo(int orgId, List<string> contacts);

        /// <summary>
        /// Gets batch of users in an org.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <param name="skip">Pick users from.</param>
        /// <param name="take">Number of users to be returned.</param>
        /// <returns>List of users.</returns>
        List<UserInfo> GetOrganizationUsersInfo(int orgId, int skip, int take);

        /// <summary>
        /// Gets selected users across organizations.
        /// </summary>
        /// <param name="contacts">List of user contacts.</param>
        /// <returns>List of users.</returns>
        List<UserInfo> GetSelectedUsersInfo(List<string> contacts);

        /// <summary>
        /// Gets all users.
        /// Number of users returned are dependent on the page size value passed.
        /// </summary>
        /// <param name="skip">Pick users from.</param>
        /// <param name="pageSize">Number of users to be returned.</param>
        /// <returns>List of users and total number of users.</returns>
        (List<MlxUser>, int) GetAll(int skip, int pageSize);

        /// <summary>
        /// Get an instance of the User
        /// </summary>
        /// <param name="uniqueIdentifier">Unique identifier</param>
        /// <returns>MLX User object</returns>
        Task<MLXUser> GetAsync(string uniqueIdentifier);

        /// <summary>
        /// Get an instance of the User
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <returns>MLX User object</returns>
        MLXUser Get(int userId);

        /// <summary>
        /// Get an instance of the User
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <param name="userId">User Id</param>
        /// <returns>MLX User object</returns>
        MLXUser Get(int orgId, int userId);

        /// <summary>
        /// Get user by user email address in an org.
        /// </summary>
        /// <param name="orgId">organization Id</param>
        /// <param name="uniqueIdentifier">Unique identifier</param>
        /// <returns>MLX User object</returns>
        Task<MLXUser> GetAsync(int orgId, string uniqueIdentifier);

        /// <summary>
        /// Gets ordered list of users.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <param name="firstRowIndex">The first row index.</param>
        /// <param name="pageSize">The page size.</param>
        /// <returns>Ordered list of users.</returns>
        List<ExtendedGroupUser> GetOrderedUsers(int orgId, int firstRowIndex, int pageSize);

        /// <summary>
        /// Filters list of users based on rules.
        /// </summary>
        /// <param name="usersProfile">The user profile list.</param>
        /// <param name="rulesJsonString">The rules JSON string.</param>
        /// <returns>The filtered list of users.</returns>
        List<ExtendedGroupUser> RuleBasedUserFiltration(List<ExtendedGroupUser> usersProfile, string rulesJsonString);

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
        List<UserInfo> GetUsersReport(int courseId, int skip, int take, string contact = null);

        /// <summary>
        /// Set an instance of the User
        /// </summary>
        /// <param name="user">User object</param>
        /// <returns>Whether updated successfully</returns>
        bool Update(MlxUser user);

        /// <summary>
        /// Update user's profile
        /// </summary>
        /// <param name="emailAddress">MlxUser.EmailAddress of existing object.</param>
        /// <param name="newUser">MlxUser object.</param>
        /// <param name="customProfileField">CustomProfileFields json string</param>
        MLXUser UpdateProfileV2(string emailAddress, MlxUser newUser, string customProfileField);

        /// <summary>
        /// Adds new user.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <param name="firstName">The first name.</param>
        /// <param name="lastName">The last name.</param>
        /// <param name="orgId">The Organization id.</param>
        /// <param name="customProfileField">Custom profile fields.</param>
        /// <param name="apiCaller">Api caller id.</param>
        Task<MLXUser> AddAsync(string emailAddress, string firstName, string lastName, int orgId, string customProfileField, int apiCaller);

        /// <summary>
        /// Updates existing user.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <param name="firstName">The first name.</param>
        /// <param name="lastName">The last name.</param>
        /// <param name="customProfileField">Custom profile fields.</param>
        Task<MLXUser> UpdateAsync(int userId, string emailAddress, string firstName, string lastName, string customProfileField);

        /// <summary>
        /// Moves user from one org to another.
        /// </summary>
        /// <param name="userIds">List of user ids.</param>
        /// <param name="emails">List of email addresses. Needed to reset user catch.</param>
        /// <param name="toOrgId">The organization to which the user is being moved.</param>
        /// <param name="isGlobalContentEnabled">Global content feature flag.</param>
        Task ChangeUsersOrganizationAsync(List<int> userIds, List<string> emails, int toOrgId, bool isGlobalContentEnabled);

        /// <summary>
        /// Gets list of Users based on list of contacts.
        /// </summary>
        /// <param name="userContactList">List of user contacts.</param>
        /// <returns>List of Users</returns>
        List<MLXUser> GetUsersList(List<string> userContactList);

        /// <summary>
        /// Gets mapping of user ids with metadata unique to sync
        /// </summary>
        /// <returns>A list of tuples that represents this mapping</returns>
        List<(int, string)> GetAllUsersMappingMetadata();

        /// <summary>
        /// Gets list of LARGE number of Users based on list of contacts.
        /// </summary>
        /// <param name="userContactList">List of user contacts.</param>
        /// <returns>List of Users</returns>
        List<MLXUser> GetBulkUsersList(List<string> userContactList);

        /// <summary>
        /// Gets list of all UserIds in the system.
        /// </summary>
        /// <returns>List of UserIds of all users</returns>
        List<int> GetAllUserIds();

        /// <summary>
        /// Get an instance of the MLX User
        /// </summary>
        /// <param name="uniqueIdentifier">Unique identifier</param>
        /// <returns>MLX User object</returns>
        Task<MLXUser> GetUserBasedOnContactAsync(string uniqueIdentifier);

        /// <summary>
        /// Get an instance of the MLX User based on ObjectID,
        /// if no user exists for the user, we search the user based on email id.
        /// </summary>
        /// <param name="objectID">Unique identifier</param>
        /// <param name="email">The email.</param>
        /// <returns>MLX User object</returns>
        Task<MLXUser> GetUserBasedOnObjectIDorContactAsync(string objectID, string email);

        /// <summary>
        /// Get an instance of the MLX User based on ObjectID
        /// </summary>
        /// <param name="objectID">Unique identifier</param>
        /// <param name="email">The email.</param>
        /// <returns>MLX User object</returns>
        Task<MLXUser> GetUserBasedOnObjectIDAsync(string objectID, string email);

        /// <summary>
        /// Updates the role type for the given user revoking the permissions for the given role
        /// </summary>
        /// <param name="userId">User identifier</param>
        /// <param name="roleType">Role type to revoke</param>
        /// <returns>Returns if the operation was successful</returns>
        Task<bool> RevokeSpecificRolePermissionsAsync(int userId, string roleType);

        /// <summary>
        /// Searches the users based on email, first name or last name.
        /// </summary>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="user">The user object.</param>
        /// <returns>List of Users.</returns>
        List<MlxUser> SearchUsers(string searchTerm, MlxUser user = null);

        /// <summary>
        /// Search the users based on email, first name or last name.
        /// </summary>
        /// <param name="orgId">Identifier of organization in which user needs to be searched.</param>
        /// <param name="searchTerm">The search term.</param>
        /// <returns>List of Users.</returns>
        public List<MlxUser> SearchUsersInAnOrganization(int orgId, string searchTerm);

        /// <summary>
        /// Searches the users based on email, first name or last name for a given course.
        /// </summary>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="courseId">Course id.</param>
        /// <returns>List of Users.</returns>
        List<User> SearchCourseUsers(string searchTerm, int courseId);

        /// <summary>
        /// Gets user profile image of all the users for which we have passed userIds
        /// </summary>
        /// <param name="userIds">User Ids</param>
        /// <returns>List of user profile image</returns>
        List<UserProfileImage> GetUserProfilePic(List<int> userIds);

        /// <summary>
        /// Get number of users
        /// </summary>
        /// <returns>Number of users</returns>
        int GetUsersCount();

        /// <summary>
        /// Deletes the users.
        /// </summary>
        /// <param name="adminUserId">The admin user identifier.</param>
        /// <param name="usersToBeDeleted">The users to be deleted.</param>
        /// <param name="soft">Soft Delete flag. False by default.</param>
        Task DeleteUsersAsync(int adminUserId, string usersToBeDeleted, bool soft = false);

        /// <summary>
        /// Adds the super admin.
        /// </summary>
        /// <param name="adminContact">The admin contact.</param>
        /// <param name="currentUserId">The current user identifier.</param>
        Task AddSuperAdminAsync(string adminContact, int currentUserId);

        /// <summary>
        /// Deletes the super admin.
        /// </summary>
        /// <param name="adminContact">The admin contact.</param>
        /// <param name="currentUserId">The current user identifier.</param>
        Task DeleteSuperAdminAsync(string adminContact, int currentUserId);

        /// <summary>
        /// Add or update bulk users
        /// </summary>
        /// <param name="userList">Bulk user data</param>
        /// <param name="currentUserId">User id who is doing the upload</param>
        void AddOrUpdateUsers(List<CsvUserData> userList, int currentUserId);

        /// <summary>
        /// Gets the size of the MLX table.
        /// </summary>
        /// <returns>MLX Table size</returns>
        int GetMLXUserTableSize();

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
        void AddUpdateUser(string email, string firstName, string lastName, string objectID, string profileImage, bool updateIfExists, ObjectType objectType);

        /// <summary>
        /// Update the Organization Identifier for the user
        /// </summary>
        /// <param name="userId">The User's identifier.</param>
        /// <param name="organizationId">The new organization's identifier.</param>
        /// <param name="userContact">The user's contact data for cache invalidation.</param>
        void UpdateUserOrganization(int userId, int organizationId, string userContact);

        /// <summary>
        /// Filter smart groups based on user's eligibility
        /// </summary>
        /// <param name="ruleBasedGroups">The list of smart groups.</param>
        /// <param name="customProfileFields">The user's custom profile field string</param>
        /// <returns>List of the eligible group Ids.</returns>
        List<int> FilterSmartGroupsForUser(List<GroupInfo> ruleBasedGroups, string customProfileFields);

        /// <summary>
        /// Get groups for the user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns groups for the user.</returns>
        Task<List<GroupInfo>> GetUserGroupsAsync(int userId);

        /// <summary>
        /// Get learning paths for the user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns learning paths for the user.</returns>
        Task<List<LearningPathMetadataResponseEntity>> GetUserLearningPathsAsync(int userId);

        /// <summary>
        /// Checks if the user is registered in the Offline identity system.
        /// </summary>
        /// <param name="username">Username to check for.</param>
        /// <returns>returns true of user is registered , false otherwise.</returns>
        bool IsUserRegisteredOnDevice(string username);

        /// <summary>
        /// Return detached list of users.
        /// </summary>
        /// <param name="userContacts">List of user contacts.</param>ram>
        /// <returns>List of users.</returns>
        Task<List<MLXUser>> ListUsersAsync(List<string> userContacts);

        /// <summary>
        /// Add list of users.
        /// </summary>
        /// <param name="users">List of users.</param>ram>
        /// <returns>List of users.</returns>
        Task AddUsersAsync(List<MLXUser> users);

        /// <summary>
        /// Updates list of users.
        /// </summary>
        /// <param name="users">List of users.</param>ram>
        /// <returns>List of users.</returns>
        Task UpdateUsersAsync(List<MLXUser> users);

        /// <summary>
        /// Get the list of contact mappings for migration
        /// </summary>
        /// <returns>List of Contact Migration Mappings</returns>
        Task<List<ContactMigrationMapping>> GetContactMigrationMappingsAsync(int offset, int batchSize);

        /// <summary>
        /// Gets the count of contact mappings that should be migrated
        /// </summary>
        /// <returns>The count of contact mappings that should be migrated</returns>
        Task<int> GetContactsToBeMigratedCountAsync();

        /// <summary>
        /// Update the current contact of user.
        /// </summary>
        /// <param name="currentContact">Current contact of user.</param>
        /// <param name="newContact">Contact which is supposed to replace the current contact of the user.</param>
        /// <returns>The error code.</returns>
        Task<int> MigrateUserContactAsync(string currentContact, string newContact);

        /// <summary>
        /// Updates the contact mogration status
        /// </summary>
        /// <param name="contactMigrationMapping">Contact mapping object to be updated.</param>
        /// <returns>The count of contact mappings that should be migrated</returns>
        Task UpdateContactMigrationStatusAsync(ContactMigrationMapping contactMigrationMapping);

        /// <summary>
        /// Insert entries in bulk for contact mogration
        /// </summary>
        /// <param name="contactMappings">Contact mappings.</param>
        Task SubmitContactMigrationAsync(List<UserContactMigrationDto> contactMappings);

        /// <summary>
        /// Gets user's contact migration status
        /// </summary>
        /// <param name="email">users new email address</param>
        /// <returns>user's contact migration status</returns>
        Task<ContactMigrationMapping> GetContactMigrationStatusAsync(string email);

        /// <summary>
        /// Add a new row in ContactMigrationMapping table
        /// </summary>
        /// <param name="mapping">Contact Migration Mapping to be added</param>
        /// <param name="userId">userId of user who submitted the request</param>
        /// <returns>Contact Migration Mapping</returns>
        Task<ContactMigrationMapping> AddContactMigrationMappingAsync(ContactMigrationMapping mapping, int userId);
    }
}
