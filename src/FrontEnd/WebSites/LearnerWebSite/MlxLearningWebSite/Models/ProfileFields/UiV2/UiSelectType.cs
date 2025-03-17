// <copyright file="UiSelectType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.ProfileFields.UiV2
{
    using System.Collections.Generic;
    using System.Linq;

    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.Models.ProfileFields;

    using Newtonsoft.Json;

    using rm.Trie;

    /// <summary>
    /// SelectType contains properties common to all the select type profile fields.
    /// Eg: Dropdown, Multiselect
    /// </summary>
    public abstract class UiSelectType : UiProfileField
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UiSelectType"/> class.
        /// </summary>
        public UiSelectType()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UiSelectType"/> class.
        /// </summary>
        /// <param name="selectType">SelectType object.</param>
        /// <param name="optionsLimit">Number of option to be returned in UI object.</param>
        public UiSelectType(SelectType selectType, int optionsLimit)
            : base(selectType)
        {
            this.PossibleValuesFileUri = ContentDeliveryHelper.GetRelativeContentUrl(selectType.PossibleValuesFileUri);
            CopyPossibleValues(selectType.PossibleValues, optionsLimit);
        }

        /// <summary>
        /// Gets or sets all the possible values file uri.
        /// </summary>
        [JsonProperty("PossibleValuesFileUri")]
        public string PossibleValuesFileUri { get; set; }

        /// <summary>
        /// Gets or sets all the possible values file uri.
        /// </summary>
        [JsonProperty("NumberPossibleValues")]
        public int NumberPossibleValues { get; set; }

        /// <summary>
        /// Gets or sets all the possible values.
        /// </summary>
        [JsonProperty("PossibleValues")]
        public List<Option> PossibleValues { get; set; }

        private void CopyPossibleValues(List<Option> possibleValues, int optionsLimit)
        {
            this.PossibleValues = new List<Option>();

            if (possibleValues == null || possibleValues.Count == 0)
            {
                this.NumberPossibleValues = 0;
                return;
            }

            this.NumberPossibleValues = possibleValues.Count;

            if (possibleValues.Count > optionsLimit)
            {
                this.PossibleValues = possibleValues.Take(optionsLimit).ToList();
            }
            else
            {
                this.PossibleValues = possibleValues.ToList();
            }
        }
    }
}
