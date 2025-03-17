// ***********************************************************************
// <copyright file="SubmitQuizResponse.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;



namespace MEC_Mobile.Model
{

    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="SubmitQuizResponse" />
    /// </summary>
    public class SubmitQuizResponse
    {

        /// <summary>
        /// Gets or sets the QuizId
        /// </summary>
        public int QuizId { get; set; }

        /// <summary>
        /// Gets or sets the RemainingAttempts
        /// </summary>
        public int RemainingAttempts { get; set; }

        /// <summary>
        /// Gets or sets the TotalCorrectAnswers
        /// </summary>
        public int TotalCorrectAnswers { get; set; }

        /// <summary>
        /// Gets or sets the best score.
        /// </summary>
        public string BestScore { get; set; }

        /// <summary>
        /// The quiz type.
        /// </summary>
        public string QuizType { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public Status Status { get; set; }
    }
}
