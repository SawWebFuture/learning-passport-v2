// <copyright file="SqlLearnerKCAnswers.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Core.Objects;
    using System.Linq;
    using System.Net;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// SQL Implementation for learner's quiz answers data in LearnerKCAnswers table including joins with other tables
    /// </summary>
    public class SqlLearnerKCAnswers : SqlCommonTask, ILearnerKCAnswers
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlLearnerKCAnswers"/> class.
        /// </summary>
        public SqlLearnerKCAnswers()
             : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlLearnerKCAnswers"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        public SqlLearnerKCAnswers(MlxContainer context)
        {
            this.Init(context);
        }

        /// <summary>
        /// Gets answers given by all users for all questions across all quizzes
        /// </summary>
        /// <returns>A Dictionary representing this information</returns>
        public List<(int, int, int, string, FillBlankQuestionUserAnswers)> GetAllUsersKCQuestionsProgress()
        {
             var learnerAnswers = this.DbContext.LearnerAssessmentResponses.Select(x => new { x.UserId, x.ModuleId, x.Answer })
                                                                .AsEnumerable()
                                                                .Select(x => (x.UserId, x.ModuleId, x.Answer))
                                                                .ToList();
             List<(int, int, int, string, FillBlankQuestionUserAnswers)> result = new List<(int, int, int, string, FillBlankQuestionUserAnswers)>();
          
             foreach (var element in learnerAnswers)
             {
                List<LearnerKCAnswerModel> learnerAnswersList = JsonConvert.DeserializeObject<List<LearnerKCAnswerModel>>(element.Answer);
                foreach (var data in learnerAnswersList)
                {
                    result.Add((element.UserId, element.ModuleId, data.QuestionId, data.Answer, data.FillBlankAnswers));
                }
             }

             return result;
        }

        /// <summary>
        /// Gets the learner KC answer details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of LearnerKCAnswerDetails</returns>
        public List<LearnerKCAnswerDetails> GetLearnerKCAnswerDetails(int userId)
        {
            var quizAnswersData = (from lar in this.DbContext.LearnerAssessmentResponses.Where(x => x.UserId == userId)                       
                                   join quiz in this.DbContext.KC on lar.ModuleId equals quiz.KCId
                                   join course in this.DbContext.Course on lar.CourseId equals course.CourseID
                                   select new LearnerKCAnswerDetails()
                                   {
                                       CourseName = course.CourseName,
                                       QuizTitle = quiz.Title,
                                       QuestionAnswerJson = lar.Answer
                                   }).ToList();

            List<LearnerKCAnswerDetails> result = new List<LearnerKCAnswerDetails>();

            foreach (var element in quizAnswersData)
            {
                List<LearnerKCAnswerModel> learnerQuestAnsList = JsonConvert.DeserializeObject<List<LearnerKCAnswerModel>>(element.QuestionAnswerJson);
                foreach (var data in learnerQuestAnsList)
                {
                    result.Add(new LearnerKCAnswerDetails()
                    { 
                        CourseName = element.CourseName,
                        QuizTitle = element.QuizTitle,
                        QuestionId = data.QuestionId,
                        IsCorrectAnswer = data.IsCorrect
                    });
                }
            }

            List<int> questionIdList = result.Select(x => x.QuestionId).ToList();

            var questions = this.DbContext.Question.Where(q => questionIdList.Contains(q.QuestionId))                                          
                                                   .ToList();

            var mergedLists = result.Join(questions, arg => arg.QuestionId, arg => arg.QuestionId, (first, second) => new LearnerKCAnswerDetails()
                {
                    CourseName = first.CourseName,
                    QuizTitle = first.QuizTitle,
                    Question = second.QuestionContent,
                    IsCorrectAnswer = first.IsCorrectAnswer
                }).ToList();

            return mergedLists;
        }

        /// <summary>
        /// Submits multiple learner kc answers
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="courseId">Course Id</param>
        /// <param name="quizId">KC Id</param>
        /// <param name="userAttemptsOverride">Optional override value for number of user attempts on quiz</param>
        /// <param name="questionAnswerJSON">JSON for questions and answers</param>
        /// <param name="correctlyAnsweredWeightage">Correctly answered weightage</param>
        /// <param name="numberSubmittedAnswers">Number of answers submitted</param>
        /// <returns>Quiz Submission Entity</returns>
        public QuizSubmissionEntity SubmitMultipleLearnerKCAnswers(int userId, int courseId, int quizId, int userAttemptsOverride, string questionAnswerJSON, double correctlyAnsweredWeightage, int numberSubmittedAnswers)
        {
            var remainingUserAttempts = new ObjectParameter("remainingUserAttempts", typeof(int?));
            var bestScore = new ObjectParameter("bestScore", typeof(float?));
            var prevBestScore = new ObjectParameter("prevBestScore", typeof(float?));
            var typeQuiz = new ObjectParameter("typeQuiz", typeof(byte?));
            var errorCode = new ObjectParameter("ErrorCode", typeof(int?));
            var isComplete = new ObjectParameter("isComplete", typeof(bool?));

            this.DbContext.spInsertMultipleLearnerKCAnswers(userId, courseId, quizId, userAttemptsOverride, questionAnswerJSON, correctlyAnsweredWeightage, numberSubmittedAnswers, errorCode, remainingUserAttempts, bestScore, prevBestScore, typeQuiz, isComplete);

            List<ObjectParameter> list = new List<ObjectParameter>() { remainingUserAttempts, bestScore, prevBestScore, typeQuiz };
            if (!Utils.ValidateOutputParameter(list))
            {
                throw new SangamException(ErrorResource.NullOutputParameter, ErrorResourceCode.ErrorNullOutputParameterStoredProcedure, HttpStatusCode.InternalServerError);
            }

            int remAnswer = Convert.ToInt32(remainingUserAttempts.Value, System.Globalization.CultureInfo.InvariantCulture);
            double bestScoreQuiz = Convert.ToDouble(bestScore.Value, System.Globalization.CultureInfo.InvariantCulture);
            double previousBestScoreQuiz = Convert.ToDouble(prevBestScore.Value, System.Globalization.CultureInfo.InvariantCulture);
            byte quizType = Convert.ToByte(typeQuiz.Value, System.Globalization.CultureInfo.InvariantCulture);
            bool isCompleted = isComplete.Value == DBNull.Value ? false : Convert.ToBoolean(isComplete.Value, System.Globalization.CultureInfo.InvariantCulture);

            return new QuizSubmissionEntity()
            {
                ErrorCode = (errorCode != null && !Convert.IsDBNull(errorCode.Value)) ? (int)errorCode.Value : 0,
                QuizId = quizId,
                RemainingAttempts = remAnswer,
                BestScore = (quizType == 1) ? bestScoreQuiz.ToString("0.00") : null,
                PreviousBestScore = (quizType == 1) ? previousBestScoreQuiz.ToString("0.00") : null,
                QuizType = ((QuizType)quizType).ToString(),
                IsCompleted = isCompleted
            };
        }
    }
}