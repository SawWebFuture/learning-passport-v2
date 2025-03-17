// ***********************************************************************
// <copyright file="UsersModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// Users list model.
    /// </summary>
    public class UsersModel : PaginationEntity
    {
        /// <summary>
        /// Gets or sets the users.
        /// </summary>
        /// <value>
        /// The users.
        /// </value>
        public List<User> Users { get; set; }

        /// <summary>
        /// Gets or sets total number of users.
        /// </summary>
        /// <value>
        /// Total User Count.
        /// </value>
        public int TotalUsers { get; set; }
    }
}