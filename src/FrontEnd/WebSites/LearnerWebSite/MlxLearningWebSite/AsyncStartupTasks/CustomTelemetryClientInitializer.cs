// <copyright file="CustomTelemetryClientInitializer.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.AsyncStartupTasks
{
    using System.Threading;
    using System.Threading.Tasks;

    using Microsoft.ApplicationInsights;

    using Microsoft.Extensions.Hosting;
    using Microsoft.Learning.Mlx.Diagnostics;

    /// <summary>
    /// Custom telemetry client initializer
    /// </summary>
    public class CustomTelemetryClientInitializer : IHostedService
    {
        /// <summary>
        /// DI instance of the application insights telemetry client
        /// </summary>
        private readonly TelemetryClient telemetryClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomTelemetryClientInitializer"/> class
        /// </summary>
        public CustomTelemetryClientInitializer(
            TelemetryClient telemetryClient)
        {
            this.telemetryClient = telemetryClient;
        }

        /// <inheritdoc />
        public Task StartAsync(CancellationToken cancellationToken)
        {
            AppInsightsTelemetryHelper.TelemetryConfigure(telemetryClient);
            return Task.CompletedTask;
        }

        /// <inheritdoc />
        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
