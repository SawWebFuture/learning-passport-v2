// ***********************************************************************
// <copyright file="AIQueryResponseTable.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MCTMonitoring.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Model class representing a table in AI's query response
    /// </summary>
    public class AIQueryResponseTable
    {
        /// <summary>
        /// Gets or sets the name of the table
        /// </summary>
        [JsonProperty(PropertyName = "name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the list of columns belonging to the table
        /// </summary>
        [JsonProperty(PropertyName = "columns")]
        public List<AIQueryResponseTableColumn> Columns { get; set; }

        /// <summary>
        /// Gets or sets the list of table rows
        /// </summary>
        [JsonProperty(PropertyName = "rows")]
        public List<List<object>> Rows { get; set; }
    }
}