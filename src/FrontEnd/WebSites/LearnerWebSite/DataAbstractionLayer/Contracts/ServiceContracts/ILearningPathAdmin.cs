// ***********************************************************************
// <copyright file="ILearningPathAdmin.cs" company="Microsoft Corporation">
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
    /// Interface ILearningPathAdmin.
    /// </summary>
    public interface ILearningPathAdmin
    {
        /// <summary>
        /// Gets the list of administrators for a learning path.
        /// </summary>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="version">The Api Version.</param>
        /// <returns>List of administrators for a learning path.</returns>
        IEnumerable<LearningPathAdministrator> GetLearningPathAdministrators(int learningPathId, string version = null);

        /// <summary>
        /// Add a list of administrators for a learning path.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="adminContacts">The list of administrator contacts.</param>
        Task AddLearningPathAdministratorsAsync(int orgId, int userId, int learningPathId, List<string> adminContacts);

        /// <summary>
        /// Delete a list of administrators for a learning path.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="adminContacts">The list of administrator contacts.</param>
        Task DeleteLearningPathAdministratorsAsync(int orgId, int userId, int learningPathId, List<string> adminContacts);

        /// <summary>
        /// Check whether an user is an administrator of a learning path or not.
        /// </summary>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Flag indicating whether an user is an administrator of a learning path or not.</returns>
        bool IsLearningPathAdmin(int learningPathId, int userId);

        /// <summary>
        /// Checks whether user is an administrator of a learning path or not.
        /// </summary>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="userId">The user identifier.</param>
        Task<bool> IsLearningPathAdminAsync(int learningPathId, int userId);
    }
}