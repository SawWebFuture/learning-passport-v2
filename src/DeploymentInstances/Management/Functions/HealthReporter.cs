// ***********************************************************************
// <copyright file="HealthReporter.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Functions
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Net;
    using System.Threading.Tasks;
    using Management.Health;
    using Management.Logging;
    using Management.MessageProcessing.Contracts;
    using Management.MessageProcessing.Implementations;
    using Management.Models.Deployment;
    using Microsoft.ApplicationInsights;
    using Microsoft.ApplicationInsights.Extensibility;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Extensions.Logging;
    using Microsoft.WindowsAzure.Storage.Table;
    using Newtonsoft.Json;

    /// <summary>
    /// Class HealthReporter
    /// </summary>
    public static class HealthReporter
    {
        /// <summary>
        /// Parallelism factor
        /// </summary>
        public const int ParallelismFactor = 4;

        /// <summary>
        /// Gets or sets the Telemetry Client
        /// </summary>
        private static readonly TelemetryClient TelemetryClient = new TelemetryClient(new TelemetryConfiguration(Environment.GetEnvironmentVariable(Constants.ApplicationInsightsSettingName)));

        /// <summary>
        /// Update deployments
        /// </summary>
        /// <param name="everyFourHour">Function schedule</param>
        /// <param name="deploymentInformationTable">Cloud table containing deployment information table</param>
        /// <param name="healthInformationTable">Cloud table containing Health information table</param>
        /// <param name="logger">Logger instance</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [FunctionName("HealthReporter")]
        public static async Task Run(
            [TimerTrigger("0 0 */4 * * *")] TimerInfo everyFourHour,
            [Table(Constants.DeploymentInformationTableName)] CloudTable deploymentInformationTable,
            [Table(Constants.HealthInformationTableName)] CloudTable healthInformationTable,
            ILogger logger)
        {
            IHealthManager healthManager = new HealthManager(logger, TelemetryClient, healthInformationTable, deploymentInformationTable);
            IDeploymentManager deploymentManager = new DeploymentManager(logger, TelemetryClient, deploymentInformationTable, null);
            IList<BulkUpdateDeploymentResult> deployments = await deploymentManager.GetAllDeploymentsAsync();

            Parallel.ForEach(
                deployments,
                new ParallelOptions { MaxDegreeOfParallelism = ParallelismFactor },
                deploymentEntity =>
                {
                    string websiteName = deploymentEntity.WebsiteName;
                    DeploymentHealth deploymentHealthResponse = healthManager.GetHealthStatus(websiteName);
                    healthManager.InsertHealthRecord(deploymentHealthResponse, websiteName);
                });
        }
    }
}
