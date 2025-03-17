//-----------------------------------------------------------------------
// <copyright file="OrganizationDTO.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    using System.ComponentModel;
    using Newtonsoft.Json;
    using ProtoBuf;

    /// <summary>
    /// The Organization Data Transfer class
    /// </summary>
    [ProtoContract]
    public class OrganizationDTO
    {
        /// <summary>
        /// Gets or sets the Organization Id
        /// </summary>
        [ProtoMember(1)]
        [JsonProperty(PropertyName = "id")]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Organization Name
        /// </summary>       
        [ProtoMember(2)]
        [JsonProperty(PropertyName = "name", Required = Required.Always)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Organization Description
        /// </summary>
        [DefaultValue("")]
        [ProtoMember(3)]
        [JsonProperty(PropertyName = "description", DefaultValueHandling = DefaultValueHandling.Populate)]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the tenant identifier.
        /// </summary>
        [ProtoMember(4)]
        [JsonProperty(PropertyName = "tenantId", DefaultValueHandling = DefaultValueHandling.Populate)]
        public string TenantId { get; set; }
    }
}
