// <copyright file="UiErrorMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.ProfileFields.UiV2
{
    using Microsoft.Learning.Mlx.Models.ProfileFields;

    using Newtonsoft.Json;

    /// <summary>
    /// ErrorMessage localized validation error message
    /// </summary>
    public class UiErrorMessage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UiErrorMessage"/> class.
        /// </summary>
        public UiErrorMessage()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UiErrorMessage"/> class.
        /// </summary>
        /// <param name="errorMessage">Service layer ErrorMessage.</param>
        public UiErrorMessage(ErrorMessage errorMessage)
        {
            this.LanguageCode = errorMessage.LanguageCode;
            this.Description = errorMessage.Description;
            this.Value = errorMessage.Value;
        }

        /// <summary>
        /// Gets or sets the Possible values
        /// </summary>
        [JsonProperty("LanguageCode")]
        public string LanguageCode { get; set; }

        /// <summary>
        /// Gets or sets the validation description.
        /// </summary>
        [JsonProperty("Description")]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the Possible values
        /// </summary>
        [JsonProperty("Value")]
        public string Value { get; set; }
    }
}
