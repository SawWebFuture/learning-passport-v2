// ***********************************************************************
// <copyright file="OAIResponseChoices.cs" company="Microsoft Corporation">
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
    /// Data holder for parsing the response choices
    /// </summary>
    public class OAIResponseChoices
    {
        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text
        /// </value>
        [JsonProperty(PropertyName = "text", Required = Required.Always)]
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets the index.
        /// </summary>
        /// <value>
        /// The index
        /// </value>
        [JsonProperty(PropertyName = "index", Required = Required.Always)]
        public int Index { get; set; }

        /// <summary>
        /// Gets or sets the logprobs.
        /// </summary>
        /// <value>
        /// The logprobs
        /// </value>
        [JsonProperty(PropertyName = "logprobs", NullValueHandling = NullValueHandling.Ignore)]
        public string LogProbs { get; set; }
    }
}