// <copyright file="DataMigrationJob.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace CommunityTraining.TaskFunctionApp.Functions;

using System;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Azure.Functions.Worker;

using Microsoft.Extensions.Logging;

using Microsoft.Learning.Mlx.SAL.MigrationOperations;

/// <summary>
/// Function to run all data migration related operations
/// Any operations defined within this function has to be idempotent.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="DataMigrationJob"/> class.
/// </remarks>
public class DataMigrationJob(
    ILogger<DataMigrationJob> logger,
    MigrationOperationsOrchestrator migrationOperationsOrchestrator)
{
    /// <summary>
    /// Maximum time in minutes that the migration process can run
    /// in a single trigger.
    /// </summary>
    public const int MaxTimePeriodForSingleExecution = 25;

    private readonly ILogger<DataMigrationJob> logger = logger;
    private readonly MigrationOperationsOrchestrator migrationOperationsOrchestrator = migrationOperationsOrchestrator;

    /// <summary>
    /// Method to invoke data migration related operations
    /// This the trigger is for every 30 minutes.
    /// </summary>
    /// <param name="timerInfo">TimerInfo object.</param>
    /// <returns>Task.</returns>
    [Function(nameof(DataMigrationJob))]
    public async Task RunAsync(
        [TimerTrigger("0 */30 * * * *")]
        TimerInfo timerInfo)
    {
        this.logger.LogInformation($"DataMigrationJob triggered");

        try
        {
            // if schedule missed due to restart/any other reasons
            // immediately triggered. In such cases, IsPastDue is true
            // do not run in such situations. This prevents cases when
            // function is immediately triggered after update
            if (!timerInfo.IsPastDue)
            {
                var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromMinutes(MaxTimePeriodForSingleExecution));
                await this.migrationOperationsOrchestrator.RunAsync(cancellationTokenSource.Token);
            }
        }
        catch (Exception ex)
        {
            this.logger.LogError(ex, "An error was encountered while executing the data migrations");
        }
    }
}
