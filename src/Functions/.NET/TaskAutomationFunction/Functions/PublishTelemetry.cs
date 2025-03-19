// <copyright file="PublishTelemetry.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace CommunityTraining.TaskFunctionApp.Functions;

using CommunityTraining.TaskFunctionApp.Helpers;

using Microsoft.Azure.Functions.Worker;

using Microsoft.Learning.Mlx.Models;

/// <summary>
/// Class containing the PublishTelemetry function which is responsible for querying and publishing telemetry of the instance.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="PublishTelemetry"/> class.
/// </remarks>
/// <param name="telemetryHelpers">AppInsights telemetry instance.</param>
public class PublishTelemetry(TelemetryHelpers telemetryHelpers)
{
    private readonly TelemetryHelpers telemetryHelpers = telemetryHelpers;

    /// <summary>
    /// Timer triggered function for collecting telemetry and publishing it.
    /// </summary>
    /// <param name="myTimer">Function schedule metadata.</param>
    [Function(nameof(PublishTelemetry))]
    public void Run([TimerTrigger("0 0 */12 * * *")] TimerInfo myTimer)
    {
        TelemetryData telemetry = this.telemetryHelpers.CollectTelemetry();
        this.telemetryHelpers.PublishTelemetry(telemetry);
    }
}
