// <copyright file="StandardFormat.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using Newtonsoft.Json;

namespace Microsoft.Learning.Mlx.Models.ProfileFields
{
    /// <summary>
    /// Supported format and its validation regex.
    /// </summary>
    public class StandardFormat
    {
        /// <summary>
        /// Supported format.
        /// </summary>
        [JsonProperty("format")]
        public string Format { get; set; }

        /// <summary>
        /// Format validation regex.
        /// </summary>
        [JsonProperty("validationRegex")]
        public string ValidationRegex { get; set; }
    }
}
