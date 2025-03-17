// ***********************************************************************
// <copyright file="UserRole.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Implementation of all rest API's related to user.</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    /// <summary>
    /// Class UserRole
    /// </summary>
    public class UserRole
    {
        /// <summary>
        /// Gets or sets a value indicating whether the user role has been processed or can it still change
        /// </summary>
        public string Processed { get; set; }

        /// <summary>
        /// Gets or sets a role type user or administrator
        /// </summary>
        public string Role { get; set; }
    }
}