// ***********************************************************************
// <copyright file="SqlLearningPath.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.SqlServer;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;

    using Newtonsoft.Json;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class SQL Learning path.
    /// </summary>
    public class SqlLearningPath : SqlCommonTask, ILearningPath
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<DataAccessFactory> logger;

        /// <summary>
        /// Instance of IDataAccessFactory.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlLearningPath"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="context">The MLX container.</param>
        public SqlLearningPath(ILogger<DataAccessFactory> logger, IDataAccessFactory dataAccessFactory, int? connectionTimeout = null, MlxContainer context = null)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.Init(context, connectionTimeout);
        }

        /// <summary>
        /// Gets the list of Learning paths for an Admin.
        /// </summary>
        /// <param name="userId">The administrator's user identifier.</param>
        /// <returns>list of Learning paths.</returns>
        public IEnumerable<LearningPathLocalizedMetadataResponseEntity> GetAdministrableLearningPaths(int userId)
        {
            return this.DbContext.LearningPathAdmin
                            .Where(lpa => lpa.AdminUserID == userId)
                            .Join(this.DbContext.LearningPath, lpa => lpa.LearningPathID, lp => lp.LearningPathID, (lpa, lp) => lp)
                            .Join(this.DbContext.Organization, lp => lp.OrgId, o => o.OrganizationID, (lp, o) => new LearningPathLocalizedMetadataResponseEntity
                            {
                                Id = lp.LearningPathID,
                                Name = lp.Name,
                                LocalizedNames = lp.LocalizedNames,
                                IconFileUrl = lp.IconFileURL,
                                Description = lp.Description,
                                LocalizedDescriptions = lp.LocalizedDescriptions,
                                DefaultLanguageCode = lp.DefaultLanguageCode,
                                CertificateStatus = lp.CertificateStatus,
                                CertificateTemplateId = lp.CertificateTemplateId,
                                LocalizedCertificateTemplateIds = lp.LocalizedCertificateTemplateIds,
                                OrderRestrictionEnabled = lp.OrderRestrictionEnabled,
                                OrganizationId = lp.OrgId,
                                OrganizationName = o.OrganizationName,
                                HasEditAccess = true,
                            });
        }

        /// <summary>
        /// Gets the list of Learning paths for an Default Org.
        /// </summary>
        /// <returns>
        /// list of Learning paths.
        /// </returns>
        public IEnumerable<LearningPathLocalizedMetadataResponseEntity> GetAdministrableLearningPathsForDefaultOrg()
        {
            return this.DbContext.LearningPath.Where(lp => lp.OrgId == 1).Select(lp => new LearningPathLocalizedMetadataResponseEntity
            {
                Id = lp.LearningPathID,
                Name = lp.Name,
                LocalizedNames = lp.LocalizedNames,
                IconFileUrl = lp.IconFileURL,
                Description = lp.Description,
                LocalizedDescriptions = lp.LocalizedDescriptions,
                DefaultLanguageCode = lp.DefaultLanguageCode,
                CertificateStatus = lp.CertificateStatus,
                CertificateTemplateId = lp.CertificateTemplateId,
                LocalizedCertificateTemplateIds = lp.LocalizedCertificateTemplateIds,
                OrderRestrictionEnabled = lp.OrderRestrictionEnabled,
                OrganizationId = lp.OrgId,
                OrganizationName = Constants.DefaultOrgName,
                HasEditAccess = false,
            });
        }

        /// <summary>
        /// Gets the list of all Learning paths.
        /// </summary>
        /// <returns>list of Learning paths.</returns>
        public IEnumerable<LearningPathLocalizedMetadataResponseEntity> GetAllLearningPaths()
        {
            return this.DbContext.LearningPath.Join(
                                                    this.DbContext.Organization,
                                                    lp => lp.OrgId,
                                                    o => o.OrganizationID,
                                                    (lp, o) => new LearningPathLocalizedMetadataResponseEntity
                                                    {
                                                        Id = lp.LearningPathID,
                                                        Name = lp.Name,
                                                        LocalizedNames = lp.LocalizedNames,
                                                        IconFileUrl = lp.IconFileURL,
                                                        Description = lp.Description,
                                                        LocalizedDescriptions = lp.LocalizedDescriptions,
                                                        DefaultLanguageCode = lp.DefaultLanguageCode,
                                                        CertificateStatus = lp.CertificateStatus,
                                                        CertificateTemplateId = lp.CertificateTemplateId,
                                                        LocalizedCertificateTemplateIds = lp.LocalizedCertificateTemplateIds,
                                                        OrderRestrictionEnabled = lp.OrderRestrictionEnabled,
                                                        OrganizationId = lp.OrgId,
                                                        OrganizationName = o.OrganizationName,
                                                    });
        }

        /// <summary>
        /// Get organization identifier of learning path.
        /// </summary>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <returns>The organization identifier of the learning path.</returns>
        public int GetLearningPathOrganizationId(int learningPathId)
        {
            return this.DbContext.LearningPath.FirstOrDefault(lp => lp.LearningPathID == learningPathId).OrgId;
        }

        /// <summary>
        /// Add new learning path.
        /// </summary>
        /// <param name="orgId">Organization identifier.</param>
        /// <param name="userId">User identifier.</param>
        /// <param name="learningPathLocalizedMetadata">Learning path metadata.</param>
        /// <returns>Identifier for newly created learning path.</returns>
        public int AddLearningPath(int orgId, int userId, LearningPathLocalizedMetadata learningPathLocalizedMetadata)
        {
            if (!this.DbContext.Organization.Any(o => o.OrganizationID == orgId))
            {
                throw new SangamException(ErrorResource.ErrorOrganizationNotFound, ErrorResourceCode.ErrorOrganizationNotFound, HttpStatusCode.NotFound, Severity.Minor);
            }

            LearningPath lp = new LearningPath
            {
                Name = learningPathLocalizedMetadata.Name,
                Description = learningPathLocalizedMetadata.Description,
                LocalizedNames = learningPathLocalizedMetadata.LocalizedNames,
                LocalizedDescriptions = learningPathLocalizedMetadata.LocalizedDescriptions,
                DefaultLanguageCode = learningPathLocalizedMetadata.DefaultLanguageCode,
                IconFileURL = learningPathLocalizedMetadata.IconFileUrl,
                CertificateStatus = learningPathLocalizedMetadata.CertificateStatus,
                CertificateTemplateId = learningPathLocalizedMetadata.CertificateTemplateId,
                LocalizedCertificateTemplateIds = learningPathLocalizedMetadata.LocalizedCertificateTemplateIds,
                OrderRestrictionEnabled = learningPathLocalizedMetadata.OrderRestrictionEnabled,
                CreatedBy = userId,
                UpdatedBy = userId,
                ChangeDatetime = DateTime.UtcNow,
                CreateDatetime = DateTime.UtcNow,
                OrgId = orgId,
            };

            SqlAzureExecutionStrategy sqlAzureRetryPolicy = new SqlAzureExecutionStrategy(
                Constants.SqlDatabaseMaxRetryCount,
                TimeSpan.FromSeconds(Constants.SqlDatabaseMaxRetryDelayInSeconds));

            try
            {
                sqlAzureRetryPolicy.Execute(
                () =>
                {
                    // Create new transaction to allow multiple SaveChanges() calls in a single transaction
                    using DbContextTransaction transaction = this.DbContext.Database.BeginTransaction();
                    this.DbContext.LearningPath.Add(lp);
                    this.DbContext.SaveChanges();

                    // Collect all org admins corresponding to the group's orgId
                    IEnumerable<int> organizationAdminContactList = this.dataAccessFactory.GetOrgAdminInstance().GetOrganizationAdminIds(lp.OrgId);

                    // create a unique collection of all ids to add to group admin mapping
                    // add current user id to collection as well
                    HashSet<int> adminIds = new HashSet<int>(organizationAdminContactList)
                    {
                        userId
                    };

                    this.DbContext.LearningPathAdmin.AddRange(adminIds.Select(
                                                                        u => new LearningPathAdmin
                                                                        {
                                                                            AdminUserID = u,
                                                                            LearningPathID = lp.LearningPathID,
                                                                            AddedDateTime = DateTime.UtcNow
                                                                        }));
                    this.DbContext.SaveChanges();

                    transaction.Commit();
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.AddUpdateLearningPath));
                throw new SangamException(ErrorResource.ErrorGenericAddLearningPath, ErrorResourceCode.ErrorGenericAddLearningPath, HttpStatusCode.InternalServerError, Severity.Significant);
            }

            var auditLog = this.GetAuditLogObject(userId, orgId, "Create Learning Path", learningPathLocalizedMetadata.Name, Convert.ToString(lp.LearningPathID));
            this.dataAccessFactory.GetAuditLogInstance().InsertAuditLog(auditLog);
            return lp.LearningPathID;
        }

        /// <summary>
        /// Update a learning path's metadata.
        /// </summary>
        /// <param name="orgId">Org identifier.</param>
        /// <param name="userId">User identifier.</param>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="learningPathLocalizedMetadata">Learning path metadata.</param>
        public void UpdateLearningPath(int orgId, int userId, int learningPathId, LearningPathLocalizedMetadata learningPathLocalizedMetadata)
        {
            LearningPath lp = this.DbContext.LearningPath.Find(learningPathId);
            if (lp != null)
            {
                lp.Name = learningPathLocalizedMetadata.Name;
                lp.Description = learningPathLocalizedMetadata.Description;
                lp.LocalizedNames = learningPathLocalizedMetadata.LocalizedNames;
                lp.LocalizedDescriptions = learningPathLocalizedMetadata.LocalizedDescriptions;
                lp.DefaultLanguageCode = learningPathLocalizedMetadata.DefaultLanguageCode;
                lp.IconFileURL = learningPathLocalizedMetadata.IconFileUrl;
                lp.CertificateStatus = learningPathLocalizedMetadata.CertificateStatus;
                lp.CertificateTemplateId = learningPathLocalizedMetadata.CertificateTemplateId;
                lp.LocalizedCertificateTemplateIds = learningPathLocalizedMetadata.LocalizedCertificateTemplateIds;
                lp.OrderRestrictionEnabled = learningPathLocalizedMetadata.OrderRestrictionEnabled;
                lp.ChangeDatetime = DateTime.UtcNow;
                lp.UpdatedBy = userId;
                this.DbContext.SaveChanges();

                var auditLog = this.GetAuditLogObject(userId, orgId, "Update Learning Path", learningPathLocalizedMetadata.Name, Convert.ToString(learningPathId));
                this.dataAccessFactory.GetAuditLogInstance().InsertAuditLog(auditLog);
            }
        }

        /// <summary>
        /// Check, whether any learning path exists with a specific identifier or not.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <returns>Flag indicating whether the learning path exists or not.</returns>
        public bool DoesExistLearningPath(int learningPathId)
        {
            return this.DbContext.LearningPath.Any(lp => lp.LearningPathID == learningPathId);
        }

        /// <summary>
        /// Delete a learning path.
        /// </summary>
        /// <param name="orgId">Org identifier.</param>
        /// <param name="userId">User identifier.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        public void DeleteLearningPath(int orgId, int userId, int learningPathId)
        {
            LearningPath lp = this.DbContext.LearningPath.Find(learningPathId);
            this.DbContext.LearningPath.Remove(lp);
            this.DbContext.SaveChanges();
            var auditLog = this.GetAuditLogObject(userId, orgId, "Delete Learning Path", lp.Name, Convert.ToString(learningPathId));
            this.dataAccessFactory.GetAuditLogInstance().InsertAuditLog(auditLog);
        }

        /// <summary>
        /// Gets an instance of a learning path 
        /// </summary>
        /// <param name="learningPathId">Learning Path identifier</param>
        /// <returns>Learning Path object</returns>
        public Task<LearningPath> GetLearningPathByIdAsync(int learningPathId)
        {
            return this.DbContext.LearningPath.FindAsync(learningPathId);
        }

        /// <summary>
        /// Get groups for the learning path
        /// </summary>
        /// <param name="learningPathId">The learning path identifier</param>
        /// <returns>Groups for the learning path</returns>
        public Task<List<GroupInfo>> GetLearningPathGroupsAsync(int learningPathId)
        {
            return this.DbContext.LearningPathGroupAssignment
                    .Where(lpga => lpga.LearningPathID == learningPathId)
                    .Join(this.DbContext.Group, lpga => lpga.GroupID, g => g.GroupID, (lpga, g) => new { g.GroupID, g.GroupName, g.Rules })
                    .Select(g => new GroupInfo
                    {
                        GroupId = g.GroupID,
                        GroupName = g.GroupName,
                        Rules = g.Rules
                    })
                    .Distinct()
                    .ToListAsync();
        }
    }
}
