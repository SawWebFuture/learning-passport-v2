// <copyright file="DropdownType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.ProfileFields
{
    using System;

    using Newtonsoft.Json;

    /// <summary>
    /// DropdownType represents dropdown profile field type.
    /// </summary>
    public class DropdownType : SelectType
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DropdownType"/> class.
        /// </summary>
        public DropdownType()
        {
            this.Type = ProfileFieldTypes.DropdownType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DropdownType"/> class.
        /// </summary>
        public DropdownType(DropdownType ddt)
            : base(ddt)
        {
            this.Type = ProfileFieldTypes.DropdownType;
            this.DefaultValue = ddt.DefaultValue;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DropdownType"/> class.
        /// </summary>
        public DropdownType(DBProfileField oldTFT, string defaultLanguageCode)
            : base(oldTFT, defaultLanguageCode)
        {
            this.Type = ProfileFieldTypes.DropdownType;
        }

        /// <summary>
        /// Gets or sets the default value.
        /// </summary>
        [JsonProperty("defaultValue")]
        public string DefaultValue { get; set; }

        /// <summary>
        /// Creates shallow copy of current object.
        /// </summary>
        /// <returns>Cloned TextfieldType object.</returns>
        public DropdownType Shallowcopy()
        {
            return (DropdownType)this.MemberwiseClone();
        }

        /// <summary>
        /// Check if a value passes drop down fields type validation criteria.
        /// </summary>
        /// <param name="value">Value to be tested.</param>
        /// <param name="associationValue">The top level association value</param>
        public void ValidateValue(string value, string associationValue = default)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new Exception("Empty value passed.");
            }

            if (this.OptionsTrieMap != null)
            {
                // check if the value specified is valid
                if (!this.OptionsTrieMap.HasKey(value.ToLower()))
                {
                    throw new Exception(string.Format("Value: '{0}' is not one of the possible options.", value));
                }
                
                // check if the association value of the value specified is valid
                if (this.OptionsTrieMap.ValueBy(value.ToLower()).AssociationValue != associationValue)
                {
                    throw new Exception(string.Format("The association value of '{0}' does not match", value));
                }
            }
            else
            {
                throw new Exception(string.Format("Missing OptionsTrieMap for custom profile field id: {0}, name: {1}", this.MappingId, this.GetDefaultName()));
            }
        }
    }
}
