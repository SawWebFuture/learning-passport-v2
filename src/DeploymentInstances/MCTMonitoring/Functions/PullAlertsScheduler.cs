// <copyright file="PullAlertsScheduler.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Functions
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using MCTMonitoring.Helper;
    using MCTMonitoring.Helper.PullAlerts;
    using MCTMonitoring.Models.PullAlerts.Messages;
    using Microsoft.Azure.Cosmos.Table;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

    /// <summary>
    /// PullAlertsScheduler timer triggered function.
    /// 1. Gets list of valid deployments.
    /// 2. Creates PullAlertEvent and make a entry in PullAlertsEventsTable.
    /// 3. Triggers PullAlerts flow.
    /// </summary>
    public class PullAlertsScheduler
    {
        /// <summary>
        /// Time duration in mins for which we will retrieve Alerts fired in all the valid deployment.
        /// </summary>s
        private const int QueryTimestampRangeMins = 20;

        private readonly ILogger<PullAlerts> log;

        /// <summary>
        /// Initializes a new instance of the <see cref="PullAlertsScheduler"/> class.
        /// </summary>
        /// <param name="log">Logger instance.</param>
        public PullAlertsScheduler(ILogger<PullAlerts> log)
        {
            this.log = log;
        }

        /// <summary>
        /// PullAlertsScheduler timer triggered function.
        /// 1. Gets list of valid deployments.
        /// 2. Creates PullAlertEvent and make a entry in PullAlertsEventsTable.
        /// 3. Triggers PullAlerts flow.
        /// </summary>
        /// <param name="timer">Function schedule metadata.</param>
        /// <param name="deploymentTable">Deployment table name.</param>
        /// <param name="pullAlertEventTable">PullAlertEvent Table.</param>
        /// <param name="pullAlertsEventQueue">PullAlertsEvent queue.</param>
        /// <returns>Task.</returns>
        [FunctionName("PullAlertsScheduler")]
        [FixedDelayRetry(3, "00:00:30")]
        public async Task Run(
            [TimerTrigger("0 */20 * * * *")] TimerInfo timer,
            [Table(Constants.DeploymentInformationTableName)] CloudTable deploymentTable,
            [Table(Constants.PullAlertEventTableName)] CloudTable pullAlertEventTable,
            [Queue(Constants.PullAlertsMessagesQueueName)] ICollector<string> pullAlertsEventQueue)
        {
            try
            {
                this.log.LogInformation($"{nameof(PullAlertsScheduler)} timer trigger function executed at: {Utils.Iso8601FormattedDateTime(DateTime.UtcNow)}.");
                var runId = Guid.NewGuid().ToString();

                // Calculate duration for which we want to fetch the alerts
                var endTime = GetEndtime();
                var startTime = GetStartTime(timer, endTime);
                this.log.LogInformation($"startTime: {Utils.Iso8601FormattedDateTime(startTime)}. endTime:  {Utils.Iso8601FormattedDateTime(endTime)}. RunId: {runId}");

                // Check if function has already been executed for current duration.
                if (DateTime.Compare(startTime, endTime) == 0)
                {
                    return;
                }

                // Gets valid deployments list.
                // ProvisioningStatus==Succeeded or DeploymentType==Custom and ManagedResourceGroupStatus==OK and DeploymentState==Active
                var deployments = (await DeploymentTableHelper.GetValidDeploymentModels(deploymentTable)).ToList();
                this.log.LogInformation($"{deployments.Count()} valid deployments found. RunId: {runId}");

                if (deployments == null || deployments.Count() == 0)
                {
                    return;
                }

                // Inserts a entry for each valid deployment in deploymentAlertsEventsTable
                var pullAlertEventTableHelper = new PullAlertEventTableHelper(this.log, runId, pullAlertEventTable);
                await pullAlertEventTableHelper.InsertAsync(deployments);

                var pullAlertMessage = new PullAlertsMessage(runId, startTime, endTime);
                pullAlertsEventQueue.Add(JsonConvert.SerializeObject(pullAlertMessage));
                this.log.LogInformation($"{nameof(PullAlerts)} triggering message pushed in {Constants.PullAlertsMessagesQueueName}. runId: {runId}");
            }
            catch (Exception e)
            {
                this.log.LogError(e, string.Format("Failed to execute {0}. InnerException: {1}.", nameof(PullAlertsScheduler), e.Message));
                throw e;
            }
        }

        // Last time PullAlertsScheduler function was triggered.
        private static DateTime LastRun(TimerInfo timer)
        {
            // Last time PullAlertsScheduler function was triggered
            return Truncate(timer.ScheduleStatus.Last.ToUniversalTime(), TimeSpan.FromMinutes(1));
        }

        // Time duration for which we want to pull in alerts. EndTime.
        private static DateTime GetEndtime()
        {
            return Truncate(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        }

        private static DateTime Truncate(DateTime dateTime, TimeSpan timeSpan)
        {
            if (timeSpan == TimeSpan.Zero)
            {
                return dateTime; // Or could throw an ArgumentException
            }

            if (dateTime == DateTime.MinValue || dateTime == DateTime.MaxValue)
            {
                return dateTime; // do not modify "guard" values
            }

            return dateTime.AddTicks(-(dateTime.Ticks % timeSpan.Ticks));
        }

        // Time duration for which we want to pull in alerts. StartTime.
        private static DateTime GetStartTime(TimerInfo timer, DateTime endTime)
        {
            // start time in hr
            DateTime startTime = endTime.AddMinutes(-QueryTimestampRangeMins);
            DateTime lastRun = LastRun(timer);

            // If last successful execution of function was before calculated start time.
            // Reset the start time to last successful execution.
            if (DateTime.Compare(startTime, lastRun) < 0)
            {
                startTime = lastRun;
            }

            return startTime;
        }
    }
}