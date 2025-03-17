// ***********************************************************************
// <copyright file="BlankInfo.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

using Newtonsoft.Json;

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Class Blank Information.
    /// </summary>
    public class BlankInfo
    {
        /// <summary>
        /// Gets or sets the blank identifier.
        /// </summary>
        /// <value>The blank identifier.</value>
        [JsonProperty(PropertyName = "blankId")]
        public int BlankId { get; set; }

        /// <summary>
        /// Gets or sets the blank type.
        /// </summary>
        /// <value>The blank type.</value>
        [JsonProperty(PropertyName = "blankType")]
        public int BlankType { get; set; }

        /// <summary>
        /// Gets or sets the match criterion.
        /// </summary>
        /// <value>The match criterion.</value>
        [JsonProperty(PropertyName = "matchCriterion")]
        public int MatchCriterion { get; set; }
    }
}