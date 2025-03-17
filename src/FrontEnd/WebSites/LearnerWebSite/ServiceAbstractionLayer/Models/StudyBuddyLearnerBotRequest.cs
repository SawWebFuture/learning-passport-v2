//-------------------------------------------------------------------------------------
// <copyright file="StudyBuddyLearnerBotRequest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Request body model for StudyBuddyLearnerBot endpoint
    /// </summary>
    public class StudyBuddyLearnerBotRequest
    {
        /// <summary>
        /// Gets or sets the query.
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        [JsonProperty(PropertyName = "Query", Required = Required.Always)]
        public string Query { get; set; }

        /// <summary>
        /// Gets or sets the chat history.
        /// </summary>
        /// <value>
        /// The chat history.
        /// </value>
        [JsonProperty(PropertyName = "ChatHistory")]
        public List<string> ChatHistory { get; set; }
    }
}
