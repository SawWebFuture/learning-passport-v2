// ***********************************************************************
// <copyright file="DeploymentState.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Deployment
{
    /// <summary>
    /// Enum DeploymentState
    /// </summary>
    public enum DeploymentState
    {
        /// <summary>
        /// Deleted deployment
        /// </summary>
        Deleted,

        /// <summary>
        /// Successful deployment
        /// </summary>
        Success,

        /// <summary>
        /// Failed Deployment
        /// </summary>
        Failed,

        /// <summary>
        /// Active deployment
        /// </summary>
        Active,
    }
}
