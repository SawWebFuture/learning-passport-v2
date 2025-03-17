// <copyright file="IDataExplorerService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Services
{
    using System.Data;
    using System.Threading.Tasks;
    using Kusto.Data.Common;

    /// <summary>
    /// IDataExplorerService defines functions
    /// which are used to interact with Azure DataExplorer.
    /// </summary>
    public interface IDataExplorerService
    {
        /// <summary>
        /// Executes a Kusto query and returns an IDataReader that may not contain any data.
        /// </summary>
        /// <param name="databaseName">Kusto database name.</param>
        /// <param name="query">Query to execute.</param>
        /// <param name="properties">Request properties.</param>
        /// <returns>IDataReader to read data from.</returns>
        public Task<IDataReader> ExecuteQueryAsync(string databaseName, string query, ClientRequestProperties properties);

        /// <summary>
        /// Executes a Kusto query and returns an IDataReader that may not contain any data. Does not retry any exceptions.
        /// </summary>
        /// <param name="databaseName">Kusto database name.</param>
        /// <param name="query">Query to execute against Kusto.</param>
        /// <param name="properties">Request properties.</param>
        /// <returns>IDataReader to read data from.</returns>
        public Task<IDataReader> ExecuteQueryAsyncNoRetries(string databaseName, string query, ClientRequestProperties properties);
    }
}
