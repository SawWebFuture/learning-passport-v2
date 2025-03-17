// ***********************************************************************
// <copyright file="UserInfoModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// User Info Model.
    /// </summary>
    public class UserInfoModel : PaginationEntity
    {
        /// <summary>
        /// Gets or sets the User Details.
        /// </summary>
        /// <value>
        /// The User Details.
        /// </value>
        public IEnumerable<UserInfo> UserList { get; set; }

        /// <summary>
        /// Gets or sets total number of users.
        /// </summary>
        /// <value>
        /// Total User Count.
        /// </value>
        public int TotalUsers { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Super admin is logged in.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this is super admin login; otherwise, <c>false</c>.
        /// </value>
        public bool IsSuperAdminLogin { get; set; }

        /// <summary>
        /// Gets or sets a value of Average Group Completion Percentage.        
        /// </summary>
        /// <value>
        ///   <c>true</c> if this is super admin login; otherwise, <c>false</c>.
        /// </value>
        public double AverageGroupCompletionPercentage { get; set; }
    }
}