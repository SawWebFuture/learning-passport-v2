// <copyright file="SqlQuestionTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Core;
    using System.Linq;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;
    using Xunit;
    using DALEntities = Microsoft.Learning.Mlx.DataAccess.Entities;

    [Collection("DatabaseTests")]
    public class SqlQuestionTests : IDisposable
    {
        private readonly DatabaseFixture Fixture;

        private readonly IDBQuestion sqlQuestion;

        public SqlQuestionTests(DatabaseFixture fixture)
        {
            this.Fixture = fixture;
            this.sqlQuestion = new SqlQuestion(DbTestsHelper.GetDatabaseContext());
        }

        [Theory]
        [MemberData(nameof(ValidAuthorRoleTypeBitmasks))]
        public void Add_ShouldCreateNewQuestionEntry_ValidData(int authorRoleTypeBitmask)
        {
            DALEntities.MLXUser newAdmin = DbTestsHelper.CreateUser("sqlQuestionTestUser", authorRoleTypeBitmask);
            var testQuestionData = TestConstants.GetTestQuestion();
            int resultQuestionId = sqlQuestion.Add(-1, testQuestionData, newAdmin.UserID);

            using var context = DbTestsHelper.GetDatabaseContext();
            var questionFromDb = context.Question.FirstOrDefault(q => q.QuestionId == resultQuestionId);

            CompareQuestionEntities(testQuestionData, questionFromDb);
        }

        [Theory]
        [MemberData(nameof(InvalidAuthorRoleTypeBitmasks))]
        public void Add_ThrowEFException_InvalidAuthorRole(int authorRoleTypeBitmask)
        {
            DALEntities.MLXUser newAdmin = DbTestsHelper.CreateUser("sqlQuestionTestUser", authorRoleTypeBitmask);
            var testQuestionData = TestConstants.GetTestQuestion();
            var ex = Assert.Throws<EntityCommandExecutionException>(() => sqlQuestion.Add(-1, testQuestionData, newAdmin.UserID));
        }

        [Theory]
        [MemberData(nameof(InvalidQuestionData))]
        public void Add_ThrowEFException_InvalidData(AddUpdateQuestion testQuestionData)
        {
            var ex = Assert.Throws<EntityCommandExecutionException>(() => sqlQuestion.Add(-1, testQuestionData, Fixture.AdminUser.UserID));
        }

        [Fact]
        public void UpdateQuestion_ShouldUpdateQuestion_SuperAdmin()
        {
            int newQuestionId = DbTestsHelper.CreateQuestion(3);
            AddUpdateQuestion updatedQuestionData = new AddUpdateQuestion
            {
                Content = "Updated Question Content",
                AnswerOptions = "Updated Answer Options",
                Answer = "Updated Answer",
                AdditionalInfo = DbTestsHelper.PopulateAdditionalInfo(),
                Type = 3
            };

            int resultQuestionId = sqlQuestion.Add(newQuestionId, updatedQuestionData, Fixture.AdminUser.UserID);

            using var context = DbTestsHelper.GetDatabaseContext();
            var questionFromDb = context.Question.FirstOrDefault(q => q.QuestionId == resultQuestionId);

            CompareQuestionEntities(updatedQuestionData, questionFromDb);
        }

        public void Dispose()
        {
            using var context = DbTestsHelper.GetDatabaseContext();
            context.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.Question");
            context.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.MLXUser WHERE EmailAddress = \'sqlQuestionTestUser\'");
        }

        /// <summary>
        /// List of author role type bitmask
        /// </summary>
        public static IEnumerable<object[]> ValidAuthorRoleTypeBitmasks => new List<object[]>
        {
            new object[] { 127 },
            new object[] { 5 },
            new object[] { 33 }
        };

        /// <summary>
        /// List of author role type bitmask
        /// </summary>
        public static IEnumerable<object[]> InvalidAuthorRoleTypeBitmasks => new List<object[]>
        {
            new object[] { 1 },
            new object[] { 3 },
            new object[] { 9 },
            new object[] { 17 },
        };

        /// <summary>
        /// List of invalid question data
        /// </summary>
        public static IEnumerable<object[]> InvalidQuestionData => new List<object[]>
        {
            new object[] { new AddUpdateQuestion { Content = null, AnswerOptions = "Mock Answer Options", Answer = "Mock Answer" } },
            new object[] { new AddUpdateQuestion { Content = null, AnswerOptions = null, Answer = "Mock Answer" } },
            new object[] { new AddUpdateQuestion { Content = "Mock Question Content", AnswerOptions = "Mock Answer Options", Answer = null } },
        };

        private void CompareQuestionEntities(AddUpdateQuestion actual, DALEntities.Question result)
        {
            Assert.Equal(actual.Content, result.QuestionContent);
            Assert.Equal(actual.AnswerOptions, result.AnswerOptions);
            Assert.Equal(actual.Answer, result.Answer);
            
            if (actual.AdditionalInfo != null)
            {
                Assert.NotNull(result.AdditionalInfo);
                Assert.Equal(JsonConvert.SerializeObject(actual.AdditionalInfo), result.AdditionalInfo);
            }
            else
            {
                Assert.Null(result.AdditionalInfo);
            }
        }
    }
}
