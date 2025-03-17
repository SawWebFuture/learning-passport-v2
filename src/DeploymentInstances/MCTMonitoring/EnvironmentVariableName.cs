// <copyright file="EnvironmentVariableName.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring
{
    /// <summary>
    /// EnvironmentVariableName contains names of the configuration properties.
    /// </summary>
    public class EnvironmentVariableName
    {
        // Function App

        /// <summary>
        /// FunctionApp subscriptionId.
        /// </summary>
        public const string FunctionAppSubscriptionId = "FunctionAppSubscriptionId";

        /// <summary>
        /// FunctionApp resource group name.
        /// </summary>
        public const string FunctionAppResourceGroupName = "FunctionAppResourceGroupName";

        /// <summary>
        /// FunctionApp name.
        /// </summary>
        public const string FunctionAppName = "FunctionAppName";

        // EventHub

        /// <summary>
        /// Event hub connection string environment variable name.
        /// </summary>
        public const string EventHubConnectionStringName = "EventHubConnectionString";

        // IcM Connector

        /// <summary>
        /// IcM service endpoint environment variable name.
        /// </summary>
        public const string IcMUri = "IcmConnectorUri";

        /// <summary>
        /// MCT IcM connector name environment variable name.
        /// </summary>
        public const string IcMConnectorId = "IcmConnectorId";

        /// <summary>
        /// MCT IcM connector id environment variable name.
        /// </summary>
        public const string IcMConnectorName = "IcmConnectorName";

        /// <summary>
        /// IcM connector certificate name stored in key vault environment variable name.
        /// </summary>
        public const string IcMConnectorCertificateName = "IcmConnectorCertificateName";

        /// <summary>
        /// Email Id of the team to whom IcMs will alert email will be sent.
        /// </summary>
        public const string IcmTeamEmailId = "IcmTeamEmailId";

        // KeyVault

        /// <summary>
        /// KeyVault uri environment variable name.
        /// </summary>
        public const string KeyVaultUri = "KeyVaultUri";

        // Kusto

        /// <summary>
        /// MCT kusto cluster uri environment variable name.
        /// </summary>
        public const string DataExplorerUri = "DataExplorerUri";

        /// <summary>
        /// MCT kusto database name environment variable name.
        /// </summary>
        public const string DataExplorerDatabaseName = "DataExplorerDatabaseName";

        /// <summary>
        /// Kusto table name where extended alerts are stored environment variable name.
        /// </summary>
        public const string DataExplorerExtendedAlertTableName = "DataExplorerExtendedAlertTableName";
    }
}
