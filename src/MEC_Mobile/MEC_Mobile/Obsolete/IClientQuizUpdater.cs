// ***********************************************************************
// <copyright file="IClientQuizUpdater.cs" company="Microsoft Corporation">
//     (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;
namespace MEC_Mobile.Manager.ClientManager
{
    using System.Threading.Tasks;
    using MEC_Mobile.Model.T;
    using static MEC_Mobile.Helpers.EnumHelper;
    using Model;
    using System.Collections.Generic;

    /// <summary>
    /// Interface Client Quiz Update 
    /// </summary>
    public interface IClientQuizUpdater
    {

        /// <summary>
        /// Submits the answers to quiz.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="submitAnswers">The submit answers.</param>
        /// <returns>Status for submit Answers </returns>
        Task<Status> SubmitAnswersToQuiz(int quizId, List<SubmitAnswer> submitAnswers);
    }
}
