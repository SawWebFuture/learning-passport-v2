// <copyright file="TextfieldUnit.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.ProfileFields
{
    using Newtonsoft.Json;

    /// <summary>
    /// <see cref="TextfieldType"/> represents text field profile field unit.
    /// <see cref="TextfieldType"/> + Value property.
    /// </summary>
    public class TextfieldUnit : TextfieldType
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TextfieldUnit"/> class.
        /// </summary>
        public TextfieldUnit()
        {
            this.Type = ProfileFieldTypes.TextfieldUnit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TextfieldUnit"/> class.
        /// </summary>
        public TextfieldUnit(TextfieldType tft, string value = null)
            : base(tft)
        {
            this.Type = ProfileFieldTypes.TextfieldUnit;
            this.Value = value;
        }

        /// <summary>
        /// Gets or sets the default value.
        /// </summary>
        [JsonProperty("value")]
        public string Value { get; set; }
    }
}