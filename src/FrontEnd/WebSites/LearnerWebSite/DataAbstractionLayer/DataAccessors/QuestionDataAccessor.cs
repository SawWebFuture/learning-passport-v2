// ***********************************************************************
// <copyright file="QuestionDataAccessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.DAL.DataAccessors
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using AutoMapper;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Question Data Accessor.
    /// </summary>
    public class QuestionDataAccessor : IQuestion
    {
        /// <summary>
        /// Instance of DB Question service
        /// </summary>
        private readonly IDBQuestion databaseQuestion;

        /// <summary>
        /// Instance of Cache Course service
        /// </summary>
        private readonly ICCourse cacheCourse;

        /// <summary>
        /// Instance of Mapper
        /// </summary>
        private readonly IMapper mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="QuestionDataAccessor"/> class.
        /// </summary>
        /// <param name="logger">Logger</param>
        /// <param name="mapper">Mapper</param>
        /// <param name="type">Database type</param>
        public QuestionDataAccessor(ILogger logger, IMapper mapper, DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                this.databaseQuestion = new SqlQuestion();
            }

            this.cacheCourse = new CacheCourse(logger, CacheFactory.GetCacheInstance());
            this.mapper = mapper;
        }

        /// <summary>
        /// Add question
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="questionId">Question Id</param>
        /// <param name="questionContent">Question content</param>
        /// <param name="userId">User Id</param>
        /// <returns>The question Id</returns>
        public int Add(int courseId, int questionId, AddUpdateQuestion questionContent, int userId)
        {
            this.cacheCourse.RemoveCourseMetaData(courseId);
            int result = this.databaseQuestion.Add(questionId, questionContent, userId);
            this.cacheCourse.RemoveCourseMetaData(courseId);
            return result;
        }

        /// <summary>
        /// Add questions
        /// </summary>
        /// <param name="questions">Input questions</param>
        public void AddQuestions(List<DataAccess.Entities.Question> questions)
        {
            this.databaseQuestion.AddQuestions(questions);
        }

        /// <summary>
        /// Add question tags
        /// </summary>
        /// <param name="questionId">Question Id</param>
        /// <param name="tags">Question tags</param>
        /// <param name="userId">User Id</param>
        public void AddQuestionTags(int questionId, string tags, int userId)
        {
            this.databaseQuestion.AddQuestionTags(questionId, tags, userId);
        }

        /// <summary>
        /// Gets mapping of question ids with metadata unique to sync
        /// </summary>
        /// <returns>A list of tuples that represents this mapping</returns>
        public List<(int, string)> GetAllQuestionsMappingMetadata()
        {
            return this.databaseQuestion.GetAllQuestionsMappingMetadata();
        }

        /// <summary>
        /// Gets the questions created by admin.
        /// </summary>
        /// <param name="adminId">The admin identifier.</param>
        /// <returns>List of Questions</returns>
        public List<DataAccess.Entities.Question> GetQuestionsCreatedByAdmin(int adminId)
        {
            return this.databaseQuestion.GetQuestionsCreatedByAdmin(adminId);
        }

        /// <summary>
        /// Get questions for user
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <returns>Questions for user</returns>
        public IEnumerable<spGetQuestions_Result> GetQuestionsForUser(int userId)
        {
            return this.databaseQuestion.GetQuestionsForUser(userId);
        }

        /// <summary>
        /// Get question by UUID
        /// </summary>
        /// <param name="questionUUID">Question UUID</param>
        public async Task<QuestionDTO> GetQuestionByUUIDAsync(string questionUUID)
        {
            DataAccess.Entities.Question question = await this.databaseQuestion.GetQuestionByUUIDAsync(questionUUID);
            return mapper.Map<QuestionDTO>(question);
        }
    }
}
