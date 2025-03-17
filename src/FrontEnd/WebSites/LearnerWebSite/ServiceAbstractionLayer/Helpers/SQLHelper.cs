// ***********************************************************************
// <copyright file="SQLHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System.IO;
    using System.Net;
    using Microsoft.Data.SqlClient;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.SqlServer.Dac;

    /// <summary>
    /// Class SQLHelper
    /// </summary>
    public class SQLHelper
    {
        /// <summary>
        /// Deploy database
        /// </summary>
        /// <param name="databaseConnectionString">Database connection string</param>
        /// <param name="adminEmailAddress">Admin email address</param>
        /// <param name="sqlAdminUsername">MLXSQLService username</param>
        /// <param name="sqlAdminPassword">MLXSQLService password</param>
        public void DeployDatabase(string databaseConnectionString, string adminEmailAddress, string sqlAdminUsername, string sqlAdminPassword)
        {
            if (string.IsNullOrWhiteSpace(databaseConnectionString)
                || string.IsNullOrWhiteSpace(adminEmailAddress)
                || string.IsNullOrWhiteSpace(sqlAdminUsername)
                || string.IsNullOrWhiteSpace(sqlAdminPassword))
            {
                throw new SangamException(ErrorResource.ErrorDatabaseDeploymentInvalidParameters, ErrorResourceCode.ErrorDatabaseDeploymentInvalidParameters, HttpStatusCode.PreconditionFailed, LoggingConstants.Severity.Significant);
            }

            // Parse database connection string to fetch connection properties
            int dataSourceStartIndex = databaseConnectionString.IndexOf("'");
            int dataSourceEndIndex = databaseConnectionString.Length - 1;
            string parsedConnectionString = databaseConnectionString.Substring(dataSourceStartIndex + 1, dataSourceEndIndex - dataSourceStartIndex - 1);

            SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(parsedConnectionString);

            DacDeployOptions dacDeployOptions = new DacDeployOptions();
            dacDeployOptions.BlockOnPossibleDataLoss = false;
            
            if (ConfigHelper.HubDevice)
            {
                //// Drops any objects that are present in the target DB schema and not in the source schema (i.e, MLXDatabase project schema)
                //// Care needs to be taken before enabling this flag. CustomProfileFieldMappingID Sequence may get dropped from DB if it has not been added to schema.
                // dacDeployOptions.DropObjectsNotInSource = true;
            }
            
            dacDeployOptions.SqlCommandVariableValues.Add("AdminEmailAddress", adminEmailAddress);
            dacDeployOptions.SqlCommandVariableValues.Add("MlxSqlServicePassword", sqlConnectionStringBuilder.Password);

            //// Connection string contains the credentials for a user with minimum privileges. Substituting with admin userId and password
            sqlConnectionStringBuilder.Password = sqlAdminPassword;
            sqlConnectionStringBuilder.UserID = sqlAdminUsername;

            DacServices dacServices = new DacServices(sqlConnectionStringBuilder.ConnectionString);
            dacServices.Deploy(
                DacPackage.Load(Path.Combine("DatabaseSchema", "MlxDatabase.dacpac")),
                sqlConnectionStringBuilder.InitialCatalog, 
                true, 
                dacDeployOptions);
        }
    }
}
