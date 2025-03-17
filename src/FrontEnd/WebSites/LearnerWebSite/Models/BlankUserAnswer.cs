// ***********************************************************************
// <copyright file="BlankUserAnswer.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// Blank user answer class.
    /// </summary>
    public class BlankUserAnswer
    {
        /// <summary>
        /// Blank Identifier.
        /// </summary>
        [JsonProperty(PropertyName = "blankId")] 
        public int BlankId { get; set; }

        /// <summary>
        /// User Answer.
        /// </summary>
        [JsonProperty(PropertyName = "answer")]
        public string Answer { get; set; }
    }
}