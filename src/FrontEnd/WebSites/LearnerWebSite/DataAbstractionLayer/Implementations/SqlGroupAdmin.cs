//-------------------------------------------------------------------------------------
// <copyright file="SqlGroupAdmin.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System.Collections.Generic;
    using System.Linq;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// SQL Database class for Group Admin functions
    /// </summary>
    public class SqlGroupAdmin : SqlCommonTask, IGroupAdmin
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlGroupAdmin"/> class.
        /// </summary>
        public SqlGroupAdmin()
             : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlGroupAdmin"/> class.
        /// </summary>
        /// <param name="context">Container object</param>
        public SqlGroupAdmin(MlxContainer context)
        {
            this.Init(context);
        }

        /// <summary>
        /// Checks if the user is group admin
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <param name="groupId">Group ID</param>
        /// <returns>True, if group admin, false otherwise</returns>
        public bool IsGroupAdmin(int userId, int groupId)
        {
            return this.DbContext.GroupAdmin.Any(u => u.AdminId == userId && u.GroupId == groupId);
        }

        /// <summary>
        /// Gets the group names for group admin.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of group names</returns>
        public List<string> GetGroupNamesForGroupAdmin(int userId)
        {
            return (from grpAdmin in this.DbContext.GroupAdmin.Where(ga => ga.AdminId == userId)
                    join grp in this.DbContext.Group on grpAdmin.GroupId equals grp.GroupID
                    select grp.GroupName).ToList();
        }
    }
}