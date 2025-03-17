// ***********************************************************************************
// <copyright file="FileHelperTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.FrontEnd.Models;
    using Moq;
    using Xunit;

    [Collection("DatabaseTests")]
    public class FileHelperTest : IDisposable
    {
        private readonly DatabaseFixture Fixture;

        private readonly FileHelper fileHelper;

        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        public FileHelperTest(DatabaseFixture fixture)
        {
            this.Fixture = fixture;
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            fileHelper = new FileHelper(mockDataAccessFactory.Object);
        }

        [Fact]
        public async Task SaveQuestionRecords_Success()
        {
            MLXUser currentUser = DbTestsHelper.CreateUser("testQuestionsImport", 127);
            var mockQuestion = new Mock<IQuestion>();
            var mockUser = new Mock<IUser>();

            mockDataAccessFactory.Setup(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUser.Object);
            mockDataAccessFactory.Setup(m => m.GetQuestionInstance()).Returns(mockQuestion.Object);

            mockQuestion.Setup(mq => mq.AddQuestions(It.IsAny<List<Microsoft.Learning.Mlx.DataAccess.Entities.Question>>()))
                   .Callback(() =>
                    {
                    }).Verifiable();

            mockUser.Setup(mu => mu.Get(It.IsAny<int>())).Returns(currentUser);

            List<QuestionsCSVData> questionList = new List<QuestionsCSVData>();
            QuestionsCSVData question1 = new QuestionsCSVData()
            {
                SerialNumber = "1",
                QuestionType = "Multiple choice",
                QuestionText = "Which of these is a bird?",
                Choice1 = "Sparrow",
                Choice2 = "Parrot",
                Choice3 = "Eagle",
                Choice4 = "Elephant",
                CorrectAnswer = "1;2;3",
                AnswerExplanation = "Sparrow Explanation; ;Eagle Explanation",
                PartialMarkingEnabled = null,
                TotalMarks = null
            };
            questionList.Add(question1);
            int importedQuestions;
            fileHelper.SaveQuestionRecordsToDB(questionList, out importedQuestions, currentUser.UserID);

            mockQuestion.Verify(x => x.AddQuestions(It.IsAny<List<Question>>()), Times.Once);
            Assert.Equal(1, importedQuestions);
        }
   
        [Fact]
        public void SaveQuestionRecords_ThrowsException_TypeNotSupported()
        {
            MLXUser currentUser = DbTestsHelper.CreateUser("testQuestionsImport", 127);
            var mockQuestion = new Mock<IQuestion>();
            var mockUser = new Mock<IUser>();

            mockDataAccessFactory.Setup(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUser.Object);
            mockDataAccessFactory.Setup(m => m.GetQuestionInstance()).Returns(mockQuestion.Object);

            mockQuestion.Setup(mq => mq.AddQuestions(It.IsAny<List<Microsoft.Learning.Mlx.DataAccess.Entities.Question>>()))
                   .Callback(() =>
                   {
                   }).Verifiable();

            mockUser.Setup(mu => mu.Get(It.IsAny<int>())).Returns(currentUser);

            List<QuestionsCSVData> questionList = new List<QuestionsCSVData>();
            QuestionsCSVData question1 = new QuestionsCSVData()
            {
                SerialNumber = "1",
                QuestionType = "Test choice",
                QuestionText = "Which of these is a bird?",
                Choice1 = "Sparrow",
                Choice2 = "Parrot",
                Choice3 = "Eagle",
                Choice4 = "Elephant",
                CorrectAnswer = "1;2;3",
                AnswerExplanation = "Sparrow Explanation",
                PartialMarkingEnabled = null,
                TotalMarks = null
            };
            questionList.Add(question1);
            int importedQuestions = 0;

            SangamException ex = Assert.Throws<SangamException>(() => fileHelper.SaveQuestionRecordsToDB(questionList, out importedQuestions, currentUser.UserID));
            Assert.Equal(ErrorResource.ErrorQuestionTypeNotSupported, ex.Message);
            Assert.Equal(ErrorResourceCode.ErrorQuestionTypeNotSupported, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
            Assert.Equal(0, importedQuestions);
            mockQuestion.Verify(x => x.AddQuestions(It.IsAny<List<Question>>()), Times.Never);
        }

        /// <summary>
        /// Cleanup all tables post the run.
        /// [TODO]:: find a better way to do this.
        /// </summary>
        public void Dispose()
        {
            using (var dbContext = DbTestsHelper.GetDatabaseContext())
            {
                dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.MLXUser WHERE EmailAddress = 'testQuestionsImport'");          
                dbContext.SaveChanges();
            }
        }
    }
}