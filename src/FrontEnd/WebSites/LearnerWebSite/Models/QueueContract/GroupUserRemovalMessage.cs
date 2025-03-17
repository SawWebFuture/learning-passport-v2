// <copyright file="GroupUserRemovalMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    using System.Collections.Generic;

    /// <summary>
    /// Deassign courses when users removed from group Queue Message model.
    /// </summary>
    public class GroupUserRemovalMessage
    {
        /// <summary>
        /// The list of user identifiers.
        /// </summary>
        public List<int> UserIds { get; set; }

        /// <summary>
        /// The current logged in user's identifier.
        /// </summary>
        public int CurrentUserId { get; set; }

        /// <summary>
        /// The group identifier.
        /// </summary>
        public int GroupId { get; set; }
    }
}
