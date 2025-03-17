// ***********************************************************************
// <copyright file="FileHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.DAL.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.FrontEnd.Models;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;
    using Question = Microsoft.Learning.Mlx.DataAccess.Entities.Question;

    /// <summary>
    /// Class File Helper
    /// </summary>
    public class FileHelper
    {
        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="FileHelper" /> class from being created.
        /// </summary>
        /// <param name="dataAccessFactory"> Instance of IDataAccessFactory </param>
        public FileHelper(IDataAccessFactory dataAccessFactory)
        {
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// Save question records to database.
        /// </summary>
        public void SaveQuestionRecordsToDB(List<QuestionsCSVData> questionsData, out int importedQuestionsCount, int userId)
        {            
            List<Question> questions = new List<Question>();
            IUser userDAO = dataAccessFactory.GetUserInstance();
            MLXUser currentMlxUser = userDAO.Get(userId);
            importedQuestionsCount = 0;

            foreach (var questionData in questionsData)
            {
                Question q = new Question
                {
                    //// thought of moving this to constructor -- delaying this change as planned
                    QuestionContent = questionData.QuestionText,
                    IsPrivate = true,
                    IsActive = true,
                    CategoryId = 0,
                    CreateDatetime = DateTime.UtcNow,
                    UsageCount = 36,
                    ErrorReported = null,
                    ErrorReportExplanation = null,
                    AuthorId = currentMlxUser.UserID,
                    Weightage = 1,
                    AnswerComments = string.Empty,
                    AdditionalInfo = questionData.AdditionalInfo,
                    Uuid = System.Guid.NewGuid()
                };

                q.QuestionTypeId = questionData.QuestionType switch
                {
                    AppConstants.SingleChoiceQuestionType => (int)Mlx.Models.Enums.QuestionType.SingleOptionCorrect,
                    AppConstants.MultipleChoiceQuestionType => (int)Mlx.Models.Enums.QuestionType.MultipleOptionsCorrect,
                    AppConstants.FillBlankQuestionType => (int)Mlx.Models.Enums.QuestionType.FillBlank,
                    AppConstants.TrueFalseQuestionType => (int)Mlx.Models.Enums.QuestionType.TrueFalse,
                    _ => 0,
                };

                switch (q.QuestionTypeId)
                {
                    case (int)Mlx.Models.Enums.QuestionType.SingleOptionCorrect:
                        bool parsed = int.TryParse(questionData.CorrectAnswer, out int intAnswer);
                        if (!parsed)
                        {
                            throw new SangamException(ErrorResource.ErrorParsingCorrectAnswerQuestionCSV, ErrorResourceCode.ErrorParsingCorrectAnswerQuestionCSV, HttpStatusCode.BadRequest, Severity.Ordinary);
                        }

                        QuestionCorrectAnswers questionCorrectAnswers2 = new QuestionCorrectAnswers()
                        {                          
                            CorrectAnswers = new List<int>() { intAnswer }
                        };

                        q.Answer = JsonConvert.SerializeObject(questionCorrectAnswers2);
                        q.AnswerOptions = PopulateAnswerOptions(questionData);
                        break;

                    case (int)Mlx.Models.Enums.QuestionType.MultipleOptionsCorrect:
                        if (questionData.CorrectAnswer.Contains(Constants.CSVMultivalueDelimeter))
                        {
                            string[] correctAnswers = questionData.CorrectAnswer.Split(Constants.CSVMultivalueDelimeter);
                            List<string> correctAnswersList = new List<string>(correctAnswers);
                            try
                            {
                                QuestionCorrectAnswers questionCorrectAnswer1 = new QuestionCorrectAnswers()
                                {
                                    CorrectAnswers = correctAnswersList.Select(int.Parse).ToList()
                                };

                                q.Answer = JsonConvert.SerializeObject(questionCorrectAnswer1);
                            }
                            catch (Exception ex)
                            {
                                throw new SangamException(ErrorResource.ErrorParsingCorrectAnswerQuestionCSV, ErrorResourceCode.ErrorParsingCorrectAnswerQuestionCSV, HttpStatusCode.BadRequest, Severity.Ordinary, ex);
                            }                                                      
                        }
                        else
                        {
                            parsed = int.TryParse(questionData.CorrectAnswer, out intAnswer);
                            if (!parsed)
                            {
                                throw new SangamException(ErrorResource.ErrorParsingCorrectAnswerQuestionCSV, ErrorResourceCode.ErrorParsingCorrectAnswerQuestionCSV, HttpStatusCode.BadRequest, Severity.Ordinary);
                            }

                            QuestionCorrectAnswers questionCorrectAnswers1 = new QuestionCorrectAnswers()
                            {
                                CorrectAnswers = new List<int>() { intAnswer }
                            };
                            q.Answer = JsonConvert.SerializeObject(questionCorrectAnswers1);
                        }

                        q.AnswerOptions = PopulateAnswerOptions(questionData);
                        break;

                    case (int)Mlx.Models.Enums.QuestionType.FillBlank:
                        q.Answer = questionData.CorrectAnswer;
                        q.AnswerOptions = string.Empty;
                        break;

                    case (int)Mlx.Models.Enums.QuestionType.TrueFalse:
                        q.Answer = questionData.CorrectAnswer;
                        q.AnswerOptions = (!string.IsNullOrWhiteSpace(questionData.Choice1) && !string.IsNullOrWhiteSpace(questionData.Choice2)) ?
                                           PopulateAnswerOptions(questionData) : string.Empty;
                        break;

                    default:
                        throw new SangamException(ErrorResource.ErrorQuestionTypeNotSupported, ErrorResourceCode.ErrorQuestionTypeNotSupported, HttpStatusCode.BadRequest, LoggingConstants.Severity.Ordinary);
                }

                if (!string.IsNullOrWhiteSpace(questionData.AnswerExplanation))
                {                  
                    q.AnswerComments = questionData.AnswerExplanation;
                }

                questions.Add(q);             
            }

            if (questions.Count > 0)
            {
                IQuestion questionDAO = dataAccessFactory.GetQuestionInstance();
                questionDAO.AddQuestions(questions);
                importedQuestionsCount = questions.Count;          
            }
        }

        /// <summary>
        /// Populate answer options.
        /// </summary>
        /// <param name="questionData">Question data</param>
        /// <returns>Serialized answer options object</returns>
        private string PopulateAnswerOptions(QuestionsCSVData questionData)
        {
            List<string> answerOptions = new List<string>() { questionData.Choice1 };
            if (!string.IsNullOrWhiteSpace(questionData.Choice2))
            {
                answerOptions.Add(questionData.Choice2);
                if (!string.IsNullOrWhiteSpace(questionData.Choice3))
                {
                    answerOptions.Add(questionData.Choice3);
                    if (!string.IsNullOrWhiteSpace(questionData.Choice4))
                    {
                        answerOptions.Add(questionData.Choice4);
                        if (!string.IsNullOrWhiteSpace(questionData.Choice5))
                        {
                            answerOptions.Add(questionData.Choice5);
                            if (!string.IsNullOrWhiteSpace(questionData.Choice6))
                            {
                                answerOptions.Add(questionData.Choice6);
                            }
                        }
                    }
                }
            }

            QuestionAnswersOptions qao = new QuestionAnswersOptions() { AnswersOptions = answerOptions };
            return JsonConvert.SerializeObject(qao);
        }
    }
}