// ***********************************************************************
// <copyright file="Log.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Deployment
{
    using Management.Deployment;

    /// <summary>
    /// Class Logs
    /// </summary>
    public class Log
    {
        /// <summary>
        /// Gets or sets the deployment entity
        /// </summary>
        public LogEntity Entity { get; set; }

        /// <summary>
        /// Gets or sets the deployment entity's status
        /// </summary>
        public DeploymentLogsStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the error
        /// </summary>
        public string Error { get; set; }
    }
}
