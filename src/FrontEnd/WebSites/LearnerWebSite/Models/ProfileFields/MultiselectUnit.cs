// <copyright file="MultiselectUnit.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.ProfileFields
{
    using System.Collections.Generic;

    using Newtonsoft.Json;

    /// <summary>
    /// Multiselect represents multi select profile field unit.
    /// MultiselectType + Values property.
    /// </summary>
    public class MultiselectUnit : MultiselectType
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MultiselectUnit"/> class.
        /// </summary>
        public MultiselectUnit()
        {
            this.Type = ProfileFieldTypes.MultiselectUnit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MultiselectUnit"/> class.
        /// </summary>
        public MultiselectUnit(MultiselectType mst, List<string> values = null)
            : base(mst)
        {
            this.Type = ProfileFieldTypes.MultiselectUnit;
            this.Values = values;
        }

        /// <summary>
        /// Gets or sets the user selected values.
        /// </summary>
        [JsonProperty("values")]
        public List<string> Values { get; set; }
    }
}