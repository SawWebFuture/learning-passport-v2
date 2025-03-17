// ***********************************************************************
// <copyright file="OAIQuizRequest.cs" company="Microsoft Corporation">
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
    /// Data holder for sending quiz request
    /// </summary>
    public class OAIQuizRequest 
    {
        /// <summary>
        /// Gets or sets the prompt.
        /// </summary>
        /// <value>
        /// The prompt
        /// </value>
        [JsonProperty(PropertyName = "prompt", Required = Required.Always)]
        public string Prompt { get; set; }

        /// <summary>
        /// Gets or sets the temperature.
        /// </summary>
        /// <value>
        /// The temperature
        /// </value>
        [JsonProperty(PropertyName = "temperature", Required = Required.Always)]
        public float Temperature { get; set; }

        /// <summary>
        /// Gets or sets the top_p.
        /// </summary>
        /// <value>
        /// The top_p
        /// </value>
        [JsonProperty(PropertyName = "top_p", Required = Required.Always)]
        public float TopP { get; set; }

        /// <summary>
        /// Gets or sets the frequency_penalty.
        /// </summary>
        /// <value>
        /// The frequency_penalty
        /// </value>
        [JsonProperty(PropertyName = "frequency_penalty", Required = Required.Always)]
        public int FrequencyPenalty { get; set; }

        /// <summary>
        /// Gets or sets the presence_penalty.
        /// </summary>
        /// <value>
        /// The presence_penalty
        /// </value>
        [JsonProperty(PropertyName = "presence_penalty", Required = Required.Always)]
        public int PresencePenalty { get; set; }

        /// <summary>
        /// Gets or sets the stop parameter.
        /// </summary>
        /// <value>
        /// The stop parameter
        /// </value>
        [JsonProperty(PropertyName = "stop", Required = Required.Always)]
        public List<string> Stop { get; set; }

        /// <summary>
        /// Gets or sets the max_tokens.
        /// </summary>
        /// <value>
        /// The max_tokens
        /// </value>
        [JsonProperty(PropertyName = "max_tokens", Required = Required.Always)]
        public int MaxTokens { get; set; }
    }
}