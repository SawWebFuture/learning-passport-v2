// ***********************************************************************
// <copyright file="DiagnosticsHelper.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Helpers
{
    using System;
    using System.Globalization;
    using Management.Models.Telemetry;
    using Management.Storage.Contracts;

    /// <summary>
    /// Common Utilities
    /// </summary>
    public class DiagnosticsHelper
    {
        /// <summary>
        /// Create customer tokens
        /// </summary>
        /// <param name="customer">Customer website name</param>
        /// <param name="subscriptionId">Subscription Id</param>
        /// <param name="storageInstance">Storage instance</param>
        /// <returns>Customer tokens entity</returns>
        public static async System.Threading.Tasks.Task<CustomerEntity> CreateCustomerTokensAsync(string customer, string subscriptionId, IStorageTable storageInstance)
        {
            await storageInstance.CreateTableIfNotExistsAsync(Constants.CustomerDetailsTable);
            await storageInstance.CreateTableIfNotExistsAsync(Constants.TelemetryTableName);

            Guid customerGuid = Guid.NewGuid();

            //// Create a container for diagnostic logs 
            await storageInstance.CreateContainerIfNotExistsAsync(customerGuid.ToString());

            ////partitioning table based on the customer name and rowkey as the timestamp of the GUID generation
            CustomerEntity customerDetail = new CustomerEntity(customer, DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture))
            {
                Timestamp = DateTime.Now,
                CustomerName = customer,
                CustomerId = customerGuid.ToString(),
                TelemetrySAS = storageInstance.RequestTableSecret(customerGuid.ToString(), Constants.TelemetryTableName),
                ErrorSAS = storageInstance.RequestBlobSecret(customerGuid.ToString()),
                SusbcriptionId = subscriptionId
            };
            
            ////insert entry to the database
            await storageInstance.AddStorageEntryAsync(customerDetail, Constants.CustomerDetailsTable);

            return customerDetail;
        }

        /// <summary>
        /// Update Customer Tokens
        /// </summary>
        /// <param name="websiteName">The customer website name</param>
        /// <param name="storageInstance">Storage Instance</param>
        /// <returns>Refreshed Customer Tokens Entity</returns>
        public static async System.Threading.Tasks.Task<CustomerEntity> UpdateCustomerTokensAsync(string websiteName, IStorageTable storageInstance)
        {
            // Fetch customer details from Customer Details table
            CustomerEntity customerDetail = await storageInstance.GetElementAsync(Constants.CustomerDataFieldName, websiteName, Constants.CustomerDetailsTable);

            // Create new SAS tokens
            customerDetail.TelemetrySAS = storageInstance.RequestTableSecret(customerDetail.CustomerId, Constants.TelemetryTableName);
            customerDetail.ErrorSAS = storageInstance.RequestBlobSecret(customerDetail.CustomerId);

            // Update the entry to the table
            await storageInstance.UpdateStorageEntryAsync(customerDetail, Constants.CustomerDetailsTable);

            return customerDetail;
        }
    }
}