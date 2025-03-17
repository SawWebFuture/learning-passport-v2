// ***********************************************************************
// <copyright file="IDeploymentServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface for deployment related service APIs
    /// </summary>
    public interface IDeploymentServiceInternal
    {
        /// <summary>
        /// Get deployment information
        /// </summary>
        Task<DeploymentInfo> GetDeploymentInfoAsync();

        /// <summary>
        /// Get deployment information with Sperate App and DB versions
        /// </summary>
        Task<DeploymentInfo> GetDeploymentInfoV2Async();

        /// <summary>
        /// Get information on various related entities, where there's a mismatch in organization IDs.
        /// </summary>
        Task<OrganizationMismatchInfo> GetOrganizationMismatchInfoAsync();

        /// <summary>
        /// Remove relationship between course, learning path, group and users, 
        /// where there's a mismatch in organization ID.
        /// </summary>
        Task SanitizeOrganizationRelationshipAsync();
    }
}

