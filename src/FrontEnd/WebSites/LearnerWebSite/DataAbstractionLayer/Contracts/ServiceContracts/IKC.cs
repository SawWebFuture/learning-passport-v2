// ***********************************************************************
// <copyright file="IKC.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface for Knowledge Check
    /// </summary>
    public interface IKC
    {
        /// <summary>
        /// Add update knowledge check
        /// </summary>
        /// <param name="knowledgeCheckObj">Knowledge check object</param>
        /// <param name="courseId">Course Id</param>
        /// <param name="userId">User Id</param>
        /// <param name="courseItemUuid">CourseItem Uuid</param>
        /// <returns>KC Id</returns>
        int AddUpdateKC(Mlx.Models.KC knowledgeCheckObj, int courseId, int userId, string courseItemUuid = null);

        /// <summary>
        /// Add KC Questions
        /// </summary>
        /// <param name="knowledgeCheckId">Knowledge check Id.</param>
        /// <param name="inputQuestions">Input questions</param>
        /// <param name="courseId">Course Id</param>
        /// <param name="userId">User Id</param>
        void AddQuestionsToKC(int knowledgeCheckId, Mlx.Models.AddKCQuestions inputQuestions, int courseId, int userId);

        /// <summary>
        /// Gets the quizzes created by admin.
        /// </summary>
        /// <param name="adminId">The admin identifier.</param>
        /// <returns>List of Quizzes</returns>
        List<DataAccess.Entities.KC> GetQuizzesCreatedByAdmin(int adminId);

        /// <summary>
        /// Gets mapping of course item ids for KCs with metadata unique to sync
        /// </summary>
        /// <returns>A list of tuples that represents this mapping</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.SpacingRules", "SA1009:ClosingParenthesisMustBeSpacedCorrectly", Justification = "Requires StyleCop Update.")]
        List<(int, string)> GetAllKCsMappingMetadata();

        /// <summary>
        /// Get KC by UUID
        /// </summary>
        /// <param name="kcUUID">KC UUID</param>
        Task<KCDTO> GetKCByUUIDAsync(string kcUUID);

        /// <summary>
        /// Gets the course quizzes for publishing.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>List Course QuizContentList .</returns>
        Task<List<QuizContent>> GetCourseQuizzesContentForPublishingAsync(int courseId);

        /// <summary>
        /// Check whether a quiz exist with a specific identifier or not.
        /// </summary>
        /// <param name="quizId">The quiz Id.</param>
        /// <returns>True, if quiz exists in the database.</returns>
        Task<bool> IsValidQuizAsync(int quizId);
    }
}