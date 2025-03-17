//-----------------------------------------------------------------------
// <copyright file="OptionsDetails.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// The answer options of a question.
    /// </summary>
    public class OptionsDetails
    {
        /// <summary>
        /// Gets or sets the answer options of a question.
        /// </summary>
        [JsonProperty(PropertyName = "optionId")]
        public int OptionId { get; set; }

        /// <summary>
        /// Gets or sets the answer options of a question.
        /// </summary>
        [JsonProperty(PropertyName = "optionName")]
        public string OptionName { get; set; }
    }
}
