// <copyright file="UiDropdownType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.ProfileFields.UiV2
{
    using Microsoft.Learning.Mlx.Models.ProfileFields;

    using Newtonsoft.Json;

    /// <summary>
    /// DropdownType represents dropdown profile field type.
    /// </summary>
    public class UiDropdownType : UiSelectType
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UiDropdownType"/> class.
        /// </summary>
        public UiDropdownType()
        {
            this.Type = ProfileFieldTypes.DropdownType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UiDropdownType"/> class.
        /// </summary>
        /// <param name="dropdownType">Service layer DropdownType.</param>
        /// <param name="optionsLimit">Number of option to be returned in UI object.</param>
        public UiDropdownType(DropdownType dropdownType, int optionsLimit)
            : base(dropdownType, optionsLimit)
        {
            this.Type = ProfileFieldTypes.DropdownType;
            this.DefaultValue = dropdownType.DefaultValue;
        }

        /// <summary>
        /// Gets or sets the default value.
        /// </summary>
        [JsonProperty("DefaultValue")]
        public string DefaultValue { get; set; }
    }
}