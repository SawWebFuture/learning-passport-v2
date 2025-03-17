// <copyright file="SqlKCTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Core;
    using System.Globalization;
    using System.Linq;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Xunit;
    using Models = Microsoft.Learning.Mlx.Models;

    [Collection("DatabaseTests")]
    public class SqlKCTest : IDisposable
    {
        private readonly DatabaseFixture Fixture;

        private readonly IDBKC sqlKC;

        public SqlKCTest(DatabaseFixture fixture)
        {
            this.Fixture = fixture;
            this.sqlKC = new SqlKC(DbTestsHelper.GetDatabaseContext());
        }

        [Theory]
        [MemberData(nameof(KCData))]
        public void AddKC_ShouldCreateNewKCForCourse_SuperAdmin(Models.KC testKC, Models.CertificateStatus certificateStatus, int displayOrder)
        {
            Course course = DbTestsHelper.CreateCourse(2, false, 0, 1033, Models.CertificateStatus.CompletionStatus);
            int resultKCId = sqlKC.AddUpdateKC(testKC, course.CourseID, Fixture.AdminUser.UserID);

            // retrieve data of newly created KC
            using var context = DbTestsHelper.GetDatabaseContext();
            var newKC = context.KC.FirstOrDefault(kc => kc.KCId == resultKCId);
            var courseItem = context.CourseItems.FirstOrDefault(ci => ci.CourseItemId == newKC.CourseItemId);
            var courseFromDB = context.Course.FirstOrDefault(c => c.CourseID == course.CourseID);

            CompareKCEntities(testKC, newKC);

            Assert.Equal((byte)certificateStatus, courseFromDB.CertificateStatus);
            Assert.Equal(displayOrder, courseItem.DisplayOrder);
        }

        [Theory]
        [MemberData(nameof(KCData))]
        public void AddKC_ShouldCreateNewKCForCourse_CourseAdmin(Models.KC testKC, Models.CertificateStatus certificateStatus, int displayOrder)
        {
            Course course = DbTestsHelper.CreateCourse(2, false, 0, 1033, Models.CertificateStatus.CompletionStatus);
            MLXUser courseAdmin = DbTestsHelper.CreateUser("courseAdmin", 4);
            DbTestsHelper.AddCourseAdmin(course, courseAdmin);

            int resultKCId = sqlKC.AddUpdateKC(testKC, course.CourseID, courseAdmin.UserID);

            // retrieve data of newly created KC
            using var context = DbTestsHelper.GetDatabaseContext();
            var newKC = context.KC.FirstOrDefault(kc => kc.KCId == resultKCId);
            var courseItem = context.CourseItems.FirstOrDefault(ci => ci.CourseItemId == newKC.CourseItemId);
            var courseFromDB = context.Course.FirstOrDefault(c => c.CourseID == course.CourseID);

            CompareKCEntities(testKC, newKC);

            Assert.Equal((byte)certificateStatus, courseFromDB.CertificateStatus);
            Assert.Equal(displayOrder, courseItem.DisplayOrder);
        }

        [Fact]
        public void AddKC_ShouldRaiseError_CannotAdminCourse()
        {
            Course course = DbTestsHelper.CreateCourse(2, false);
            var ex = Assert.Throws<EntityCommandExecutionException>(() => sqlKC.AddUpdateKC(TestConstants.GetTestPracticeQuiz(), course.CourseID, Fixture.User.UserID));
        }

        [Fact]
        public void UpdateKC_ShouldUpdateKC_SuperAdmin()
        {
            // create new KC
            Course course = DbTestsHelper.CreateCourse(2, false);
            int newKCId = DbTestsHelper.CreateQuiz(course.CourseID, 1).KCId;

            Models.KC updatedKC = new Models.KC
            {
                Title = "Mock Exam Updated",
                QuizType = (byte)Microsoft.Learning.Mlx.Models.QuizType.Exam,
                IsShuffleQuestions = false,
                TotalScore = "100",
                PassingPercent = 80,
                NumOfAttempts = 5,
                IsCertificationKc = true,
                StartTime = DateTime.UtcNow.ToString(),
                EndTime = DateTime.UtcNow.ToString(),
                Id = Convert.ToString(newKCId, CultureInfo.InvariantCulture)
            };

            int updatedKCId = sqlKC.AddUpdateKC(updatedKC, course.CourseID, Fixture.AdminUser.UserID);

            // retrieve data of newly created KC
            using var context = DbTestsHelper.GetDatabaseContext();
            var updatedKCFromDb = context.KC.FirstOrDefault(kc => kc.KCId == updatedKCId);

            CompareKCEntities(updatedKC, updatedKCFromDb);
        }

        [Fact]
        public void AddQuestionsToKC_ShouldRaiseError_CannotAdminCourse()
        {
            Course course = DbTestsHelper.CreateCourse(2, false);
            int knowledgeCheckId = DbTestsHelper.CreateQuiz(course.CourseID, 1).KCId;

            Models.AddKCQuestions questionIds = new Models.AddKCQuestions
            {
                QuestionsIdsString = "3003,3004",
                RemoveOldQuestions = true
            };

            var ex = Assert.Throws<EntityCommandExecutionException>(() => sqlKC.AddQuestionsToKC(knowledgeCheckId, questionIds, course.CourseID, Fixture.User.UserID));
        }

        [Fact]
        public void AddQuestionsToKC_ShouldAddQuestionsToKC_SuperAdmin()
        {
            Course course = DbTestsHelper.CreateCourse(2, false);
            int kcId = DbTestsHelper.CreateQuiz(course.CourseID, 1).KCId;

            // create first question
            int newQuestionId1 = DbTestsHelper.CreateQuestion();

            Models.AddKCQuestions questionIds = new Models.AddKCQuestions
            {
                QuestionsIdsString = string.Join(',', newQuestionId1),
                RemoveOldQuestions = true
            };

            // add to KC
            sqlKC.AddQuestionsToKC(kcId, questionIds, course.CourseID, Fixture.AdminUser.UserID);

            using var context = DbTestsHelper.GetDatabaseContext();
            var resultSet = context.KCQuestion.Where(kcq => kcq.KCId == kcId).AsEnumerable();

            // verify that there should be only 1 entry corresponding to the KC in KCQuestion
            Assert.Single(resultSet);

            int newQuestionId2 = DbTestsHelper.CreateQuestion();
            int newQuestionId3 = DbTestsHelper.CreateQuestion();

            Models.AddKCQuestions newQuestionIds = new Models.AddKCQuestions
            {
                QuestionsIdsString = string.Join(',', newQuestionId2, newQuestionId3),
                RemoveOldQuestions = true
            };

            sqlKC.AddQuestionsToKC(kcId, newQuestionIds, course.CourseID, Fixture.AdminUser.UserID);

            var resultSetAfterSecondInsert = context.KCQuestion.Where(kcq => kcq.KCId == kcId).AsEnumerable();
            var firstQuestionPresent = context.KCQuestion.Any(kcq => kcq.KCId == kcId && kcq.QuestionId == newQuestionId1);
            var kc = context.KC.FirstOrDefault(kc => kc.KCId == kcId);

            Assert.Equal(2, kc.TotalQuestions);
            Assert.False(firstQuestionPresent);
            Assert.Equal(2, resultSetAfterSecondInsert.Count());

            Assert.Collection(
                resultSetAfterSecondInsert,
                item => Assert.Equal(1, item.DisplayOrder),
                item => Assert.Equal(2, item.DisplayOrder));
        }

        [Fact]
        public void AddQuestionsToKC_ShouldAddQuestionsToKC_CourseAdmin()
        {
            Course course = DbTestsHelper.CreateCourse(2, false);
            MLXUser courseAdmin = DbTestsHelper.CreateUser("courseAdmin", 4);
            DbTestsHelper.AddCourseAdmin(course, courseAdmin);
            int kcId = DbTestsHelper.CreateQuiz(course.CourseID, 1).KCId;

            // create first question
            int newQuestionId1 = DbTestsHelper.CreateQuestion();

            Models.AddKCQuestions questionIds = new Models.AddKCQuestions
            {
                QuestionsIdsString = string.Join(',', newQuestionId1),
                RemoveOldQuestions = true
            };

            // add to KC
            sqlKC.AddQuestionsToKC(kcId, questionIds, course.CourseID, courseAdmin.UserID);

            using var context = DbTestsHelper.GetDatabaseContext();
            var resultSet = context.KCQuestion.Where(kcq => kcq.KCId == kcId).AsEnumerable();

            // verify that there should be only 1 entry corresponding to the KC in KCQuestion
            Assert.Single(resultSet);

            int newQuestionId2 = DbTestsHelper.CreateQuestion();
            int newQuestionId3 = DbTestsHelper.CreateQuestion();

            Models.AddKCQuestions newQuestionIds = new Models.AddKCQuestions
            {
                QuestionsIdsString = string.Join(',', newQuestionId2, newQuestionId3),
                RemoveOldQuestions = true
            };

            sqlKC.AddQuestionsToKC(kcId, newQuestionIds, course.CourseID, courseAdmin.UserID);

            var resultSetAfterSecondInsert = context.KCQuestion.Where(kcq => kcq.KCId == kcId).AsEnumerable();
            var firstQuestionEntryExists = context.KCQuestion.Any(kcq => kcq.KCId == kcId && kcq.QuestionId == newQuestionId1);
            var kc = context.KC.FirstOrDefault(kc => kc.KCId == kcId);

            Assert.Equal(2, kc.TotalQuestions);
            Assert.False(firstQuestionEntryExists);

            Assert.Equal(2, resultSetAfterSecondInsert.Count());

            Assert.Collection(
                resultSetAfterSecondInsert,
                item => Assert.Equal(1, item.DisplayOrder),
                item => Assert.Equal(2, item.DisplayOrder));
        }

        public void Dispose()
        {
            using var context = DbTestsHelper.GetDatabaseContext();
            context.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.CourseInstructors");
            context.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.CourseItems");
            context.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.KCQuestion");
            context.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.Question");
            context.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.KC");
            context.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.Course");
            context.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.MLXUser WHERE EmailAddress=\'courseAdmin\'");
        }

        /// <summary>
        /// List of test KC data
        /// </summary>
        public static IEnumerable<object[]> KCData => new List<object[]>
        {
            new object[] { TestConstants.GetTestPracticeQuiz(), Models.CertificateStatus.CompletionStatus, 1 },
            new object[] { TestConstants.GetTestExam(), Models.CertificateStatus.CertificationQuiz, 10 }
        };

        private void CompareKCEntities(Models.KC actual, KC result)
        {
            Assert.Equal(actual.Title, result.Title);
            Assert.Equal(actual.QuizType, result.QuizType);
            Assert.Equal(actual.NumOfAttempts, result.NumOfAttempts);
            Assert.Equal(Convert.ToInt32(actual.TotalScore, CultureInfo.InvariantCulture), result.TotalScore);
            Assert.Equal(actual.IsShuffleQuestions, result.IsShuffleQuestions);
            Assert.Equal(actual.IsCertificationKc, result.IsCertificationKc);
            Assert.Equal(actual.PassingPercent, result.PassingPercent);
        }
    }
}
