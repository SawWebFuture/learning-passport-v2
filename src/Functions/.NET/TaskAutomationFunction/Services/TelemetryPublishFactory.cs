// ***********************************************************************
// <copyright file="TelemetryPublishFactory.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace CommunityTraining.TaskFunctionApp.Services
{
    using CommunityTraining.TaskFunctionApp.Contracts;
    using CommunityTraining.TaskFunctionApp.Models;
    using Microsoft.ApplicationInsights;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Factory to get the instance for Telemetry Publish based on configuration parameters
    /// </summary>
    public class TelemetryPublishFactory
    {
        /// <summary>
        /// Get an instance of the Telemetry Publish
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="telemetryClient">Instance of TelemetryClient</param>
        /// <param name="type">Telemetry Publish Mechanism</param>
        /// <returns>IPublishData object</returns>
        public static IPublishData GetTelemetryPublishInstance(ILogger logger, TelemetryClient telemetryClient, TelemetryPublishType type = TelemetryPublishType.ApplicationInsights)
        {
            if (type == TelemetryPublishType.ApplicationInsights)
            {
                return new AppInsightsPublish(logger, telemetryClient);
            }
            else
            {
                return null;
            }
        }
    }
}