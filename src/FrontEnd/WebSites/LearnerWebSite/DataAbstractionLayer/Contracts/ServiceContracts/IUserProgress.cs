// ***********************************************************************
// <copyright file="IUserProgress.cs" company="Microsoft Corporation">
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
    /// Interface IUserProgress.
    /// </summary>
    public interface IUserProgress
    {
        /// <summary>
        /// Delete progress of user in a learning path or course
        /// </summary>
        /// <param name="contentId">Identifier of content where progress has to be deleted</param>
        /// <param name="userIdentifier">User identifier whose progess as to be deleted</param>
        /// <param name="isLearningPath">Flag to determine if progress has to be deleted for learning path or course</param>
        /// <param name="adminUserId">User identifier of admin</param>
        Task DeleteProgressUserAsync(int contentId, string userIdentifier, bool isLearningPath, int adminUserId);
    }
}
