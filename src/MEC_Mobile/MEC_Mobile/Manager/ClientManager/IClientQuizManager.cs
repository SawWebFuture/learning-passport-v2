// ***********************************************************************
// <copyright file="IClientQuizManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager
{
    using System.Collections.Generic;
    using System.Threading.Tasks;    
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="IClientQuizManager" />
    /// </summary>
    public interface IClientQuizManager
    {
        /// <summary>
        /// The GetQuizQuestions
        /// </summary>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        void GetQuizQuestions(int quizId);

        /// <summary>
        /// Defines the ViewQuizQuestionsListener
        /// </summary>
        event ClientConstants.QuizQuestionsResponseListener ViewQuizQuestionsListener;

        /// <summary>
        /// Pushes the quiz status.
        /// </summary>
        /// <param name="quizList">The quiz list.</param>
        /// <returns>Status as success or failure</returns>
        Task<Status> PushQuizStatus(List<CourseItem> quizList);

        /// <summary>
        /// The SetLoginObjectType
        /// </summary>
        /// <param name="loginObject">The loginObject<see cref="IClientLoginManager"/></param>
        void SetLoginObjectType(IClientLoginManager loginObject);

        /// <summary>
        /// Submits the answers to quiz.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="submitAnswers">The submit answers.</param>
        /// <param name="completionPercentage">The completionPercentage<see cref="double"/></param>
        /// <returns>Status for submit Answers </returns>
        Task<SubmitQuizResponse> SubmitAnswersToQuiz(int quizId, List<SubmitAnswer> submitAnswers, double completionPercentage, int quizType);

        /// <summary>
        /// Saves the user quiz attempt to local mobile database.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="submitAnswer">The submit answer.</param>
        /// <param name="completionPercentage">The completion percentage.</param>
        /// <returns></returns>
        Status SaveUserQuizAttempt(int quizId, List<SubmitAnswer> submitAnswer, double completionPercentage);

        /// <summary>
        /// Updates the user score.
        /// </summary>
        /// <param name="score">The score.</param>
        /// <param name="quizId">The quiz identifier.</param>
        void UpdateLocalUserScore(double score, int quizId);

        /// <summary>
        /// Gets the number of quiz questions.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <returns></returns>
        int GetNumberOfQuizQuestions(int quizId);

        /// <summary>
        /// Uploads the user image on exam quiz asynchronous.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <returns></returns>
        Task<Status> UploadUserImageOnExamQuiz(int quizId);

        /// <summary>
        /// Updates the user attempts on exam quiz.
        /// </summary>
        /// <param name="userAttempts">The user attempts.</param>
        /// <param name="quizId">The quiz identifier.</param>
        void UpdateExamAttempts(int userAttempts, int quizId);

        /// <summary>
        /// Deletes the temporary user images for exam.
        /// </summary>
        void DeleteTempUserImagesForExam();
    }
}
