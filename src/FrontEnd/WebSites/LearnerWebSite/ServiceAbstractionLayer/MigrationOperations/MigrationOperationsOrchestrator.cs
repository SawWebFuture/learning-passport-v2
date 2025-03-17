// <copyright file="MigrationOperationsOrchestrator.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.MigrationOperations
{
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;

    using Microsoft.ApplicationInsights;

    using Microsoft.Extensions.Logging;

    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.SAL.Models.Enums;

    /// <summary>
    /// Migration orchestrator to control
    /// what data migration operations need to be executed.
    /// </summary>
    public class MigrationOperationsOrchestrator
    {
        /// <summary>
        /// Batch size lookup for each data migration task
        /// </summary>
        private readonly Dictionary<DataMigrationTaskType, int> MigrationTaskBatchSize = new Dictionary<DataMigrationTaskType, int>()
        {
            { DataMigrationTaskType.UserCourseEnrollmentMigration, 100 },
            { DataMigrationTaskType.UserCourseCompletionDateMigration, 2500 },
            { DataMigrationTaskType.OfflineContentUuidDataMigration, -1 },
            { DataMigrationTaskType.UserContactCaseMigration, 10000 }
        };

        /// <summary>
        /// DI injected logger instance
        /// </summary>
        private readonly ILogger<MigrationOperationsOrchestrator> logger;

        /// <summary>
        /// DI data access factory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Injected telemetry client. For function apps, TelemetryClient is auto
        /// registered in the DI container
        /// </summary>
        private readonly TelemetryClient telemetryClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="MigrationOperationsOrchestrator"/>
        /// </summary>
        public MigrationOperationsOrchestrator(
            IDataAccessFactory dataAccessFactory,
            ILogger<MigrationOperationsOrchestrator> logger,
            TelemetryClient telemetryClient)
        {
            this.dataAccessFactory = dataAccessFactory;            
            this.telemetryClient = telemetryClient;
            this.logger = logger;
        }

        /// <summary>
        /// Start processing data migrations tasks
        /// </summary>
        public async Task RunAsync(CancellationToken cancellationToken = default)
        {
            var pendingMigrationsDataObj = dataAccessFactory.GetPendingMigrationsInstance();
            var pendingMigrations = await pendingMigrationsDataObj.ListAsync(t => t.JobStatus == 0);

            foreach (var pendingMigration in pendingMigrations)
            {
                await RunMigrationJobAsync(pendingMigration, cancellationToken);
            }
        }

        /// <summary>
        /// Method for migrating admin and self
        /// course enrollments from CourseUsers table to UserCourseEnrollments table        
        /// </summary>
        /// <param name="migrationOperation">Migration operation Yable entity.</param>
        /// <param name="cancellationToken">Cancellation Token.</param>
        internal async Task RunMigrationJobAsync(
            PendingMigrations migrationOperation,
            CancellationToken cancellationToken)
        {
            var jobCompleted = false;
            var dataMigrationTaskType = (DataMigrationTaskType)migrationOperation.TaskType;
            var batchSize = MigrationTaskBatchSize[dataMigrationTaskType];

            var pendingMigrationsDataObj = dataAccessFactory.GetPendingMigrationsInstance();

            logger.LogInformation($"{dataMigrationTaskType} data migration triggered at: {DateTime.UtcNow}");

            var lastProcessedBatch = migrationOperation.LastProcessedBatch;
            var batchOffset = migrationOperation.Offset;

            // when running in offline devices, we pass default DateTime
            // hence first condition always evaluates to true and it runs continuously
            // if current time is 5 minutes to the next execution time, stop execution
            while (!jobCompleted)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    logger.LogInformation("Execution time exceeded maximum time for single execution. Terminating job.");
                    return;
                }

                var resultStatus = await ProcessBatchAsync(dataMigrationTaskType, batchOffset, batchSize);

                // log error that the underlying data operations failed            
                if (resultStatus == -1)
                {
                    logger.LogError($"{dataMigrationTaskType}: migration encountered an error. Last processed batch: {lastProcessedBatch}");
                    return;
                }

                lastProcessedBatch += 1;
                batchOffset += batchSize;

                logger.LogInformation($"{dataMigrationTaskType}: batch processing completed. Total batches completed: {lastProcessedBatch}");

                migrationOperation.LastProcessedBatch = lastProcessedBatch;
                migrationOperation.Offset = batchOffset;

                // if the data operations return 0,
                // it means that all CourseUsers entries are processed
                if (resultStatus == 0)
                {
                    jobCompleted = true;
                    migrationOperation.JobStatus = 1;

                    logger.LogInformation($"{dataMigrationTaskType}: all entries have been processed. Migration job complete");

                    var eventProperties = new Dictionary<string, string>
                    {
                        { "totalBatches", $"{lastProcessedBatch}" },
                        { "publishedTelemetry", bool.TrueString }
                    };

                    telemetryClient.TrackEvent(
                        eventName: $"{dataMigrationTaskType}",
                        properties: eventProperties);
                }

                await pendingMigrationsDataObj.UpdateAsync(migrationOperation);
            }

            logger.LogInformation($"{dataMigrationTaskType} data migration ended at: {DateTime.UtcNow}");
        }

        /// <summary>
        /// Method for processing single batch for the migration job
        /// </summary>
        /// <param name="dataMigrationTaskType">Type of Data migration task.</param>
        /// <param name="offset">The offset for the next batch</param>
        /// <param name="batchSize">The size of the batch</param>
        internal async Task<int> ProcessBatchAsync(DataMigrationTaskType dataMigrationTaskType, int offset, int batchSize)
        {
            var resultStatus = dataMigrationTaskType switch
            {
                DataMigrationTaskType.UserCourseEnrollmentMigration => await dataAccessFactory.GetMigrationsInstance().MigrateCourseUserEntriesAsync(offset, batchSize),
                DataMigrationTaskType.UserCourseCompletionDateMigration => await dataAccessFactory.GetMigrationsInstance().MigrateCourseCompletionDateAsync(offset, batchSize),
                DataMigrationTaskType.OfflineContentUuidDataMigration => await dataAccessFactory.GetMigrationsInstance().MigrateOfflineContentUuidAsync(),
                DataMigrationTaskType.UserContactCaseMigration => await dataAccessFactory.GetMigrationsInstance().MigrateUserContactCaseAsync(offset, batchSize),
                _ => throw new InvalidOperationException($"The migration task type {dataMigrationTaskType} is invalid")
            };

            return resultStatus;
        }
    }
}
