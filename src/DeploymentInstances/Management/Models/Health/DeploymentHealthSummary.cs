//-------------------------------------------------------------------------------------
// <copyright file="DeploymentHealthSummary.cs" company="Microsoft Corporation">           
//     (c) © Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------

namespace Management.Health
{
    using Newtonsoft.Json;

    /// <summary>
    /// Deployment Health Model Wrapper
    /// </summary>
    public class DeploymentHealthSummary
    {
        /// <summary>
        /// Gets or sets the overall deployment health status
        /// </summary>
        public string OverAllStatus { get; set; }

        /// <summary>
        /// Gets or sets the database health status
        /// </summary>
        public string DatabaseStatus { get; set; }

        /// <summary>
        /// Gets or sets the blob health status
        /// </summary>
        public string BlobStatus { get; set; }

        /// <summary>
        /// Gets or sets the cache health status
        /// </summary>
        public string CacheStatus { get; set; }

        /// <summary>
        /// Gets or sets the local storage health status
        /// </summary>
        public string LocalStorageStatus { get; set; }

        /// <summary>
        /// Gets or sets the certificateExpiryDate
        /// </summary>
        public string CertificateExpiryDate { get; set; }

        /// <summary>
        /// Gets or sets the landing page health status
        /// </summary>
        public string LandingPageStatus { get; set; }
    }
}