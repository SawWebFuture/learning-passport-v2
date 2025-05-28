// ***********************************************************************
// <copyright file="MlxContainer.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DataAccess.Entities
{
    using System;
    using System.Data.SqlClient;
    using global::Azure.Core;
    using global::Azure.Identity;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Learning.Mlx.Commons;

    /// <summary>
    /// Class MlxContainer.
    /// </summary>
    /// <seealso cref="System.Data.Entity.DbContext" />
    public partial class MlxContainer
    {
        /// <summary>
        /// The database resource name
        /// </summary>
        private const string DBResourceName = "https://database.windows.net/.default";

        /// <summary>
        /// The unit test database connection string identifier
        /// </summary>
        private const string UnitTestDBConnectionStringIdentifier = "Data Source=(localdb)\\unittestdb";

        /// <summary>
        /// The DB MSI token cache
        /// </summary>
        private static AccessToken MSITokenCache = default;

        /// <summary>
        /// The allowed buffer duration for which cached tokens can be returned.
        /// </summary>
        private readonly TimeSpan MSITokenRefreshBuffer = TimeSpan.FromMinutes(5);

        /// <summary>
        /// Initializes a new instance of the <see cref="MlxContainer" /> class
        /// </summary>
        /// <param name="connectionString">The connection string for database context</param>
        public MlxContainer(string connectionString)
            : base(connectionString)
        {
            if (connectionString.Contains(UnitTestDBConnectionStringIdentifier, StringComparison.InvariantCultureIgnoreCase) // InMemory Testing DB
                || connectionString.Contains("Password", StringComparison.InvariantCultureIgnoreCase) || connectionString.Contains("PWD", StringComparison.InvariantCultureIgnoreCase) 
                || connectionString.Contains("UserID", StringComparison.InvariantCultureIgnoreCase) || connectionString.Contains("UID", StringComparison.InvariantCultureIgnoreCase) || connectionString.Contains("User Id", StringComparison.InvariantCultureIgnoreCase))
            {
                // NoOp : Pass the same connection string to to get DB Context
                return;
            }
            else
            {
                // MSI token to be used for accessing the DB
                try
                {
                    // Example MSI Connection string. Replace <server-name> and <db-name> with your server name and database name.
                    //// "MlxContainer": "metadata=res://*/Mlx.csdl|res://*/Mlx.ssdl|res://*/Mlx.msl;provider=System.Data.SqlClient;provider connection string='Data Source=tcp:<server-name>.database.windows.net,1433;Initial Catalog=<db-name>;Persist Security Info=False;MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;App=EntityFramework'",

                    SqlConnection conn = (SqlConnection)Database.Connection;
                    if (string.IsNullOrWhiteSpace(MSITokenCache.Token) || MSITokenCache.ExpiresOn <= DateTimeOffset.UtcNow.Add(MSITokenRefreshBuffer))
                    {
                        TokenCredential tokenCredential;
                        var clientId = ConfigHelper.ManagedIdentityClientId;
                        var environment = Environment.GetEnvironmentVariable(Constants.ASPNETCoreEnvironmentKey);
                        if (environment == Environments.Production)
                        {
                            tokenCredential = string.IsNullOrWhiteSpace(clientId) ? new ManagedIdentityCredential() : new ManagedIdentityCredential(clientId: clientId);
                        }
                        else
                        {
                            tokenCredential = new DefaultAzureCredential(); // CodeQL [SM05137] This is non-production testing code which doesn't get invoked in production.
                        }

                        MSITokenCache = tokenCredential.GetToken(new TokenRequestContext(new string[] { DBResourceName }), default);
                    }

                    conn.AccessToken = MSITokenCache.Token;
                }
                catch (Exception)
                {
                    MSITokenCache = default;
                    throw;
                }
            }
        }
    }
}