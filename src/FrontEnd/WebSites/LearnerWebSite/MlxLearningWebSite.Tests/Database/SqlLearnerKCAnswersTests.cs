// ***********************************************************************************
// <copyright file="SqlLearnerKCAnswersTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Implementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Newtonsoft.Json;
    using Xunit;

    /// <summary>
    /// Unit tests for the <see cref="SqlLearnerKCAnswers"/> class.
    /// </summary>
    [Collection("DatabaseTests")]
    public class SqlLearnerKCAnswersTests : IClassFixture<SqlLearnerKCAnswersFixture>, IDisposable
    {
        /// <summary>
        /// Private instance of the SqlLearnerKCAnswersFixture class to use populated test data.
        /// </summary>
        private readonly SqlLearnerKCAnswersFixture fixture;

        /// <summary>
        /// Private instance of the ILearnerKCAnswers class to be tested.
        /// </summary>
        private readonly ILearnerKCAnswers sqlLearnerKCAnswers;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlLearnerKCAnswersTests"/> class.
        /// </summary>
        public SqlLearnerKCAnswersTests(SqlLearnerKCAnswersFixture sqlLearnerKCAnswersFixture)
        {
            fixture = sqlLearnerKCAnswersFixture;
            sqlLearnerKCAnswers = new SqlLearnerKCAnswers(DbTestsHelper.GetDatabaseContext());
        }

        /// <summary>
        /// Tests internal server error code when null output is returned by stored procedure.
        /// </summary>
        [Fact]
        public void SubmitMultipleLearnerKCAnswers_ThrowsInternalServerError_NullOutputParameter()
        {
            SangamException ex = Assert.Throws<SangamException>(() => sqlLearnerKCAnswers.SubmitMultipleLearnerKCAnswers(fixture.TestUserId, 0, fixture.TestPracticeQuiz.KCId, -1, string.Empty, 0, 0));
            Assert.Equal(ErrorResource.NullOutputParameter, ex.Message);
            Assert.Equal(ErrorResourceCode.ErrorNullOutputParameterStoredProcedure, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.InternalServerError, ex.HttpStatusCode);
        }

        /// <summary>
        /// Tests learner attempts are updated and proper error code is returned beyond maximum allowed attempts.
        /// </summary>
        [Fact]
        public void SubmitMultipleLearnerKCAnswers_ReturnsCorrectErrorCode_MaxAttempts()
        {
            // Test learner answers for existing questions and quizzes in the fixture
            List<LearnerAnswers> detailedQuestionAnswer = new List<LearnerAnswers>()
            {
                new LearnerAnswers
                {
                    QuestionId = fixture.TestExamQuestions[0].QuestionId,
                    CorrectAnswer = "1",
                    Answer = "1",
                    IsCorrect = true
                }
            };

            string questionAnswerJson = JsonConvert.SerializeObject(detailedQuestionAnswer);
            double correctlyAnsweredWeightage = detailedQuestionAnswer.Where(x => x.IsCorrect == true).Count();
            int numberQuestionsAttempted = detailedQuestionAnswer.Count;

            // First learner attempt with one correct answer
            sqlLearnerKCAnswers.SubmitMultipleLearnerKCAnswers(fixture.TestUserId, fixture.TestCourse.CourseID, fixture.TestExamQuiz.KCId, -1, questionAnswerJson, correctlyAnsweredWeightage, numberQuestionsAttempted);

            // Verify number of learner attempts and related data is updated correctly in all tables
            VerifyLMPTableEntry(fixture.TestExamQuiz.CourseItemId, false, 50, 1);
            VerifyLKCTableEntry(fixture.TestExamQuiz.KCId, fixture.TestExamQuestions[0].QuestionId, true, "1", "1");
            VerifyLCATableEntry(0, 0, 50);

            // Second learner attempt with one correct answer
            sqlLearnerKCAnswers.SubmitMultipleLearnerKCAnswers(fixture.TestUserId, fixture.TestCourse.CourseID, fixture.TestExamQuiz.KCId, -1, questionAnswerJson, correctlyAnsweredWeightage, numberQuestionsAttempted);

            // Verify number of learner attempts and related data is updated correctly in all tables
            VerifyLMPTableEntry(fixture.TestExamQuiz.CourseItemId, false, 50, 2);
            VerifyLKCTableEntry(fixture.TestExamQuiz.KCId, fixture.TestExamQuestions[0].QuestionId, true, "1", "1");
            VerifyLCATableEntry(0, 0, 50);

            // Add another correct answer in learner attempt
            detailedQuestionAnswer.Add(new LearnerAnswers
            {
                QuestionId = fixture.TestExamQuestions[1].QuestionId,
                CorrectAnswer = JsonConvert.DeserializeObject<Answers>(fixture.TestExamQuestions[1].Answer).CorrectAnswers.FirstOrDefault(),
                Answer = JsonConvert.DeserializeObject<Answers>(fixture.TestExamQuestions[1].Answer).CorrectAnswers.FirstOrDefault(),
                IsCorrect = true
            });

            questionAnswerJson = JsonConvert.SerializeObject(detailedQuestionAnswer);
            correctlyAnsweredWeightage = detailedQuestionAnswer.Where(x => x.IsCorrect == true).Count();
            numberQuestionsAttempted = detailedQuestionAnswer.Count;

            // Another learner attempt with better score
            QuizSubmissionEntity quizSubmissionEntity = sqlLearnerKCAnswers.SubmitMultipleLearnerKCAnswers(
                fixture.TestUserId, fixture.TestCourse.CourseID, fixture.TestExamQuiz.KCId, -1, questionAnswerJson, correctlyAnsweredWeightage, numberQuestionsAttempted);

            // Verify learner attempts exceeded error is returned and score is not updated again
            Assert.Equal(ErrorResourceCode.ErrorUserAttemptsExceededAllowedAttempts, quizSubmissionEntity.ErrorCode);
            VerifyLMPTableEntry(fixture.TestExamQuiz.CourseItemId, false, 50, 2);
            VerifyLKCTableEntry(fixture.TestExamQuiz.KCId, fixture.TestExamQuestions[0].QuestionId, true, "1", "1");
            VerifyLCATableEntry(0, 0, 50);
        }

        /// <summary>
        /// Tests LMP completion status update behaviours for both practice and exam quizzes
        /// </summary>
        [Fact]
        public void SubmitMultipleLearnerKCAnswers_Success_LMPCompletionStatus()
        {
            // Test learner answers for existing questions and quizzes in the fixture
            List<LearnerAnswers> detailedQuestionAnswer = new List<LearnerAnswers>()
            {
                new LearnerAnswers
                {
                    QuestionId = fixture.TestExamQuestions[0].QuestionId,
                    CorrectAnswer = "1",
                    Answer = "1",
                    IsCorrect = true
                },
                new LearnerAnswers
                {
                    QuestionId = fixture.TestExamQuestions[1].QuestionId,
                    CorrectAnswer = "2",
                    Answer = "3",
                    IsCorrect = false
                },
                new LearnerAnswers
                {
                    QuestionId = fixture.TestExamQuestions[2].QuestionId,
                    CorrectAnswer = JsonConvert.SerializeObject(DbTestsHelper.PopulateFillBlankQuestionCorrectAnswers()),
                    FillBlankAnswers = PopulateFillBlankQuestionUserAnswers(),
                    IsCorrect = true
                },
                new LearnerAnswers
                {
                    QuestionId = fixture.TestExamQuestions[3].QuestionId,
                    CorrectAnswer = JsonConvert.SerializeObject(new TrueFalseQuestionCorrectAnswers() { CorrectAnswers = "true" }),
                    Answer = "true",
                    IsCorrect = true
                }
            };

            string questionAnswerJson = JsonConvert.SerializeObject(detailedQuestionAnswer);          
            double correctlyAnsweredWeightage = detailedQuestionAnswer.Where(x => x.IsCorrect == true).Count();
            int numberQuestionsAttempted = detailedQuestionAnswer.Count;

            // Learner attempts exam with only 1 correct answer
            QuizSubmissionEntity quizSubmissionEntity = sqlLearnerKCAnswers.SubmitMultipleLearnerKCAnswers(
                fixture.TestUserId, fixture.TestCourse.CourseID, fixture.TestExamQuiz.KCId, -1, questionAnswerJson, correctlyAnsweredWeightage, numberQuestionsAttempted);

            // Verify data is updated correctly in database and LMP CompletionStatus is false
            Assert.Equal(0, quizSubmissionEntity.ErrorCode);
            VerifyLMPTableEntry(fixture.TestExamQuiz.CourseItemId, false, 75, 1);
            VerifyLKCTableEntry(fixture.TestExamQuiz.KCId, fixture.TestExamQuestions[0].QuestionId, true, "1", "1");
            VerifyLKCTableEntry(fixture.TestExamQuiz.KCId, fixture.TestExamQuestions[1].QuestionId, false, "3", "2");
            VerifyLKCTableEntry(fixture.TestExamQuiz.KCId, fixture.TestExamQuestions[2].QuestionId, true, null, JsonConvert.SerializeObject(DbTestsHelper.PopulateFillBlankQuestionCorrectAnswers()), PopulateFillBlankQuestionUserAnswers());
            VerifyLKCTableEntry(fixture.TestExamQuiz.KCId, fixture.TestExamQuestions[3].QuestionId, true, "true", JsonConvert.SerializeObject(new TrueFalseQuestionCorrectAnswers() { CorrectAnswers = "true" }));
            VerifyLCATableEntry(0, 0, 75);

            detailedQuestionAnswer[0].QuestionId = fixture.TestPracticeQuestions[0].QuestionId;
            detailedQuestionAnswer[1].QuestionId = fixture.TestPracticeQuestions[1].QuestionId;
            detailedQuestionAnswer[2].QuestionId = fixture.TestPracticeQuestions[2].QuestionId;
            detailedQuestionAnswer[3].QuestionId = fixture.TestPracticeQuestions[3].QuestionId;

            questionAnswerJson = JsonConvert.SerializeObject(detailedQuestionAnswer);
            correctlyAnsweredWeightage = detailedQuestionAnswer.Where(x => x.IsCorrect == true).Count();
            numberQuestionsAttempted = detailedQuestionAnswer.Count;

            // Learner attempts practice quiz with only 1 correct answer
            quizSubmissionEntity = sqlLearnerKCAnswers.SubmitMultipleLearnerKCAnswers(
                fixture.TestUserId, fixture.TestCourse.CourseID, fixture.TestPracticeQuiz.KCId, -1, questionAnswerJson, correctlyAnsweredWeightage, numberQuestionsAttempted);

            // Verify data is updated correctly in database and LMP CompletionStatus is true
            Assert.Equal(0, quizSubmissionEntity.ErrorCode);
            VerifyLMPTableEntry(fixture.TestPracticeQuiz.CourseItemId, true, 75, 1);
            VerifyLKCTableEntry(fixture.TestPracticeQuiz.KCId, fixture.TestPracticeQuestions[0].QuestionId, true, "1", "1");
            VerifyLKCTableEntry(fixture.TestPracticeQuiz.KCId, fixture.TestPracticeQuestions[1].QuestionId, false, "3", "2");
            VerifyLKCTableEntry(fixture.TestPracticeQuiz.KCId, fixture.TestPracticeQuestions[2].QuestionId, true, null, JsonConvert.SerializeObject(DbTestsHelper.PopulateFillBlankQuestionCorrectAnswers()), PopulateFillBlankQuestionUserAnswers());
            VerifyLKCTableEntry(fixture.TestPracticeQuiz.KCId, fixture.TestPracticeQuestions[3].QuestionId, true, "true", JsonConvert.SerializeObject(new TrueFalseQuestionCorrectAnswers() { CorrectAnswers = "true" }));
            VerifyLCATableEntry(0, 75, 75);
        }

        /// <summary>
        /// Tests LCA completion status update behaviours for both practice and exam quizzes
        /// </summary>
        [Fact]
        public void SubmitMultipleLearnerKCAnswers_Success_LCACompletionStatus()
        {
            // Test learner answers for existing questions and quizzes in the fixture
            List<LearnerAnswers> detailedQuestionAnswer = new List<LearnerAnswers>()
            {
                new LearnerAnswers
                {
                    QuestionId = fixture.TestExamQuestions[0].QuestionId,
                    CorrectAnswer = "1",
                    Answer = "1",
                    IsCorrect = true
                },
                new LearnerAnswers
                {
                    QuestionId = fixture.TestExamQuestions[1].QuestionId,
                    CorrectAnswer = "2",
                    Answer = "2",
                    IsCorrect = true
                },
                new LearnerAnswers
                {
                    QuestionId = fixture.TestExamQuestions[2].QuestionId,
                    CorrectAnswer = JsonConvert.SerializeObject(DbTestsHelper.PopulateFillBlankQuestionCorrectAnswers()),
                    FillBlankAnswers = PopulateFillBlankQuestionUserAnswers(),
                    IsCorrect = true
                },
                new LearnerAnswers
                {
                    QuestionId = fixture.TestExamQuestions[3].QuestionId,
                    CorrectAnswer = JsonConvert.SerializeObject(new TrueFalseQuestionCorrectAnswers() { CorrectAnswers = "true" }),
                    Answer = "true",
                    IsCorrect = true
                }
            };

            string questionAnswerJson = JsonConvert.SerializeObject(detailedQuestionAnswer);
            double correctlyAnsweredWeightage = detailedQuestionAnswer.Where(x => x.IsCorrect == true).Count();
            int numberQuestionsAttempted = detailedQuestionAnswer.Count;

            // Learner attempts exam with both correct answers
            QuizSubmissionEntity quizSubmissionEntity = sqlLearnerKCAnswers.SubmitMultipleLearnerKCAnswers(
                fixture.TestUserId, fixture.TestCourse.CourseID, fixture.TestExamQuiz.KCId, -1, questionAnswerJson, correctlyAnsweredWeightage, numberQuestionsAttempted);

            // Verify data is updated correctly in database and LCA CompletionStatus is false
            Assert.Equal(0, quizSubmissionEntity.ErrorCode);
            VerifyLMPTableEntry(fixture.TestExamQuiz.CourseItemId, true, 100, 1);
            VerifyLKCTableEntry(fixture.TestExamQuiz.KCId, fixture.TestExamQuestions[0].QuestionId, true, "1", "1");
            VerifyLKCTableEntry(fixture.TestExamQuiz.KCId, fixture.TestExamQuestions[1].QuestionId, true, "2", "2");
            VerifyLKCTableEntry(fixture.TestExamQuiz.KCId, fixture.TestExamQuestions[2].QuestionId, true, null, JsonConvert.SerializeObject(DbTestsHelper.PopulateFillBlankQuestionCorrectAnswers()), PopulateFillBlankQuestionUserAnswers());
            VerifyLKCTableEntry(fixture.TestExamQuiz.KCId, fixture.TestExamQuestions[3].QuestionId, true, "true", JsonConvert.SerializeObject(new TrueFalseQuestionCorrectAnswers() { CorrectAnswers = "true" }));
            VerifyLCATableEntry(0, 0, 100);

            detailedQuestionAnswer[0].QuestionId = fixture.TestPracticeQuestions[0].QuestionId;
            detailedQuestionAnswer[1].QuestionId = fixture.TestPracticeQuestions[1].QuestionId;
            detailedQuestionAnswer[2].QuestionId = fixture.TestPracticeQuestions[2].QuestionId;
            detailedQuestionAnswer[3].QuestionId = fixture.TestPracticeQuestions[3].QuestionId;

            questionAnswerJson = JsonConvert.SerializeObject(detailedQuestionAnswer);
            correctlyAnsweredWeightage = detailedQuestionAnswer.Where(x => x.IsCorrect == true).Count();
            numberQuestionsAttempted = detailedQuestionAnswer.Count;

            // Learner attempts practice quiz with both correct answers
            quizSubmissionEntity = sqlLearnerKCAnswers.SubmitMultipleLearnerKCAnswers(
                fixture.TestUserId, fixture.TestCourse.CourseID, fixture.TestPracticeQuiz.KCId, -1, questionAnswerJson, correctlyAnsweredWeightage, numberQuestionsAttempted);

            // Verify data is updated correctly in database and LCA CompletionStatus is true
            Assert.Equal(0, quizSubmissionEntity.ErrorCode);
            VerifyLMPTableEntry(fixture.TestPracticeQuiz.CourseItemId, true, 100, 1);
            VerifyLKCTableEntry(fixture.TestPracticeQuiz.KCId, fixture.TestPracticeQuestions[0].QuestionId, true, "1", "1");
            VerifyLKCTableEntry(fixture.TestPracticeQuiz.KCId, fixture.TestPracticeQuestions[1].QuestionId, true, "2", "2");
            VerifyLKCTableEntry(fixture.TestPracticeQuiz.KCId, fixture.TestPracticeQuestions[2].QuestionId, true, null, JsonConvert.SerializeObject(DbTestsHelper.PopulateFillBlankQuestionCorrectAnswers()), PopulateFillBlankQuestionUserAnswers());
            VerifyLKCTableEntry(fixture.TestPracticeQuiz.KCId, fixture.TestPracticeQuestions[3].QuestionId, true, "true", JsonConvert.SerializeObject(new TrueFalseQuestionCorrectAnswers() { CorrectAnswers = "true" }));
            VerifyLCATableEntry(1, 100, 100);
        }

        /// <summary>
        /// Tests successful learner submission scenarios for exam quizzes
        /// </summary>
        [Fact]
        public void SubmitMultipleLearnerKCAnswers_Success_ExamQuiz()
        {
            // Test learner answers for existing questions and quizzes in the fixture
            List<LearnerAnswers> detailedQuestionAnswer = new List<LearnerAnswers>()
            {
                new LearnerAnswers
                {
                    QuestionId = fixture.TestExamQuestions[0].QuestionId,
                    CorrectAnswer = "1",
                    Answer = "1",
                    IsCorrect = true
                },
                new LearnerAnswers
                {
                    QuestionId = fixture.TestExamQuestions[1].QuestionId,
                    CorrectAnswer = "2",
                    Answer = "2",
                    IsCorrect = true
                },
                new LearnerAnswers
                {
                    QuestionId = fixture.TestExamQuestions[2].QuestionId,
                    CorrectAnswer = JsonConvert.SerializeObject(DbTestsHelper.PopulateFillBlankQuestionCorrectAnswers()),
                    FillBlankAnswers = PopulateFillBlankQuestionUserAnswers(),
                    IsCorrect = true
                },
                new LearnerAnswers
                {
                    QuestionId = fixture.TestExamQuestions[3].QuestionId,
                    CorrectAnswer = JsonConvert.SerializeObject(new TrueFalseQuestionCorrectAnswers() { CorrectAnswers = "true" }),
                    Answer = "true",
                    IsCorrect = true
                }
            };

            string questionAnswerJson = JsonConvert.SerializeObject(detailedQuestionAnswer);
            double correctlyAnsweredWeightage = detailedQuestionAnswer.Where(x => x.IsCorrect == true).Count();
            int numberQuestionsAttempted = detailedQuestionAnswer.Count;

            // First Learner attempt with both correct answers
            QuizSubmissionEntity quizSubmissionEntity = sqlLearnerKCAnswers.SubmitMultipleLearnerKCAnswers(
                fixture.TestUserId, fixture.TestCourse.CourseID, fixture.TestExamQuiz.KCId, -1, questionAnswerJson, correctlyAnsweredWeightage, numberQuestionsAttempted);

            // Verify data is updated correctly in all tables and no errors are returned
            Assert.Equal(0, quizSubmissionEntity.ErrorCode);
            VerifyLMPTableEntry(fixture.TestExamQuiz.CourseItemId, true, 100, 1);
            VerifyLKCTableEntry(fixture.TestExamQuiz.KCId, fixture.TestExamQuestions[0].QuestionId, true, "1", "1");
            VerifyLKCTableEntry(fixture.TestExamQuiz.KCId, fixture.TestExamQuestions[1].QuestionId, true, "2", "2");
            VerifyLKCTableEntry(fixture.TestExamQuiz.KCId, fixture.TestExamQuestions[2].QuestionId, true, null, JsonConvert.SerializeObject(DbTestsHelper.PopulateFillBlankQuestionCorrectAnswers()), PopulateFillBlankQuestionUserAnswers());
            VerifyLKCTableEntry(fixture.TestExamQuiz.KCId, fixture.TestExamQuestions[3].QuestionId, true, "true", JsonConvert.SerializeObject(new TrueFalseQuestionCorrectAnswers() { CorrectAnswers = "true" }));
            VerifyLCATableEntry(0, 0, 100);

            detailedQuestionAnswer[1].IsCorrect = false;
            detailedQuestionAnswer[1].Answer = "3";

            questionAnswerJson = JsonConvert.SerializeObject(detailedQuestionAnswer);
            correctlyAnsweredWeightage = detailedQuestionAnswer.Where(x => x.IsCorrect == true).Count();
            numberQuestionsAttempted = detailedQuestionAnswer.Count;

            // Another learner attempt with worse score
            quizSubmissionEntity = sqlLearnerKCAnswers.SubmitMultipleLearnerKCAnswers(
                fixture.TestUserId, fixture.TestCourse.CourseID, fixture.TestExamQuiz.KCId, -1, questionAnswerJson, correctlyAnsweredWeightage, numberQuestionsAttempted);

            // Verify worse score is not updated for exams
            Assert.Equal(0, quizSubmissionEntity.ErrorCode);
            VerifyLMPTableEntry(fixture.TestExamQuiz.CourseItemId, true, 100, 2);
            VerifyLKCTableEntry(fixture.TestExamQuiz.KCId, fixture.TestExamQuestions[0].QuestionId, true, "1", "1");
            VerifyLKCTableEntry(fixture.TestExamQuiz.KCId, fixture.TestExamQuestions[1].QuestionId, true, "2", "2");
            VerifyLKCTableEntry(fixture.TestExamQuiz.KCId, fixture.TestExamQuestions[2].QuestionId, true, null, JsonConvert.SerializeObject(DbTestsHelper.PopulateFillBlankQuestionCorrectAnswers()), PopulateFillBlankQuestionUserAnswers());
            VerifyLKCTableEntry(fixture.TestExamQuiz.KCId, fixture.TestExamQuestions[3].QuestionId, true, "true", JsonConvert.SerializeObject(new TrueFalseQuestionCorrectAnswers() { CorrectAnswers = "true" }));
            VerifyLCATableEntry(0, 0, 100);
        }

        /// <summary>
        /// Tests successful learner submission scenarios for practice quizzes
        /// </summary>
        [Fact]
        public void SubmitMultipleLearnerKCAnswers_Success_PracticeQuiz()
        {
            // Test learner answers for existing questions and quizzes in the fixture
            List<LearnerAnswers> detailedQuestionAnswer = new List<LearnerAnswers>()
            {
                new LearnerAnswers
                {
                    QuestionId = fixture.TestPracticeQuestions[0].QuestionId,
                    CorrectAnswer = "1",
                    Answer = "1",
                    IsCorrect = true
                },
                new LearnerAnswers
                {
                    QuestionId = fixture.TestPracticeQuestions[1].QuestionId,
                    CorrectAnswer = "2",
                    Answer = "2",
                    IsCorrect = true
                },
                new LearnerAnswers
                {
                    QuestionId = fixture.TestPracticeQuestions[2].QuestionId,
                    CorrectAnswer = JsonConvert.SerializeObject(DbTestsHelper.PopulateFillBlankQuestionCorrectAnswers()),
                    FillBlankAnswers = PopulateFillBlankQuestionUserAnswers(),
                    IsCorrect = true
                },
                new LearnerAnswers
                {
                    QuestionId = fixture.TestPracticeQuestions[3].QuestionId,
                    CorrectAnswer = JsonConvert.SerializeObject(new TrueFalseQuestionCorrectAnswers() { CorrectAnswers = "true" }),
                    Answer = "true",
                    IsCorrect = true
                }
            };

            string questionAnswerJson = JsonConvert.SerializeObject(detailedQuestionAnswer);
            double correctlyAnsweredWeightage = detailedQuestionAnswer.Where(x => x.IsCorrect == true).Count();
            int numberQuestionsAttempted = detailedQuestionAnswer.Count;

            // Learner attempt with both correct answers
            QuizSubmissionEntity quizSubmissionEntity = sqlLearnerKCAnswers.SubmitMultipleLearnerKCAnswers(
                fixture.TestUserId, fixture.TestCourse.CourseID, fixture.TestPracticeQuiz.KCId, -1, questionAnswerJson, correctlyAnsweredWeightage, numberQuestionsAttempted);

            // Verify data is updated correctly in database and no errors are returned
            Assert.Equal(0, quizSubmissionEntity.ErrorCode);
            VerifyLMPTableEntry(fixture.TestPracticeQuiz.CourseItemId, true, 100, 1);
            VerifyLKCTableEntry(fixture.TestPracticeQuiz.KCId, fixture.TestPracticeQuestions[0].QuestionId, true, "1", "1");
            VerifyLKCTableEntry(fixture.TestPracticeQuiz.KCId, fixture.TestPracticeQuestions[1].QuestionId, true, "2", "2");
            VerifyLKCTableEntry(fixture.TestPracticeQuiz.KCId, fixture.TestPracticeQuestions[2].QuestionId, true, null, JsonConvert.SerializeObject(DbTestsHelper.PopulateFillBlankQuestionCorrectAnswers()), PopulateFillBlankQuestionUserAnswers());
            VerifyLKCTableEntry(fixture.TestPracticeQuiz.KCId, fixture.TestPracticeQuestions[3].QuestionId, true, "true", JsonConvert.SerializeObject(new TrueFalseQuestionCorrectAnswers() { CorrectAnswers = "true" }));
            VerifyLCATableEntry(0, 100, 0);

            detailedQuestionAnswer[1].IsCorrect = false;
            detailedQuestionAnswer[1].Answer = "3";

            questionAnswerJson = JsonConvert.SerializeObject(detailedQuestionAnswer);
            correctlyAnsweredWeightage = detailedQuestionAnswer.Where(x => x.IsCorrect == true).Count();
            numberQuestionsAttempted = detailedQuestionAnswer.Count;

            // Another learner attempt with worse score
            quizSubmissionEntity = sqlLearnerKCAnswers.SubmitMultipleLearnerKCAnswers(
                fixture.TestUserId, fixture.TestCourse.CourseID, fixture.TestPracticeQuiz.KCId, -1, questionAnswerJson, correctlyAnsweredWeightage, numberQuestionsAttempted);

            // Verify worse score is NOT updated for practice quizzes
            Assert.Equal(0, quizSubmissionEntity.ErrorCode);
            VerifyLMPTableEntry(fixture.TestPracticeQuiz.CourseItemId, true, 100, 2);
            VerifyLKCTableEntry(fixture.TestPracticeQuiz.KCId, fixture.TestPracticeQuestions[0].QuestionId, true, "1", "1");
            VerifyLKCTableEntry(fixture.TestPracticeQuiz.KCId, fixture.TestPracticeQuestions[1].QuestionId, true, "2", "2");
            VerifyLKCTableEntry(fixture.TestPracticeQuiz.KCId, fixture.TestPracticeQuestions[2].QuestionId, true, null, JsonConvert.SerializeObject(DbTestsHelper.PopulateFillBlankQuestionCorrectAnswers()), PopulateFillBlankQuestionUserAnswers());
            VerifyLKCTableEntry(fixture.TestPracticeQuiz.KCId, fixture.TestPracticeQuestions[3].QuestionId, true, "true", JsonConvert.SerializeObject(new TrueFalseQuestionCorrectAnswers() { CorrectAnswers = "true" }));
            VerifyLCATableEntry(0, 100, 0);
        }

        /// <summary>
        /// Cleanup test specific dummy data
        /// </summary>
        public void Dispose()
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.LearnerAssessmentResponses");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.LearnerModuleProgress");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.LearnerCourseActivity");
        }

        /// <summary>
        /// Helper method to populate fill blank type question's user's answers
        /// </summary>
        /// <returns>Fill blank question user answers</returns>
        private FillBlankQuestionUserAnswers PopulateFillBlankQuestionUserAnswers()
        {
            FillBlankQuestionUserAnswers fillBlankQuestionUserAnswers = new Microsoft.Learning.Mlx.Models.FillBlankQuestionUserAnswers()
            {
                FillBlankUserAnswers = new List<BlankUserAnswer>()
            };

            BlankUserAnswer blankUserAnswers1 = new BlankUserAnswer()
            {
                BlankId = 1,
                Answer = "Asia"
            };

            BlankUserAnswer blankUserAnswers2 = new BlankUserAnswer()
            {
                BlankId = 2,
                Answer = "capital"
            };

            fillBlankQuestionUserAnswers.FillBlankUserAnswers.Add(blankUserAnswers1);
            fillBlankQuestionUserAnswers.FillBlankUserAnswers.Add(blankUserAnswers2);

            return fillBlankQuestionUserAnswers;
        }

        /// <summary>
        /// Private helper method to verify LMP table data.
        /// </summary>
        /// <param name="courseItemId">The course item identifier.</param>
        /// <param name="expectedIsComplete">The expected completion state.</param>
        /// <param name="expectedScore">The expected score.</param>
        /// <param name="expectedUserAttempts">The expected number of learner attempts.</param>
        private void VerifyLMPTableEntry(int courseItemId, bool expectedIsComplete, float expectedScore, int expectedUserAttempts)
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            LearnerModuleProgress lmpEntry = dbContext.LearnerModuleProgress.FirstOrDefault(x => x.UserId == fixture.TestUserId && x.CourseId == fixture.TestCourse.CourseID && x.CourseItemId == courseItemId);
            Assert.Equal(expectedIsComplete, lmpEntry.IsComplete);
            Assert.Equal(expectedScore, lmpEntry.Score);
            Assert.Equal(expectedUserAttempts, lmpEntry.UserAttempts);
        }

        /// <summary>
        /// Private helper method to verify LKC table data.
        /// </summary>
        /// <param name="kcId">The quiz identifier.</param>
        /// <param name="questionid">The question identifier.</param>
        /// <param name="expectedIsCorrect">The expected answer correct state.</param>
        /// <param name="answer">The expected learner answer.</param>
        /// <param name="correctAnswer">The expected correct answer.</param>
        /// <param name="fillBlankQuestionUserAnswers">The expected fill blank question user answer</param>
        private void VerifyLKCTableEntry(int kcId, int questionid, bool expectedIsCorrect, string answer, string correctAnswer, FillBlankQuestionUserAnswers fillBlankQuestionUserAnswers = null)
        {           
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            var larEntry = dbContext.LearnerAssessmentResponses.FirstOrDefault(x => x.UserId == fixture.TestUserId && x.CourseId == fixture.TestCourse.CourseID && x.ModuleId == kcId);
            var larAnswer = JsonConvert.DeserializeObject<List<LearnerKCAnswerModel>>(larEntry.Answer);
            var larAnswerForQuestion = larAnswer.Where(x => x.QuestionId == questionid)
                                                .Select(x => new LearnerKCAnswerModel()
                                                {
                                                    QuestionId = x.QuestionId,
                                                    IsCorrect = x.IsCorrect,
                                                    Answer = x.Answer,
                                                    FillBlankAnswers = x.FillBlankAnswers,
                                                    CorrectAnswer = x.CorrectAnswer
                                                })
                                                .FirstOrDefault();
            Assert.Equal(expectedIsCorrect, larAnswerForQuestion.IsCorrect);
            Assert.Equal(answer, larAnswerForQuestion.Answer);
            Assert.Equal(correctAnswer, larAnswerForQuestion.CorrectAnswer);

            if (fillBlankQuestionUserAnswers != null)
            {
                Assert.Equal(fillBlankQuestionUserAnswers.ToJsonString(), larAnswerForQuestion.FillBlankAnswers.ToJsonString());
            }
            else
            {
                Assert.Null(larAnswerForQuestion.FillBlankAnswers);
            }
        }

        /// <summary>
        /// Private helper method to verify LCA table data.
        /// </summary>
        /// <param name="expectedCompletionStatus">The expected completion status.</param>
        /// <param name="expectedScore">The expected practice quiz score.</param>
        /// <param name="expectedExamScore">The expected exam quiz score.</param>
        private void VerifyLCATableEntry(byte expectedCompletionStatus, float expectedScore, float expectedExamScore)
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            LearnerCourseActivity lcaEntry = dbContext.LearnerCourseActivity.FirstOrDefault(x => x.UserID == fixture.TestUserId && x.CourseID == fixture.TestCourse.CourseID);
            Assert.Equal(expectedCompletionStatus, lcaEntry.CompletionStatus);
            Assert.Equal(expectedScore, lcaEntry.Score);
            Assert.Equal(expectedExamScore, lcaEntry.ExamScore);
        }
    }
}