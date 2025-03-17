//-------------------------------------------------------------------------------------
// <copyright file="Exam.cs" company="Microsoft Corporation">           
//     (c) © 2013 Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------

namespace UnitTestMockData.Entities
{
    using System.Collections.Generic;

    /// <summary>
    /// Quiz class
    /// </summary>
    public class Exam
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the PassedCompletionPercentage.
        /// </summary>
        /// <value>
        /// The PassedCompletionPercentage.
        /// </value>
        public string PassedCompletionPercentage { get; set; }

        /// <summary>
        /// Gets or sets the failedCompletionPercentage.
        /// </summary>
        /// <value>
        /// The failedCompletionPercentage.
        /// </value>
        public string FailedCompletionPercentage { get; set; }

        /// <summary>
        /// Gets or sets the AvergaeCompletionPercentage.
        /// </summary>
        /// <value>
        /// The AvergaeCompletionPercentage.
        /// </value>
        public string AvergaeCompletionPercentage { get; set; }

        /// <summary>
        /// Gets or sets the PassingPercentage.
        /// </summary>l
        /// <value>
        /// The PassingPercentage.
        /// </value>
        public string PassingPercentage { get; set; }

        /// <summary>
        /// Gets or sets the NoOfAttempts.
        /// </summary>
        /// <value>
        /// The NoOfAttempts.
        /// </value>
        public string NoOfAttempts { get; set; }

        /// <summary>
        /// Gets or sets the Questions.
        /// </summary>
        /// <value>
        /// The Questions.
        /// </value>
        public List<Question> Questions { get; set; }
    }
}
