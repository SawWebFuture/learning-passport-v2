// ***********************************************************************
// <copyright file="CommonHelper.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace GenerateSASToken.Utilities
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using Entities;
    using Newtonsoft.Json;
    using Storage.Implementations;

    /// <summary>
    /// Common Utilities
    /// </summary>
    public class CommonHelper
    {
        /// <summary>
        /// Gets the customers configurations set in the JSON file specified by the filePath
        /// </summary>
        /// <param name="filePath">File path for the configuration file</param>
        /// <returns>Returns the configuration entity</returns>
        public static ConfigurationEntity GetCustomerConfiguration(string filePath)
        {
            try
            {
                using (StreamReader r = new StreamReader(filePath))
                {
                    string json = r.ReadToEnd();
                    ConfigurationEntity entity = JsonConvert.DeserializeObject<ConfigurationEntity>(json);
                    return entity;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// Generates new secrets for customers
        /// </summary>
        public static void GetNewSecretsForCustomers()
        {
            string configurationFilePath = ConfigurationManager.AppSettings["configurationPath"];

            ConfigurationEntity entity = CommonHelper.GetCustomerConfiguration(configurationFilePath);

            StorageTable storageInstance = new StorageTable();

            foreach (string customer in entity.Customers)
            {
                //// Only add entries for new customers
                if (!storageInstance.ElementExists(Constants.CustomerDataFieldName, customer, Constants.CustomerDetailsTable))
                {
                    CreateCustomerTokens(customer, string.Empty, storageInstance);
                }
            }
        }

        /// <summary>
        /// Create customer tokens
        /// </summary>
        /// <param name="customer">Customer website name</param>
        /// <param name="subscriptionId">Subscription Id</param>
        /// <param name="storageInstance">Storage instance</param>
        /// <returns>Customer tokens entity</returns>
        public static CustomerEntity CreateCustomerTokens(string customer, string subscriptionId, StorageTable storageInstance)
        {
            storageInstance.CreateTableIfNotExists(Constants.CustomerDetailsTable);
            storageInstance.CreateTableIfNotExists(Constants.TelemetryTableName);

            Guid customerGuid = Guid.NewGuid();

            //// Create a container for diagnostic logs 
            storageInstance.CreateContainerIfNotExists(customerGuid.ToString());

            ////partitioning table based on the customer name and rowkey as the timestamp of the GUID generation
            CustomerEntity customerDetail = new CustomerEntity(customer, DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture));
            customerDetail.Timestamp = DateTime.Now;
            customerDetail.CustomerName = customer;
            customerDetail.CustomerId = customerGuid.ToString();
            customerDetail.TelemetrySAS = storageInstance.RequestTableSecret(customerGuid.ToString(), Constants.TelemetryTableName);
            customerDetail.ErrorSAS = storageInstance.RequestBlobSecret(customerGuid.ToString());
            //// populate Request Level Logs(Application Insights SAS) later.
            customerDetail.LogsSAS = string.Empty;
            customerDetail.SusbcriptionId = subscriptionId;

            ////insert entry to the database
            storageInstance.AddStorageEntry(customerDetail, Constants.CustomerDetailsTable);

            return customerDetail;
        }

        /// <summary>
        /// Renews the secrets in the customers
        /// </summary>
        public static void RenewSecretsForCustomers()
        {
            string configurationFilePath = ConfigurationManager.AppSettings["configurationPath"];

            ConfigurationEntity entity = CommonHelper.GetCustomerConfiguration(configurationFilePath);

            StorageTable storageInstance = new StorageTable();
            storageInstance.CreateTableIfNotExists(Constants.CustomerDetailsTable);
            storageInstance.CreateTableIfNotExists(Constants.TelemetryTableName);

            foreach (string customer in entity.Customers)
            {
                //// add an entry for new customers and refresh for older customers
                if (!storageInstance.ElementExists(Constants.CustomerDataFieldName, customer, Constants.CustomerDetailsTable))
                {
                    Guid customerGuid = Guid.NewGuid();

                    //// Create a container for diagnostic logs 
                    storageInstance.CreateContainerIfNotExists(customerGuid.ToString());

                    ////partitioning table based on the customer name and rowkey as the timestamp of the GUID generation
                    CustomerEntity customerDetail = new CustomerEntity(customer, DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture));
                    customerDetail.Timestamp = DateTime.Now;
                    customerDetail.CustomerName = customer;
                    customerDetail.CustomerId = customerGuid.ToString();
                    customerDetail.TelemetrySAS = storageInstance.RequestTableSecret(customerGuid.ToString(), Constants.TelemetryTableName);
                    customerDetail.ErrorSAS = storageInstance.RequestBlobSecret(customerGuid.ToString());
                    //// populate Request Level Logs(Application Insights SAS) later.
                    customerDetail.LogsSAS = string.Empty;

                    ////insert entry to the database
                    storageInstance.AddStorageEntry(customerDetail, Constants.CustomerDetailsTable);
                }
                else
                {
                    CustomerEntity existingCustomerEntity = storageInstance.GetStorageEntryValueForField<CustomerEntity>(Constants.CustomerDataFieldName, customer, Constants.CustomerDetailsTable);

                    //// Create a container if it does not exist for diagnostic logs 
                    storageInstance.CreateContainerIfNotExists(existingCustomerEntity.CustomerId);

                    ////partitioning table based on the customer name and rowkey as the timestamp of the GUID generation
                    CustomerEntity customerDetail = new CustomerEntity(customer, DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture));
                    customerDetail.Timestamp = DateTime.Now;
                    customerDetail.CustomerName = customer;

                    ////re-use the same GUID as GUID should remain the same for the customer.
                    customerDetail.CustomerId = existingCustomerEntity.CustomerId;
                    customerDetail.TelemetrySAS = storageInstance.RequestTableSecret(existingCustomerEntity.CustomerId, Constants.TelemetryTableName);
                    customerDetail.ErrorSAS = storageInstance.RequestBlobSecret(existingCustomerEntity.CustomerId);
                    //// populate Request Level Logs(Application Insights SAS) later.
                    customerDetail.LogsSAS = string.Empty;

                    ////insert entry to the database
                    storageInstance.AddStorageEntry(customerDetail, Constants.CustomerDetailsTable);
                }
            }
        }
    }
}