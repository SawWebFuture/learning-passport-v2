// ***********************************************************************************
// <copyright file="SqlLearnerKCAnswersFixture.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Data;
    using System.Data.SqlClient;
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// Common fixture class for all test in <see cref="SqlLearnerKCAnswersTests"/>.
    /// </summary>
    public class SqlLearnerKCAnswersFixture : IDisposable
    {
        /// <summary>
        /// Private constant value for test user identifier.
        /// </summary>
        public int TestUserId { get; private set; }

        /// <summary>
        /// Common test data for course.
        /// </summary>
        public Course TestCourse { get; private set; }

        /// <summary>
        /// Common test data for practice quiz.
        /// </summary>
        public KC TestPracticeQuiz { get; private set; }

        /// <summary>
        /// Common test data for exam quiz.
        /// </summary>
        public KC TestExamQuiz { get; private set; }

        /// <summary>
        /// Common test data for practice quiz questions.
        /// </summary>
        public Question[] TestPracticeQuestions { get; private set; }

        /// <summary>
        /// Common test data for exam quiz questions.
        /// </summary>
        public Question[] TestExamQuestions { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlLearnerKCAnswersFixture"/> class.
        /// </summary>
        public SqlLearnerKCAnswersFixture()
        {
            TestUserId = DbTestsHelper.CreateUser("testQuizLearner", 1).UserID;
            TestCourse = DbTestsHelper.CreateCourse(1);
            TestPracticeQuiz = DbTestsHelper.CreateQuiz(TestCourse.CourseID, 0);
            TestExamQuiz = DbTestsHelper.CreateQuiz(TestCourse.CourseID, 1);
            TestPracticeQuestions = DbTestsHelper.CreateQuestions(TestPracticeQuiz.KCId);
            TestExamQuestions = DbTestsHelper.CreateQuestions(TestExamQuiz.KCId);
        }

        /// <summary>
        /// Cleanup all related tables and base fixtures.
        /// </summary>
        public void Dispose()
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.OfferProduct");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.Offer");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.Course");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.KC");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.Question");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.MLXUser WHERE UserId = @UserId", new SqlParameter("@UserId", TestUserId) { SqlDbType = SqlDbType.Int });
        }
    }
}