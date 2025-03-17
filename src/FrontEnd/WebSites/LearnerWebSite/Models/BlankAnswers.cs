// ***********************************************************************
// <copyright file="BlankAnswers.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Class Blank Answers.
    /// </summary>
    public class BlankAnswers
    {
        /// <summary>
        /// Gets or sets the blank identifier.
        /// </summary>
        /// <value>The blank identifier.</value>
        [JsonProperty(PropertyName = "blankId")]
        public int BlankId { get; set; }

        /// <summary>
        /// Gets or sets the list of answers.
        /// </summary>
        /// <value>The list of answers.</value>
        [JsonProperty(PropertyName = "answers")]
        public List<string> Answers { get; set; }
    }
}