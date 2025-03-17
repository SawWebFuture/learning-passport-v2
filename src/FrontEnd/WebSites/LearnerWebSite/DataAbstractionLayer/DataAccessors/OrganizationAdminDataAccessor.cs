// <copyright file="OrganizationAdminDataAccessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.DataAccessors
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Implementations;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.ProfileFields;

    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Data accessor class for returning cached values when available for users table data
    /// </summary>
    public class OrganizationAdminDataAccessor : IOrganizationAdmin 
    {
        /// <summary>
        /// Instance of Organization Admin service
        /// </summary>
        private readonly IOrganizationAdmin databaseOrganizationAdmin;

        /// <summary>
        /// Instance of Cache User service
        /// </summary>
        private readonly ICUser cacheUser;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationAdminDataAccessor"/> class.
        /// </summary>
        public OrganizationAdminDataAccessor(ILogger logger, DatabaseType type = DatabaseType.MSSQL)
        {
                if (type == DatabaseType.MSSQL)
                {
                    this.databaseOrganizationAdmin = new SqlOrganizationAdmin();
                }

                this.cacheUser = new CacheUser(logger, CacheFactory.GetCacheInstance());
        }

        /// <inheritdoc/>
        public List<string> GetOrgNamesForOrgAdmin(int userId)
        {
            return this.databaseOrganizationAdmin.GetOrgNamesForOrgAdmin(userId);
        }

        /// <inheritdoc/>
        public IEnumerable<string> GetOrgAdmins(int orgId)
        {
            return this.databaseOrganizationAdmin.GetOrgAdmins(orgId);
        }

        /// <inheritdoc/>
        public bool IsUserOrganizationAdmin(string contact)
        {
            return this.databaseOrganizationAdmin.IsUserOrganizationAdmin(contact);
        }

        /// <inheritdoc/>
        public IEnumerable<int> GetOrganizationAdminIds(int orgId)
        {
            return this.databaseOrganizationAdmin.GetOrganizationAdminIds(orgId);
        }

        /// <inheritdoc/>
        public IEnumerable<OrganizationDTO> GetOrganizationsForUser(string contact)
        {
            return this.databaseOrganizationAdmin.GetOrganizationsForUser(contact);
        }

        /// <inheritdoc/>
        public void AddOrganizationAdmin(OrganizationAdminDTO organizationAdminData, int currentUserId)
        {
            this.cacheUser.RemoveUserBasedOnContact(organizationAdminData.Contact);
            this.databaseOrganizationAdmin.AddOrganizationAdmin(organizationAdminData, currentUserId);
        }

        /// <inheritdoc/>
        public void UpdateOrganizationAdmin(OrganizationAdminDTO organizationAdminData, int currentUserId)
        {
            this.cacheUser.RemoveUserBasedOnContact(organizationAdminData.Contact);
            this.databaseOrganizationAdmin.UpdateOrganizationAdmin(organizationAdminData, currentUserId);
        }

        /// <inheritdoc/>
        public void DeleteOrganizationAdmin(int currentUserId, string adminContact)
        {
            this.cacheUser.RemoveUserBasedOnContact(adminContact);
            this.databaseOrganizationAdmin.DeleteOrganizationAdmin(currentUserId, adminContact);
        }

        /// <inheritdoc/>
        public async Task<bool> IsOrganizationAdminAsync(int orgId, string contact)
        {
            return await this.databaseOrganizationAdmin.IsOrganizationAdminAsync(orgId, contact);
        }

        /// <inheritdoc/>
        public IEnumerable<OrganizationAdminDTO> GetOrganizationAdmins()
        {
            return this.databaseOrganizationAdmin.GetOrganizationAdmins();
        }
    }
   }
