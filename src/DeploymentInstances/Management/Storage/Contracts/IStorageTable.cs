// ***********************************************************************
// <copyright file="IStorageTable.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Storage.Contracts
{
    using Management.Models.Telemetry;
    using Microsoft.WindowsAzure.Storage.Table;

    /// <summary>
    /// Interface IStorageTable
    /// </summary>
    public interface IStorageTable
    {
        /// <summary>
        /// Creates a table if it does not exist
        /// </summary>
        /// <param name="tableName">Name of the table to be created</param>
        /// <returns>Returns true if created, else false</returns>
        System.Threading.Tasks.Task<bool> CreateTableIfNotExistsAsync(string tableName);

        /// <summary>
        /// Creates a table if it does not exist
        /// </summary>
        /// <param name="containerName">Name of the container to be created</param>
        /// <returns>Returns true if created, else false</returns>
        System.Threading.Tasks.Task<bool> CreateContainerIfNotExistsAsync(string containerName);

        /// <summary>
        /// Creates a new storage entity entry in the specified table
        /// </summary>
        /// <param name="entity">Entity to be inserted</param>
        /// <param name="tableName">Table to which the given entity is to be inserted</param>
        /// <returns>Returns true if success, else false</returns>
        System.Threading.Tasks.Task<bool> AddStorageEntryAsync(TableEntity entity, string tableName);

        /// <summary>
        /// Updates the storage entity entry in the specified table
        /// </summary>
        /// <param name="entity">Entity to be updated</param>
        /// <param name="tableName">Table in which the given entity needs to be updated</param>
        /// <returns>Task object running the update</returns>
        System.Threading.Tasks.Task UpdateStorageEntryAsync(TableEntity entity, string tableName);
        
        /// <summary>
        /// Utility to check if the element with given field name and value exists
        /// </summary>
        /// <param name="fieldName">Query field name</param>
        /// <param name="fieldValue">Query field value</param>
        /// <param name="tableName">Query table name</param>
        /// <returns>Returns true if element exists, else false</returns>
        System.Threading.Tasks.Task<bool> ElementExistsAsync(string fieldName, string fieldValue, string tableName);

        /// <summary>
        /// Utility to returns element with given field name and value.
        /// </summary>
        /// <param name="fieldName">Query field name</param>
        /// <param name="fieldValue">Query field value</param>
        /// <param name="tableName">Query table name</param>
        /// <returns>Returns element with given field name and value.</returns>
        System.Threading.Tasks.Task<CustomerEntity> GetElementAsync(string fieldName, string fieldValue, string tableName);

        /// <summary>
        /// Utility to request for Shared Access Secure Token with only Add permissions
        /// </summary>
        /// <param name="customerId">Partition Key for Shared Access Secure Token</param>
        /// <param name="tableName">Name of the table over which we want to give access</param>
        /// <returns>Returns the generated secret</returns>
        string RequestTableSecret(string customerId, string tableName);

        /// <summary>
        /// Utility to request for Shared Access Secure Token for blob container with only Add permissions
        /// </summary>
        /// <param name="containerName">Name of the container over which we want to give access</param>
        /// <returns>Returns the generated secret</returns>
        string RequestBlobSecret(string containerName);

        /// <summary>
        /// Utility to soft delete the customer entity
        /// </summary>
        /// <param name="customerEntity">Customer Entity to be Deleted.</param>
        /// <param name="tableName">Query table name</param>
        void SoftDeleteCustomerEntity(CustomerEntity customerEntity, string tableName);
    }
}
