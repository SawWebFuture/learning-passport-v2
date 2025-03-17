// ***********************************************************************
// <copyright file="ServiceQuizManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="ServiceQuizManager" />
    /// </summary>
    public class ServiceQuizManager : IServiceQuizManager
    {
        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ServiceQuizManager> SQuizManager =
            new Lazy<ServiceQuizManager>(() => new ServiceQuizManager());

        /// <summary>
        /// Defines the irest
        /// </summary>
        private IRestService irest;

        /// <summary>
        /// Prevents a default instance of the <see cref="ServiceQuizManager"/> class from being created.
        /// </summary>
        private ServiceQuizManager()
        {
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ServiceQuizManager Instance => SQuizManager.Value;

        /// <summary>
        /// The SubmitAnswersToQuiz
        /// </summary>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        /// <param name="submitAnswers">The submitAnswers<see cref="List{SubmitAnswer}"/></param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        public async Task<SubmitQuizResponse> SubmitAnswersToQuiz(int quizId, List<SubmitAnswer> submitAnswers)
        {
            try
            {
                this.irest = IRestService.Instance;
                SubmitQuizResponse status = await this.irest.SubmitAnswersToQuiz(quizId, submitAnswers);
                return status;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Uploads the user image on exam quiz.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="imageDataStreamList">The image data stream list.</param>
        /// <returns></returns>
        public async Task<Status> UploadUserImageOnExamQuiz(int quizId, List<Stream> imageDataStreamList)
        {
            try
            {
                this.irest = IRestService.Instance;
                Status status = await this.irest.UploadUserImageOnExamQuiz(quizId, imageDataStreamList);
                return status;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
