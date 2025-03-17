// <copyright file="EdgeDeviceComputeJob.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.BackgroundJobs
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Quartz;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Background job for computing analytics on an Edge device. The content of this job is the same as that of the ComputeJob webjob.
    /// Concurrent execution is disallowed, thus preventing multiple instances of the job from running at the same time.
    /// </summary>
    [DisallowConcurrentExecution]
    public class EdgeDeviceComputeJob : IJob
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<EdgeDeviceComputeJob> logger;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="EdgeDeviceComputeJob"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        public EdgeDeviceComputeJob(ILogger<EdgeDeviceComputeJob> logger, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// Called by the Scheduler when an associated Trigger fires.
        /// </summary>
        /// <param name="jobExecutionContext">A context bundle containing Job environment metadata and settings.</param>
        /// <returns>Completed Task instance.</returns>
        public Task Execute(IJobExecutionContext jobExecutionContext)
        {
            try
            {
                logger.LogInformation("ComputeJob triggered...");
                dataAccessFactory.GetAdministratorAnalyticsInstance().ComputeAnalytics();
                logger.LogInformation("ComputeJob completed!");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.CourseAnalytics));
            }

            return Task.CompletedTask;
        }
    }
}
