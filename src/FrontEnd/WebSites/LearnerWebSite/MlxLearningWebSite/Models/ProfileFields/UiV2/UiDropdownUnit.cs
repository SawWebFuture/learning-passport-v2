// <copyright file="UiDropdownUnit.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.ProfileFields.UiV2
{
    using Microsoft.Learning.Mlx.Models.ProfileFields;

    using Newtonsoft.Json;

    /// <summary>
    /// DropdownUnit represents dropdown profile field unit.
    /// DropdownType + Value property.
    /// </summary>
    public class UiDropdownUnit : UiDropdownType
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UiDropdownUnit"/> class.
        /// </summary>
        public UiDropdownUnit()
        {
            this.Type = ProfileFieldTypes.DropdownUnit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UiDropdownUnit"/> class.
        /// </summary>
        /// <param name="dropdownUnit">Service layer DropdownUnit.</param>
        /// <param name="optionsLimit">Number of option to be returned in UI object.</param>
        public UiDropdownUnit(DropdownUnit dropdownUnit, int optionsLimit)
            : base(dropdownUnit, optionsLimit)
        {
            this.Type = ProfileFieldTypes.DropdownUnit;
            this.Value = dropdownUnit.Value;
        }

        /// <summary>
        /// Gets or sets the user selected value.
        /// </summary>
        [JsonProperty("Value")]
        public string Value { get; set; }
    }
}