// <copyright file="UiTextfieldType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.ProfileFields.UiV2
{
    using System.Collections.Generic;

    using Microsoft.Learning.Mlx.Models.ProfileFields;
    
    using Newtonsoft.Json;

    /// <summary>
    /// <see cref="UiTextfieldType"/> represents text field profile field type.
    /// </summary>
    public class UiTextfieldType : UiProfileField
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UiTextfieldType"/> class.
        /// </summary>
        public UiTextfieldType()
        {
            this.Type = ProfileFieldTypes.TextfieldType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UiTextfieldType"/> class.
        /// </summary>
        /// <param name="textfieldType">Service layer TextfieldType.</param>
        public UiTextfieldType(TextfieldType textfieldType)
            : base(textfieldType)
        {
            this.Type = ProfileFieldTypes.TextfieldType;
            this.DefaultValue = textfieldType.DefaultValue;

            CopyValidationLogic(textfieldType.ValidationLogic);
        }

        /// <summary>
        /// Gets or sets the default value.
        /// </summary>
        [JsonProperty("DefaultValue")]
        public string DefaultValue { get; set; }

        /// <summary>
        /// Gets or sets the Validation logic
        /// </summary>
        [JsonProperty("ValidationLogic")]
        public List<UIValidationLogic> ValidationLogic { get; set; }

        private void CopyValidationLogic(List<ValidationLogic> validationLogics)
        {
            if (validationLogics == null)
            {
                return;                
            }

            this.ValidationLogic = new List<UIValidationLogic>();
            foreach (var validationLogic in validationLogics)
            {
                this.ValidationLogic.Add(new UIValidationLogic(validationLogic));
            }
        }
    }
}