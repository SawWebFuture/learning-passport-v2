// ***********************************************************************
// <copyright file="SqlLearnerModuleProgress.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Entity;
    using System.Data.SqlClient;
    using System.Data.SqlTypes;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// SQL Implementation of ILearnerModuleProgress interface
    /// </summary>
    public class SqlLearnerModuleProgress : SqlCommonTask, ILearnerModuleProgress
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlLearnerModuleProgress"/> class.
        /// </summary>
        public SqlLearnerModuleProgress()
        {
            this.Init(null);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlLearnerModuleProgress"/> class.
        /// </summary>
        /// <param name="context">The context</param>
        public SqlLearnerModuleProgress(MlxContainer context)
        {
            this.Init(context);
        }

        /// <summary>
        /// Gets the list of user lessons
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <returns>List of learner module progress</returns>
        public List<LearnerModuleProgress> GetListOfUserLessons(int userId)
        {
            return (from lmp in this.DbContext.LearnerModuleProgress.Where(x => x.UserId == userId)
                    join lesson in this.DbContext.Lesson on lmp.CourseItemId equals lesson.CourseItemId
                    select lmp).ToList();
        }

        /// <summary>
        /// Gets the lesson progress for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of LearnerProgressForCourseItem</returns>
        public List<LearnerProgressForCourseItem> GetLessonProgressForUser(int userId)
        {
            var lessonData = (from lmp in this.DbContext.LearnerModuleProgress.Where(x => x.UserId == userId)
                              join lesson in this.DbContext.Lesson on lmp.CourseItemId equals lesson.CourseItemId
                              join course in this.DbContext.Course on lmp.CourseId equals course.CourseID
                              select new LearnerProgressForCourseItem()
                              {
                                  CourseName = course.CourseName,
                                  Title = lesson.Title,
                                  IsCompleted = lmp.IsComplete ?? false,
                                  CompletedDate = lmp.CompletedDate
                              }).ToList();

            return lessonData;
        }

        /// <summary>
        /// Gets the quiz progress for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of LearnerProgressForCourseItem</returns>
        public List<LearnerProgressForCourseItem> GetQuizProgressForUser(int userId)
        {
            var quizData = (from lmp in this.DbContext.LearnerModuleProgress.Where(x => x.UserId == userId)
                            join quiz in this.DbContext.KC on lmp.CourseItemId equals quiz.CourseItemId
                            join course in this.DbContext.Course on lmp.CourseId equals course.CourseID
                            select new LearnerProgressForCourseItem()
                            {
                                CourseName = course.CourseName,
                                Title = quiz.Title,
                                Score = lmp.Score,
                                IsCompleted = lmp.IsComplete ?? false,
                                CompletedDate = lmp.CompletedDate
                            }).ToList();

            return quizData;
        }

        /// <summary>
        /// Gets the exam progress for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>List of Learner exam scores</returns>
        public Task<List<double>> GetExamProgressForUserAsync(int userId, int courseId)
        {
            // Get scores for all exams and lessons having positive score
            return this.DbContext.LearnerModuleProgress
            .Join(
                this.DbContext.KC,
                lmp => lmp.CourseItemId,
                a => a.CourseItemId,
                (lmp, a)
                    => new { lmp, a })
            .AsNoTracking()
            .Where(
                j =>
                    j.lmp.UserId == userId &&
                    j.lmp.CourseId == courseId &&
                    j.lmp.Score > 0 &&
                    j.a.QuizType != 0)
            .Select(j => j.lmp.Score)
            .ToListAsync();
        }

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
        public Task UpdateLessonCompletionStatusAsync(int userId, int courseId, int courseItemId, bool isComplete, int? videoProgressDuration, double score, string metadata, SqlParameter isLCAUpdatedParam)
        {
            return this.DbContext.Database.ExecuteSqlCommandAsync(
                "EXEC [MSLCatalog].[spUpdateLessonCompletionStatus] @UserId, @CourseId, @CourseItemId, @IsComplete, @VideoProgressDuration, @Score, @Metadata, @IsLCAUpdated OUTPUT",
                new SqlParameter("@UserId", userId)
                {
                    SqlDbType = SqlDbType.Int
                },
                new SqlParameter("@CourseId", courseId)
                {
                    SqlDbType = SqlDbType.Int
                },
                new SqlParameter("@CourseItemId", courseItemId)
                {
                    SqlDbType = SqlDbType.Int
                },
                new SqlParameter("@IsComplete", isComplete)
                {
                    SqlDbType = SqlDbType.Bit
                },
                new SqlParameter("@VideoProgressDuration", videoProgressDuration ?? SqlInt32.Null)
                {
                    SqlDbType = SqlDbType.Int
                },
                new SqlParameter("@Score", score)
                {
                    SqlDbType = SqlDbType.Float
                },
                new SqlParameter("@Metadata", metadata)
                {
                    SqlDbType = SqlDbType.NVarChar
                },
                isLCAUpdatedParam);
        }

        /// <inheritdoc/>
        public async Task UpdateVideoLessonProgressDurationForUserAsync(int userId, int courseId, int courseItemId, int videoProgressDuration)
        {
            // Retrieve the LearnerModuleProgress entity based on the provided user, course, and course item identifiers
            var learnerModuleProgress = await this.DbContext.LearnerModuleProgress
                .FirstOrDefaultAsync(x => x.UserId == userId && x.CourseId == courseId && x.CourseItemId == courseItemId);

            // Updating the VideoProgressDuration if the entity is found
            if (learnerModuleProgress != null)
            {
                learnerModuleProgress.VideoProgressDuration = videoProgressDuration;
                await this.DbContext.SaveChangesAsync();
            }
            else
            {
                // Creating a new LMP entity if not found.
                SqlParameter isLCAUpdatedParam = new SqlParameter("@IsLCAUpdated", SqlDbType.Bit)
                {
                    Direction = ParameterDirection.Output
                };

                await UpdateLessonCompletionStatusAsync(userId, courseId, courseItemId, false, videoProgressDuration, 0.0, string.Empty, isLCAUpdatedParam);           
            }
        }

        /// <summary>
        /// Gets lesson completion status for all users for all lessons
        /// </summary>
        /// <returns>A Dictionary representing this information</returns>
        public List<(int, int, bool)> GetAllUsersLessonProgress()
        {
            Dictionary<int, int> lessonIdForCourseItemId = this.DbContext.Lesson.ToDictionary(x => x.CourseItemId, y => y.LessonId);

            return this.DbContext.LearnerModuleProgress.Where(x => lessonIdForCourseItemId.Keys.Contains(x.CourseItemId))
                                                       .Select(x => new { x.UserId, x.CourseItemId, x.IsComplete.Value })
                                                       .AsEnumerable()
                                                       .Select(x => (x.UserId, lessonIdForCourseItemId[x.CourseItemId], x.Value))
                                                       .ToList();
        }

        /// <summary>
        /// Gets number of user attempts for all users and for all quizzes
        /// </summary>
        /// <returns>A list of tuples representing this information</returns>
        public List<(int, int, int)> GetAllUsersKCAttempts()
        {
            return this.DbContext.KC.Join(this.DbContext.LearnerModuleProgress, x => x.CourseItemId, y => y.CourseItemId, (kc, lmp) => new { lmp.UserId, kc.KCId, lmp.UserAttempts })
                                    .AsEnumerable()
                                    .Select(x => (x.UserId, x.KCId, x.UserAttempts))
                                    .ToList();
        }

        /// <summary>
        /// Gets learner attempt details for specified user, course and course item.
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="userId">User Id</param>
        /// <param name="courseItemId">Course Item Id</param>
        /// <returns>The learner attempt details for the specified user, course and course item.</returns>
        public Task<LearnerAttemptDetails> GetLearnerAttemptDetailsAsync(int courseId, int userId, int courseItemId)
        {
            Task<LearnerAttemptDetails> details = this.DbContext.LearnerModuleProgress
                                 .Where(lmp => lmp.CourseId == courseId && lmp.UserId == userId && lmp.CourseItemId == courseItemId)
                                 .Select(x => new LearnerAttemptDetails()
                                 {
                                     Score = x.Score,
                                     UserAttempts = x.UserAttempts,
                                     IsCompleted = x.IsComplete ?? false
                                 })
                                 .FirstOrDefaultAsync();

            return details;
        }

        /// <summary>
        /// Gets the course's module progress for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>List of Learner module progress</returns>
        public Task<List<LearnerModuleProgress>> GetCourseProgressForUserAsync(int userId, int courseId)
        { 
            return this.DbContext.LearnerModuleProgress.Where(a => a.UserId == userId && a.CourseId == courseId)
                   .ToListAsync();
        }
    }
}