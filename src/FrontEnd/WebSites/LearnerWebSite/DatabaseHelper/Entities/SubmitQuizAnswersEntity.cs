//-------------------------------------------------------------------------------------
// <copyright file="SubmitQuizAnswersEntity.cs" company="Microsoft Corporation">           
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
    /// Model class for submitting answer to quiz
    /// </summary>
    public class SubmitQuizAnswersEntity
    {
        /// <summary>
        /// Gets or sets quiz ID
        /// </summary>
        [JsonProperty("quizId")]
        public int QuizId { get; set; }

        /// <summary>
        /// Gets or sets submitted answers
        /// </summary>
        [JsonProperty("submittedAnswers")]
        public List<SubmittedAnswer> SubmittedAnswers { get; set; }
    }

    /// <summary>
    /// Model class for submitted answers
    /// </summary>
    public class SubmittedAnswer
    {
        /// <summary>
        /// Gets or sets question ID
        /// </summary>
        public int QuestionId { get; set; }

        /// <summary>
        /// Gets or sets answer
        /// </summary>
        public string Answer { get; set; }
    }
}
