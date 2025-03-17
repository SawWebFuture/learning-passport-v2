// <copyright file="Option.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.ProfileFields
{
    using Newtonsoft.Json;

    /// <summary>
    /// Represents a possible value for a select type profile field
    /// </summary>
    public class Option
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Option"/> class.
        /// </summary>
        public Option()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Option"/> class.
        /// </summary>
        /// <param name="record">CSV record</param>
        public Option(OptionsCSV record)
        {
            this.Value = record.Option;
            this.AssociationValue = record.AssociationValue;
        }

        /// <summary>
        /// The top level association value
        /// </summary>
        [JsonProperty("associationValue")]
        public string AssociationValue { get; set; }

        /// <summary>
        /// The actual value of the option
        /// </summary>
        [JsonProperty("value")]
        public string Value { get; set; }
    }
}
