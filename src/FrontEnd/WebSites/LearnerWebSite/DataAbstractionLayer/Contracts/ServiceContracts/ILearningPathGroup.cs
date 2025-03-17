// ***********************************************************************
// <copyright file="ILearningPathGroup.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface ILearningPathGroup.
    /// </summary>
    public interface ILearningPathGroup
    {
        /// <summary>
        /// Adds the Learning paths to group.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="learningPathIds">List of learning path identifiers.</param>
        void AddLearningPathToGroupMapping(int orgId, int userId, int groupId, List<int> learningPathIds);

        /// <summary>
        /// Adds the Learning paths to group's users.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="learningPathIds">List of learning path identifiers.</param>
        void AddLearningPathsToGroupUsers(int orgId, int userId, int groupId, List<int> learningPathIds);

        /// <summary>
        /// Removes the Learning path from group.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="learningPathIds">List of learning path identifiers.</param>
        void RemoveLearningPathsFromGroup(int orgId, int userId, int groupId, List<int> learningPathIds);

        /// <summary>
        /// Get identifiers of learning paths assigned to the group.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        IEnumerable<int> GetAssignedLearningPaths(int groupId);

        /// <summary>
        /// Get identifiers of learning paths assigned to the set of groups.
        /// </summary>
        /// <param name="groupIds">The group identifier hashset.</param>
        IEnumerable<int> GetAssignedLearningPaths(HashSet<int> groupIds);

        /// <summary>
        /// Get identifiers of learning paths assigned to the hashset of groups.
        /// </summary>
        /// <param name="groupIds">The group identifier hashset.</param>
        /// <returns>Dictionary of Learning path IDs by groups</returns>
        Dictionary<int, List<int>> GetAssignedLearningPathsByGroup(HashSet<int> groupIds);

        /// <summary>
        /// Get identifiers of groups, which have assigned the learning path.
        /// </summary>
        /// <param name="learningPathId">The Learning path identifier.</param>
        IEnumerable<int> GetGroupsForLearningPath(int learningPathId);

        /// <summary>
        /// Get number of instances, where Learning Path and group's organization do not match and 
        /// neither the group is not in default Organization nor the learning path is in default Organization
        /// </summary>
        Task<int> GetGroupLearningPathOrgMismatchCountAsync();

        /// <summary>
        /// Checks whether a user is enrolled to a learning path via group
        /// </summary>
        /// <param name="learningPathId">The learning path identifier</param>
        /// <param name="userId">The user identifier</param>
        Task<bool> CheckUserLearningPathEnrollmentViaGroupAsync(int learningPathId, int userId);
    }
}
