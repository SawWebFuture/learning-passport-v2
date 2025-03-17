//-------------------------------------------------------------------------------------
// <copyright file="QuizEntity.cs" company="Microsoft Corporation">           
//     (c) © 2013 Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------

[module: System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "*", Justification = "Suppression is OK here.")]

namespace DatabaseHelper.Entities
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using Newtonsoft.Json;

    /// <summary>
    /// Quiz entity
    /// </summary>
    public class QuizEntity
    {
    }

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