// ***********************************************************************
// <copyright file="ConfigurationEntity.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Telemetry
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Configuration Entity
    /// </summary>
    public class ConfigurationEntity
    {
        /// <summary>
        /// Gets or sets the Expiry time for the token
        /// </summary>
        public int TokenExpiryTimeInDays { get; set; }

        /// <summary>
        /// Gets or sets the String Array of customer names
        /// </summary>
        public JArray Customers { get; set; }
    }
}
