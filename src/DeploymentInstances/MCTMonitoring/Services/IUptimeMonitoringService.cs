// <copyright file="IUptimeMonitoringService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using MCTMonitoring.Models.PullAlerts.Tables;
    using MCTMonitoring.Models.UptimeMonitoring;
    using Microsoft.Azure.WebJobs;

    /// <summary>
    /// Interface IUptimeMonitoringService
    /// </summary>
    public interface IUptimeMonitoringService
    {
        /// <summary>
        /// Pings deployment MCT health endpoint for ensuring uptime
        /// </summary>
        /// <param name="deployment">Deployment</param>
        public Task CheckDeploymentUptime(DeploymentTableModel deployment, IAsyncCollector<UptimeResult> outputEventHub);

        /// <summary>
        /// Pings Azure Resoruce Health API for ensuring underlying resources availability
        /// </summary>
        /// <param name="deployment">Deployment</param>
        /// <param name="accessToken">Access Token</param>
        public Task CheckAzureResourcesUptime(DeploymentTableModel deployment, string accessToken, IAsyncCollector<UptimeResult> outputEventHub);
    }
}
