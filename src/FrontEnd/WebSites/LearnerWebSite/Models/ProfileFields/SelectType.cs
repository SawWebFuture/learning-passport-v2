// <copyright file="SelectType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.ProfileFields
{
    using System;
    using System.Collections.Generic;

    using Newtonsoft.Json;

    using rm.Trie;

    /// <summary>
    /// SelectType contains properties common to all the select type profile fields.
    /// Eg: Dropdown, Multiselect
    /// </summary>
    public abstract class SelectType : ProfileField
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SelectType"/> class.
        /// </summary>
        public SelectType()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SelectType"/> class.
        /// </summary>
        /// <param name="st">SelectType object.</param>
        public SelectType(SelectType st)
            : base(st)
        {
            this.PossibleValuesFileUri = st.PossibleValuesFileUri;
            this.PossibleValues = st.PossibleValues;
            this.OptionsTrieMap = st.OptionsTrieMap;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SelectType"/> class.
        /// This is needed for first time migration of v1 profile fields.
        /// </summary>
        public SelectType(DBProfileField v1PF, string defaultLanguageCode)
            : base(v1PF, defaultLanguageCode)
        {            
            this.PossibleValues = new List<Option>();
            foreach (var value in v1PF.PossibleValues)
            {
                this.PossibleValues.Add(new Option
                {
                    Value = value,
                    AssociationValue = null
                });
            }
        }

        /// <summary>
        /// Gets or sets all the possible values file uri.
        /// </summary>
        [JsonProperty("possibleValuesFileUri")]
        public string PossibleValuesFileUri { get; set; }

        /// <summary>
        /// Gets or sets all the possible values.
        /// </summary>
        [JsonProperty("possibleValues")]
        public List<Option> PossibleValues { get; set; }

        /// <summary>
        /// TrieMapof options. Created for quick search, contains and collision detection.
        /// WARNING: ITrieMap is not thread safe, this will work in our case since we will set it once and do only read operations on it.
        /// To be used in service layer.
        /// </summary>
        [JsonIgnore]
        public ITrieMap<Option> OptionsTrieMap { get; set; }
    }
}
