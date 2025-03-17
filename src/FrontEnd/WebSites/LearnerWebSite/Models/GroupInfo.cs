//-------------------------------------------------------------------------------------
// <copyright file="GroupInfo.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Information associated to Group.
    /// </summary>
    public class GroupInfo
    {
        /// <summary>
        /// Gets or sets the Group Id.
        /// </summary>
        /// <value>The Group Id.</value>
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the Group Name.
        /// </summary>
        /// <value>The Group Name.</value>
        public string GroupName { get; set; }

        /// <summary>
        /// Gets or sets the Group Description.
        /// </summary>
        /// <value>The Group Description.</value>
        public string GroupDescription { get; set; }

        /// <summary>
        /// Gets or sets the Number Of Users.
        /// </summary>
        /// <value>The Number Of Users.</value>
        public int NumberOfUsers { get; set; }

        /// <summary>
        /// Gets or sets the group type.
        /// </summary>
        /// <value>The group type.</value>
        public string GroupType { get; set; }

        /// <summary>
        /// Gets or sets the group rules.
        /// </summary>
        /// <value>The group rules.</value>
        public string Rules { get; set; }

        /// <summary>
        /// Gets or sets the group rules object.
        /// </summary>
        /// <value>The group rules object.</value>
        public RulesObject RulesObj { get; set; }

        /// <summary>
        /// Gets or sets the group organization identifier.
        /// </summary>
        /// <value>The group organization identifier.</value>
        public int OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the group organization name.
        /// </summary>
        /// <value>
        /// The group organization name.
        /// </value>
        public string OrganizationName { get; set; }
    }
}