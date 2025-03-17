// ***********************************************************************
// <copyright file="AIQueryRequest.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MCTMonitoring.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// Class AIQueryRequest
    /// </summary>
    public class AIQueryRequest
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AIQueryRequest"/> class.
        /// </summary>
        /// <param name="query">The query string</param>
        public AIQueryRequest(string query)
        {
            this.Query = query;
        }

        /// <summary>
        /// Gets or sets the application insights query
        /// </summary>
        [JsonProperty(PropertyName = "query")]
        public string Query { get; set; }
    }
}
