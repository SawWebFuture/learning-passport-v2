// ***********************************************************************
// <copyright file="ResourceGroup.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Deployment
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Class ResourceGroup
    /// </summary>
    public class ResourceGroup
    {
        /// <summary>
        /// Gets or sets the resources in a resource group
        /// </summary>
        [JsonProperty(PropertyName = "value", Required = Required.Always)]
        public List<ResourceGroupResource> Resources { get; set; }
    }
}
