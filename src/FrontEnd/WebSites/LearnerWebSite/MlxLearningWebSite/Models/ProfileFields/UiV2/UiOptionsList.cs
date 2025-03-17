// <copyright file="UiOptionsList.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.ProfileFields.UiV2
{
    using System.Collections.Generic;

    using Newtonsoft.Json;

    /// <summary>
    /// List of SelectType ProfileField options.
    /// </summary>
    public class UiOptionsList
    {
        /// <summary>
        /// List of options.
        /// </summary>
        [JsonProperty("Value")]
        public List<string> Value { get; set; }

        /// <summary>
        /// Link to retrieve next set of options.
        /// </summary>
        [JsonProperty("NextPageLink")]
        public string NextPageLink { get; set; }
    }
}
