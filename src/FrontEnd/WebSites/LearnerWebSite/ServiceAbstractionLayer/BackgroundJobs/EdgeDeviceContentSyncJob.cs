// <copyright file="EdgeDeviceContentSyncJob.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.BackgroundJobs
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Azure.Devices.Shared;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models.Offline;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Quartz;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Background job for syncing content of online instance to Edge instance.
    /// Concurrent execution is disallowed, thus preventing multiple instances of the job from running at the same time.
    /// </summary>
    [DisallowConcurrentExecution]
    public class EdgeDeviceContentSyncJob : IJob
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<EdgeDeviceContentSyncJob> logger;

        /// <summary>
        /// Private reference to the injected instance of the EdgeDeviceContentSyncHelper.
        /// </summary>
        private readonly EdgeDeviceContentSyncHelper edgeDeviceContentSyncHelper;

        /// <summary>
        /// Private reference to the injected instance of the IoTHubEdgeDeviceConnectionHelper
        /// </summary>
        private readonly IotEdgeDeviceConnectionHelper iotEdgeDeviceConnectionHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="EdgeDeviceContentSyncJob"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="edgeDeviceContentSyncHelper">Injected instance of EdgeDeviceContentSyncHelper.</param>
        /// <param name="iotEdgeDeviceConnectionHelper">Injected instance of IotEdgeDeviceConnectionHelper.</param>
        public EdgeDeviceContentSyncJob(ILogger<EdgeDeviceContentSyncJob> logger, EdgeDeviceContentSyncHelper edgeDeviceContentSyncHelper, IotEdgeDeviceConnectionHelper iotEdgeDeviceConnectionHelper)
        {
            this.logger = logger;
            this.edgeDeviceContentSyncHelper = edgeDeviceContentSyncHelper;
            this.iotEdgeDeviceConnectionHelper = iotEdgeDeviceConnectionHelper;
        }

        /// <summary>
        /// Called by the Scheduler when an associated Trigger fires.
        /// </summary>
        /// <param name="jobExecutionContext">A context bundle containing Job environment metadata and settings.</param>
        /// <returns>Completed Task instance.</returns>
        public async Task Execute(IJobExecutionContext jobExecutionContext)
        {
            logger.LogDebug("ContentSyncJob triggered...");

            try
            {
                if (CommonsHelper.CheckInternetConnectivity())
                {
                    Twin deviceTwin = await iotEdgeDeviceConnectionHelper.GetDeviceTwinAsync();
                    ContentSyncModel desiredPropertiesContentSyncData = iotEdgeDeviceConnectionHelper.GetDesiredContentSyncData(deviceTwin);

                    if (desiredPropertiesContentSyncData?.Requests?.Count == 0)
                    {
                        logger.LogInformation("Device is in sync with Online Instance");
                    }

                    if (desiredPropertiesContentSyncData != null)
                    {
                        ContentSyncModel reportedPropertiesContentSyncData = iotEdgeDeviceConnectionHelper.GetReportedContentSyncData(deviceTwin) ?? new ContentSyncModel();

                        // Sync Edge instance and get updated Reported Properties
                        ContentSyncModel updatedReportedPropertiesContentSyncData = await edgeDeviceContentSyncHelper.SyncEdgeDeviceContentAsync(desiredPropertiesContentSyncData, reportedPropertiesContentSyncData, string.Empty);

                        // Publish Reported Properties to IoT Hub
                        await iotEdgeDeviceConnectionHelper.PublishContentSyncDataToReportedPropertiesAsync(updatedReportedPropertiesContentSyncData);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.EdgeDeviceContentSync));
            }

            logger.LogDebug("ContentSyncJob completed!");
        }
    }
}
