//-------------------------------------------------------------------------------------
// <copyright file="Quiz.cs" company="Microsoft Corporation">           
//     (c) © 2013 Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------

namespace UnitTestMockData.Entities
{
    using System.Collections.Generic;

    /// <summary>
    /// Quiz class
    /// </summary>
    public class Quiz
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the name of the question.
        /// </summary>
        /// <value>
        /// The name of the question.
        /// </value>
        public List<Question> Questions { get; set; }

        /// <summary>
        /// Gets or sets the name of the CompletionPercentage.
        /// </summary>
        /// <value>
        /// The name of the CompletionPercentage.
        /// </value>
        public string CompletionPercentage { get; set; }
    }
}
