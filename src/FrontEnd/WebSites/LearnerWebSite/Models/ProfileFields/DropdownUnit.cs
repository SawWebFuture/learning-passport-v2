// <copyright file="DropdownUnit.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.ProfileFields
{
    using Newtonsoft.Json;

    /// <summary>
    /// DropdownUnit represents dropdown profile field unit.
    /// DropdownType + Value property.
    /// </summary>
    public class DropdownUnit : DropdownType
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DropdownUnit"/> class.
        /// </summary>
        public DropdownUnit()
        {
            this.Type = ProfileFieldTypes.DropdownUnit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DropdownUnit"/> class.
        /// </summary>
        public DropdownUnit(DropdownType ddt, string value = null)
            : base(ddt)
        {
            this.Type = ProfileFieldTypes.DropdownUnit;
            this.Value = value;
        }

        /// <summary>
        /// Gets or sets the user selected value.
        /// </summary>
        [JsonProperty("value")]
        public string Value { get; set; }
    }
}
