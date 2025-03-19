// ***********************************************************************
// <copyright file="TelemetryPublishType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace CommunityTraining.TaskFunctionApp.Models
{
    /// <summary>
    /// Enumeration DatabaseType
    /// </summary>
    public enum TelemetryPublishType
    {
        /// <summary>
        /// Azure Application Insights
        /// </summary>
        ApplicationInsights,

        /// <summary>
        /// Default value
        /// </summary>
        Default,
    }
}