// ***********************************************************************
// <copyright file="CustomerEntity.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace GenerateSASToken.Entities
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using Microsoft.WindowsAzure.Storage.Table;

    /// <summary>
    /// Customer Entity
    /// </summary>
    public class CustomerEntity : TableEntity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerEntity"/> class
        /// </summary>
        /// <param name="partitionKey">Partition key for Azure Table</param>
        /// <param name="rowKey">Row key for Azure Table</param>
        public CustomerEntity(string partitionKey, string rowKey)
        {
            this.PartitionKey = partitionKey;
            this.RowKey = rowKey;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerEntity"/> class
        /// </summary>
        public CustomerEntity()
        {
        }
        
        /// <summary>
        /// Gets or sets the Name of the customer
        /// </summary>
        public string CustomerName { get; set; }

        /// <summary>
        /// Gets or sets the GUID for the customer
        /// </summary>
        public string CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the Shared Access Secure Token for the telemetry data
        /// </summary>
        public string TelemetrySAS { get; set; }

        /// <summary>
        /// Gets or sets the Shared Access Secure Token for the error data
        /// </summary>
        public string ErrorSAS { get; set; }

        /// <summary>
        /// Gets or sets the Shared Access Secure Token for the logs data
        /// </summary>
        public string LogsSAS { get; set; }

        /// <summary>
        /// Gets or sets the Subscription Id
        /// </summary>
        public string SusbcriptionId { get; set; }
    }
}
