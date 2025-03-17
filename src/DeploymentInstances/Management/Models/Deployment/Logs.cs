// ***********************************************************************
// <copyright file="Logs.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Logs
{
    using Microsoft.WindowsAzure.Storage.Table;

    /// <summary>
    /// Class Logs, to store the <see cref="Log"/> object to the deploymentLogs table
    /// </summary>
    public class Logs : TableEntity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Logs"/> class
        /// </summary>
        /// <param name="partitionKey">Partition key for Azure Table</param>
        /// <param name="rowKey">Row key for Azure Table</param>
        public Logs(string partitionKey, string rowKey)
        {
            this.PartitionKey = partitionKey;
            this.RowKey = rowKey;
        }

        /// <summary>
        /// Gets or sets the Id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the deployment entity
        /// </summary>
        public string Entity { get; set; }

        /// <summary>
        /// Gets or sets the deployment entity's status
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the error
        /// </summary>
        public string Error { get; set; }
    }
}