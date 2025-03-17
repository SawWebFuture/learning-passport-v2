// <copyright file="SqlOrganizationAdmin.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.Core.Objects;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// SQL implementation for OrganizationAdmin schema.
    /// </summary>
    /// <seealso cref="IOrganization" />
    public class SqlOrganizationAdmin : SqlCommonTask, IOrganizationAdmin
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlOrganizationAdmin"/> class.
        /// </summary>
        public SqlOrganizationAdmin()
             : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlOrganizationAdmin"/> class.
        /// </summary>
        /// <param name="context">The MLX container.</param>
        public SqlOrganizationAdmin(MlxContainer context)
        {
            this.Init(context);
        }

        /// <summary>
        /// Gets the org names for org admin.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of organization names.</returns>
        public List<string> GetOrgNamesForOrgAdmin(int userId)
        {
            return (from user in this.DbContext.MLXUser.Where(u => u.UserID == userId)
                    join orgAdmin in this.DbContext.OrganizationAdmins on user.EmailAddress equals orgAdmin.AdminEmailId
                    join org in this.DbContext.Organization on orgAdmin.OrganizationId equals org.OrganizationID
                    select org.OrganizationName).ToList();
        }

        /// <summary>
        /// Gets a list of all admins for specified org id.
        /// </summary>
        /// <param name="orgId">The org id.</param>
        /// <returns>List of org admins.</returns>
        public IEnumerable<string> GetOrgAdmins(int orgId)
        {
            return this.DbContext.OrganizationAdmins.Where(o => o.OrganizationId == orgId).Select(oa => oa.AdminEmailId);
        }

        /// <summary>
        /// Checks whether the given contact is a organization admin.
        /// </summary>
        /// <param name="contact">The user contact.</param>
        /// <returns>Boolean value stating if the current user is a organization admin.</returns>
        public bool IsUserOrganizationAdmin(string contact)
        {
            return this.DbContext.OrganizationAdmins.Any(oa => oa.AdminEmailId == contact);
        }

        /// <inheritdoc/>
        public async Task<bool> IsOrganizationAdminAsync(int orgId, string contact)
        {
            return await this.DbContext.OrganizationAdmins.AnyAsync(oa => oa.OrganizationId == orgId && oa.AdminEmailId == contact);
        }

        /// <summary>
        /// Gets a list of all organization admins for specified organization Id.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <returns>User Id enumerable object of the concerned organization admins.</returns>
        public IEnumerable<int> GetOrganizationAdminIds(int orgId)
        {
            return this.DbContext.OrganizationAdmins.Where(oa => oa.OrganizationId == orgId)
                                                    .Join(
                                                        this.DbContext.MLXUser,
                                                        oa => oa.AdminEmailId,
                                                        u => u.EmailAddress,
                                                        (oa, u) => u.UserID);
        }

        /// <summary>
        /// Get all organization administrators.
        /// </summary>
        /// <returns>IEnumerable object of all organization administrators.</returns>
        public IEnumerable<OrganizationAdminDTO> GetOrganizationAdmins()
        {
            return this.DbContext.OrganizationAdmins.Join(
                                                            this.DbContext.MLXUser,
                                                            oa => oa.AdminEmailId,
                                                            u => u.EmailAddress,
                                                            (oa, u) => new { oa.AdminEmailId, oa.OrganizationId, u.FirstName, u.LastName })
                                                    .Join(
                                                            this.DbContext.Organization,
                                                            g => g.OrganizationId,
                                                            o => o.OrganizationID,
                                                            (g, o) => new { g.AdminEmailId, g.OrganizationId, g.FirstName, g.LastName, o })
                                                    .GroupBy(e => e.AdminEmailId)
                                                    .Select(g => new OrganizationAdminDTO
                                                    {
                                                        Name = g.Select(x => (x.FirstName != null && x.LastName != null) ?
                                                            x.FirstName + " " + x.LastName :
                                                            string.Empty).FirstOrDefault(),
                                                        Contact = g.Key,
                                                        Organizations = g.Select(x => new OrganizationDTO { Id = x.o.OrganizationID, Name = x.o.OrganizationName, Description = x.o.OrganizationDesc }).ToList(),
                                                    });
        }

        /// <summary>
        /// Get all organizations for which this user is admin.
        /// </summary>
        /// <param name="contact">The contact for current authenticated user.</param>
        /// <returns>List of all organizations administrable by current user.</returns>
        public IEnumerable<OrganizationDTO> GetOrganizationsForUser(string contact)
        {
            return this.DbContext.OrganizationAdmins.Join(
                                                            this.DbContext.Organization,
                                                            oa => oa.OrganizationId,
                                                            o => o.OrganizationID,
                                                            (oa, o) => new { o.OrganizationID, o.OrganizationName, o.OrganizationDesc, oa.AdminEmailId })
                                                    .Where(join => join.AdminEmailId == contact)
                                                    .Select(o => new OrganizationDTO
                                                    {
                                                        Name = o.OrganizationName,
                                                        Description = o.OrganizationDesc,
                                                        Id = o.OrganizationID,
                                                    });
        }

        /// <summary>
        /// Create new organization Admin.
        /// </summary>
        /// <param name="organizationAdminData">The organization admin data <see cref="OrganizationAdminDTO"/>.</param>
        /// <param name="currentUserId">The current user identifier executing the action.</param>
        public void AddOrganizationAdmin(OrganizationAdminDTO organizationAdminData, int currentUserId)
        {
            string orgIds = string.Join(',', organizationAdminData.OrganizationIds);

            ObjectParameter errorCodeParam = new ObjectParameter("errorCode", typeof(int));

            this.DbContext.spAddDivisionAdmin(currentUserId, organizationAdminData.Contact, orgIds, errorCodeParam);
            int errorCode = errorCodeParam != null ? (int)errorCodeParam.Value : ErrorResourceCode.ErrorGenericAddOrganizationAdmin;

            if (errorCode == ErrorResourceCode.ErrorGenericAddOrganizationAdmin)
            {
                throw new SangamException(ErrorResource.ErrorGenericAddOrganizationAdmin, ErrorResourceCode.ErrorGenericAddOrganizationAdmin, HttpStatusCode.InternalServerError, Severity.Significant);
            }
        }

        /// <summary>
        /// Update organization admin.
        /// </summary>
        /// <param name="organizationAdminData">The updated organization admin data.</param>
        /// <param name="currentUserId">The current user id.</param>
        public void UpdateOrganizationAdmin(OrganizationAdminDTO organizationAdminData, int currentUserId)
        {
            // [ToDo] calculate orgIds diff and delete and update.
            ObjectParameter deleteErrorCodeParam = new ObjectParameter("errorCode", 0);
            this.DbContext.spDeleteDivisionAdmin(organizationAdminData.Contact, currentUserId, deleteErrorCodeParam);
            int deleteErrorCode = deleteErrorCodeParam != null ? (int)deleteErrorCodeParam.Value : ErrorResourceCode.ErrorGenericAddOrganizationAdmin;

            if (deleteErrorCode == ErrorResourceCode.ErrorGenericDeleteOrganizationAdmin)
            {
                throw new SangamException(ErrorResource.ErrorGenericUpdateOrganizationAdmin, ErrorResourceCode.ErrorGenericUpdateOrganizationAdmin, HttpStatusCode.InternalServerError, Severity.Significant);
            }

            string orgIds = string.Join(',', organizationAdminData.OrganizationIds);
            ObjectParameter addErrorCodeParam = new ObjectParameter("errorCode", 0);
            this.DbContext.spAddDivisionAdmin(currentUserId, organizationAdminData.Contact, orgIds, addErrorCodeParam);
            int addErrorCode = addErrorCodeParam != null ? (int)addErrorCodeParam.Value : ErrorResourceCode.ErrorGenericAddOrganizationAdmin;

            if (addErrorCode == ErrorResourceCode.ErrorGenericAddOrganizationAdmin)
            {
                throw new SangamException(ErrorResource.ErrorGenericUpdateOrganizationAdmin, ErrorResourceCode.ErrorGenericUpdateOrganizationAdmin, HttpStatusCode.InternalServerError, Severity.Significant);
            }
        }

        /// <summary>
        /// Delete organization Admin.
        /// </summary>
        /// <param name="currentUserId">The current user id.</param>
        /// <param name="adminContact">The organization admin contact.</param>
        public void DeleteOrganizationAdmin(int currentUserId, string adminContact)
        {
            ObjectParameter errorCodeParam = new ObjectParameter("errorCode", 0);
            this.DbContext.spDeleteDivisionAdmin(adminContact, currentUserId, errorCodeParam);
            int errorCode = errorCodeParam != null ? (int)errorCodeParam.Value : ErrorResourceCode.ErrorGenericAddOrganizationAdmin;

            if (errorCode == ErrorResourceCode.ErrorGenericDeleteOrganizationAdmin)
            {
                throw new SangamException(ErrorResource.ErrorGenericDeleteOrganizationAdmin, ErrorResourceCode.ErrorGenericDeleteOrganizationAdmin, HttpStatusCode.InternalServerError, Severity.Significant);
            }
        }
    }
}