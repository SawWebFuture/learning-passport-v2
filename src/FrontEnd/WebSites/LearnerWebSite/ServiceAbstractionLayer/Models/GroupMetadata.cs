//-------------------------------------------------------------------------------------
// <copyright file="GroupMetadata.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// Class GroupMetadata
    /// </summary>
    public class GroupMetadata
    {
        /// <summary>
        /// Gets or sets the name of the group.
        /// </summary>
        /// <value>The name of the group.</value>
        [JsonProperty(Required = Required.Always)]
        public string GroupName { get; set; }

        /// <summary>
        /// Gets or sets the group description.
        /// </summary>
        /// <value>The group description.</value>
        public string GroupDescription { get; set; }

        /// <summary>
        /// Gets or sets the admin contact.
        /// </summary>
        /// <value>The admin contact.</value>
        public string AdminContact { get; set; }

        /// <summary>
        /// Gets or sets the organization id.
        /// </summary>
        /// <value>
        /// The organization identifier.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public int OrganizationId { get; set; }
    }
}