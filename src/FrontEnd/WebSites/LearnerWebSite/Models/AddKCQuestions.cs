// ***********************************************************************
// <copyright file="AddKCQuestions.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// Class Add KC Questions
    /// </summary>
    public class AddKCQuestions
    {
        /// <summary>
        /// Gets or sets Question Ids
        /// </summary>
        [JsonProperty(PropertyName = "questionIdsString", Required = Required.Always)]
        public string QuestionsIdsString { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to Remove Old Questions
        /// </summary>
        [JsonProperty(PropertyName = "removeOldQuestions", Required = Required.Always)]
        public bool RemoveOldQuestions { get; set; }
    }
}