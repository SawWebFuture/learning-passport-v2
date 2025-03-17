//-------------------------------------------------------------------------------------
// <copyright file="GroupMemberUser.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// User associated to Group.
    /// </summary>
    public class GroupMemberUser
    {
        /// <summary>
        /// Gets or sets the User Id.
        /// </summary>
        /// <value>The User Id.</value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the User Name.
        /// </summary>
        /// <value>The User Name.</value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Contact.
        /// </summary>
        /// <value>The Contact.</value>
        public string ContactInfo { get; set; }

        /// <summary>
        /// Gets or sets the Status.
        /// </summary>
        /// <value>The Status.</value>
        public string Status { get; set; }
    }
}