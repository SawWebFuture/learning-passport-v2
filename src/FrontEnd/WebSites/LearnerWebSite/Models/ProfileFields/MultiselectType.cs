// <copyright file="MultiselectType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.ProfileFields
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// MultiselectType represents multi select profile field type.
    /// </summary>
    public class MultiselectType : SelectType
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MultiselectType"/> class.
        /// </summary>
        public MultiselectType()
        {
            this.Type = ProfileFieldTypes.MultiselectType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MultiselectType"/> class.
        /// </summary>
        /// <param name="mst">MultiselectType object.</param>
        public MultiselectType(MultiselectType mst)
            : base(mst)
        {
            this.Type = ProfileFieldTypes.MultiselectType;
            this.DefaultValues = mst.DefaultValues;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MultiselectType"/> class.
        /// </summary>
        public MultiselectType(DBProfileField oldTFT, string defaultLanguageCode)
            : base(oldTFT, defaultLanguageCode)
        {
            this.Type = ProfileFieldTypes.MultiselectType;
        }

        /// <summary>
        /// Gets or sets the default values.
        /// </summary>
        [JsonProperty("defaultValues")]
        public List<string> DefaultValues { get; set; }

        /// <summary>
        /// Creates shallow copy of current object.
        /// </summary>
        /// <returns>Cloned TextfieldType object.</returns>
        public MultiselectType Shallowcopy()
        {
            return (MultiselectType)this.MemberwiseClone();
        }

        /// <summary>
        /// Check if a value passes multiselect fields type validation criteria.
        /// </summary>
        /// <param name="values">List ';' separated values to be tested.</param>
        /// <param name="associationValue">The top level association value</param>
        public void ValidateValues(string values, string associationValue = default)
        {
            if (string.IsNullOrEmpty(values))
            {
                throw new Exception("No values is passed.");
            }

            var valuesList = JsonConvert.DeserializeObject<List<string>>(values);

            if (valuesList.Count != valuesList.Distinct().Count())
            {
                throw new Exception(string.Format("All the values needs to be unique: '{0}'", JsonConvert.SerializeObject(values)));
            }

            if (this.OptionsTrieMap != null)
            {
                foreach (var val in valuesList)
                {
                    if (string.IsNullOrEmpty(val))
                    {
                        throw new Exception("Empty value passed.");
                    }

                    if (!this.OptionsTrieMap.HasKey(val.ToLower()))
                    {
                        throw new Exception(string.Format("Value: '{0}' is not one of the possible options.", val));
                    }

                    if (this.OptionsTrieMap.ValueBy(val.ToLower())?.AssociationValue != associationValue)
                    {
                        throw new Exception($"The association value does not match for value: {val}");
                    }
                }
            }
            else
            {
                throw new Exception(string.Format("Missing OptionsTrieMap for custom profile field id: {0}, name: {1}", this.MappingId, this.GetDefaultName()));
            }
        }
    }
}
