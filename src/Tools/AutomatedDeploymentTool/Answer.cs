// ***********************************************************************
// <copyright file="Answer.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary>Class that stores the correct answer json to a question</summary>
// ***********************************************************************

namespace AutomatedDeploymentTool
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Answer model
    /// </summary>
    public class Answer
    {
        /// <summary>
        /// Gets or sets correct answers
        /// </summary>
        [JsonProperty("correctAnswers")]
        public List<int> CorrectAnsers { get; set; }
    }
}
