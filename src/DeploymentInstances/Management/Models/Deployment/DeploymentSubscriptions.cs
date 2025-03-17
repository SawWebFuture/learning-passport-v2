// ***********************************************************************
// <copyright file="DeploymentSubscriptions.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Deployment
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Class DeploymentSubscriptions
    /// </summary>
    public class DeploymentSubscriptions
    {
        /// <summary>
        /// Gets or sets the subscriptions
        /// </summary>
        [JsonProperty(PropertyName = "value", Required = Required.Always)]
        public List<Subscription> Subscriptions { get; set; }
    }
}
