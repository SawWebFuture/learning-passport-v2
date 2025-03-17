//-------------------------------------------------------------------------------------
// <copyright file="GroupUsersModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// All Users For Reports Model
    /// </summary>
    public class GroupUsersModel : PaginationEntity
    {
        /// <summary>
        /// Gets or sets the User Details.
        /// </summary>
        /// <value>
        /// The User Details.
        /// </value>
        public IEnumerable<GroupMemberUser> UserList { get; set; }

        /// <summary>
        /// Gets or sets total number of users.
        /// </summary>
        /// <value>
        /// Total User Count.
        /// </value>
        public int TotalUsers { get; set; }
    }
}