// ***********************************************************************
// <copyright file="ManagedApplicationProperties.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.ManagedApplication
{
    using Management.Notifications;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Class ManagedApplicationProperties
    /// </summary>
    public class ManagedApplicationProperties
    {
        /// <summary>
        /// Gets or sets the Application Definition Id
        /// </summary>
        [JsonProperty(PropertyName = "applicationDefinitionId")]
        public string ApplicationDefinitionId { get; set; }

        /// <summary>
        /// Gets or sets the Managed resource group Id
        /// </summary>
        [JsonProperty(PropertyName = "managedResourceGroupId")]
        public string ManagedResourceGroupId { get; set; }

        /// <summary>
        /// Gets or sets the Template outputs
        /// </summary>
        [JsonProperty(PropertyName = "outputs")]
        public object Outputs { get; set; }

        /// <summary>
        /// Gets or sets the Template parameters
        /// </summary>
        [JsonProperty(PropertyName = "parameters")]
        public JObject Parameters { get; set; }

        /// <summary>
        /// Gets or sets the Template provisioning state
        /// </summary>
        [JsonProperty(PropertyName = "provisioningState")]
        public TemplateProvisioningState ProvisioningState { get; set; }
    }
}
