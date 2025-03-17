// <copyright file="UiStandardFormat.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using Newtonsoft.Json;

namespace Microsoft.Learning.Mlx.FrontEnd.Models.ProfileFields.UiV2
{
    /// <summary>
    /// Supported format and its validation regex.
    /// </summary>
    public class UiStandardFormat
    {
        /// <summary>
        /// Supported format.
        /// </summary>
        [JsonProperty("Format")]
        public string Format { get; set; }

        /// <summary>
        /// Format validation regex.
        /// </summary>
        [JsonProperty("ValidationRegex")]
        public string ValidationRegex { get; set; }
    }
}
