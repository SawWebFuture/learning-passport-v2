//-------------------------------------------------------------------------------------
// <copyright file="LearnerKcAnswersEntity.cs" company="Microsoft Corporation">           
//     (c) © 2013 Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------

namespace DatabaseHelper.Entities
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Learner quiz answers
    /// </summary>
    public class LearnerKcAnswersEntity
    {
        /// <summary>
        /// Gets or sets CourseId
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets QuestionId
        /// </summary>
        public int QuestionId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is correct
        /// </summary>
        public bool IsCorrect { get; set; }

        /// <summary>
        /// Gets or sets Answer
        /// </summary>
        public string Answer { get; set; }

        /// <summary>
        /// Gets or sets CorrectAnswer
        /// </summary>
        public string CorrectAnswer { get; set; }
    }
}
