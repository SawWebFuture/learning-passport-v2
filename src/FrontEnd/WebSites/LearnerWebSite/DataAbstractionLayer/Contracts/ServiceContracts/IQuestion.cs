// ***********************************************************************
// <copyright file="IQuestion.cs" company="Microsoft Corporation">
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
    /// Interface for Question
    /// </summary>
    public interface IQuestion
    {
        /// <summary>
        /// Add question
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="questionId">Question Id</param>
        /// <param name="questionContent">Question content</param>
        /// <param name="userId">User Id</param>
        /// <returns>The question Id</returns>
        int Add(int courseId, int questionId, AddUpdateQuestion questionContent, int userId);

        /// <summary>
        /// Add questions
        /// </summary>
        /// <param name="questions">Input questions</param>
        void AddQuestions(List<DataAccess.Entities.Question> questions);

        /// <summary>
        /// Add question tags
        /// </summary>
        /// <param name="questionId">Question Id</param>
        /// <param name="tags">Question tags</param>
        /// <param name="userId">User Id</param>
        void AddQuestionTags(int questionId, string tags, int userId);

        /// <summary>
        /// Get questions for user
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <returns>Questions for user</returns>
        IEnumerable<spGetQuestions_Result> GetQuestionsForUser(int userId);

        /// <summary>
        /// Gets the questions created by admin.
        /// </summary>
        /// <param name="adminId">The admin identifier.</param>
        /// <returns>List of Questions</returns>
        List<DataAccess.Entities.Question> GetQuestionsCreatedByAdmin(int adminId);

        /// <summary>
        /// Gets mapping of question ids with metadata unique to sync
        /// </summary>
        /// <returns>A list of tuples that represents this mapping</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.SpacingRules", "SA1009:ClosingParenthesisMustBeSpacedCorrectly", Justification = "Requires StyleCop Update.")]
        List<(int, string)> GetAllQuestionsMappingMetadata();

        /// <summary>
        /// Get question by UUID
        /// </summary>
        /// <param name="questionUUID">Question UUID</param>
        Task<QuestionDTO> GetQuestionByUUIDAsync(string questionUUID);
    }
}