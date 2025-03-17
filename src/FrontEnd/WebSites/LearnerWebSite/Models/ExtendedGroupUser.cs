//-------------------------------------------------------------------------------------
// <copyright file="ExtendedGroupUser.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Extended User Group.
    /// </summary>
    public class ExtendedGroupUser : GroupMemberUser
    {
        /// <summary>
        /// Gets or sets the custom profile fields.
        /// </summary>
        /// <value>The custom profile fields.</value>
        public string CustomProfileFields { get; set; }

        /// <summary>
        /// Gets or sets the custom profile fields deserialized object.
        /// </summary>
        public JObject CustomProfile { get; set; }

        /// <summary>
        /// Gets or sets the list of custom profile keys.
        /// </summary>
        public List<string> CustomProfileKeys { get; set; }
    }
}