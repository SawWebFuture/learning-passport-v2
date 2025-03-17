//-------------------------------------------------------------------------------------
// <copyright file="DeploymentHealth.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Deployment Health Model Wrapper
    /// </summary>
    public class DeploymentHealth
    {
        /// <summary>
        /// Gets or sets the overall deployment health status
        /// </summary>
        public HealthStatus OverAllStatus { get; set; }

        /// <summary>
        /// Gets or sets the break up of deployment health status
        /// </summary>
        public DeploymentHealthDetails Details { get; set; }
    }
}