// <copyright file="TextFieldType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.ProfileFields
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.RegularExpressions;

    using Newtonsoft.Json;

    /// <summary>
    /// <see cref="TextfieldType"/> represents text field profile field type.
    /// </summary>
    public class TextfieldType : ProfileField
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TextfieldType"/> class.
        /// </summary>
        public TextfieldType()
        {
            this.Type = ProfileFieldTypes.TextfieldType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TextfieldType"/> class.
        /// </summary>
        public TextfieldType(TextfieldType tft)
            : base(tft)
        {
            this.Type = ProfileFieldTypes.TextfieldType;
            this.DefaultValue = tft.DefaultValue;
            this.ValidationLogic = tft.ValidationLogic;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TextfieldType"/> class.
        /// </summary>
        public TextfieldType(DBProfileField oldTFT, string defaultLanguageCode)
            : base(oldTFT, defaultLanguageCode)
        {
            this.Type = ProfileFieldTypes.TextfieldType;
        }

        /// <summary>
        /// Gets or sets the default value.
        /// </summary>
        [JsonProperty("defaultValue")]
        public string DefaultValue { get; set; }

        /// <summary>
        /// Gets or sets the Validation logic
        /// </summary>
        [JsonProperty("validationLogic")]
        public List<ValidationLogic> ValidationLogic { get; set; }

        /// <summary>
        /// Creates shallow copy of current object.
        /// </summary>
        /// <returns>Cloned TextfieldType object.</returns>
        public TextfieldType Shallowcopy()
        {
            return (TextfieldType)this.MemberwiseClone();
        }

        /// <summary>
        /// Check if a given value passes text fields type validation criteria.
        /// </summary>
        /// <param name="value">Value to be tested.</param>
        /// <param name="associationValue">The value selected for top level profile field</param>
        public void ValidateValue(string value, string associationValue = default)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new Exception("Empty value passed.");
            }

            if (this.ValidationLogic != null)
            {
                var validationLogic = this.ValidationLogic.FirstOrDefault(v => v.AssociationValue == associationValue);
                if (validationLogic != null && !string.IsNullOrEmpty(validationLogic.Regex))
                {
                    // Run validation regex.
                    if (!Regex.Match(value, validationLogic.Regex).Success)
                    {
                        throw new Exception(string.Format("Value: '{0}' does not match with regex '{1}'.", value, validationLogic.Regex));
                    }
                }
            }
        }
    }
}
