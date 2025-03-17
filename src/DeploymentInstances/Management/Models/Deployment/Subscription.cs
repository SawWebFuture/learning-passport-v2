// ***********************************************************************
// <copyright file="Subscription.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Deployment
{
    using Newtonsoft.Json;

    /// <summary>
    /// Class Subscription
    /// </summary>
    public class Subscription
    {
        /// <summary>
        /// Gets or sets the Id
        /// </summary>
        [JsonProperty(PropertyName = "subscriptionId", Required = Required.Always)]
        public string Id { get; set; }
    }
}
