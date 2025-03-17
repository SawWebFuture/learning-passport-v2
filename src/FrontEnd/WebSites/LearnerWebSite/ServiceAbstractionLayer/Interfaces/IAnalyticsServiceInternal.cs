// ***********************************************************************
// <copyright file="IAnalyticsServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface for Analytics Service
    /// </summary>
    public interface IAnalyticsServiceInternal
    {
        /// <summary>
        /// Gets the course progress detail report for user.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of LearnerModulesProgressDetail</returns>
        List<LearnerModulesProgressDetail> GetLearnerCourseProgressDetails(int courseId, int userId);

        /// <summary>
        /// Gets the quiz progress detail report for user.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>User Quiz Progress Details</returns>
        UserQuizProgressDetails GetLearnerQuizProgressDetails(int courseId, int quizId, int userId);

        /// <summary>
        /// Gets the learner report card.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="callerId">The calling user identifier.</param>
        /// <returns>Learner Report Card</returns>
        Task<LearnerReportCard> GetLearnerReportCardAsync(int userId, int callerId);
    }
}
