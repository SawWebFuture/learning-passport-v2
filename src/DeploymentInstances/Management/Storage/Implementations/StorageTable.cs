// ***********************************************************************
// <copyright file="StorageTable.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Management.Deployment;
    using Management.Models.Telemetry;
    using Management.Storage.Contracts;
    using Microsoft.WindowsAzure.Storage;
    using Microsoft.WindowsAzure.Storage.Blob;
    using Microsoft.WindowsAzure.Storage.Table;

    /// <summary>
    /// Storage Table Utilities
    /// </summary>
    public class StorageTable : IStorageTable
    {
        /// <summary>
        /// The storage account
        /// </summary>
        private CloudStorageAccount storageAccount;

        /// <summary>
        /// Table client
        /// </summary>
        private CloudTableClient tableClient;

        /// <summary>
        /// Blob client
        /// </summary>
        private CloudBlobClient blobClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="StorageTable"/> class
        /// </summary>
        /// <param name="connectionString">Storage connection string</param>
        public StorageTable(string connectionString = "")
        {
            if (!string.IsNullOrWhiteSpace(connectionString))
            {
                this.storageAccount = GetStorageAccount(connectionString);
            }

            if (this.tableClient == null)
            {
                this.tableClient = this.storageAccount.CreateCloudTableClient();
            }

            if (this.blobClient == null)
            {
                this.blobClient = this.storageAccount.CreateCloudBlobClient();
            }
        }

        /// <summary>
        /// Creates a table if it does not exist
        /// </summary>
        /// <param name="tableName">Name of the table to be created</param>
        /// <returns>Returns true if created, else false</returns>
        public async System.Threading.Tasks.Task<bool> CreateTableIfNotExistsAsync(string tableName)
        {
            try
            {
                // Retrieve a reference to the table.
                CloudTable table = this.tableClient.GetTableReference(tableName);

                // Create the table if it doesn't exist.
                return await table.CreateIfNotExistsAsync();
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Creates a table if it does not exist
        /// </summary>
        /// <param name="containerName">Name of the container to be created</param>
        /// <returns>Returns true if created, else false</returns>
        public async System.Threading.Tasks.Task<bool> CreateContainerIfNotExistsAsync(string containerName)
        {
            try
            {
                // Retrieve a reference to the container.
                CloudBlobContainer container = this.blobClient.GetContainerReference(containerName);

                // Create the container if it doesn't exist.
                return await container.CreateIfNotExistsAsync();
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Creates a new storage entity entry in the specified table
        /// </summary>
        /// <param name="entity">Entity to be inserted</param>
        /// <param name="tableName">Table to which the given entity is to be inserted</param>
        /// <returns>Returns true if success, else false</returns>
        public async System.Threading.Tasks.Task<bool> AddStorageEntryAsync(TableEntity entity, string tableName)
        {
            CloudTable customerTable = this.tableClient.GetTableReference(tableName);

            // Create the TableOperation object that inserts the customer entity.
            TableOperation insertOperation = TableOperation.Insert(entity);

            // Execute the insert operation.
            TableResult operationResult = await customerTable.ExecuteAsync(insertOperation);

            if (operationResult.HttpStatusCode == (int)HttpStatusCode.OK || operationResult.HttpStatusCode == (int)HttpStatusCode.NoContent)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Updates the storage entity entry in the specified table
        /// </summary>
        /// <param name="entity">Entity to be updated</param>
        /// <param name="tableName">Table in which given entity is to be updated</param>
        /// <returns>Returns true if success, else false</returns>
        public async Task UpdateStorageEntryAsync(TableEntity entity, string tableName)
        {
            CloudTable customerTable = this.tableClient.GetTableReference(tableName);

            // Create the TableOperation object that updates the customer entity
            TableOperation updateOperation = TableOperation.Replace(entity);

            // Execute the update operation
            TableResult operationResult = await customerTable.ExecuteAsync(updateOperation);

            // If status code does not indicate success, update was not successful
            // Throw Exception with relevant message
            if (operationResult.HttpStatusCode != (int)HttpStatusCode.NoContent)
            {
                throw new Exception(ErrorResources.ErrorUpdatingStorageEntity);
            }
        }

        /// <summary>
        /// Utility to check if the element with given field name and value exists
        /// </summary>
        /// <param name="fieldName">Query field name</param>
        /// <param name="fieldValue">Query field value</param>
        /// <param name="tableName">Query table name</param>
        /// <returns>Returns true if element exists, else false</returns>
        public async System.Threading.Tasks.Task<bool> ElementExistsAsync(string fieldName, string fieldValue, string tableName)
        {
            CloudTable customerTable = this.tableClient.GetTableReference(tableName);

            try
            {
                TableQuery<TableEntity> query = new TableQuery<TableEntity>().Where(TableQuery.GenerateFilterCondition(fieldName, QueryComparisons.Equal, fieldValue));
                IEnumerable<TableEntity> queryOutput = await customerTable.ExecuteQuerySegmentedAsync(query, null);
                if (queryOutput.Count() > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Utility to returns element with given field name and value.
        /// </summary>
        /// <param name="fieldName">Query field name</param>
        /// <param name="fieldValue">Query field value</param>
        /// <param name="tableName">Query table name</param>
        /// <returns>Returns element with given field name and value.</returns>
        public async System.Threading.Tasks.Task<CustomerEntity> GetElementAsync(string fieldName, string fieldValue, string tableName)
        {
            CloudTable customerTable = this.tableClient.GetTableReference(tableName);

            try
            {
                TableQuery<CustomerEntity> query = new TableQuery<CustomerEntity>().Where(TableQuery.GenerateFilterCondition(fieldName, QueryComparisons.Equal, fieldValue));
                var customerEntity = await customerTable.ExecuteQuerySegmentedAsync<CustomerEntity>(query, null);
                if (customerEntity == null || customerEntity.Results == null || customerEntity.Results.Count < 1)
                {
                    return null;
                }
                else
                {
                    return customerEntity.Results[0];
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// Utility to soft delete the customer entity
        /// </summary>
        /// <param name="customerEntity">Customer Entity to be Deleted.</param>
        /// <param name="tableName">Query table name</param>
        public async void SoftDeleteCustomerEntity(CustomerEntity customerEntity, string tableName)
        {
            CloudTable customerTable = this.tableClient.GetTableReference(tableName);
            customerEntity.DeploymentState = DeploymentState.Deleted.ToString();
            TableOperation insertOrUpdateOperation = TableOperation.InsertOrReplace(customerEntity);
            await customerTable.ExecuteAsync(insertOrUpdateOperation);
        }

        /// <summary>
        /// Utility to request for Shared Access Secure Token with only Add permissions
        /// </summary>
        /// <param name="customerId">Partition Key for Shared Access Secure Token</param>
        /// <param name="tableName">Name of the table over which we want to give access</param>
        /// <returns>Returns the generated secret</returns>
        public string RequestTableSecret(string customerId, string tableName)
        {
            CloudTable customerTable = this.tableClient.GetTableReference(tableName);

            ////Access policy with expiry and only Add permissions.
            SharedAccessTablePolicy policy = new SharedAccessTablePolicy()
            {
                SharedAccessExpiryTime = DateTime.UtcNow.AddDays(Constants.StorageAccessPolicyDuration),
                Permissions = SharedAccessTablePermissions.Add
            };

            ////Token explicit for customerId partition key only. All row keys within the same customerId will be possible.
            string sasToken = customerTable.GetSharedAccessSignature(policy, null, customerId, null, customerId, null);

            return sasToken;
        }

        /// <summary>
        /// Utility to request for Shared Access Secure Token for blob container with only Add permissions
        /// </summary>
        /// <param name="containerName">Name of the container over which we want to give access</param>
        /// <returns>Returns the generated secret</returns>
        public string RequestBlobSecret(string containerName)
        {
            //// Get a reference to the container
            CloudBlobContainer customerContainer = this.blobClient.GetContainerReference(containerName);

            //// Create the container if it does not exist
            customerContainer.CreateIfNotExistsAsync();

            //// Create a new shared access policy and define its constraints. The access policy provides create, write, add, list permissions. No read permissions given so that the customer is unable to read logs once published.
            SharedAccessBlobPolicy sharedPolicy = new SharedAccessBlobPolicy()
            {
                SharedAccessExpiryTime = DateTime.UtcNow.AddDays(Constants.StorageAccessPolicyDuration),
                Permissions = SharedAccessBlobPermissions.Write | SharedAccessBlobPermissions.Create | SharedAccessBlobPermissions.Add | SharedAccessBlobPermissions.List
            };

            //// Add the new policy to the container's permissions, and set the container's permissions.
            string sasToken = customerContainer.GetSharedAccessSignature(sharedPolicy);

            return sasToken;
        }

        /// <summary>
        /// Get the storage account
        /// </summary>
        /// <param name="connectionString">Storage connection string</param>
        /// <returns>Returns the current storage account configured in the Connection string</returns>
        private static CloudStorageAccount GetStorageAccount(string connectionString)
        {
            try
            {
                CloudStorageAccount cloudStorageAccount = null;
                string[] s = connectionString.Split(new char[] { ';' });
                if (s.Length >= 3)
                {
                    string azureStorageAccountName = s[1];
                    azureStorageAccountName = azureStorageAccountName.Substring("AccountName=".Length);
                    string azureStorageAccountKey = s[2];
                    azureStorageAccountKey = azureStorageAccountKey.Substring("AccountKey=".Length);
                    cloudStorageAccount = new Microsoft.WindowsAzure.Storage.CloudStorageAccount(new Microsoft.WindowsAzure.Storage.Auth.StorageCredentials(azureStorageAccountName, azureStorageAccountKey), true);
                    return cloudStorageAccount;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Connection string is not in proper format.");
                    return null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return null;
            }
        }
    }
}
