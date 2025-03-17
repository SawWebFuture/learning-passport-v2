// <copyright file="LearningPathDataAccessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.DataAccessors
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Implementation to access Learning Path data
    /// </summary>
    public class LearningPathDataAccessor : ILearningPath
    {
        /// <summary>
        /// Instance of DB Learning Path service
        /// </summary>
        private readonly ILearningPath databaseLearningPath;

        /// <summary>
        /// Instance of Cache Learning Path service
        /// </summary>
        private readonly ICLearningPath cacheLearningPath;

        /// <summary>
        /// Initializes a new instance of the <see cref="LearningPathDataAccessor"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Database type</param>
        public LearningPathDataAccessor(ILogger<DataAccessFactory> logger, IDataAccessFactory dataAccessFactory, int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                this.databaseLearningPath = new SqlLearningPath(logger, dataAccessFactory, connectionTimeout);
            }

            this.cacheLearningPath = new CacheLearningPath(logger, CacheFactory.GetCacheInstance());
        }

        /// <summary>
        /// Gets the list of Learning paths for an Admin.
        /// </summary>
        /// <param name="userId">The administrator's user identifier.</param>
        /// <returns>list of Learning paths.</returns>
        public IEnumerable<LearningPathLocalizedMetadataResponseEntity> GetAdministrableLearningPaths(int userId)
        {
            return this.databaseLearningPath.GetAdministrableLearningPaths(userId);
        }

        /// <summary>
        /// Gets the list of Learning paths for an Default Org.
        /// </summary>
        /// <returns>
        /// list of Learning paths.
        /// </returns>
        public IEnumerable<LearningPathLocalizedMetadataResponseEntity> GetAdministrableLearningPathsForDefaultOrg()
        {
            return this.databaseLearningPath.GetAdministrableLearningPathsForDefaultOrg();
        }

        /// <summary>
        /// Gets the list of all Learning paths.
        /// </summary>
        /// <returns>list of Learning paths.</returns>
        public IEnumerable<LearningPathLocalizedMetadataResponseEntity> GetAllLearningPaths()
        {
            return this.databaseLearningPath.GetAllLearningPaths();
        }

        /// <summary>
        /// Get organization identifier of learning path.
        /// </summary>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <returns>The organization identifier of the learning path.</returns>
        public int GetLearningPathOrganizationId(int learningPathId)
        {
            return this.databaseLearningPath.GetLearningPathOrganizationId(learningPathId);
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
            return this.databaseLearningPath.AddLearningPath(orgId, userId, learningPathLocalizedMetadata);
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
            this.databaseLearningPath.UpdateLearningPath(orgId, userId, learningPathId, learningPathLocalizedMetadata);
            this.cacheLearningPath.RemoveLearningPath(learningPathId);
        }

        /// <summary>
        /// Check, whether any learning path exists with a specific identifier or not.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <returns>Flag indicating whether the learning path exists or not.</returns>
        public bool DoesExistLearningPath(int learningPathId)
        {
            return this.databaseLearningPath.DoesExistLearningPath(learningPathId);
        }

        /// <summary>
        /// Delete a learning path.
        /// </summary>
        /// <param name="orgId">Org identifier.</param>
        /// <param name="userId">User identifier.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        public void DeleteLearningPath(int orgId, int userId, int learningPathId)
        {
            this.databaseLearningPath.DeleteLearningPath(orgId, userId, learningPathId);
            this.cacheLearningPath.RemoveLearningPath(learningPathId);
        }

        /// <summary>
        /// Gets an instance of a learning path 
        /// </summary>
        /// <param name="learningPathId">Learning Path identifier</param>
        /// <returns>Learning Path object</returns>
        public async Task<LearningPath> GetLearningPathByIdAsync(int learningPathId)
        {
            LearningPath learningPath = this.cacheLearningPath.GetLearningPathById(learningPathId);

            if (learningPath == null)
            {
                learningPath = await this.databaseLearningPath.GetLearningPathByIdAsync(learningPathId);
                this.cacheLearningPath.SetLearningPathById(learningPathId, learningPath);
            }

            return learningPath;
        }

        /// <summary>
        /// Get groups for the learning path
        /// </summary>
        /// <param name="learningPathId">The learning path identifier</param>
        /// <returns>Groups for the learning path</returns>
        public Task<List<GroupInfo>> GetLearningPathGroupsAsync(int learningPathId)
        {
            return this.databaseLearningPath.GetLearningPathGroupsAsync(learningPathId);
        }
    }
}
