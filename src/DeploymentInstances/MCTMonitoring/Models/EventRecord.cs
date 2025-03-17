// ***********************************************************************
// <copyright file="EventRecord.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MCTMonitoring.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Model class representing a column for the table in AI's query response
    /// </summary>
    public class EventRecord
    {
        /// <summary>
        /// Gets or sets the event records
        /// </summary>
        [JsonProperty(PropertyName = "records")]
        public List<object> Records { get; set; }
    }
}