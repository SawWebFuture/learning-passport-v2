// <copyright file="Name.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.ProfileFields
{
    using Newtonsoft.Json;

    /// <summary>
    /// ProfileFieldName presents all the localized values of profile field name.
    /// </summary>
    public class Name
    {
        /// <summary>
        /// Gets or sets the Possible values
        /// </summary>
        [JsonRequired]
        [JsonProperty("languageCode")]
        public string LanguageCode { get; set; }

        /// <summary>
        /// Gets or sets the Possible values
        /// </summary>
        [JsonRequired]
        [JsonProperty("value")]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the Possible values
        /// </summary>
        [JsonProperty("isDefault")]
        public bool IsDefault { get; set; }
    }
}
