// <copyright file="SmartGroupRectifierDTO.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace SmartGroupMembershipRectifierWebjob
{
    using Newtonsoft.Json;

    /// <summary>
    /// Smart group data rectification class
    /// </summary>
    public class SmartGroupRectifierDTO
    {
        /// <summary>
        /// Gets or sets the start user Id
        /// </summary>
        [JsonProperty("startUserId")]
        [JsonRequired]
        public int StartUserId { get; set; }

        /// <summary>
        /// Gets or sets the end user Id
        /// </summary>
        [JsonProperty("endUserId")]
        [JsonRequired]
        public int EndUserId { get; set; }

        /// <summary>
        /// Gets or sets the concurrency
        [JsonProperty("concurrency")]
        [JsonRequired]
        public int Concurrency { get; set; }

        /// <summary>
        /// Gets or sets the concurrency
        [JsonProperty("command")]
        [JsonRequired]
        public CommandType Command { get; set; }
    }
}
