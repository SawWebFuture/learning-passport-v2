// *************************************************************************************
// <copyright file="OrganizationAdminServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>All REST APIs for Organization Administration and related actions.</summary>
// *************************************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System.Collections.Generic;
    using System.Linq;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;

    /// <summary>
    /// Organization Administration Service.
    /// </summary>
    /// <seealso cref="IOrganizationAdminServiceInternal"/>
    public class OrganizationAdminServiceInternal : IOrganizationAdminServiceInternal
    {
        /// <summary>
        /// Private instance of the data access factory injected at runtime.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of MaskingHelper
        /// </summary>
        private readonly MaskingHelper maskingHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationAdminServiceInternal"/> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of DataAccessFactory injected at runtime.</param>
        /// <param name="maskingHelper">The masking helper.</param>
        public OrganizationAdminServiceInternal(IDataAccessFactory dataAccessFactory, MaskingHelper maskingHelper)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.maskingHelper = maskingHelper;
        }

        /// <summary>
        /// Get all organization administrators.
        /// </summary>
        /// <returns>List of all organization administrators.</returns>
        public List<OrganizationAdminDTO> GetOrganizationAdmins()
        {
            IOrganizationAdmin orgAdminDAO = this.dataAccessFactory.GetOrgAdminInstance();
            return orgAdminDAO.GetOrganizationAdmins().ToList();
        }

        /// <inheritdoc/>
        public List<OrganizationAdminDTO> GetOrganizationAdmins(bool isSuperAdmin, string userContact)
        {
            List<OrganizationAdminDTO> allOrgAdmins = GetOrganizationAdmins();
            if (ConfigHelper.IsProfileFieldsMaskEnabled)
            {
                maskingHelper.Mask(allOrgAdmins, typeof(OrganizationAdminDTO));
            }

            if (isSuperAdmin == true)
            {
                return allOrgAdmins;
            }
            
            // get orgIds of orgs which the current user is org admin
            HashSet<int> administratorOrgIds = allOrgAdmins.Where(oa => oa.Contact == userContact).SelectMany(x => x.Organizations).Select(x => x.Id).ToHashSet();
            List<OrganizationAdminDTO> orgAdmins = new List<OrganizationAdminDTO>();
            foreach (var orgAdmin in allOrgAdmins)
            {
                // add org admins who are admins of org which the administrator(current user) is also admin to.
                if (orgAdmin.Organizations.Select(x => x.Id).Intersect(administratorOrgIds).Count() > 0)
                {
                    orgAdmins.Add(orgAdmin);
                }
            }

            return orgAdmins;
        }

        /// <summary>
        /// Get all organizations administrable by current user.
        /// </summary>
        /// <param name="isSuperAdmin">Whether the current authenticated user's is super admin or not.</param>
        /// <param name="userContact">The current authenticated user's contact.</param>
        /// <returns>List of all organizations administrable by current user.</returns>
        public List<OrganizationDTO> GetOrganizationsForUser(bool isSuperAdmin, string userContact)
        {
            if (isSuperAdmin == true)
            {
                return this.dataAccessFactory.GetOrganizationInstance().GetAllOrganizations().ToList();
            }

            return this.dataAccessFactory.GetOrgAdminInstance().GetOrganizationsForUser(userContact).ToList();
        }

        /// <summary>
        /// Create new organization admin.
        /// </summary>
        /// <param name="organizationAdminData">The organization admin data <see cref="OrganizationAdminDTO"/>.</param>
        /// <param name="currentUserId">The current user identifier executing the action.</param>
        public void AddOrganizationAdmin(OrganizationAdminDTO organizationAdminData, int currentUserId)
        {
            IOrganizationAdmin organizationAdminDAO = this.dataAccessFactory.GetOrgAdminInstance();
            organizationAdminDAO.AddOrganizationAdmin(organizationAdminData, currentUserId);
        }

        /// <summary>
        /// Update organization admin.
        /// </summary>
        /// <param name="organizationAdminData">The updated organization admin data <see cref="OrganizationAdminDTO"/>.</param>
        /// <param name="currentUserId">The current user id.</param>
        public void UpdateOrganizationAdmin(OrganizationAdminDTO organizationAdminData, int currentUserId)
        {
            IOrganizationAdmin organizationAdminDAO = this.dataAccessFactory.GetOrgAdminInstance();
            organizationAdminDAO.UpdateOrganizationAdmin(organizationAdminData, currentUserId);
        }

        /// <summary>
        /// Delete organization admin.
        /// </summary>
        /// <param name="currentUserId">The current user Id.</param>
        /// <param name="adminContacts">The organization admin contact list to delete.</param>
        public void DeleteOrganizationAdmin(int currentUserId, ContactsDataHolder adminContacts)
        {
            IOrganizationAdmin organizationAdminDAO = this.dataAccessFactory.GetOrgAdminInstance();
            foreach (string adminContact in adminContacts.Contacts)
            {
                organizationAdminDAO.DeleteOrganizationAdmin(currentUserId, adminContact);
            }
        }
    }
}
