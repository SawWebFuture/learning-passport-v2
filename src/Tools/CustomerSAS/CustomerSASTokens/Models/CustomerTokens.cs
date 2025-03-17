// ***********************************************************************
// <copyright file="CustomerTokens.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace CustomerSASTokens.Models
{
    /// <summary>
    /// Class Customer Tokens
    /// </summary>
    public class CustomerTokens
    {
        /// <summary>
        /// Gets or sets the Customer GUID
        /// </summary>
        public string CustomerGUID { get; set; }

        /// <summary>
        /// Gets or sets the Telemetry Token
        /// </summary>
        public string TelemetryToken { get; set; }

        /// <summary>
        /// Gets or sets the Diagnostics Token
        /// </summary>
        public string DiagnosticsToken { get; set; }
    }
}