// ***********************************************************************
// <copyright file="Admin.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;

    /// <summary>
    /// Administrator class
    /// </summary>
    public class Admin
    {
        /// <summary>
        /// Gets or sets the admin user Id.
        /// </summary>
        /// <value>
        /// The admin user Id.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the admin email identifier.
        /// </summary>
        /// <value>
        /// The admin email identifier.
        /// </value>
        public string AdminEmailId { get; set; }

        /// <summary>
        /// Gets or sets the added date.
        /// </summary>
        /// <value>
        /// The added date.
        /// </value>
        public DateTime AddedDate { get; set; }

        /// <summary>
        /// Gets or sets the added by.
        /// </summary>
        /// <value>
        /// The added by.
        /// </value>
        public string AddedBy { get; set; }

        /// <summary>
        /// Gets or sets the Role Type.
        /// </summary>
        /// <value>
        /// The Role Type.
        /// </value>
        public string RoleType { get; set; }

        /// <summary>
        /// Gets or sets the Role Name.
        /// </summary>
        /// <value>
        /// The Role Name.
        /// </value>
        public string RoleName { get; set; }
    }
}