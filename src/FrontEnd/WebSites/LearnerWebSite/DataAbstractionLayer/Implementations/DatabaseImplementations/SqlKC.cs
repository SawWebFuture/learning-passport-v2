// ***********************************************************************
// <copyright file="SqlKC.cs" company="Microsoft Corporation">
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
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Polly;

    /// <summary>
    /// Class SQL KC
    /// </summary>
    public class SqlKC : SqlCommonTask, IDBKC
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlKC"/> class.
        /// </summary>
        public SqlKC()
            : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlKC"/> class.
        /// </summary>
        /// <param name="context">Container context</param>
        public SqlKC(MlxContainer context)
        {
            this.Init(context);
        }

        /// <summary>
        /// Add update knowledge check
        /// </summary>
        /// <param name="kCObj">Knowledge check object</param>
        /// <param name="courseId">Course Id</param>
        /// <param name="userId">User Id</param>
        /// <param name="courseItemUuid">CourseItem Uuid</param>
        /// <returns>KC Id</returns>
        public int AddUpdateKC(Mlx.Models.KC kCObj, int courseId, int userId, string courseItemUuid = null)
        {
            var knowledgeCheckId = new ObjectParameter("kcId", Convert.ToInt32(kCObj.Id, CultureInfo.InvariantCulture));
            this.DbContext.spAddUpdateKC(userId, courseId, kCObj.DisplayOrder, Convert.ToInt32(kCObj.TotalScore, CultureInfo.InvariantCulture), new DateTimeWithZone(DateTime.Parse(kCObj.StartTime.TrimEnd('Z'), CultureInfo.InvariantCulture)).LocalTime, new DateTimeWithZone(DateTime.Parse(kCObj.EndTime.TrimEnd('Z'), CultureInfo.InvariantCulture)).LocalTime, kCObj.Title, kCObj.Description, knowledgeCheckId, kCObj.IsCertificationKc, kCObj.IsShuffleQuestions, kCObj.IsAnswerCorrectnessHidden, kCObj.PassingPercent, kCObj.QuizType, kCObj.NumOfAttempts > 0 ? kCObj.NumOfAttempts : 1, kCObj.Uuid, courseItemUuid);
            return (int)knowledgeCheckId.Value;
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
            this.DbContext.spAddKCQuestions(knowledgeCheckId, inputQuestions.QuestionsIdsString, inputQuestions.RemoveOldQuestions, courseId, userId);
        }

        /// <summary>
        /// Gets the quizzes created by admin.
        /// </summary>
        /// <param name="adminId">The admin identifier.</param>
        /// <returns>List of Quizzes</returns>
        public List<DataAccess.Entities.KC> GetQuizzesCreatedByAdmin(int adminId)
        {
            return this.DbContext.KC.Where(kc => kc.AuthorId == adminId).ToList();
        }

        /// <summary>
        /// Gets mapping of KCIds UUID to sync
        /// </summary>
        /// <returns>A list of tuples that represents this mapping</returns>
        public List<(int, string)> GetAllKCsMappingMetadata()
        {
            return this.DbContext.KC.AsEnumerable().Select(x => (x.KCId, x.Uuid.ToString())).ToList();
        }

        /// <summary>
        /// Get KC by UUID
        /// </summary>
        /// <param name="kcUUID">KC UUID</param>
        public Task<DataAccess.Entities.KC> GetKCByUUIDAsync(string kcUUID)
        {
            Guid kcGUID = Guid.Parse(kcUUID);
            return this.DbContext.KC.FirstOrDefaultAsync(kc => kc.Uuid == kcGUID);
        }

        /// <summary>
        /// Gets the course quizzes for publishing.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>List Course QuizContentList .</returns>
        public Task<List<QuizContent>> GetCourseQuizzesContentForPublishingAsync(int courseId)
        {
            return this.DbContext.CourseItems.Where(ci => ci.CourseId == courseId)
                .Join(this.DbContext.KC, ci => ci.CourseItemId, kc => kc.CourseItemId, (ci, kc) => kc)
                .Select(kc => new QuizContent
                {
                    QuizId = kc.KCId,
                    NumberOfQuestions = kc.TotalQuestions
                }).ToListAsync();
        }

        /// <summary>
        /// Check whether a quiz exist with a specific identifier or not.
        /// </summary>
        /// <param name="quizId">The quiz Id.</param>
        /// <returns>True, if quiz exists in the database.</returns>
        public async Task<bool> IsValidQuizAsync(int quizId)
        {
            return await this.DbContext.KC.AnyAsync(q => q.KCId == quizId);
        }
    }
}