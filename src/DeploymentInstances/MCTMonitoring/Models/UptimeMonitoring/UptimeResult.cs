// <copyright file="UptimeResult.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Models.UptimeMonitoring
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Model class representing Uptime Monitoring Result
    /// </summary>
    public class UptimeResult
    {
        /// <summary>
        /// Deployement Name
        /// </summary>
        public string DeploymentName;

        /// <summary>
        /// Monitoring Target
        /// </summary>
        public string Target;

        /// <summary>
        /// flag representing uptime if true and downtime if false
        /// </summary>
        public bool IsUp;

        /// <summary>
        /// Monitoring timestamp
        /// </summary>
        public DateTime Timestamp;

        /// <summary>
        /// Details of failure if any.
        /// </summary>
        public string FailureDetails;
    }
}
