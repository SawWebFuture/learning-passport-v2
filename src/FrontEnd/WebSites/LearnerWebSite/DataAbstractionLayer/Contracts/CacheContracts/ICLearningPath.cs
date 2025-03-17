// ***********************************************************************
// <copyright file="ICLearningPath.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface ICLearningPath
    /// </summary>
    public interface ICLearningPath
    {
        /// <summary>
        /// Removes a learning path's data from cache.
        /// </summary>
        /// <param name="learningPathId">The learning path identifier.</param>
        void RemoveLearningPath(int learningPathId);

        /// <summary>
        /// Set a Learning Path's data
        /// </summary>
        /// <param name="learningPathId">Learning Path Id</param>
        /// <param name="learningPath">Learning Path Object</param>
        void SetLearningPathById(int learningPathId, LearningPath learningPath);

        /// <summary>
        /// Gets an instance of a learning path 
        /// </summary>
        /// <param name="learningPathId">Learning Path identifier</param>
        /// <returns>Learning Path object</returns>
        LearningPath GetLearningPathById(int learningPathId);
    }
}
