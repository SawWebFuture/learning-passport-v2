// ***********************************************************************
// <copyright file="SubmitAnswer.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    /// <summary>
    /// Defines the <see cref="SubmitAnswer" />
    /// </summary>
    public class SubmitAnswer
    {
        /// <summary>
        /// Gets or sets the QuestionId
        /// </summary>
        public int QuestionId { get; set; }

        /// <summary>
        /// Gets or sets the Answer
        /// </summary>
        public string Answer { get; set; }
    }
}
