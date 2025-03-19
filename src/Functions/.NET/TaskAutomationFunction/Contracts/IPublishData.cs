// ***********************************************************************
// <copyright file="IPublishData.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace CommunityTraining.TaskFunctionApp.Contracts
{
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Contract for publishing telemetry data
    /// </summary>
    public interface IPublishData
    {
        /// <summary>
        /// Publishes the telemetry to the respective agent for which the implementation is defined
        /// </summary>
        /// <param name="telemetryInstance">Telemetry data</param>
        void PublishTelemetryData(TelemetryData telemetryInstance);
    }
}
