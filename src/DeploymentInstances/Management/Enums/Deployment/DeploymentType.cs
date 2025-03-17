// ***********************************************************************
// <copyright file="DeploymentType.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Deployment
{
    /// <summary>
    /// Enum DeploymentType
    /// </summary>
    public enum DeploymentType
    {
        /// <summary>
        /// Standard deployment
        /// </summary>
        Standard,

        /// <summary>
        /// Custom deployment: could either be migrated or other custom changes
        /// </summary>
        Custom
    }
}
