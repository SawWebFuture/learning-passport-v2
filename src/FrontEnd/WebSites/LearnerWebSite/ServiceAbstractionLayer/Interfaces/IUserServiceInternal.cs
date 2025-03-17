// ***********************************************************************
// <copyright file="IUserServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Http;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Users;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;

    /// <summary>
    /// Interface to user service
    /// </summary>
    public interface IUserServiceInternal
    {
        /// <summary>
        /// Updates a user's contact.
        /// </summary>
        /// <param name="data">Current contact and the contact which is supposed to replace the current contact of the user.</param>
        void UpdateUserContact(UserContactDataHolder data);

        /// <summary>
        /// List of users with email Address or first name or last name matches the search term.
        /// </summary>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="user">The user object.</param>
        /// <returns>List of users as HttpResponseMessage.</returns>
        List<MlxUser> SearchUsers(string searchTerm, MlxUser user);

        /// <summary>
        /// Search the users based on email, first name or last name.
        /// </summary>
        /// <param name="orgId">Identifier of organization in which user needs to be searched.</param>
        /// <param name="searchTerm">The search term.</param>
        /// <returns>List of Users.</returns>
        public List<MlxUser> SearchUsersInAnOrganization(int orgId, string searchTerm);

        /// <summary>
        /// Deletes the users.
        /// </summary>
        /// <param name="adminUserId">The admin user identifier.</param>
        /// <param name="usersToDelete">List of user ids to delete.</param>
        Task DeleteUsersAsync(int adminUserId, List<int> usersToDelete);

        /// <summary>
        /// Add or update bulk users through csv file
        /// </summary>
        /// <param name="toOrgId">Move users to org id.</param>
        /// <param name="users">List of users.</param>
        /// <param name="apiCaller">Api caller user id.</param>
        /// <param name="isAsync">Flag for forcefully making an operation asynchronous.</param>
        /// <param name="errorLimit"> Error limit count</param>
        Task UpsertUsersAsync(
            int toOrgId,
            List<UserDto> users,
            int apiCaller,
            bool isAsync,
            int errorLimit);

        /// <summary>
        /// Gets progress details for all users
        /// </summary>
        /// <returns>Instance of users progress model</returns>
        UsersProgress ExportAllUsersProgress();

        /// <summary>
        /// Imports or uploads user progress exported by an offline hub into a cloud server
        /// </summary>
        /// <param name="files">Files exported by the offline hub device</param>
        /// <param name="userId">The user identifier.</param>
        Task ImportUsersProgressAsync(IFormFileCollection files, int userId);

        /// <summary>
        /// Update the Organization Identifier for the user
        /// </summary>
        /// <param name="userContact">The User's Contact.</param>
        /// <param name="organizationName">The name of the new organization.</param>
        /// <param name="callerId">The calling user identifier.</param>
        Task UpdateUserOrganizationAsync(string userContact, string organizationName, int callerId);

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
        /// Returns User by contact details.
        /// </summary>
        /// <param name="contact">Contact details for the user</param>
        /// <returns>User details if a user exists for provided contact. </returns>
        Task<MlxUser> GetUserByContactAsync(string contact);

        /// <summary>
        /// Migrate User contacts.
        /// </summary>
        /// <param name="contactMappings">The user contact mappings.</param>
        /// <param name="apiCaller">Api caller user id.</param>
        /// <param name="errorLimit">Error limit.</param>
        Task MigrateUserContactsAsync(List<UserContactMigrationDto> contactMappings, int apiCaller, int errorLimit);

        /// <summary>
        /// Check if the user is migrated
        /// </summary>
        /// <param name="email">The contact of user</param>
        /// <returns>Returns user migration details</returns>
        Task<ContactMigrationMapping> GetUsersMigrationStatusAsync(string email);

        /// <summary>
        /// Migrate user's contact from phone auth to email based
        /// </summary>
        /// <param name="mapping">The contact migration details of user</param>
        /// <param name="userId">userId of user who submitted the migration request</param>
        Task<ContactMigrationMapping> MigrateUsersContactAsync(ContactMigrationMapping mapping, int userId);
    }
}
