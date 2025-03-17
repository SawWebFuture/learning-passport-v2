// ***********************************************************************
// <copyright file="IQuizServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Models;

    /// <summary>
    /// Interface for QuizServiceInternal
    /// </summary>
    public interface IQuizServiceInternal
    {
        /// <summary>
        /// Submits the answers to quiz.
        /// </summary>
        /// <param name="answer">User's answer</param>
        /// <param name="user">The user object.</param>
        /// <param name="currentLanguageCode">Currently active language</param>
        /// <param name="quizId">The quiz identifier</param>
        /// <param name="importProgress">Progress import flag</param>
        /// <returns>Http Response Message.</returns>
        Task<QuizSubmissionResponse> SubmitAnswersToQuizAsync(UserQuestionAnswerModel answer, MlxUser user, string currentLanguageCode, int quizId = -1, bool importProgress = false);

        /// <summary>
        /// Submits the answers to quiz.
        /// </summary>
        /// <param name="files">The files.</param>
        /// <param name="user">The user object.</param>
        /// <param name="quizId">The quiz identifier.</param>
        Task SubmitUserImagesForQuizAsync(IFormFileCollection files, MlxUser user, int quizId);

        /// <summary>
        /// Submits the answers to quiz.
        /// </summary>
        /// <param name="user">The user object.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="quizId">Quiz Id.</param>
        /// <param name="learnerQuesAnsInputDict">List of questions and answers</param>
        /// <param name="userAttemptsOverride">Optional override value for number of user attempts on quiz</param>
        /// <param name="courseItemId">The course item identifier</param>
        /// <param name="sendEvents">if set to <c>true</c> [send events].</param>
        /// <param name="currentLanguageCode">Currently active language</param>
        /// <param name="importProgress">Progress import flag</param>
        /// <param name="submittedAnswers">Submitted Answers</param>
        /// <returns>QuizId and Number of questions answered correctly by learner.</returns>
        Task<QuizSubmissionResponse> SubmitAnswersToQuizAsync(MlxUser user, int courseId, int quizId, IDictionary<int, Tuple<string, FillBlankQuestionUserAnswers>> learnerQuesAnsInputDict, int userAttemptsOverride = -1, int courseItemId = -1, bool sendEvents = true, string currentLanguageCode = "", bool importProgress = false, List<LearnerAnswers> submittedAnswers = null);

        /// <summary>
        /// Updates the course module status.
        /// </summary>        
        /// <param name="courseId">Course Id whose progress has to be imported</param>
        /// <param name="lessonProgress">Input modules statuses</param>
        /// <param name="currentLanguageCode">Currently active language</param>
        /// <returns>Http Response Message.</returns>
        Task<QuizSubmissionStatusResponseList> ImportQuizProgressAsync(int courseId, ImportQuizProgressHolder lessonProgress, string currentLanguageCode);
    }
}
