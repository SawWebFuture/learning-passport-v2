// <copyright file="DataMigrationJob.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace TaskAutomationFunction.Functions
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;

    using Microsoft.Azure.WebJobs;

    using Microsoft.Extensions.Logging;
    
    using Microsoft.Learning.Mlx.SAL.MigrationOperations;

    /// <summary>
    /// Function to run all data migration related operations
    /// Any operations defined within this function has to be idempotent.
    /// </summary>
    public class DataMigrationJob
    {
        /// <summary>
        /// Maximum time in minutes that the migration process can run
        /// in a single trigger
        /// </summary>
        public const int MaxTimePeriodForSingleExecution = 25;

        /// <summary>
        /// DI object for migration orchestrator
        /// </summary>
        private readonly MigrationOperationsOrchestrator migrationOperationsOrchestrator;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataMigrationJob"/> class
        /// </summary>
        public DataMigrationJob(
            MigrationOperationsOrchestrator migrationOperationsOrchestrator)
        {
            this.migrationOperationsOrchestrator = migrationOperationsOrchestrator;
        }

        /// <summary>
        /// Method to invoke data migration related operations
        /// This the trigger is for every 30 minutes
        /// </summary>
        [FunctionName("DataMigrationJob")]
        public async Task RunAsync(
            [TimerTrigger("0 */30 * * * *")]
            TimerInfo timerInfo,
            ILogger logger)
        {
            logger.LogInformation($"DataMigrationJob triggered");

            try
            {
                // if schedule missed due to restart/any other reasons
                // immediately triggered. In such cases, IsPastDue is true
                // do not run in such situations. This prevents cases when
                // function is immediately triggered after update
                if (!timerInfo.IsPastDue)
                {
                    var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromMinutes(MaxTimePeriodForSingleExecution));
                    await migrationOperationsOrchestrator.RunAsync(cancellationTokenSource.Token);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error was encountered while executing the data migrations");
            }
        }
    }
}
