// ***********************************************************************
// <copyright file="KCDataAccessor.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// KC Data Accessor.
    /// </summary>
    public class KCDataAccessor : IKC
    {
        /// <summary>
        /// Instance of DB KC service
        /// </summary>
        private readonly IDBKC databaseKC;

        /// <summary>
        /// Instance of Cache Course service
        /// </summary>
        private readonly ICCourse cacheCourse;

        /// <summary>
        /// Instance of Mapper
        /// </summary>
        private readonly IMapper mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="KCDataAccessor"/> class.
        /// </summary>
        /// <param name="logger">Logger</param>
        /// <param name="mapper">Mapper</param>
        /// <param name="type">Database type</param>
        public KCDataAccessor(ILogger logger, IMapper mapper, DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                this.databaseKC = new SqlKC();
            }

            this.cacheCourse = new CacheCourse(logger, CacheFactory.GetCacheInstance());
            this.mapper = mapper;
        }

        /// <summary>
        /// Add KC Questions
        /// </summary>
        /// <param name="knowledgeCheckId">Knowledge check Id.</param>
        /// <param name="inputQuestions">Input questions</param>
        /// <param name="courseId">Course Id</param>
        /// <param name="userId">User Id</param>
        public void AddQuestionsToKC(int knowledgeCheckId, AddKCQuestions inputQuestions, int courseId, int userId)
        {
            this.cacheCourse.RemoveCourseMetaData(courseId);
            this.databaseKC.AddQuestionsToKC(knowledgeCheckId, inputQuestions, courseId, userId);
            this.cacheCourse.RemoveCourseMetaData(courseId);
        }

        /// <summary>
        /// Add update knowledge check
        /// </summary>
        /// <param name="knowledgeCheckObj">Knowledge check object</param>
        /// <param name="courseId">Course Id</param>
        /// <param name="userId">User Id</param>
        /// <param name="courseItemUuid">CourseItem Uuid</param>
        /// <returns>KC Id</returns>
        public int AddUpdateKC(Mlx.Models.KC knowledgeCheckObj, int courseId, int userId, string courseItemUuid = null)
        {
            this.cacheCourse.RemoveCourseMetaData(courseId);
            int result = this.databaseKC.AddUpdateKC(knowledgeCheckObj, courseId, userId, courseItemUuid);
            this.cacheCourse.RemoveCourseMetaData(courseId);
            return result;
        }

        /// <summary>
        /// Gets mapping of course item ids for KCs with metadata unique to sync
        /// </summary>
        /// <returns>A list of tuples that represents this mapping</returns>
        public List<(int, string)> GetAllKCsMappingMetadata()
        {
            return this.databaseKC.GetAllKCsMappingMetadata();
        }

        /// <summary>
        /// Gets the quizzes created by admin.
        /// </summary>
        /// <param name="adminId">The admin identifier.</param>
        /// <returns>List of Quizzes</returns>
        public List<DataAccess.Entities.KC> GetQuizzesCreatedByAdmin(int adminId)
        {
            return this.databaseKC.GetQuizzesCreatedByAdmin(adminId);
        }

        /// <summary>
        /// Get kc by UUID
        /// </summary>
        /// <param name="kcUUID">KC UUID</param>
        public async Task<KCDTO> GetKCByUUIDAsync(string kcUUID)
        {
            DataAccess.Entities.KC kc = await this.databaseKC.GetKCByUUIDAsync(kcUUID);
            return mapper.Map<KCDTO>(kc);
        }

        /// <summary>
        /// Gets the course quizzes for publishing.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>List Course QuizContentList .</returns>
        public Task<List<QuizContent>> GetCourseQuizzesContentForPublishingAsync(int courseId)
        {
            return this.databaseKC.GetCourseQuizzesContentForPublishingAsync(courseId);
        }

        /// <summary>
        /// Check whether a quiz exist with a specific identifier or not.
        /// </summary>
        /// <param name="quizId">The quiz Id.</param>
        /// <returns>True, if quiz exists in the database.</returns>
        public async Task<bool> IsValidQuizAsync(int quizId)
        {
            return await this.databaseKC.IsValidQuizAsync(quizId);
        }
    }
}
