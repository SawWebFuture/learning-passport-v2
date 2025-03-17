// **********************************************************************
// <copyright file="OrganizationAdminDTO.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Organization Administrator Data Transfer Class.
    /// </summary>
    public class OrganizationAdminDTO
    {
        /// <summary>
        /// Gets or sets the list of organization Ids for organization administrator.
        /// </summary>
        /// <value>
        /// The list of organization Ids for the organization administrator.
        /// </value>
        [JsonProperty(PropertyName = "organizationIds", Required = Required.Always, DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public List<int> OrganizationIds { get; set; }

        /// <summary>
        /// Gets or sets the organization administrator contact.
        /// </summary>
        /// <value>
        /// The organization administrator contact.
        /// </value>
        [JsonProperty(PropertyName = "contact", Required = Required.Always)]
        public string Contact { get; set; }

        /// <summary>
        /// Gets or sets the organization administrator name.
        /// </summary>
        /// <value>
        /// The organization administrator name.
        /// </value>
        [JsonProperty(PropertyName = "name", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the list of organizations managed by the organization administrator.
        /// </summary>
        /// <value>
        /// The list of organizations managed by the organization administrator.
        /// </value>
        [JsonProperty(PropertyName = "organizations", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public List<OrganizationDTO> Organizations { get; set; }
    }
}
