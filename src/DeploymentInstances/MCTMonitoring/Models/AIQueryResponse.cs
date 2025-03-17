// ***********************************************************************
// <copyright file="AIQueryResponse.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MCTMonitoring.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Model class representing AI's query response
    /// </summary>
    public class AIQueryResponse
    {
        /// <summary>
        /// Gets or sets the list of tables in the query response
        /// </summary>
        [JsonProperty(PropertyName = "tables")]
        public List<AIQueryResponseTable> Tables { get; set; }
    }
}
