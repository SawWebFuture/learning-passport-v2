//-------------------------------------------------------------------------------------
// <copyright file="IGroupAdmin.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System.Collections.Generic;

    /// <summary>
    /// Interface for group admin related functions
    /// </summary>
    public interface IGroupAdmin
    {
        /// <summary>
        /// Checks if given user is group admin
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <param name="groupId">Group ID</param>
        /// <returns>True, if group admin, false otherwise</returns>
        bool IsGroupAdmin(int userId, int groupId);

        /// <summary>
        /// Gets the group names for group admin.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of group names</returns>
        List<string> GetGroupNamesForGroupAdmin(int userId);
    }
}
