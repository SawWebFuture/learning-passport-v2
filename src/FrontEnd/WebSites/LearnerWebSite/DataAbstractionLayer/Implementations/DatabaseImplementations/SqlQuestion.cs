// ***********************************************************************
// <copyright file="SqlQuestion.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.Core.Objects;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Newtonsoft.Json;

    /// <summary>
    /// Class SQL Question
    /// </summary>
    public class SqlQuestion : SqlCommonTask, IDBQuestion
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlQuestion"/> class.
        /// </summary>
        public SqlQuestion()
             : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlQuestion"/> class.
        /// </summary>
        /// <param name="context">Container context</param>
        public SqlQuestion(MlxContainer context)
        {
            this.Init(context);
        }

        /// <summary>
        /// Add question
        /// </summary>
        /// <param name="questionId">Question Id</param>
        /// <param name="questionContent">Question content</param>
        /// <param name="userId">User Id</param>
        /// <returns>The question Id</returns>
        public int Add(int questionId, AddUpdateQuestion questionContent, int userId)
        {
            ObjectParameter questionIdParam = new ObjectParameter("questionId", typeof(int?));
            if (questionId > 0)
            {
                questionIdParam.Value = questionId;
            }

            string additionalInfo = null;

            try
            {
                if (questionContent.AdditionalInfo != null && questionContent.Type == (int)QuestionType.FillBlank)
                {
                    additionalInfo = JsonConvert.SerializeObject(questionContent.AdditionalInfo);
                }
            }
            catch (Exception ex)
            {
                throw new SangamException(ErrorResource.ErrorAdditionalInfoSerialization, ErrorResourceCode.ErrorAdditionalInfoSerialization, System.Net.HttpStatusCode.BadRequest, LoggingConstants.Severity.Ordinary, ex);
            }         

            this.DbContext.spInsertQuestion(userId, questionContent.IsPrivate, true, 0, questionContent.Type, questionContent.Content, questionContent.AnswerOptions, questionContent.Comments, questionContent.Answer, questionContent.IsShuffleAnswers, questionContent.Weightage, questionContent.Uuid, additionalInfo, questionIdParam);
            return (int)questionIdParam.Value;
        }

        /// <summary>
        /// Add question tags
        /// </summary>
        /// <param name="questionId">Question Id</param>
        /// <param name="tags">Question tags</param>
        /// <param name="userId">User Id</param>
        public void AddQuestionTags(int questionId, string tags, int userId)
        {
            this.DbContext.spAddQuestionTags(questionId, tags, userId);
        }

        /// <summary>
        /// Get questions for user
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <returns>Questions for user</returns>
        public IEnumerable<spGetQuestions_Result> GetQuestionsForUser(int userId)
        {
            return this.DbContext.spGetQuestions(userId).ToList();
        }

        /// <summary>
        /// Add questions
        /// </summary>
        /// <param name="questions">Input questions</param>
        public void AddQuestions(List<DataAccess.Entities.Question> questions)
        {
            this.DbContext.Question.AddRange(questions);
            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Gets the questions created by admin.
        /// </summary>
        /// <param name="adminId">The admin identifier.</param>
        /// <returns>List of Questions</returns>
        public List<DataAccess.Entities.Question> GetQuestionsCreatedByAdmin(int adminId)
        {
            return this.DbContext.Question.Where(q => q.MLXUser.UserID == adminId).ToList();
        }

        /// <summary>
        /// Gets mapping of question ids with UUid to sync
        /// </summary>
        /// <returns>A list of tuples that represents this mapping</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.SpacingRules", "SA1009:ClosingParenthesisMustBeSpacedCorrectly", Justification = "Requires StyleCop Update.")]
        public List<(int, string)> GetAllQuestionsMappingMetadata()
        {
            return this.DbContext.Question.AsEnumerable().Select(x => (x.QuestionId, x.Uuid.ToString())).ToList();
        }

        /// <summary>
        /// Get Question by UUID
        /// </summary>
        /// <param name="questionUUID">Question UUID</param>
        public Task<DataAccess.Entities.Question> GetQuestionByUUIDAsync(string questionUUID)
        {
            Guid questionGUID = Guid.Parse(questionUUID);
            return this.DbContext.Question.FirstOrDefaultAsync(q => q.Uuid == questionGUID);
        }
    }
}