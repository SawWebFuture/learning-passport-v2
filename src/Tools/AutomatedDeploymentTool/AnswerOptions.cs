// ***********************************************************************
// <copyright file="AnswerOptions.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary>Class that stores the list of answer options for a question</summary>
// ***********************************************************************

namespace AutomatedDeploymentTool
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Answer options
    /// </summary>
    public class AnswerOptions
    {
        /// <summary>
        /// Gets or sets answer options
        /// </summary>
        [JsonProperty("answerOptions")]
        public List<string> Options { get; set; }
    }
}
