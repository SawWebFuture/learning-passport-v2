// ***********************************************************************
// <copyright file="DeploymentUpdateObject.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Deployment
{
    /// <summary>
    /// Class DeploymentUpdateObject
    /// </summary>
    public class DeploymentUpdateObject
    {
        /// <summary>
        /// Gets or sets the Deployment ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// Gets or sets the Function Package Url
        /// </summary>
        public string PackageUrl { get; set; }
    }
}
