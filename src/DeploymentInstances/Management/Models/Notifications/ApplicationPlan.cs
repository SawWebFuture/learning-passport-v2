// ***********************************************************************
// <copyright file="ApplicationPlan.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Notifications
{
    using Newtonsoft.Json;

    /// <summary>
    /// Class ApplicationPlan
    /// </summary>
    public class ApplicationPlan
    {
        /// <summary>
        /// Gets or sets the Publisher
        /// </summary>
        [JsonProperty("publisher")]
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the Product
        /// </summary>
        [JsonProperty("product")]
        public string Product { get; set; }

        /// <summary>
        /// Gets or sets the SKU name
        /// </summary>
        [JsonProperty("name")]
        public string SKUName { get; set; }

        /// <summary>
        /// Gets or sets the version
        /// </summary>
        [JsonProperty("version")]
        public string Version { get; set; }
    }
}
