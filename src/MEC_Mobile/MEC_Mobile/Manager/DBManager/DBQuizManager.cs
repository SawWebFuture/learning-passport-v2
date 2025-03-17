// ***********************************************************************
// <copyright file="DBQuizManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using MEC_Mobile.Model;

    /// <summary>
    /// Defines the <see cref="DBQuizManager" />
    /// </summary>
    public class DBQuizManager : IDBQuizManager
    {
        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<DBQuizManager> DBQuiz =
            new Lazy<DBQuizManager>(() => new DBQuizManager());

        /// <summary>
        /// Gets or sets the dbAccessLayer
        /// </summary>
        public DBAccessLayer dbAccessLayer { get; set; }

        /// <summary>
        /// Defines the LOG_TAG
        /// </summary>
        internal const string LOG_TAG = "DBConfigurationManager ";

        /// <summary>
        /// Prevents a default instance of the <see cref="DBQuizManager"/> class from being created.
        /// </summary>
        private DBQuizManager()
        {
            this.dbAccessLayer = DBAccessLayer.Instance;
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static DBQuizManager Instance => DBQuiz.Value;

        /// <summary>
        /// The DeleteQuestions
        /// </summary>
        /// <param name="questionList">The questionList<see cref="List{Question}"/></param>
        public void DeleteQuestions(List<Question> questionList)
        {
            try
            {
                this.dbAccessLayer.delete(DatabaseConstants.TABLE_QUESTION, questionList);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error DeleteQuestions " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Updates the user score.
        /// </summary>
        /// <param name="score">The score.</param>
        /// <param name="quizId">The quiz identifier.</param>
        public void UpdateLocalUserScore(double score, int quizId)
        {
            try
            {
                this.dbAccessLayer.UpdateLocalUserScore(score, quizId);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error UpdateLocalUserScore " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Gets the number of quiz questions.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <returns></returns>
        public int GetNumberOfQuizQuestions(int quizId)
        {
            return this.dbAccessLayer.GetNumberOfQuizQuestions(quizId);
        }

        /// <summary>
        /// The DeleteQuizzes
        /// </summary>
        /// <param name="quizList">The quizList<see cref="List{Quiz}"/></param>
        public void DeleteQuizzes(List<Quiz> quizList)
        {
            try
            {
                this.dbAccessLayer.delete(DatabaseConstants.TABLE_QUIZ, quizList);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error DeleteQuizzes " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// The GetAllQuizzes
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <returns>The <see cref="List{Quiz}"/></returns>
        public List<Quiz> GetAllQuizzes(int courseId)
        {
            List<Quiz> quizList = new List<Quiz>();
            try
            {
                quizList.AddRange(this.dbAccessLayer.GetCourseQuizzes(courseId));
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error GetAllQuizzes " + ex.Message);
                throw;
            }
            return quizList;
        }

        /// <summary>
        /// The GetQuizQuestions
        /// </summary>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        /// <returns>The <see cref="List{Question}"/></returns>
        public List<Question> GetQuizQuestions(int quizId)
        {
            List<Question> questionList = new List<Question>();
            try
            {
                questionList.AddRange(this.dbAccessLayer.GetQuizQuestions(quizId));
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error GetQuizQuestions " + ex.Message);
                throw;
            }
            return questionList;
        }

        /// <summary>
        /// The InsertOrUpdateQuizzes
        /// </summary>
        /// <param name="quizzes">The quizzes<see cref="List{Quiz}"/></param>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        public void InsertOrUpdateQuizzes(List<Quiz> quizzes, int courseId)
        {
            try
            {
                this.dbAccessLayer.InsertOrUpdateQuizzes(quizzes, courseId);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error InsertOrUpdateQuizzes " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// The InsertOrUpdateQuizQuestions
        /// </summary>
        /// <param name="quizQuestions">The quizQuestions<see cref="List{Question}"/></param>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        public void InsertOrUpdateQuizQuestions(List<Question> quizQuestions, int quizId)
        {
            try
            {
                // dbAccessLayer.InsertOrUpdateQuizQuestions(quizQuestions, quizId);  //Commented old function call to avoid compilation issue.
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error InsertOrUpdateQuizQuestions " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Updates the user answer.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="submitAnswers">The submitAnswers<see cref="List{SubmitAnswer}"/></param>
        /// <param name="completionPercentage">The completionPercentage<see cref="double"/></param>
        public void SaveUserQuizAttempt(int quizId, List<SubmitAnswer> submitAnswers, double completionPercentage)
        {
            try
            {
                this.dbAccessLayer.SaveUserQuizAttempt(quizId, submitAnswers, completionPercentage);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error SaveUserQuizAttempt " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Gets all not synced course quiz.
        /// </summary>
        /// <param name="courseItems">The course items.</param>
        /// <returns></returns>
        public Dictionary<int, List<SubmitAnswer>> GetAllNotSyncedCourseQuiz(List<CourseItem> courseItems)
        {
            try
            {
                return this.dbAccessLayer.GetAllNotSyncedCourseQuiz(courseItems);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error SaveUserQuizAttemptOffline " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Updates the user attempts on exam quiz.
        /// </summary>
        /// <param name="userAttempts">The user attempts.</param>
        /// <param name="quizId">The quiz identifier.</param>
        public void UpdateExamAttempts(int userAttempts, int quizId)
        {
            try
            {
                this.dbAccessLayer.UpdateExamAttempts(userAttempts, quizId);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error UpdateExamAttempts " + ex.Message);
                throw;
            }
        }
    }
}
