// ***********************************************************************
// <copyright file="StorageTable.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace GenerateSASToken.Storage.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Linq;
    using System.Net;
    using Microsoft.WindowsAzure.Storage;
    using Microsoft.WindowsAzure.Storage.Blob;
    using Microsoft.WindowsAzure.Storage.Table;
    using Utilities;

    /// <summary>
    /// Storage Table Utilities
    /// </summary>
    public class StorageTable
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
            else
            {
                this.storageAccount = GetStorageAccount(ConfigurationManager.ConnectionStrings["AzureStorage"].ConnectionString);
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
        public bool CreateTableIfNotExists(string tableName)
        {
            try
            {
                // Retrieve a reference to the table.
                CloudTable table = this.tableClient.GetTableReference(tableName);

                // Create the table if it doesn't exist.
                return table.CreateIfNotExists();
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
        public bool CreateContainerIfNotExists(string containerName)
        {
            try
            {
                // Retrieve a reference to the container.
                CloudBlobContainer container = this.blobClient.GetContainerReference(containerName);

                // Create the container if it doesn't exist.
                return container.CreateIfNotExists();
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
        public bool AddStorageEntry(TableEntity entity, string tableName)
        {
            CloudTable customerTable = this.tableClient.GetTableReference(tableName);

            // Create the TableOperation object that inserts the customer entity.
            TableOperation insertOperation = TableOperation.Insert(entity);

            // Execute the insert operation.
            TableResult operationResult = customerTable.Execute(insertOperation);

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
        /// Generic method to retrieve the First Entry in the specified table with the 
        /// </summary>
        /// <typeparam name="Type">Type that inherits from TableEntity</typeparam>
        /// <param name="queryFieldName">Query field name</param>
        /// <param name="queryFieldValue">Query field value</param>
        /// <param name="tableName">Name of table to be queried</param>
        /// <returns>Returns the type if query is success, else null</returns>
        public Type GetStorageEntryValueForField<Type>(string queryFieldName, string queryFieldValue, string tableName) where Type : TableEntity, new()
        {
            CloudTable customerTable = this.tableClient.GetTableReference(tableName);

            try
            {
                TableQuery<Type> query = new TableQuery<Type>().Where(TableQuery.GenerateFilterCondition(queryFieldName, QueryComparisons.Equal, queryFieldValue));
                var outputEntity = customerTable.ExecuteQuery<Type>(query).First();
                return outputEntity;
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// Utility to check if the element with given field name and value exists
        /// </summary>
        /// <param name="fieldName">Query field name</param>
        /// <param name="fieldValue">Query field value</param>
        /// <param name="tableName">Query table name</param>
        /// <returns>Returns true if element exists, else false</returns>
        public bool ElementExists(string fieldName, string fieldValue, string tableName)
        {
            CloudTable customerTable = this.tableClient.GetTableReference(tableName);

            try
            {
                TableQuery<TableEntity> query = new TableQuery<TableEntity>().Where(TableQuery.GenerateFilterCondition(fieldName, QueryComparisons.Equal, fieldValue));
                IEnumerable<TableEntity> queryOutput = customerTable.ExecuteQuery(query);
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
                SharedAccessExpiryTime = DateTime.UtcNow.AddDays(Constants.StorageAccessPolicyDuration), Permissions = SharedAccessTablePermissions.Add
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
            customerContainer.CreateIfNotExists();
            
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
