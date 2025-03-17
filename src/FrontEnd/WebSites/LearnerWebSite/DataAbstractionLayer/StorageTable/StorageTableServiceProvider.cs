// <copyright file="StorageTableServiceProvider.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.DAL.StorageTable
{
    using global::Azure.Data.Tables;
    
    using Microsoft.Azure.Storage;
    using Microsoft.Learning.Mlx.Commons;

    /// <summary>
    /// Service client provider for storage tables
    /// </summary>
    public class StorageTableServiceProvider
    {
        /// <summary>
        /// DI - storage account details
        /// </summary>
        private readonly CloudStorageAccount cloudStorageAccount;

        /// <summary>
        /// Initializes a new instance of the <see cref="StorageTableServiceProvider"/> class
        /// </summary>
        public StorageTableServiceProvider(
            CloudStorageAccount cloudStorageAccount)
        {
            this.cloudStorageAccount = cloudStorageAccount;
        }

        /// <summary>
        /// Gets the storage table service
        /// </summary>
        /// <param name="tableName">The storage table name</param>
        /// <param name="tableType">Storage table type</param>
        /// <returns>Instance of the storage table</returns>
        public virtual TableClient GetStorageTableClient(string tableName, TableType tableType = TableType.Storage)
        {
            if (tableType == TableType.Storage)
            {
                return new TableClient(Secrets.GetStorageConnectionString(), tableName);
            }

            return default;
        }
    }
}
