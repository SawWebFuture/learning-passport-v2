// ***********************************************************************
// <copyright file="ManagedApplicationSKU.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.ManagedApplication
{
    using Newtonsoft.Json;

    /// <summary>
    /// Class ManagedApplicationSKU
    /// </summary>
    public class ManagedApplicationSKU
    {
        /// <summary>
        /// Gets or sets the capacity
        /// </summary>
        [JsonProperty("capacity")]
        public int Capacity { get; set; }

        /// <summary>
        /// Gets or sets the family
        /// </summary>
        [JsonProperty("family")]
        public string Family { get; set; }

        /// <summary>
        /// Gets or sets the model
        /// </summary>
        [JsonProperty("model")]
        public string Model { get; set; }

        /// <summary>
        /// Gets or sets the name
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the size
        /// </summary>
        [JsonProperty("size")]
        public string Size { get; set; }

        /// <summary>
        /// Gets or sets the tier
        /// </summary>
        [JsonProperty("tier")]
        public string Tier { get; set; }
    }
}
