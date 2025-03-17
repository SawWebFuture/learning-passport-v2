// ***********************************************************************
// <copyright file="TemplateProvisioningState.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Notifications
{
    /// <summary>
    /// Enum Provisioning State to define the status of the ARM template
    /// </summary>
    public enum TemplateProvisioningState
    {
        /// <summary>
        /// Accepted Provisioning State
        /// </summary>
        Accepted,

        /// <summary>
        /// Canceled Provisioning state
        /// </summary>
        Canceled, 

        /// <summary>
        /// Create provisioning state
        /// </summary>
        Created,

        /// <summary>
        /// Creating provisioning state
        /// </summary>
        Creating,

        /// <summary>
        /// Deleted Provisioning State
        /// </summary>
        Deleted,

        /// <summary>
        /// Deleting Provisioning State
        /// </summary>
        Deleting,

        /// <summary>
        /// Failed Provisioning State
        /// </summary>
        Failed,

        /// <summary>
        /// Ready provisioning state
        /// </summary>
        Ready,

        /// <summary>
        /// Running Provisioning state
        /// </summary>
        Running,

        /// <summary>
        /// Succeeded Provisioning State
        /// </summary>
        Succeeded,

        /// <summary>
        /// Updating provisioning state
        /// </summary>
        Updating
    }
}
