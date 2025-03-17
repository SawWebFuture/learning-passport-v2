// <copyright file="ListOptions.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.ProfileFields
{
    using System.Collections.Generic;

    using Newtonsoft.Json;

    /// <summary>
    /// List of SelectType ProfileField options.
    /// </summary>
    public class ListOptions
    {
        /// <summary>
        /// List of options.
        /// </summary>
        [JsonProperty("value")]
        public List<string> Value { get; set; }

        /// <summary>
        /// Link to retrieve next set of options.
        /// </summary>
        [JsonProperty("nextPageLink")]
        public string NextPageLink { get; set; }
    }
}
