// ***********************************************************************
// <copyright file="Constants.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace GenerateSASToken.Utilities
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Constants for the Application
    /// </summary>
    public static class Constants
    {
        /// <summary>
        /// Gets or sets the Storage Access Policy Duration in days
        /// </summary>
        public const int StorageAccessPolicyDuration = 365;

        /// <summary>
        /// Gets or sets the Table name for Customer Details table
        /// </summary>
        public const string CustomerDetailsTable = "CustomerDetails";

        /// <summary>
        /// Gets or sets the Table name for telemetry table
        /// </summary>
        public const string TelemetryTableName = "TelemetryData";

        /// <summary>
        /// Gets or sets the Table name for logs table
        /// </summary>
        public const string LogsTableName = "Logs";

        /// <summary>
        /// Gets or sets the Table name for error traces
        /// </summary>
        public const string ErrorTracesTableName = "ErrorTraces";

        /// <summary>
        /// Gets or sets the Customer Name Field Name
        /// </summary>
        public const string CustomerDataFieldName = "CustomerName";

        /// <summary>
        /// Gets or sets the Customer Id Field Name
        /// </summary>
        public const string CustomerIdFieldName = "CustomerId";
    }
}