// <copyright file="CachedOrganizationConfigNew.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.ProfileFields.Cache
{
    using System.Collections.Generic;

    using Newtonsoft.Json;
    using ProtoBuf;

    /// <summary>
    /// Object representing cached organization config new.
    /// </summary>
    [ProtoContract]
    public class CachedOrganizationConfigNew
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CachedOrganizationConfigNew"/> class.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        public CachedOrganizationConfigNew(int orgId)
        {
            this.OrganizationID = orgId;
        }

        /// <summary>
        /// Organization id.
        /// </summary>
        [ProtoMember(1)]
        [JsonProperty("organizationID")]
        public int OrganizationID { get; set; }

        /// <summary>
        /// List of custom profile fields.
        /// </summary>
        [ProtoMember(2)]
        [JsonProperty("customProfileFields")]
        public List<ProfileField> CustomProfileFields { get; set; }

        /// <summary>
        /// List of custom profile fields migrated to schema that supports connected profile fiels
        /// </summary>
        [ProtoMember(3)]
        [JsonProperty("customProfileFieldsV3")]
        public List<ProfileField> CustomProfileFieldsV3 { get; set; }
    }
}
