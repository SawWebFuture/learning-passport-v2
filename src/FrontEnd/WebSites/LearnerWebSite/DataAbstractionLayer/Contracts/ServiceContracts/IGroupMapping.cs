// ***********************************************************************
// <copyright file="IGroupMapping.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface for mapped groups related functions
    /// </summary>
    public interface IGroupMapping
    {
        /// <summary>
        /// Gets the mapping groups.
        /// </summary>
        /// <param name="status">The status.</param>
        /// <returns>List of Mapped Groups</returns>
        List<GroupMapping> GetMappingGroups(GroupStatus status);

        /// <summary>
        /// Gets the mapping groups for admin.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of Mapped Groups</returns>
        List<GroupMapping> GetMappingGroupsForAdmin(int userId);

        /// <summary>
        /// Creates the group with mapping group.
        /// </summary>
        /// <param name="groupName">Name of the group.</param>
        /// <param name="groupDescription">The group description.</param>
        /// <param name="objectId">The object identifier.</param>
        /// <param name="tenantId">The Tenant identifier.</param>
        /// <param name="groupType">The group type.</param>
        /// <param name="creatorId">The creator identifier.</param>
        /// <param name="orgId">The org identifier.</param>
        /// <returns>Group ID of created group</returns>
        int CreateGroupWithMappingGroup(string groupName, string groupDescription, string objectId, string tenantId, byte groupType, int creatorId, int orgId);

        /// <summary>
        /// Gets the mapping group users.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <returns>List of Users</returns>
        List<MlxUser> GetMappingGroupUsers(int groupId);

        /// <summary>
        /// Get group mapping details
        /// </summary>
        /// <param name="groupId">Group Id</param>
        /// <returns>Group mapping</returns>
        GroupMapping GetGroupMapping(int groupId);

        /// <summary>
        /// Updates the group mapping status.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="status">The status.</param>
        void UpdateGroupMappingStatus(int groupId, GroupStatus status);

        /// <summary>
        /// Updates the group mapping status.
        /// </summary>
        /// <param name="fromStatus">From status.</param>
        /// <param name="toStatus">To status.</param>
        void UpdateGroupMappingStatus(GroupStatus fromStatus, GroupStatus toStatus);

        /// <summary>
        /// Updates the group mapping and tenant identifier.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="tenantId">The tenant identifier.</param>
        Task UpdateGroupMappingTenantIdAsync(int groupId, string tenantId);
    }
}
