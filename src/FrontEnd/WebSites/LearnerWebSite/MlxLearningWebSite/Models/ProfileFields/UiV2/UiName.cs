// <copyright file="UiName.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.ProfileFields.UiV2
{
    using Microsoft.Learning.Mlx.Models.ProfileFields;

    using Newtonsoft.Json;

    /// <summary>
    /// ProfileFieldName presents all the localized values of profile field name.
    /// </summary>
    public class UiName
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UiName"/> class.
        /// </summary>
        public UiName()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UiName"/> class.
        /// </summary>
        /// <param name="name">Service layer Name.</param>
        public UiName(Name name)
        {
            this.LanguageCode = name.LanguageCode;
            this.Value = name.Value;
            this.IsDefault = name.IsDefault;
        }

        /// <summary>
        /// Gets or sets the Possible values
        /// </summary>
        [JsonRequired]
        [JsonProperty("LanguageCode")]
        public string LanguageCode { get; set; }

        /// <summary>
        /// Gets or sets the Possible values
        /// </summary>
        [JsonRequired]
        [JsonProperty("Value")]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the Possible values
        /// </summary>
        [JsonProperty("IsDefault")]
        public bool IsDefault { get; set; }
    }
}
