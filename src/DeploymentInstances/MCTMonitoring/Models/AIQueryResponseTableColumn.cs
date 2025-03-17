// ***********************************************************************
// <copyright file="AIQueryResponseTableColumn.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MCTMonitoring.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// Model class representing a column for the table in AI's query response
    /// </summary>
    public class AIQueryResponseTableColumn
    {
        /// <summary>
        /// Gets or sets the name of the column
        /// </summary>
        [JsonProperty(PropertyName = "name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the data type for the column
        /// </summary>
        [JsonProperty(PropertyName = "type")]
        public string Type { get; set; }
    }
}