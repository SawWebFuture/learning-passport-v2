// ***********************************************************************
// <copyright file="PublishTelemetry.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace TaskAutomationFunction.Functions
{
    using global::TaskAutomationFunction.Helpers;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Class containing the PublishTelemetry function which is responsible for querying and publishing telemetry of the instance
    /// </summary>
    public class PublishTelemetry
    {
        /// <summary>
        /// Instance of TelemetryHelper.
        /// </summary>
        private readonly TelemetryHelpers telemetryHelpers;

        /// <summary>
        /// Initializes a new instance of the <see cref="PublishTelemetry"/> class.
        /// </summary>
        /// <param name="telemetryHelpers">AppInsights telemetry instance.</param>
        public PublishTelemetry(TelemetryHelpers telemetryHelpers)
        {
            this.telemetryHelpers = telemetryHelpers;
        }

        /// <summary>
        /// Timer triggered function for collecting telemetry and publishing it
        /// </summary>
        /// <param name="myTimer">Function schedule metadata</param>
        /// <param name="log">Logger instance</param>
        [FunctionName("PublishTelemetry")]
        public void Run([TimerTrigger("0 0 */12 * * *")] TimerInfo myTimer, ILogger log)
        {
            TelemetryData telemetry = telemetryHelpers.CollectTelemetry();
            telemetryHelpers.PublishTelemetry(telemetry);
        }
    }
}
