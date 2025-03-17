// ***********************************************************************
// <copyright file="LogEntity.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Deployment
{
    /// <summary>
    /// Enum LogsEntity
    /// </summary>
    public enum LogEntity
    {
        /// <summary>
        /// Production database
        /// </summary>
        ProductionDatabase,

        /// <summary>
        /// Staging database
        /// </summary>
        StagingDatabase,

        /// <summary>
        /// Streaming endpoint
        /// </summary>
        StreamingEndpoint,

        /// <summary>
        /// Refresh Function
        /// </summary>
        RefreshFunction,

        /// <summary>
        /// The entity to update the status of website
        /// </summary>
        Website,

        /// <summary>
        /// The entity to store the status of Create Deployment
        /// </summary>
        CreateDeployment,

        /// <summary>
        /// The entity to store the status of Update Deployment
        /// </summary>
        UpdateDeployment,

        /// <summary>
        /// Application Insights Continuous Export log entity
        /// </summary>
        ApplicationInsightsContinuousExport,

        /// <summary>
        /// Telemetry log entity
        /// </summary>
        Telemetry
    }
}
