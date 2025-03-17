// <copyright file="MlxDatabaseConfiguration.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.DataAccess
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.SqlServer;
    using Microsoft.Learning.Mlx.Commons;

    /// <summary>
    /// Database configuration class for setting Entity Framework options.
    /// This class is automatically detected by entity framework
    /// when placed in the same assembly as the DbContext class definition.
    /// </summary>
    public class MlxDatabaseConfiguration : DbConfiguration
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MlxDatabaseConfiguration"/> class.
        /// </summary>
        public MlxDatabaseConfiguration()
        {
            SetExecutionStrategy(
                "System.Data.SqlClient",
                () => new SqlAzureExecutionStrategy(Constants.SqlDatabaseMaxRetryCount, TimeSpan.FromSeconds(Constants.SqlDatabaseMaxRetryDelayInSeconds)));
        }
    }
}
