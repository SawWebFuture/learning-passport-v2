// ***********************************************************************
// <copyright file="ILearnerKCAnswers.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface ILearnerKCAnswers that defines different methods for learner's quiz answers data
    /// </summary>
    public interface ILearnerKCAnswers
    {
        /// <summary>
        /// Gets the learner KC answer details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of LearnerKCAnswerDetails</returns>
        List<LearnerKCAnswerDetails> GetLearnerKCAnswerDetails(int userId);

        /// <summary>
        /// Submits multiple learner kc answers
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="courseId">Course Id</param>
        /// <param name="quizId">KC Id</param>
        /// <param name="userAttemptsOverride">Optional override value for number of user attempts on quiz</param>
        /// <param name="questionAnswerJSON">Json for questions and answers</param>
        /// <param name="correctlyAnsweredWeightage">Correctly answered weightage</param>
        /// <param name="numberSubmittedAnswers">Number of answers submitted</param>
        /// <returns>Quiz Submission Entity</returns>
        QuizSubmissionEntity SubmitMultipleLearnerKCAnswers(int userId, int courseId, int quizId, int userAttemptsOverride, string questionAnswerJSON, double correctlyAnsweredWeightage, int numberSubmittedAnswers);

        /// <summary>
        /// Gets answers given by all users for all questions across all quizzes
        /// </summary>
        /// <returns>A Dictionary representing this information</returns>
        List<(int, int, int, string, FillBlankQuestionUserAnswers)> GetAllUsersKCQuestionsProgress();
    }
}
