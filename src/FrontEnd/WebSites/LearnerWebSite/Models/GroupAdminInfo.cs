//-------------------------------------------------------------------------------------
// <copyright file="GroupAdminInfo.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// User associated to Group.
    /// </summary>
    public class GroupAdminInfo
    {
        /// <summary>
        /// Gets or sets the Admin's User Id.
        /// </summary>
        /// <value>The Admin's User Id.</value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Admin's Name.
        /// </summary>
        /// <value>The Admin's Name.</value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Contact.
        /// </summary>
        /// <value>The Contact.</value>
        public string ContactInfo { get; set; }
    }
}