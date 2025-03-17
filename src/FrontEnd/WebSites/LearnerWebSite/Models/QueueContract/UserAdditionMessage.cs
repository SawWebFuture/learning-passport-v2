// <copyright file="UserAdditionMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using System.Collections.Generic;

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    /// <summary>
    ///  User Addition Queue Message model
    /// </summary>
    public class UserAdditionMessage
    {
        /// <summary>
        /// Gets or sets the organization identifier.
        /// </summary>
        public int? OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the group identifier.
        /// </summary>
        public int? GroupId { get; set; }

        /// <summary>
        /// Gets or sets the AdminUserIdentifier.
        /// </summary>
        public int AdminUserId { get; set; }

        /// <summary>
        /// Gets or sets the user list.
        /// </summary>
        public List<CsvUserData> UserList { get; set; }
    }
}
