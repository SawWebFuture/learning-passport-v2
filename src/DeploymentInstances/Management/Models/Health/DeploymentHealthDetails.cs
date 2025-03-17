//-------------------------------------------------------------------------------------
// <copyright file="DeploymentHealthDetails.cs" company="Microsoft Corporation">           
//     (c) © Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------

namespace Management.Health
{
    using Newtonsoft.Json;

    /// <summary>
    /// Deployment Health Model
    /// </summary>
    public class DeploymentHealthDetails
    {
        /// <summary>
        /// Gets or sets the database health check parameter
        /// </summary>
        public AttributeHealthStatus Database { get; set; }

        /// <summary>
        /// Gets or sets the Azure Storage health check parameter
        /// </summary>
        public AttributeHealthStatus Blob { get; set; }

        /// <summary>
        /// Gets or sets the cache health
        /// </summary>
        public AttributeHealthStatus Cache { get; set; }

        /// <summary>
        /// Gets or sets the local storage health
        /// </summary>
        public AttributeHealthStatus LocalStorage { get; set; }

        /// <summary>
        /// Gets or sets the certificate expiry status
        /// </summary>
        public CertificateHealth Certificate { get; set; }

        /// <summary>
        /// Gets or sets the landing page load  status
        /// </summary>
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public AttributeHealthStatus LandingPage { get; set; }
    }
}