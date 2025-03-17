// ***********************************************************************
// <copyright file="ResourceGroupResource.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Deployment
{
    using Newtonsoft.Json;

    /// <summary>
    /// Class ResourceGroupResource
    /// </summary>
    public class ResourceGroupResource
    {
        /// <summary>
        /// Gets or sets the resource Id
        /// </summary>
        [JsonProperty(PropertyName = "id", Required = Required.Always)]
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the resource name
        /// </summary>
        [JsonProperty(PropertyName = "name", Required = Required.Always)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the resource type
        /// </summary>
        [JsonProperty(PropertyName = "type", Required = Required.Always)]
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets the resource kind
        /// </summary>
        [JsonProperty(PropertyName = "kind", Required = Required.Default)]
        public string Kind { get; set; }
    }
}
