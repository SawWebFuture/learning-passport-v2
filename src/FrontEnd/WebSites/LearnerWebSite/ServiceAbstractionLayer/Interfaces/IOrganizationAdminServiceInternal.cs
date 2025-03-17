// ********************************************************************************************
// <copyright file="IOrganizationAdminServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// ********************************************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;

    /// <summary>
    /// Interface IOrganizationAdminServiceInternal.
    /// </summary>
    public interface IOrganizationAdminServiceInternal
    {
        /// <summary>
        /// Get all organization administrators.
        /// </summary>
        /// <returns>List of all organization administrators.</returns>
        List<OrganizationAdminDTO> GetOrganizationAdmins();

        /// <summary>
        /// Get organization administrators of organizations where the user is also an organization administrator.
        /// If the user is Super admin, all the organization administrators are returned.
        /// </summary>
        /// <param name="isSuperAdmin">Whether the current authenticated user's is super admin or not.</param>
        /// <param name="userContact">The current authenticated user's contact.</param>
        /// <returns>List of organization administrators.</returns>
        List<OrganizationAdminDTO> GetOrganizationAdmins(bool isSuperAdmin, string userContact);

        /// <summary>
        /// Get all organizations for current user.
        /// </summary>
        /// <param name="isSuperAdmin">Whether the current authenticated user's is super admin or not.</param>
        /// <param name="userContact">The current authenticated user's contact.</param>
        /// <returns>List of all organizations administrable by current user.</returns>
        List<OrganizationDTO> GetOrganizationsForUser(bool isSuperAdmin, string userContact);

        /// <summary>
        /// Create new organization admin.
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
        /// Delete organization admin.
        /// </summary>
        /// <param name="currentUserId">The current user Id.</param>
        /// <param name="adminContacts">The organization admin contact to delete.</param>
        void DeleteOrganizationAdmin(int currentUserId, ContactsDataHolder adminContacts);
    }
}
