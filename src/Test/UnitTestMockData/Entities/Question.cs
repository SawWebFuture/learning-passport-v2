//-------------------------------------------------------------------------------------
// <copyright file="Question.cs" company="Microsoft Corporation">           
//     (c) © 2013 Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------
namespace UnitTestMockData.Entities
{
    /// <summary>
    /// Quiz class
    /// </summary>
    public class Question
    {
        /// <summary>
        /// Gets or sets the QuestionName.
        /// </summary>
        /// <value>
        /// The QuestionName.
        /// </value>
        public string QuestionName { get; set; }

        /// <summary>
        /// Gets or sets the option 1.
        /// </summary>
        /// <value>
        /// The option1.
        /// </value>
        public string Option1 { get; set; }

        /// <summary>
        /// Gets or sets the option 2.
        /// </summary>
        /// <value>
        /// The option2.
        /// </value>
        public string Option2 { get; set; }

        /// <summary>
        /// Gets or sets the option 3.
        /// </summary>
        /// <value>
        /// The option3.
        /// </value>
        public string Option3 { get; set; }

        /// <summary>
        /// Gets or sets the option 4.
        /// </summary>
        /// <value>
        /// The option4.
        /// </value>
        public string Option4 { get; set; }

        /// <summary>
        /// Gets or sets the CorrectAnswer.
        /// </summary>
        /// <value>
        /// The CorrectAnswer
        /// </value>
        public string CorrectAnswer { get; set; }

        /// <summary>
        /// Gets or sets the WrongAnswer.
        /// </summary>
        /// <value>
        /// The WrongAnswer.
        /// </value>
        public string WrongAnswer { get; set; }
    }
}
