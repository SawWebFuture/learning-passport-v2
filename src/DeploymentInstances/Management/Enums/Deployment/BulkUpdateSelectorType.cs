// ***********************************************************************
// <copyright file="BulkUpdateSelectorType.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Deployment
{
    /// <summary>
    /// Enum BulkUpdateSelectorType
    /// </summary>
    public enum BulkUpdateSelectorType
    {
        /// <summary>
        /// Select based on priority
        /// </summary>
        Priority,

        /// <summary>
        /// Select based on identity
        /// </summary>
        Identity,

        /// <summary>
        /// Select based on resource group region
        /// </summary>
        Region,

        /// <summary>
        /// All deployments
        /// </summary>
        All,

        /// <summary>
        /// No selection criteria
        /// </summary>
        None        
    }
}
