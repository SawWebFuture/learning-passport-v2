// <copyright file="ValidationLogic.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.ProfileFields
{
    using System.Collections.Generic;

    using Newtonsoft.Json;

    /// <summary>
    /// Validation contains regex to validate the value passed by user.
    /// Also contains localized error message set by the admin to be displayed in case validation fails.
    /// </summary>
    public class ValidationLogic
    {
        /// <summary>
        /// Gets or sets the Possible values
        /// </summary>
        [JsonProperty("regex")]
        public string Regex { get; set; }

        /// <summary>
        /// Gets or sets the Possible values
        /// </summary>
        [JsonProperty("errorMessage")]
        public List<ErrorMessage> ErrorMessages { get; set; }

        /// <summary>
        /// Gets or sets The top level association value
        /// </summary>
        [JsonProperty("associationValue")]
        public string AssociationValue { get; set; }
    }
}
