// ***********************************************************************
// <copyright file="Deployment.cs" company="Microsoft Corporation">
//     (c) © 2012 Microsoft. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace DeploymentHealthCheckJob
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Deployment class
    /// </summary>
    public class Deployment
    {
        /// <summary>
        /// Gets or sets Deployment Name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets Deployment URL
        /// </summary>
        public string URL { get; set; }

        /// <summary>
        /// Gets or sets Deployment Status
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// Gets or sets Deployment State
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// Gets or sets Deployment State
        /// </summary>
        public string PlayStoreUrl { get; set; }
    }
}
