// ***********************************************************************
// <copyright file="IServiceQuizManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="IServiceQuizManager" />
    /// </summary>
    public interface IServiceQuizManager
    {
        /// <summary>
        /// The SubmitAnswersToQuiz
        /// </summary>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        /// <param name="submitAnswers">The submitAnswers<see cref="List{SubmitAnswer}"/></param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        Task<SubmitQuizResponse> SubmitAnswersToQuiz(int quizId, List<SubmitAnswer> submitAnswers);


        /// <summary>
        /// The UploadUserImageOnExamQuiz
        /// </summary>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        /// <param name="imageDataStreamList">The imageDataStreamList<see cref="List{Stream}"/></param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        Task<Status> UploadUserImageOnExamQuiz(int quizId, List<Stream> imageDataStreamList);
    }
}
