// ***********************************************************************
// <copyright file="SqlLearningPathAdmin.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;    
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Class SQL Learning path Admin.
    /// </summary>
    public class SqlLearningPathAdmin : SqlCommonTask, ILearningPathAdmin
    {
        /// <summary>
        /// Private instance of user data cache
        /// </summary>
        private readonly ICUser cacheUser;

        /// <summary>
        /// Instance of IDataAccessFactory.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlLearningPathAdmin"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        /// <param name="context">The MLX container.</param>
        public SqlLearningPathAdmin(ILogger logger, IDataAccessFactory dataAccessFactory, MlxContainer context = null)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.cacheUser = new CacheUser(logger, CacheFactory.GetCacheInstance());
            this.Init(context);
        }

        /// <summary>
        /// Gets the list of administrators for a learning path.
        /// </summary>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="version">The Api Version.</param>
        /// <returns>List of administrators for a learning path.</returns>
        public IEnumerable<LearningPathAdministrator> GetLearningPathAdministrators(int learningPathId, string version = null)
        {
            var learningPathAdmins = this.DbContext.LearningPathAdmin.Where(la => la.LearningPathID == learningPathId)
                                                    .Join(this.DbContext.MLXUser, la => la.AdminUserID, u => u.UserID, (la, u) => new { la, u })
                                                    .Where(ula => ula.u.IsActive)
                                                    .Join(this.DbContext.LearningPath, ula => ula.la.LearningPathID, l => l.LearningPathID, (ula, l) => new { ula.la, ula.u, l.OrgId })
                                                    .GroupJoin(
                                                                this.DbContext.OrganizationAdmins,
                                                                uola => new { contact = uola.u.EmailAddress, orgId = uola.OrgId },
                                                                oa => new { contact = oa.AdminEmailId, orgId = oa.OrganizationId },
                                                                (uola, oa) => new { addDate = uola.la.AddedDateTime, user = uola.u, orga = oa })
                                                    .SelectMany(
                                                                join => join.orga.DefaultIfEmpty(),
                                                                (u, oa) => new { addDate = u.addDate, u.user, oa })
                                                    .Where(el => el.oa == null)
                                                    .Select(res => new LearningPathAdministrator
                                                    {
                                                        Id = res.user.UserID,
                                                        Contact = res.user.EmailAddress,
                                                        AddedDateTime = res.addDate,
                                                        RoleType = version == "2" ? res.user.RoleTypeBitMaskList.ToString() : null,
                                                    }).ToList();

            if (version == "2")
            {
                foreach (var item in learningPathAdmins)
                {
                    var roles = Roles.GetRolesForBitmask(Convert.ToInt64(item.RoleType)).ToList();
                    item.RoleName = roles[^1];
                }
            }

            return learningPathAdmins;
        }

        /// <summary>
        /// Add a list of administrators for a learning path.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="adminContacts">The list of administrator contacts.</param>
        public async Task AddLearningPathAdministratorsAsync(int orgId, int userId, int learningPathId, List<string> adminContacts)
        {
            foreach (string adminContact in adminContacts)
            {
                this.DbContext.spAddLearningPathAdministrator(adminContact, learningPathId, userId);

                // TODO: Find a way to avoid this explicit call. Need to see why user cache object with ObjectID as key is being created in offline.
                if (ConfigHelper.HubDevice)
                {
                    MLXUser user = await this.dataAccessFactory.GetUserInstance().GetUserBasedOnContactAsync(adminContact);
                    this.cacheUser.RemoveUserBasedOnContact(user.ObjectID);
                }

                this.cacheUser.RemoveUserBasedOnContact(adminContact);
            }

            var auditLog = this.GetAuditLogObject(userId, orgId, "Add Learning Path Admins", "LearningPathId:" + Convert.ToString(learningPathId), string.Join(",", adminContacts));
            this.dataAccessFactory.GetAuditLogInstance().InsertAuditLog(auditLog);
        }

        /// <summary>
        /// Delete a list of administrators for a learning path.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="adminContacts">The list of administrator contacts.</param>
        public async Task DeleteLearningPathAdministratorsAsync(int orgId, int userId, int learningPathId, List<string> adminContacts)
        {
            foreach (string adminContact in adminContacts)
            {
                this.DbContext.spRemoveLearningPathAdministrator(adminContact, learningPathId, userId, orgId);

                // TODO: Find a way to avoid this explicit call. Need to see why user cache object with ObjectID as key is being created in offline.
                if (ConfigHelper.HubDevice)
                {
                    MLXUser user = await this.dataAccessFactory.GetUserInstance().GetUserBasedOnContactAsync(adminContact);
                    this.cacheUser.RemoveUserBasedOnContact(user.ObjectID);
                }

                this.cacheUser.RemoveUserBasedOnContact(adminContact);
            }
        }

        /// <summary>
        /// Check whether an user is an administrator of a learning path or not.
        /// </summary>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Flag indicating whether an user is an administrator of a learning path or not.</returns>
        public bool IsLearningPathAdmin(int learningPathId, int userId)
        {
            return this.DbContext.LearningPathAdmin.Any(lpa => lpa.LearningPathID == learningPathId && lpa.AdminUserID == userId);
        }

        /// <inheritdoc />
        public Task<bool> IsLearningPathAdminAsync(int learningPathId, int userId)
        {
            return this.DbContext.LearningPathAdmin
                                    .AnyAsync(lpa => lpa.LearningPathID == learningPathId && lpa.AdminUserID == userId);
        }
    }
}
