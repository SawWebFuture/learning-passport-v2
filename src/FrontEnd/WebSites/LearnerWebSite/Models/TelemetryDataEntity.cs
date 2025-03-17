// ***********************************************************************
// <copyright file="TelemetryDataEntity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Database Type</summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using Microsoft.Azure.Cosmos.Table;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Class TelemetryDataEntity
    /// </summary>
    public class TelemetryDataEntity : TableEntity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TelemetryDataEntity"/> class
        /// </summary>
        /// <param name="partitionKey">Partition key for Azure Table</param>
        /// <param name="rowKey">Row key for Azure Table</param>
        public TelemetryDataEntity(string partitionKey, string rowKey)
        {
            this.PartitionKey = partitionKey;
            this.RowKey = rowKey;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TelemetryDataEntity"/> class
        /// </summary>
        public TelemetryDataEntity()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TelemetryDataEntity"/> class
        /// </summary>
        /// <param name="partitionKey">Partition Key</param>
        /// <param name="rowKey">Row Key</param>
        /// <param name="dateTime">Current Time</param>
        /// <param name="telemetryData">Telemetry Data</param>
        /// <param name="telemetryDataString">Serialized Telemetry Data</param>
        public TelemetryDataEntity(string partitionKey, string rowKey, DateTime dateTime, JObject telemetryData, string telemetryDataString)
        {
            this.PartitionKey = partitionKey;
            this.RowKey = rowKey;
            this.Timestamp = dateTime;
            this.TelemetryData = telemetryData;
            this.TelemetryDataString = telemetryDataString;
        }

        /// <summary>
        /// Gets or sets the Telemetry Data. Keeping it JSON as the fields being captured may evolve in the future
        /// </summary>
        public JObject TelemetryData { get; set; }

        /// <summary>
        /// Gets or sets the Telemetry Data String. Keeping it JSON String as the fields being captured may evolve in the future
        /// </summary>
        public string TelemetryDataString { get; set; }
    }
}