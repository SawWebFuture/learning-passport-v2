// <copyright file="UiMultiselectUnit.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.ProfileFields.UiV2
{
    using System.Collections.Generic;

    using Microsoft.Learning.Mlx.Models.ProfileFields;

    using Newtonsoft.Json;

    /// <summary>
    /// MultiselectUnit represents multi select profile field unit.
    /// MultiselectType + Values property.
    /// </summary>
    public class UiMultiselectUnit : UiMultiselectType
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UiMultiselectUnit"/> class.
        /// </summary>
        public UiMultiselectUnit()
        {
            this.Type = ProfileFieldTypes.MultiselectUnit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UiMultiselectUnit"/> class.
        /// </summary>
        /// <param name="multiselectUnit">Service layer MultiselectUnit.</param>
        /// <param name="optionsLimit">Number of option to be returned in UI object.</param>
        public UiMultiselectUnit(MultiselectUnit multiselectUnit, int optionsLimit)
            : base(multiselectUnit, optionsLimit)
        {
            this.Type = ProfileFieldTypes.MultiselectUnit;
            this.Values = multiselectUnit.Values;
        }

        /// <summary>
        /// Gets or sets the default values.
        /// </summary>
        [JsonProperty("Values")]
        public List<string> Values { get; set; }
    }
}