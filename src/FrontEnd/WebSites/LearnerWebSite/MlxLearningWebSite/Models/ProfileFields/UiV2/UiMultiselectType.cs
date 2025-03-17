// <copyright file="UiMultiselectType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.ProfileFields.UiV2
{
    using System.Collections.Generic;

    using Microsoft.Learning.Mlx.Models.ProfileFields;

    using Newtonsoft.Json;

    /// <summary>
    /// MultiselectType represents multi select profile field type.
    /// </summary>
    public class UiMultiselectType : UiSelectType
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UiMultiselectType"/> class.
        /// </summary>
        public UiMultiselectType()
        {
            this.Type = ProfileFieldTypes.MultiselectType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UiMultiselectType"/> class.
        /// </summary>
        /// <param name="multiselectType">Service layer MultiselectType.</param>
        /// <param name="optionsLimit">Number of option to be returned in UI object.</param>
        public UiMultiselectType(MultiselectType multiselectType, int optionsLimit)
            : base(multiselectType, optionsLimit)
        {
            this.Type = ProfileFieldTypes.MultiselectType;
            this.DefaultValues = multiselectType.DefaultValues;
        }

        /// <summary>
        /// Gets or sets the default values.
        /// </summary>
        [JsonProperty("DefaultValues")]
        public List<string> DefaultValues { get; set; }
    }
}