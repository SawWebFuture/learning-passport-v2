// ***********************************************************************
// <copyright file="TelemetryPublishFactory.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace TaskAutomationFunction.Services
{
    using Microsoft.ApplicationInsights.Extensibility;
    using Microsoft.Extensions.Logging;
    using TaskAutomationFunction.Contracts;
    using TaskAutomationFunction.Models;

    /// <summary>
    /// Factory to get the instance for Telemetry Publish based on configuration parameters
    /// </summary>
    public class TelemetryPublishFactory
    {
        /// <summary>
        /// Get an instance of the Telemetry Publish
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="telemetryConfiguration">Instance of TelemetryConfiguration</param>
        /// <param name="type">Telemetry Publish Mechanism</param>
        /// <returns>IPublishData object</returns>
        public static IPublishData GetTelemetryPublishInstance(ILogger logger, TelemetryConfiguration telemetryConfiguration, TelemetryPublishType type = TelemetryPublishType.ApplicationInsights)
        {
            if (type == TelemetryPublishType.ApplicationInsights)
            {
                return new AppInsightsPublish(logger, telemetryConfiguration);
            }
            else
            {
                return null;
            }
        }
    }
}