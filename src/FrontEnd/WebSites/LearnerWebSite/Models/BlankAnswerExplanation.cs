// ***********************************************************************
// <copyright file="BlankAnswerExplanation.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

using Newtonsoft.Json;

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Class Blank Answer Explanation.
    /// </summary>
    public class BlankAnswerExplanation
    {
        /// <summary>
        /// Gets or sets the blank identifier.
        /// </summary>
        /// <value>The blank identifier.</value>
        [JsonProperty(PropertyName = "blankId")]
        public int BlankId { get; set; }

        /// <summary>
        /// Gets or sets the answer explanation corresponding to blank.
        /// </summary>
        /// <value>The answer explanation corresponding to blank.</value>
        [JsonProperty(PropertyName = "explanation")]
        public string Explanation { get; set; }
    }
}