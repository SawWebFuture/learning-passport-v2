// ***********************************************************************
// <copyright file="UserOrganizationDataHolder.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models.DataHolder
{
    using Newtonsoft.Json;

    /// <summary>
    /// Data holder class for user's  organization name.
    /// </summary>
    public class UserOrganizationDataHolder
    {
        /// <summary>
        /// Gets or sets user's contact
        /// </summary>
        [JsonProperty(PropertyName = "userContact", Required = Required.Always)]
        public string UserContact { get; set; }

        /// <summary>
        /// Gets or sets organization name
        /// </summary>
        [JsonProperty(PropertyName = "organizationName", Required = Required.Always)]
        public string OrganizationName { get; set; }
    }
}