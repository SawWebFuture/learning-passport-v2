// <copyright file="UiTextfieldUnit.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.ProfileFields.UiV2
{
    using Microsoft.Learning.Mlx.Models.ProfileFields;

    using Newtonsoft.Json;

    /// <summary>
    /// <see cref="UiTextfieldType"/> represents text field profile field unit.
    /// <see cref="UiTextfieldType"/> + Value property.
    /// </summary>
    public class UiTextfieldUnit : UiTextfieldType
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UiTextfieldUnit"/> class.
        /// </summary>
        public UiTextfieldUnit()
        {
            this.Type = ProfileFieldTypes.TextfieldUnit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UiTextfieldUnit"/> class.
        /// </summary>
        /// <param name="textfieldUnit">Service layer TextfieldUnit.</param>
        public UiTextfieldUnit(TextfieldUnit textfieldUnit)
            : base(textfieldUnit)
        {
            this.Type = ProfileFieldTypes.TextfieldUnit;
            this.Value = textfieldUnit.Value;
        }

        /// <summary>
        /// Gets or sets the user entered value.
        /// </summary>
        [JsonProperty("Value")]
        public string Value { get; set; }
    }
}