// ***********************************************************************
// <copyright file="ILearningPath.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface ILearningPath.
    /// </summary>
    public interface ILearningPath
    {
        /// <summary>
        /// Gets the list of Learning paths for an Admin.
        /// </summary>
        /// <param name="userId">The administrator's user identifier.</param>
        /// <returns>list of Learning paths.</returns>
        IEnumerable<LearningPathLocalizedMetadataResponseEntity> GetAdministrableLearningPaths(int userId);

        /// <summary>
        /// Gets the list of Learning paths for an Default Org.
        /// </summary>
        /// <returns>list of Learning paths.</returns>
        IEnumerable<LearningPathLocalizedMetadataResponseEntity> GetAdministrableLearningPathsForDefaultOrg();

        /// <summary>
        /// Gets the list of all Learning paths.
        /// </summary>
        /// <returns>list of Learning paths.</returns>
        IEnumerable<LearningPathLocalizedMetadataResponseEntity> GetAllLearningPaths();

        /// <summary>
        /// Get organization identifier of learning path.
        /// </summary>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <returns>The organization identifier of the learning path.</returns>
        int GetLearningPathOrganizationId(int learningPathId);

        /// <summary>
        /// Add new learning path.
        /// </summary>
        /// <param name="orgId">Organization identifier.</param>
        /// <param name="userId">User identifier.</param>
        /// <param name="learningPathLocalizedMetadata">Learning path metadata.</param>
        /// <returns>Identifier for newly created learning path.</returns>
        int AddLearningPath(int orgId, int userId, LearningPathLocalizedMetadata learningPathLocalizedMetadata);

        /// <summary>
        /// Update a learning path's metadata.
        /// </summary>
        /// <param name="orgId">Org identifier.</param>
        /// <param name="userId">User identifier.</param>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="learningPathLocalizedMetadata">Learning path metadata.</param>
        void UpdateLearningPath(int orgId, int userId, int learningPathId, LearningPathLocalizedMetadata learningPathLocalizedMetadata);

        /// <summary>
        /// Check, whether any learning path exists with a specific identifier or not.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <returns>Flag indicating whether the learning path exists or not.</returns>
        bool DoesExistLearningPath(int learningPathId);

        /// <summary>
        /// Delete a learning path.
        /// </summary>
        /// <param name="orgId">Org identifier.</param>
        /// <param name="userId">User identifier.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        void DeleteLearningPath(int orgId, int userId, int learningPathId);

        /// <summary>
        /// Gets an instance of a learning path 
        /// </summary>
        /// <param name="learningPathId">Learning Path identifier</param>
        /// <returns>Learning Path object</returns>
        Task<LearningPath> GetLearningPathByIdAsync(int learningPathId);

        /// <summary>
        /// Get groups for the learning path
        /// </summary>
        /// <param name="learningPathId">The learning path identifier</param>
        /// <returns>Groups for the learning path</returns>
        Task<List<GroupInfo>> GetLearningPathGroupsAsync(int learningPathId);
    }
}
