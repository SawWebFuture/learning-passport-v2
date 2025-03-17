// <copyright file="ErrorMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.ProfileFields
{
    using Newtonsoft.Json;

    /// <summary>
    /// ErrorMessage localized validation error message
    /// </summary>
    public class ErrorMessage
    {
        /// <summary>
        /// Gets or sets the Possible values
        /// </summary>
        [JsonProperty("languageCode")]
        public string LanguageCode { get; set; }

        /// <summary>
        /// Gets or sets the validation description.
        /// </summary>
        [JsonProperty("description")]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the Possible values
        /// </summary>
        [JsonProperty("value")]
        public string Value { get; set; }
    }
}
