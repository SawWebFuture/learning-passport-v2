// ***********************************************************************
// <copyright file="ISecondaryStorage.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Storage.Contracts
{
    using System.Threading.Tasks;
    using Management.Models.Deployment;
    using Microsoft.WindowsAzure.Storage.Table;

    /// <summary>
    /// Interface ISecondaryStorage
    /// </summary>
    public interface ISecondaryStorage
    {
        /// <summary>
        /// Delete entity from the table, and move to archive table.
        /// </summary>
        /// <param name="tableName">Table name</param>
        /// <param name="deployment">Deployment Object.</param>
        /// <param name="archiveTableName"> Archive table name.</param>
        /// <returns>Boolean value defining whether the value was successfully Deleted</returns>
        Task<bool> SoftDeleteDeploymentEntity(string tableName, Deployment deployment, string archiveTableName);

        /// <summary>
        /// Insert or update table entity
        /// </summary>
        /// <param name="tableName">Table name</param>
        /// <param name="tableEntity">Table entity</param>
        /// <returns>Boolean value defining whether the value was successfully added</returns>
        Task<bool> InsertOrUpdateTableEntity(string tableName, TableEntity tableEntity);

        /// <summary>
        /// Get table entity
        /// </summary>
        /// <param name="tableName">Table name</param>
        /// <param name="partitionKey">Partition key</param>
        /// <param name="rowKey">Row key</param>
        /// <returns>Table entity with specified filters</returns>
        Task<Deployment> GetDeploymentEntity(string tableName, string partitionKey, string rowKey);
    }
}
