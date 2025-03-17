// ***********************************************************************
// <copyright file="IDBQuizManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    using System.Collections.Generic;
    using MEC_Mobile.Model;

    /// <summary>
    /// Defines the <see cref="IDBQuizManager" />
    /// </summary>
    public interface IDBQuizManager
    {
        /// <summary>
        /// Gets all quizzes.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns></returns>
        List<Quiz> GetAllQuizzes(int courseId);

        /// <summary>
        /// Inserts the or update quizzes.
        /// </summary>
        /// <param name="quizzes">The quizzes.</param>
        /// <param name="courseId">The course identifier.</param>
        void InsertOrUpdateQuizzes(List<Quiz> quizzes, int courseId);

        /// <summary>
        /// Gets the quiz questions.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <returns></returns>
        List<Question> GetQuizQuestions(int quizId);

        /// <summary>
        /// Inserts the or update quiz questions.
        /// </summary>
        /// <param name="quizQuestions">The quiz questions.</param>
        /// <param name="quizId">The quiz identifier.</param>
        void InsertOrUpdateQuizQuestions(List<Question> quizQuestions, int quizId);

        /// <summary>
        /// Deletes the quizzes.
        /// </summary>
        /// <param name="quizList">The quiz list.</param>
        void DeleteQuizzes(List<Quiz> quizList);

        /// <summary>
        /// Deletes the questions.
        /// </summary>
        /// <param name="questionList">The question list.</param>
        void DeleteQuestions(List<Question> questionList);

        /// <summary>
        /// Updates the user score.
        /// </summary>
        /// <param name="score">The score.</param>
        /// <param name="quizId">The quiz identifier.</param>
        void UpdateLocalUserScore(double score, int quizId);

        /// <summary>
        /// Updates the user attempts on exam quiz.
        /// </summary>
        /// <param name="userAttempts">The user attempts.</param>
        /// <param name="quizId">The quiz identifier.</param>
        void UpdateExamAttempts(int userAttempts, int quizId);

        /// <summary>
        /// Gets the number of quiz questions.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <returns></returns>
        int GetNumberOfQuizQuestions(int quizId);

        /// <summary>
        /// Saves the user quiz attempt.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="submitAnswers">The submit answers.</param>
        /// <param name="completionPercentage">The completionPercentage<see cref="double"/></param>
        void SaveUserQuizAttempt(int quizId, List<SubmitAnswer> submitAnswers, double completionPercentage);

        /// <summary>
        /// Gets all not synced course quiz.
        /// </summary>
        /// <param name="courseItems">The course items.</param>
        /// <returns>Dictionary where quizId is key and Value is list of submitted answers for that quiz</returns>
        Dictionary<int, List<SubmitAnswer>> GetAllNotSyncedCourseQuiz(List<CourseItem> courseItems);
    }
}
