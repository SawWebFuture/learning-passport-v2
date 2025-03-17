// ***********************************************************************
// <copyright file="SqlLearningPathGroup.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.SqlClient;
    using System.Linq;
    using System.Threading.Tasks;
    
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// Class SQL Learning path Group.
    /// </summary>
    public class SqlLearningPathGroup : SqlCommonTask, ILearningPathGroup
    {
        /// <summary>
        /// Instance of IDataAccessFactory.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlLearningPathGroup"/> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="context">The MLX container.</param>
        public SqlLearningPathGroup(IDataAccessFactory dataAccessFactory, int? connectionTimeout = null, MlxContainer context = null)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.Init(context, connectionTimeout);
        }

        /// <summary>
        /// Adds the Learning paths to group.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="learningPathIds">List of learning path identifiers.</param>
        public void AddLearningPathToGroupMapping(int orgId, int userId, int groupId, List<int> learningPathIds)
        {
            this.DbContext.LearningPathGroupAssignment.AddRange(learningPathIds.Select(learningPathId => new LearningPathGroupAssignment
            {
                LearningPathID = learningPathId,
                GroupID = groupId,
                AddedBy = userId,
                AddedDatetime = DateTime.UtcNow
            }).ToList());

            this.DbContext.SaveChanges();
            var auditLog = this.GetAuditLogObject(userId, orgId, "Adding Learning Path group mapping", Convert.ToString(groupId), string.Join(",", learningPathIds));
            this.dataAccessFactory.GetAuditLogInstance().InsertAuditLog(auditLog);
        }

        /// <summary>
        /// Adds the Learning paths to group's users.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="learningPathIds">List of learning path identifiers.</param>
        public void AddLearningPathsToGroupUsers(int orgId, int userId, int groupId, List<int> learningPathIds)
        {
            this.DbContext.Configuration.EnsureTransactionsForFunctionsAndCommands = false;
            this.DbContext.spAssignLearningPathsToGroupUsers(userId, string.Join(",", learningPathIds), groupId, orgId);
        }

        /// <summary>
        /// Removes the Learning path from group.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="learningPathIds">List of learning path identifiers.</param>
        public void RemoveLearningPathsFromGroup(int orgId, int userId, int groupId, List<int> learningPathIds)
        {
            if (learningPathIds.Count > 0)
            {
                var learningPathMappings = this.DbContext.LearningPathGroupAssignment
                                                .Where(lpga => lpga.GroupID == groupId && learningPathIds.Contains(lpga.LearningPathID));
                this.DbContext.LearningPathGroupAssignment.RemoveRange(learningPathMappings.AsEnumerable());
                this.DbContext.SaveChanges();
                var auditLog = this.GetAuditLogObject(userId, orgId, "Removing Learning Paths from group", Convert.ToString(groupId), string.Join(",", learningPathIds));
                this.dataAccessFactory.GetAuditLogInstance().InsertAuditLog(auditLog);
            }
        }

        /// <summary>
        /// Get identifiers of learning paths assigned to the group.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        public IEnumerable<int> GetAssignedLearningPaths(int groupId)
        {
            return this.DbContext.LearningPathGroupAssignment
                        .Where(lpga => lpga.GroupID == groupId)
                        .Select(lpga => lpga.LearningPathID);
        }

        /// <summary>
        /// Get identifiers of learning paths assigned to the hashset of groups.
        /// </summary>
        /// <param name="groupIds">The group identifier hashset.</param>
        public IEnumerable<int> GetAssignedLearningPaths(HashSet<int> groupIds)
        {
            return this.DbContext.LearningPathGroupAssignment
                        .Where(lpga => groupIds.Contains(lpga.GroupID))
                        .Select(lpga => lpga.LearningPathID)
                        .Distinct();
        }

        /// <summary>
        /// Get identifiers of learning paths assigned to the hashset of groups.
        /// </summary>
        /// <param name="groupIds">The group identifier hashset.</param>
        /// <returns>Dictionary of Learning path IDs by groups</returns>
        public Dictionary<int, List<int>> GetAssignedLearningPathsByGroup(HashSet<int> groupIds)
        {
            Dictionary<int, List<int>> learningPathIdsByGroup = new Dictionary<int, List<int>>();
            var res = this.DbContext.LearningPathGroupAssignment
                        .Where(lpga => groupIds.Contains(lpga.GroupID))
                        .GroupBy(g => g.GroupID);

            foreach (var entry in res)
            {
                foreach (var lpg in entry)
                {
                    if (!learningPathIdsByGroup.ContainsKey(lpg.GroupID))
                    {
                        learningPathIdsByGroup[lpg.GroupID] = new List<int>() { lpg.LearningPathID };
                    }
                    else
                    {
                        learningPathIdsByGroup[lpg.GroupID].Add(lpg.LearningPathID);
                    }
                }
            }

            return learningPathIdsByGroup;
        }

        /// <summary>
        /// Get identifiers of groups, which have assigned the learning path.
        /// </summary>
        /// <param name="learningPathId">The Learning path identifier.</param>
        public IEnumerable<int> GetGroupsForLearningPath(int learningPathId)
        {
            return this.DbContext.LearningPathGroupAssignment
                        .Where(lpga => lpga.LearningPathID == learningPathId)
                        .Select(lpga => lpga.GroupID);
        }

        /// <summary>
        /// Get number of instances, where Learning Path and group's organization do not match and 
        /// neither the group is not in default Organization nor the learning path is in default Organization
        /// </summary>
        public Task<int> GetGroupLearningPathOrgMismatchCountAsync()
        {
            return this.DbContext.Group.Where(g => g.OrgId != Constants.DefaultOrganizationId)
                .Join(this.DbContext.LearningPathGroupAssignment, g => g.GroupID, lpga => lpga.GroupID, (g, lpga) => new { g.OrgId, g.GroupID, lpga.LearningPathID })
                .Join(this.DbContext.LearningPath.Where(lp => !ConfigHelper.IsGlobalContentEnabled || (ConfigHelper.IsGlobalContentEnabled && lp.OrgId != Constants.DefaultOrganizationId)), lpg => lpg.LearningPathID, lp => lp.LearningPathID, (lpg, lp) => new { groupOrgId = lpg.OrgId, lpOrgId = lp.OrgId })
                .Where(entry => entry.groupOrgId != entry.lpOrgId)
                .CountAsync();
        }

        /// <inheritdoc />
        public Task<bool> CheckUserLearningPathEnrollmentViaGroupAsync(int learningPathId, int userId)
        {
            return this.DbContext.Database.SqlQuery<bool>(
                "SELECT " +
                "   CASE WHEN EXISTS " +
                "   (" +
                "       SELECT 1 " +
                "       FROM [MSLCatalog].[GroupUser] AS GU " +
                "       INNER JOIN [MSLCatalog].[LearningPathGroupAssignment] AS LPGA " +
                "       ON GU.[groupId] = LPGA.[groupId] AND GU.[userId] = @userId AND LPGA.[learningPathId] = @learningPathId" +
                "   ) " +
                "   THEN CAST(1 AS BIT) " +
                "   ELSE CAST(0 AS BIT) " +
                "   END ",
                new SqlParameter("@userId", userId),
                new SqlParameter("@learningPathId", learningPathId)).SingleAsync();
        }
    }
}