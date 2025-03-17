// <copyright file="EdgeDeviceDataMigrationJob.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.BackgroundJobs
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;
    
    using Microsoft.Extensions.Logging;
    
    using Microsoft.Learning.Mlx.SAL.MigrationOperations;
    
    using Quartz;

    /// <summary>
    /// Background job for running data migration tasks
    /// in edge devices. The job will run at every 30 minute intervals
    /// and terminate within 25 minutes of execution or job completion,
    /// whichever is earliest. This is the quartz job equivalent of the
    /// DataMigrationJob timer triggered function in the TFA for cloud instances
    /// </summary>
    [DisallowConcurrentExecution]
    public class EdgeDeviceDataMigrationJob : IJob
    {
        /// <summary>
        /// Maximum time in minutes that the migration process can run
        /// in a single trigger
        /// </summary>
        public const int MaxTimePeriodForSingleExecution = 25;

        /// <summary>
        /// Logger instance from the services container
        /// </summary>
        private readonly ILogger<EdgeDeviceDataMigrationJob> logger;

        /// <summary>
        /// DI object for migration orchestrator
        /// </summary>
        private readonly MigrationOperationsOrchestrator migrationOperationsOrchestrator;

        /// <summary>
        /// Initializes a new instance of the <see cref="EdgeDeviceDataMigrationJob"/> class.
        /// </summary>
        public EdgeDeviceDataMigrationJob(
            ILogger<EdgeDeviceDataMigrationJob> logger,
            MigrationOperationsOrchestrator migrationOperationsOrchestrator)
        {
            this.logger = logger;
            this.migrationOperationsOrchestrator = migrationOperationsOrchestrator;
        }

        /// <summary>
        /// Entry point for the job
        /// </summary>
        public async Task Execute(IJobExecutionContext context)
        {
            logger.LogInformation($"{nameof(EdgeDeviceDataMigrationJob)} triggered");

            try
            {
                var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromMinutes(MaxTimePeriodForSingleExecution));
                await migrationOperationsOrchestrator.RunAsync(cancellationTokenSource.Token);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error was encountered while executing the data migrations");
            }
        }
    }
}
