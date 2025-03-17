//-------------------------------------------------------------------------------------
// <copyright file="UserDeletionMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    using System.Collections.Generic;

    /// <summary>
    /// User deletion Queue Message model
    /// </summary>
    public class UserDeletionMessage
    {
        /// <summary>
        /// Gets or sets the AdminUserIdentifier.
        /// </summary>
        public int AdminUserId { get; set; }

        /// <summary>
        /// Gets or sets the user identifiers.
        /// </summary>
        public List<int> UserIds { get; set; }
    }
}
