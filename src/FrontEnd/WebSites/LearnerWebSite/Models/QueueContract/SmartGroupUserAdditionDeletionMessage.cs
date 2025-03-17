// <copyright file="SmartGroupUserAdditionDeletionMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    using System.Collections.Generic;

    /// <summary>
    ///  Smart Group User Addition Queue Message model
    /// </summary>
    public class SmartGroupUserAdditionDeletionMessage
    {
        /// <summary>
        /// The id of group creator.
        /// </summary>
        public int CreatorId { get; set; }

        /// <summary>
        /// Gets or sets the rules json string.
        /// </summary>
        public string RulesJsonString { get; set; }

        /// <summary>
        /// Gets or sets the group identifier.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the org identifier.
        /// </summary>
        public int OrgId { get; set; }

        /// <summary>
        /// Gets or sets the first index of the row.
        /// </summary>
        public int FirstRowIndex { get; set; }

        /// <summary>
        /// Gets or sets the size of the page.
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// Gets or sets the list of user contacts.
        /// </summary>
        public List<string> UserContacts { get; set; }

        /// <summary>
        /// Gets or sets the user addition scenario to smart group.
        /// </summary>
        public string UserAdditionScenario { get; set; }

        /// <summary>
        /// Gets or sets the IsNewAddition flag.
        /// True when the user added is a new user else null.
        /// </summary>
        public bool IsNewAddition { get; set; } = false;
    }
}