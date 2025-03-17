// <copyright file="UIValidationLogic.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.ProfileFields.UiV2
{
    using System.Collections.Generic;

    using Microsoft.Learning.Mlx.Models.ProfileFields;

    using Newtonsoft.Json;

    /// <summary>
    /// Validation contains regex to validate the value passed by user.
    /// Also contains localized error message set by the admin to be displayed in case validation fails.
    /// </summary>
    public class UIValidationLogic
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UIValidationLogic"/> class.
        /// </summary>
        public UIValidationLogic()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UIValidationLogic"/> class.
        /// </summary>
        /// <param name="validationLogic">Service layer ValidationLogic.</param>
        public UIValidationLogic(ValidationLogic validationLogic)
        {
            this.Regex = validationLogic.Regex;
            this.AssociationValue = validationLogic.AssociationValue;

            CopyErrorMessages(validationLogic.ErrorMessages);
        }

        /// <summary>
        /// Gets or sets the Possible values
        /// </summary>
        [JsonProperty("Regex")]
        public string Regex { get; set; }

        /// <summary>
        /// Gets or sets the Possible values
        /// </summary>
        [JsonProperty("ErrorMessage")]
        public List<UiErrorMessage> ErrorMessages { get; set; }

        /// <summary>
        /// Gets or sets The top level association value
        /// </summary>
        [JsonProperty("AssociationValue")]
        public string AssociationValue { get; set; }

        private void CopyErrorMessages(List<ErrorMessage> errorMessages)
        {
            if (errorMessages == null)
            {
                return;
            }

            this.ErrorMessages = new List<UiErrorMessage>();
            foreach (var errMsg in errorMessages)
            {
                ErrorMessages.Add(new UiErrorMessage(errMsg));
            }
        }
    }
}
