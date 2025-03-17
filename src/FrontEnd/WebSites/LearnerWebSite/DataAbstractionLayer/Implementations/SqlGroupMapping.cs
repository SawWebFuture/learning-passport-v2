// ***********************************************************************
// <copyright file="SqlGroupMapping.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// SQL implementation for Group Mapping schema.
    /// </summary>
    /// <seealso cref="Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations.SqlCommonTask" />
    /// <seealso cref="Microsoft.Learning.Mlx.DAL.Contracts.IGroupMapping" />
    public class SqlGroupMapping : SqlCommonTask, IGroupMapping
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlGroupMapping"/> class.
        /// </summary>
        public SqlGroupMapping()
             : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlGroupMapping"/> class.
        /// </summary>
        /// <param name="context">Container context</param>
        public SqlGroupMapping(MlxContainer context)
        {
            this.Init(context);
        }

        /// <summary>
        /// Gets the mapping groups.
        /// </summary>
        /// <param name="status">The status.</param>
        /// <returns>List of Mapped Groups</returns>
        public List<GroupMapping> GetMappingGroups(GroupStatus status)
        {
            return this.DbContext.GroupMapping.Where(x => x.Status == (byte)status).ToList();
        }

        /// <summary>
        /// Gets the mapping groups for admin.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of Mapped Groups</returns>
        public List<GroupMapping> GetMappingGroupsForAdmin(int userId)
        {
            return (from ownerGroups in this.DbContext.GroupAdmin
                    join mappingGroups in this.DbContext.GroupMapping
                    on ownerGroups.GroupId equals mappingGroups.GroupId
                    where ownerGroups.AdminId == userId
                    select mappingGroups).ToList();
        }

        /// <summary>
        /// Creates the group with mapping group.
        /// </summary>
        /// <param name="groupName">Name of the group.</param>
        /// <param name="groupDescription">The group description.</param>
        /// <param name="objectId">The object identifier.</param>
        /// <param name="tenantId">The tenant identifier.</param>
        /// <param name="groupType">The group type.</param>
        /// <param name="creatorId">The creator identifier.</param>
        /// <param name="orgId">The org identifier.</param>
        /// <returns>Group ID of created group</returns>
        public int CreateGroupWithMappingGroup(string groupName, string groupDescription, string objectId, string tenantId, byte groupType, int creatorId, int orgId)
        {
            int groupId = 0;
            var groupIdParameter = new System.Data.Entity.Core.Objects.ObjectParameter("groupId", typeof(int));
            this.DbContext.spCreateGroupWithMappingGroup(groupName, groupDescription, objectId, tenantId, groupType, creatorId, orgId, groupIdParameter);
            if (groupIdParameter != null)
            {
                groupId = (int)groupIdParameter.Value;
            }

            return groupId;
        }

        /// <summary>
        /// Gets the mapping group users.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <returns>List of Users</returns>
        public List<MlxUser> GetMappingGroupUsers(int groupId)
        {
            return (from groupUsers in this.DbContext.GroupUser
                    join user in this.DbContext.MLXUser
                    on groupUsers.UserId equals user.UserID
                    where groupUsers.GroupID == groupId
                    select new MlxUser
                    {
                        Id = user.UserID,
                        EmailAddress = user.EmailAddress,
                        OrganizationId = user.OrganizationID
                    }).ToList();
        }

        /// <summary>
        /// Get group mapping details
        /// </summary>
        /// <param name="groupId">Group Id</param>
        /// <returns>Group mapping</returns>
        public GroupMapping GetGroupMapping(int groupId)
        {
            return this.DbContext.GroupMapping.Where(g => g.GroupId == groupId).FirstOrDefault();
        }

        /// <summary>
        /// Updates the group mapping status.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="status">The status.</param>
        public void UpdateGroupMappingStatus(int groupId, GroupStatus status)
        {
            var groupMapping = this.DbContext.GroupMapping.Where(g => g.GroupId == groupId).FirstOrDefault();
            if (groupMapping != null)
            {
                groupMapping.Status = (byte)status;
                this.DbContext.SaveChanges();
            }
        }

        /// <summary>
        /// Updates the group mapping status.
        /// </summary>
        /// <param name="fromStatus">From status.</param>
        /// <param name="toStatus">To status.</param>
        public void UpdateGroupMappingStatus(GroupStatus fromStatus, GroupStatus toStatus)
        {
            this.DbContext.GroupMapping.Where(g => g.Status == (byte)fromStatus).ToList()
                .ForEach(g => g.Status = (byte)toStatus);
            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Updates the group mapping tenant identifier.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="tenantId">The tenant identifier.</param>
        public async Task UpdateGroupMappingTenantIdAsync(int groupId, string tenantId)
        {
            var groupMapping = await this.DbContext.GroupMapping.Where(gm => gm.GroupId == groupId).FirstOrDefaultAsync();
            if (groupMapping != null)
            {
                groupMapping.TenantId = tenantId;
                await this.DbContext.SaveChangesAsync();
            }
        }
    }
}
