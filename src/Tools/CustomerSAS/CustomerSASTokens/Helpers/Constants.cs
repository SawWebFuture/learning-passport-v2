// ***********************************************************************
// <copyright file="Constants.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace CustomerSASTokens.Helpers
{
    /// <summary>
    /// Class Constants
    /// </summary>
    public class Constants
    {
        /// <summary>
        /// Gets or sets the resource name for Key Vault.
        /// </summary>
        public const string KeyVaultResource = "https://vault.azure.net";

        /// <summary>
        /// Gets or sets the endpoint for MSI token
        /// </summary>
        public const string MSITokenEndpoint = "{0}?resource={1}&api-version=2017-09-01";

        /// <summary>
        /// Gets or sets the endpoint for obtaining Key Vault's secrets
        /// </summary>
        /// <value>The secret's endpoint for Key Vault.</value>
        public const string KeyVaultSecretsEndpoint = "{0}?api-version=2016-10-01";

        /// <summary>
        /// Enumeration Resource Type
        /// </summary>
        public enum ResourceType
        {
            /// <summary>
            /// Key Vault Resource Type
            /// </summary>
            KeyVault
        }

        /// <summary>
        /// Severity of system failures and exceptions
        /// </summary>
        public enum Severity
        {
            /// <summary>
            /// Catastrophic failure
            /// </summary>
            Catastrophic = 1,

            /// <summary>
            /// Critical failure
            /// </summary>
            Critical = 2,

            /// <summary>
            /// Significant failure
            /// </summary>
            Significant = 3,

            /// <summary>
            /// Ordinary Failure
            /// </summary>
            Ordinary = 4,

            /// <summary>
            /// Minor failure
            /// </summary>
            Minor = 5,

            /// <summary>
            /// Default severity value
            /// </summary>
            Missing = 6
        }
    }
}