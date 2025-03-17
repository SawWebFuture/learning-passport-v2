// ***********************************************************************
// <copyright file="ManagedApplications.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.ManagedApplication
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Class ManagedApplications
    /// </summary>
    public class ManagedApplications
    {
        /// <summary>
        /// Gets or sets the list of managed applications
        /// </summary>
        [JsonProperty(PropertyName = "value", Required = Required.Always)]
        public List<ManagedApplication> Applications { get; set; }
    }
}
