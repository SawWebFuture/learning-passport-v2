// ***********************************************************************
// <copyright file="ManagedApplication.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.ManagedApplication
{
    using Management.Models.Notifications;
    using Newtonsoft.Json;

    /// <summary>
    /// Class ManagedApplication
    /// </summary>
    public class ManagedApplication
    {
        /// <summary>
        /// Gets or sets the Id
        /// </summary>
        [JsonProperty(PropertyName = "id", Required = Required.Always)]
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the Identity
        /// </summary>
        [JsonProperty(PropertyName = "identity")]
        public object Identity { get; set; }

        /// <summary>
        /// Gets or sets the application type
        /// </summary>
        [JsonProperty(PropertyName = "kind", Required = Required.Always)]
        public string ApplicationType { get; set; }

        /// <summary>
        /// Gets or sets the location
        /// </summary>
        [JsonProperty(PropertyName = "location", Required = Required.Always)]
        public string Location { get; set; }

        /// <summary>
        /// Gets or sets the managed by property
        /// </summary>
        [JsonProperty(PropertyName = "managedBy")]
        public string ManagedBy { get; set; }

        /// <summary>
        /// Gets or sets the name
        /// </summary>
        [JsonProperty(PropertyName = "name", Required = Required.Always)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the application plan
        /// </summary>
        [JsonProperty(PropertyName = "plan", Required = Required.Always)]
        public ApplicationPlan ApplicationPlan { get; set; }

        /// <summary>
        /// Gets or sets the application properties
        /// </summary>
        [JsonProperty(PropertyName = "properties", Required = Required.Always)]
        public ManagedApplicationProperties Properties { get; set; }

        /// <summary>
        /// Gets or sets the SKU
        /// </summary>
        [JsonProperty(PropertyName = "sku")]
        public ManagedApplicationSKU SKU { get; set; }

        /// <summary>
        /// Gets or sets the tags
        /// </summary>
        [JsonProperty(PropertyName = "tags")]
        public object Tags { get; set; }

        /// <summary>
        /// Gets or sets the application type
        /// </summary>
        [JsonProperty(PropertyName = "type")]
        public string Type { get; set; }
    }
}
