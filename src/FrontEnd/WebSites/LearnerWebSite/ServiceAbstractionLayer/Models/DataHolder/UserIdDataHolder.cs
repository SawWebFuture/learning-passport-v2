// ***********************************************************************
// <copyright file="UserIdDataHolder.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Implementation of all rest API's related to user.</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models.DataHolder
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Data holder class for user ids.
    /// </summary>
    public class UserIdDataHolder
    {
        /// <summary>
        /// Gets or sets ids of the users
        /// </summary>
        [Required]
        public List<int> Ids { get; set; }
    }
}