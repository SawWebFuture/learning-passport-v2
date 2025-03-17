// ***********************************************************************
// <copyright file="IOrganizationAdmin.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface IOrganizationAdmin
    /// </summary>
    public interface IOrganizationAdmin
    {
        /// <summary>
        /// Gets the org names for org admin.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of organization names</returns>
        List<string> GetOrgNamesForOrgAdmin(int userId);

        /// <summary>
        /// Gets a list of all admins for specified org id
        /// </summary>
        /// <param name="orgId">The org id</param>
        /// <returns>List of org admins</returns>
        IEnumerable<string> GetOrgAdmins(int orgId);

        /// <summary>
        /// Checks whether the given contact is an organization admin.
        /// </summary>
        /// <param name="contact">The user contact.</param>
        /// <returns>Boolean value stating if the current user is a organization admin.</returns>
        bool IsUserOrganizationAdmin(string contact);

        /// <summary>
        /// Checks whether the given contact is current organization admin.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <param name="contact">The user contact.</param>
        /// <returns>Boolean value stating if the current user is a organization admin.</returns>
        Task<bool> IsOrganizationAdminAsync(int orgId, string contact);

        /// <summary>
        /// Gets a list of all organization admins for specified organization Id.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <returns>User Id enumerable object of the concerned organization admins.</returns>
        IEnumerable<int> GetOrganizationAdminIds(int orgId);

        /// <summary>
        /// Get all organization administrators.
        /// </summary>
        /// <returns>IEnumerable object of all organization administrators.</returns>
        IEnumerable<OrganizationAdminDTO> GetOrganizationAdmins();

        /// <summary>
        /// Get all organizations for which this user is admin.
        /// </summary>
        /// <param name="contact">The contact for current authenticated user.</param>
        /// <returns>List of all organizations for current user.</returns>
        IEnumerable<OrganizationDTO> GetOrganizationsForUser(string contact);

        /// <summary>
        /// Create new organization Admin.
        /// </summary>
        /// <param name="organizationAdminData">The organization admin data <see cref="OrganizationAdminDTO"/>.</param>
        /// <param name="currentUserId">The current user identifier executing the action.</param>
        void AddOrganizationAdmin(OrganizationAdminDTO organizationAdminData, int currentUserId);

        /// <summary>
        /// Update organization admin.
        /// </summary>
        /// <param name="organizationAdminData">The updated organization admin data.</param>
        /// <param name="currentUserId">The current user id.</param>
        void UpdateOrganizationAdmin(OrganizationAdminDTO organizationAdminData, int currentUserId);

        /// <summary>
        /// Delete organization Admin.
        /// </summary>
        /// <param name="currentUserId">The current user id.</param>
        /// <param name="adminContact">The organization admin contact.</param>
        void DeleteOrganizationAdmin(int currentUserId, string adminContact);
    }
}
