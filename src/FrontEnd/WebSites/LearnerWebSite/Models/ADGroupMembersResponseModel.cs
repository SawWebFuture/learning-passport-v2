// ***********************************************************************
// <copyright file="ADGroupMembersResponseModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// AD Group Members Response Model
    /// </summary>
    public class ADGroupMembersResponseModel
    {
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public Status Status { get; set; }

        /// <summary>
        /// Gets or sets the users.
        /// </summary>
        /// <value>
        /// The users.
        /// </value>
        public List<CsvUserData> Users { get; set; }
    }
}