// ***********************************************************************
// <copyright file="CourseUsersModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Course user model
    /// </summary>
    public class CourseUsersModel : PaginationEntity
    {
        /// <summary>
        /// Gets or sets the users.
        /// </summary>
        /// <value>
        /// The users.
        /// </value>
        public IEnumerable<User> Users { get; set; }

        /// <summary>
        /// Gets or sets the admins.
        /// </summary>
        /// <value>
        /// The admins.
        /// </value>
        public IEnumerable<Admin> Admins { get; set; }

        /// <summary>
        /// Gets or sets total number of users.
        /// </summary>
        /// <value>
        /// Total User Count.
        /// </value>
        public int TotalUsers { get; set; }

        /// <summary>
        /// Gets or sets total number of admins.
        /// </summary>
        /// <value>
        /// Total admin count.
        /// </value>
        public int TotalAdmins { get; set; }
    }
}