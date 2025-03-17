// ***********************************************************************
// <copyright file="OAIResponseUsage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models 
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Data holder for parsing quiz response usage
    /// </summary>
    public class OAIResponseUsage 
    {
        /// <summary>
        /// Gets or sets the completion_tokens.
        /// </summary>
        /// <value>
        /// The completion_tokens
        /// </value>
        [JsonProperty(PropertyName = "completion_tokens", Required = Required.Always)]
        public int CompletionTokens { get; set; }

        /// <summary>
        /// Gets or sets the prompt_tokens.
        /// </summary>
        /// <value>
        /// The prompt_tokens
        /// </value>
        [JsonProperty(PropertyName = "prompt_tokens", Required = Required.Always)]
        public int PromptTokens { get; set; }

        /// <summary>
        /// Gets or sets the total_tokens.
        /// </summary>
        /// <value>
        /// The total_tokens
        /// </value>
        [JsonProperty(PropertyName = "total_tokens", Required = Required.Always)]
        public int TotalTokens { get; set; }
    }
}