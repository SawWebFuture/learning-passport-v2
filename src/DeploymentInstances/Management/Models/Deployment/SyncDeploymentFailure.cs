// ***********************************************************************
// <copyright file="SyncDeploymentFailure.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Deployment
{
    using Management.Deployment;

    /// <summary>
    /// Class SyncDeploymentFailure
    /// </summary>
    public class SyncDeploymentFailure
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SyncDeploymentFailure" /> class
        /// </summary>
        /// <param name="entityType">Entity type</param>
        /// <param name="entityId">Entity Id</param>
        public SyncDeploymentFailure(SyncDeploymentFailureEntityType entityType, string entityId)
        {
            this.EntityType = entityType;
            this.Id = entityId;
        }

        /// <summary>
        /// Gets or sets the sync failure entity
        /// </summary>
        public SyncDeploymentFailureEntityType EntityType { get; set; }

        /// <summary>
        /// Gets or sets the entity Id
        /// </summary>
        public string Id { get; set; }
    }
}
