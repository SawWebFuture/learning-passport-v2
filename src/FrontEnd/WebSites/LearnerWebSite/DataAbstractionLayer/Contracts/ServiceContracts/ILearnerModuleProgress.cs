// ***********************************************************************
// <copyright file="ILearnerModuleProgress.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System.Collections.Generic;
    using System.Data.SqlClient;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface for learner progress related functions
    /// </summary>
    public interface ILearnerModuleProgress
    {
        /// <summary>
        /// Gets lesson completion status for all users for all lessons
        /// </summary>
        /// <returns>A Dictionary representing this information</returns>
        List<(int, int, bool)> GetAllUsersLessonProgress();

        /// <summary>
        /// Gets the list of user lessons
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <returns>List of learner module progress</returns>
        List<LearnerModuleProgress> GetListOfUserLessons(int userId);

        /// <summary>
        /// Gets the lesson progress for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of LearnerProgressForCourseItem</returns>
        List<LearnerProgressForCourseItem> GetLessonProgressForUser(int userId);

        /// <summary>
        /// Gets the quiz progress for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of LearnerProgressForCourseItem</returns>
        List<LearnerProgressForCourseItem> GetQuizProgressForUser(int userId);

        /// <summary>
        /// Gets the exam progress for user of a specific course.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>List of Learner exam scores</returns>
        Task<List<double>> GetExamProgressForUserAsync(int userId, int courseId);

        /// <summary>
        /// Updates lesson completion status in learner module progress
        /// </summary>
        /// <param name="userId">user Id</param>
        /// <param name="courseId">Course Id</param>
        /// <param name="courseItemId">Course Item Id</param>
        /// <param name="isComplete">If complete</param>
        /// <param name="videoProgressDuration">video progress duration</param>
        /// <param name="score">The Score</param>
        /// <param name="metadata">The metadata</param>
        /// <param name="isLCAUpdatedParam">updated param</param>
        Task UpdateLessonCompletionStatusAsync(int userId, int courseId, int courseItemId, bool isComplete, int? videoProgressDuration, double score, string metadata, SqlParameter isLCAUpdatedParam);

        /// <summary>
        /// Updates the video progress duration for a specific user, course, and course item.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="courseItemId">The course item identifier.</param>
        /// <param name="videoProgressDuration">The updated video progress duration.</param>
        /// <param name="currentCompletionStatus">The current completion status.</param>
        Task UpdateVideoLessonProgressDurationForUserAsync(int userId, int courseId, int courseItemId, int videoProgressDuration);

        /// <summary>
        /// Gets number of user attempts for all users and for all quizzes
        /// </summary>
        /// <returns>A list of tuples representing this information</returns>
        List<(int, int, int)> GetAllUsersKCAttempts();

        /// <summary>
        /// Gets learner attempt details for specified user, course and course item.
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="userId">User Id</param>
        /// <param name="courseItemId">Course Item Id</param>
        /// <returns>The learner attempt details for the specified user, course and course item.</returns>
        Task<LearnerAttemptDetails> GetLearnerAttemptDetailsAsync(int courseId, int userId, int courseItemId);

        /// <summary>
        /// Gets the course's module progress for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>List of Learner module progress</returns>
        Task<List<LearnerModuleProgress>> GetCourseProgressForUserAsync(int userId, int courseId);
    }
}