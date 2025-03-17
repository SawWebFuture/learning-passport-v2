// ***********************************************************************************
// <copyright file="QuizServiceInternalTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.SAL
{
    using System.IO;
    using System.Text;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Storage;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.Models;
    using Moq;
    using Newtonsoft.Json;
    using Xunit;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Unit tests for the <see cref="QuizServiceInternal"/> class.
    /// </summary>
    public class QuizServiceInternalTests
    {
        /// <summary>
        /// Private mock instance of the IDataAccessFactory interface.
        /// </summary>
        private readonly Mock<IDataAccessFactory> dataAccessFactoryMock;

        /// <summary>
        /// Private mock instance of common image helper.
        /// </summary>
        private readonly Mock<CommonImageHelper> mockCommonImageHelper;

        /// <summary>
        /// Private mock instance of the IUserProgressService interface.
        /// </summary>
        private readonly Mock<IUserProgressService> mockUserProgressService;

        private readonly Mock<BlobStore> blobStoreMock;

        /// <summary>
        /// Private instance of the QuizServiceInternal class to be tested.
        /// </summary>
        private QuizServiceInternal quizServiceInternal;

        /// <summary>
        /// Initializes a new instance of the <see cref="QuizServiceInternalTests"/> class.
        /// </summary>
        public QuizServiceInternalTests()
        {
            dataAccessFactoryMock = new Mock<IDataAccessFactory>();
            mockUserProgressService = new Mock<IUserProgressService>();
            var mockCloudStorageHelper = TestMockFactory.GetMockCloudStorageHelper();
            blobStoreMock = new Mock<BlobStore>(mockCloudStorageHelper.Object);
            mockCommonImageHelper = new Mock<CommonImageHelper>(new Mock<ILogger<CommonImageHelper>>().Object, dataAccessFactoryMock.Object, mockCloudStorageHelper.Object, blobStoreMock.Object);
            quizServiceInternal = new QuizServiceInternal(new Mock<ILogger<QuizServiceInternal>>().Object, mockUserProgressService.Object, dataAccessFactoryMock.Object, blobStoreMock.Object, mockCommonImageHelper.Object);

            var lcaMock = new Mock<ILearnerCourseActivity>();
            dataAccessFactoryMock.Setup(mock => mock.GetLearnerCourseActivityInstance(It.IsAny<int?>(), DatabaseType.MSSQL)).Returns(lcaMock.Object);
            lcaMock.Setup(mock => mock.UpdateCertificateStatusAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<byte>()));
        }

        /// <summary>
        /// Tests Bad Request error code when duplicate question identifiers are provided.
        /// </summary>
        [Theory]
        [MemberData(nameof(DuplicateQuestionIds))]
        public async Task SubmitAnswersToQuiz_ThrowsBadRequest_DuplicateQuestionIds(int[] questionIds)
        {
            int dummyQuizId = 1;
            Tuple<int, int> dummyCourseIdCourseItemId = new Tuple<int, int>(1, 1);
            UserQuestionAnswerModel userQuestionAnswerModel = new UserQuestionAnswerModel
            {
                QuizId = dummyQuizId,
                SubmittedAnswers = questionIds.Select(x => new LearnerAnswers { QuestionId = x }).ToList()
            };

            Mock<ICourse> courseMock = new Mock<ICourse>();
            courseMock.Setup(x => x.GetCourseIdCourseItemIdForQuizId(It.IsAny<int>(), It.IsAny<bool>())).Returns(dummyCourseIdCourseItemId);
            dataAccessFactoryMock.Setup(x => x.GetCourseInstance(It.IsAny<int?>())).Returns(courseMock.Object);

            HttpException ex = await Assert.ThrowsAsync<HttpException>(() => quizServiceInternal.SubmitAnswersToQuizAsync(userQuestionAnswerModel, TestMockFactory.GetMockLearnerModel(), "en-US"));
            courseMock.Verify(x => x.GetCourseIdCourseItemIdForQuizId(dummyQuizId, false), Times.Once);
            Assert.Equal(ErrorResource.ErrorDuplicateQuestionSubmited, ex.Message);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
        }
        
        /// <summary>
        /// Tests first method level Success for quiz answer submission.
        /// </summary>
        [Fact]
        public async Task SubmitAnswersToQuiz_Success_FirstLevel()
        {
            int dummyQuizId = 1;
            Tuple<int, int> dummyCourseIdCourseItemId = new Tuple<int, int>(1, 1);
            List<int> dummyQuestionIds = new List<int> { 1, 2, 3, 4 };
            UserQuestionAnswerModel userQuestionAnswerModel = new UserQuestionAnswerModel
            {
                QuizId = dummyQuizId,
                SubmittedAnswers = dummyQuestionIds.Select(x => new LearnerAnswers { QuestionId = x }).ToList()
            };

            Mock<ICourse> courseMock = new Mock<ICourse>();
            courseMock.Setup(x => x.GetCourseIdCourseItemIdForQuizId(It.IsAny<int>(), It.IsAny<bool>())).Returns(dummyCourseIdCourseItemId);
            CourseDTO dummyCourse = new CourseDTO()
            {
                CourseID = 1,
                CourseItems = new List<CourseItemsDTO>() 
                {
                    new CourseItemsDTO() 
                    {
                        KC = new List<KCDTO>() { 
                            new KCDTO()
                            {
                                KCId = dummyQuizId,
                                KCQuestion = new List<KCQuestionDTO>() 
                                    { new KCQuestionDTO() 
                                        { 
                                            Question = new QuestionDTO() 
                                    } 
                                }
                            }
                        }
                    }
                }
            };

            courseMock.Setup(x => x.GetAsync(1, It.IsAny<bool>())).ReturnsAsync(dummyCourse);
            var mockLearnerKCAnswers = new Mock<ILearnerKCAnswers>();
            var dummyQuizSubmissionEntity = new QuizSubmissionEntity()
            {
                RemainingAttempts = 1,
                BestScore = "100",
                QuizType = QuizType.Exam.ToString(),
                PreviousBestScore = "80",
                IsCompleted = true
            };
            mockLearnerKCAnswers.Setup(x => x.SubmitMultipleLearnerKCAnswers(TestMockFactory.GetMockLearnerModel().Id, 1, 1, It.IsAny<int>(), It.IsAny<string>(), It.IsAny<double>(), It.IsAny<int>())).Returns(dummyQuizSubmissionEntity);
            dataAccessFactoryMock.Setup(x => x.GetLearnerKCAnswersInstance(It.IsAny<DatabaseType>())).Returns(mockLearnerKCAnswers.Object);
            dataAccessFactoryMock.Setup(x => x.GetCourseInstance(It.IsAny<int?>())).Returns(courseMock.Object);

            await quizServiceInternal.SubmitAnswersToQuizAsync(userQuestionAnswerModel, TestMockFactory.GetMockLearnerModel(), It.IsAny<string>());
            courseMock.Verify(x => x.GetCourseIdCourseItemIdForQuizId(dummyQuizId, false), Times.Once);
            mockUserProgressService.Verify(x => x.EnsureCompletionAndGetCertificateIfApplicableAsync(It.IsAny<MlxUser>(), 1, It.IsAny<string>(), true, true, It.IsAny<Dictionary<string, Object>>(), true), Times.Once);
        }

        /// <summary>
        /// Tests second method level Success for quiz answer submission.
        /// </summary>
        [Theory]
        [MemberData(nameof(LearnerQuestionAnswers))]
        public async Task SubmitAnswersToQuiz_Success_SecondLevel(string dummyLearnerQuestionAnswerStrings)
        {
            int dummyQuizId = 1, dummyUserId = 1;
            Tuple<int, int> dummyCourseIdCourseItemId = new Tuple<int, int>(1, 1);
        
            Dictionary<int, Tuple<string, FillBlankQuestionUserAnswers>> dummyLearnerQuestionAnswers = JsonConvert.DeserializeObject<Dictionary<int, Tuple<string, FillBlankQuestionUserAnswers>>>(dummyLearnerQuestionAnswerStrings);
            Dictionary<int, Tuple<int, string, FillBlankQuestionCorrectAnswers>> dummyCorrectQuestionAnswers = new Dictionary<int, Tuple<int, string, FillBlankQuestionCorrectAnswers>>
            {
                { 1, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(1, "1,3", null) },
                { 2, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(2, "2", null) },
                { 3, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(1, "3,4", null) },
                { 4, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(2, "4", null) },
                { 5, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(3, null, new FillBlankQuestionCorrectAnswers() { CorrectAnswers = new List<BlankAnswers>() { { new BlankAnswers() { BlankId = 1, Answers = new List<string>() { "Paris"} } }, { new BlankAnswers() { BlankId = 2, Answers = new List<string>() { "Canberra" } } } } }) },
                { 6, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(3, null, new FillBlankQuestionCorrectAnswers() { CorrectAnswers = new List<BlankAnswers>() { { new BlankAnswers() { BlankId = 1, Answers = new List<string>() { "Asia"} } }, { new BlankAnswers() { BlankId = 2, Answers = new List<string>() { "Australia" } } } } }) },
                { 7, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(4, "True", null) },
                { 8, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(4, "False", null) }
            };

            int totalCorrectAnswers = 0;

            Dictionary<int, Tuple<string, FillBlankQuestionUserAnswers>> dummyLearnerQuestionAnswersSingleAndMultiChoice = dummyLearnerQuestionAnswers.Where(x => x.Key <= 4).ToDictionary(x => x.Key, x => x.Value);

            foreach (KeyValuePair<int, Tuple<string, FillBlankQuestionUserAnswers>> entry in dummyLearnerQuestionAnswersSingleAndMultiChoice)
            {
                List<string> userAnswersList = entry.Value.Item1.Split(',').ToList();
                userAnswersList.Sort();
                int isCorrect = string.Equals(dummyCorrectQuestionAnswers[entry.Key].Item2, string.Join(',', userAnswersList), StringComparison.OrdinalIgnoreCase) ? 1 : 0;
                totalCorrectAnswers += isCorrect;
            }

            totalCorrectAnswers += dummyLearnerQuestionAnswers.Where(x => x.Key > 6).Count(x => string.Equals(dummyCorrectQuestionAnswers[x.Key].Item2, x.Value.Item1, StringComparison.OrdinalIgnoreCase));
            totalCorrectAnswers += dummyLearnerQuestionAnswers.Where(x => x.Key > 4 && x.Key <= 6).Count(x => string.Equals(dummyCorrectQuestionAnswers[x.Key].Item3.CorrectAnswers[0].Answers.FirstOrDefault(), x.Value.Item2.FillBlankUserAnswers[0].Answer, StringComparison.OrdinalIgnoreCase)
                                                                                                           && string.Equals(dummyCorrectQuestionAnswers[x.Key].Item3.CorrectAnswers[1].Answers.FirstOrDefault(), x.Value.Item2.FillBlankUserAnswers[1].Answer, StringComparison.OrdinalIgnoreCase));
            UserQuestionAnswerModel userQuestionAnswerModel = new UserQuestionAnswerModel
            {
                QuizId = dummyQuizId,
                SubmittedAnswers = dummyLearnerQuestionAnswers.Select(x => new LearnerAnswers { QuestionId = x.Key, Answer = x.Value.Item1, FillBlankAnswers = x.Value.Item2 }).ToList()
            };

            KCDTO dummyKC = new KCDTO()
            {
                KCId = dummyQuizId,
                KCQuestion = new List<KCQuestionDTO>()
                {
                }
            };

            int countQuestions = 0;

            foreach (KeyValuePair<int, Tuple<int, string, FillBlankQuestionCorrectAnswers>> element in dummyCorrectQuestionAnswers)
            {
                countQuestions++;
                KCQuestionDTO dummyKCQuestion = new KCQuestionDTO()
                {
                    KCId = 1,
                    QuestionId = element.Key,
                    Question = new QuestionDTO()
                    {
                        QuestionId = element.Key,
                        Weightage = 1,
                        QuestionTypeId = element.Value.Item1
                    }
                };

                switch (element.Value.Item1)
                {
                    case 1:
                    case 2:
                        dummyKCQuestion.Question.Answer = JsonConvert.SerializeObject(new Answers
                        {
                            CorrectAnswers = new List<string> { element.Value.Item2 }
                        });

                        break;
                    case 4:
                        dummyKCQuestion.Question.Answer = JsonConvert.SerializeObject(new TrueFalseQuestionCorrectAnswers
                        {
                            CorrectAnswers = element.Value.Item2
                        });

                        break;
                    case 3:
                        dummyKCQuestion.Question.Answer = JsonConvert.SerializeObject(new FillBlankQuestionCorrectAnswers
                        {
                            CorrectAnswers = element.Value.Item3.CorrectAnswers
                        });

                        dummyKCQuestion.Question.AdditionalInfo = JsonConvert.SerializeObject(new AdditionalInfo
                        {
                            FillBlankInfo = new List<BlankInfo>() { { new BlankInfo() { BlankId = 1, BlankType = (int)BlankType.OpenEntry, MatchCriterion = (int)MatchCriterion.ExactMatch } }, { new BlankInfo() { BlankId = 2, BlankType = (int)BlankType.OpenEntry, MatchCriterion = (int)MatchCriterion.ExactMatch } } }
                        });

                        break;
                }

                dummyKC.KCQuestion.Add(dummyKCQuestion);
            }

            CourseItemsDTO dummyCourseItem = new CourseItemsDTO()
            {
                CourseItemId = 1,
                KC = new List<KCDTO>()
                {
                    dummyKC
                }
            };

            CourseDTO dummyCourse = new CourseDTO()
            {
                CourseID = 1,
                CourseItems = new List<CourseItemsDTO>()
                {
                    dummyCourseItem
                }
            };

            QuizSubmissionEntity quizSubmissionEntityModel = new QuizSubmissionEntity
            {
                ErrorCode = 0,
                QuizId = dummyQuizId,
                RemainingAttempts = 1,
                BestScore = "50",
                PreviousBestScore = "10",
                QuizType = QuizType.Practice.ToString(),
                IsCompleted = true
            };
            
            Mock<ICourse> courseMock = new Mock<ICourse>();
            Mock<ILearnerKCAnswers> learnerKCMock = new Mock<ILearnerKCAnswers>();
            courseMock.Setup(x => x.GetCourseIdCourseItemIdForQuizId(It.IsAny<int>(), It.IsAny<bool>())).Returns(dummyCourseIdCourseItemId);
            courseMock.Setup(x => x.GetAsync(It.IsAny<int>(), It.IsAny<bool>())).ReturnsAsync(dummyCourse);         
            learnerKCMock.Setup(x => x.SubmitMultipleLearnerKCAnswers(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<double>(), It.IsAny<int>())).Returns(quizSubmissionEntityModel);
            mockUserProgressService.Setup(x => x.EnsureCompletionAndGetCertificateIfApplicableAsync(It.IsAny<MlxUser>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<Dictionary<string, object>>(), It.IsAny<bool>()));
            dataAccessFactoryMock.Setup(x => x.GetCourseInstance(It.IsAny<int?>())).Returns(courseMock.Object);
            dataAccessFactoryMock.Setup(x => x.GetLearnerKCAnswersInstance(It.IsAny<DatabaseType>())).Returns(learnerKCMock.Object);

            var learner = TestMockFactory.GetMockLearnerModel();
            QuizSubmissionResponse quizSubmissionResponse = await quizServiceInternal.SubmitAnswersToQuizAsync(userQuestionAnswerModel, learner, It.IsAny<string>());
            courseMock.Verify(x => x.GetCourseIdCourseItemIdForQuizId(dummyQuizId, false), Times.Once);          
            learnerKCMock.Verify(x => x.SubmitMultipleLearnerKCAnswers(dummyUserId, dummyCourseIdCourseItemId.Item1, dummyQuizId, It.IsAny<int>(), It.IsAny<string>(), It.IsAny<double>(), It.IsAny<int>()), Times.Once);
            mockUserProgressService.Verify(x => x.EnsureCompletionAndGetCertificateIfApplicableAsync(learner, dummyCourseIdCourseItemId.Item1, It.IsAny<string>(), true, It.IsAny<bool>(), It.IsAny<Dictionary<string, object>>(), It.IsAny<bool>()), Times.Once);
            Assert.Equal(dummyQuizId, quizSubmissionResponse.QuizId);
            Assert.Equal(quizSubmissionEntityModel.RemainingAttempts, quizSubmissionResponse.RemainingAttempts);
            Assert.Equal(quizSubmissionEntityModel.BestScore, quizSubmissionResponse.BestScore);
            Assert.Equal(quizSubmissionEntityModel.QuizType, quizSubmissionResponse.QuizType);
            Assert.Equal(totalCorrectAnswers, quizSubmissionResponse.TotalCorrectAnswers);
        }

        /// <summary>
        /// Tests appropriate error messages and codes thrown for different database error scenarios
        /// </summary>
        [Theory]
        [MemberData(nameof(QuizSubmissionErrorCodes))]
        public async Task SubmitAnswersToQuiz_ThrowsCorrectErrors_DatabaseErrors(int quizSubmissionErrorCode, HttpStatusCode quizSubmissionStatusCode, string quizSubmissionErrorMessage)
        {
            int dummyQuizId = 1, dummyUserId = 1;
            Tuple<int, int> dummyCourseIdCourseItemId = new Tuple<int, int>(1, 1);
            Dictionary<int, Tuple<int, string, FillBlankQuestionCorrectAnswers>> dummyCorrectQuestionAnswers = new Dictionary<int, Tuple<int, string, FillBlankQuestionCorrectAnswers>>
            {
                { 1, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(1, "1,3", null) },
                { 2, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(2, "2", null) },
                { 3, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(1, "3,4", null) },
                { 4, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(2, "4", null) },
                { 5, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(3, null, new FillBlankQuestionCorrectAnswers() { CorrectAnswers = new List<BlankAnswers>() { { new BlankAnswers() { BlankId = 1, Answers = new List<string>() { "Paris"} } }, { new BlankAnswers() { BlankId = 2, Answers = new List<string>() { "Canberra" } } } } }) },
                { 6, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(3, null, new FillBlankQuestionCorrectAnswers() { CorrectAnswers = new List<BlankAnswers>() { { new BlankAnswers() { BlankId = 1, Answers = new List<string>() { "Asia"} } }, { new BlankAnswers() { BlankId = 2, Answers = new List<string>() { "Australia" } } } } }) },
                { 7, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(4, "True", null) },
                { 8, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(4, "False", null) }
            };

            UserQuestionAnswerModel userQuestionAnswerModel = new UserQuestionAnswerModel
            {
                QuizId = dummyQuizId,
                SubmittedAnswers = new List<LearnerAnswers>()
            };

            foreach (KeyValuePair<int, Tuple<int, string, FillBlankQuestionCorrectAnswers>> element in dummyCorrectQuestionAnswers)
            {
                LearnerAnswers la = new LearnerAnswers();
                la.QuestionId = element.Key;
                switch (element.Value.Item1)
                {
                    case 1:
                    case 2:
                    case 4:                       
                        la.Answer = element.Value.Item2;                     

                        break;
                    case 3:
                        la.FillBlankAnswers = new FillBlankQuestionUserAnswers();
                        la.FillBlankAnswers.FillBlankUserAnswers = new List<BlankUserAnswer>();

                        foreach (var blankCorrectAnswer in element.Value.Item3.CorrectAnswers)
                        {
                            la.FillBlankAnswers.FillBlankUserAnswers.Add(new BlankUserAnswer() { BlankId = blankCorrectAnswer.BlankId, Answer = blankCorrectAnswer.Answers.FirstOrDefault() });
                        }                      

                        break;
                }

                userQuestionAnswerModel.SubmittedAnswers.Add(la);
            }

            KCDTO dummyKC = new KCDTO()
            {
                KCId = dummyQuizId,
                KCQuestion = new List<KCQuestionDTO>()
                {
                }
            };

            int countQuestions = 0;
            foreach (KeyValuePair<int, Tuple<int, string, FillBlankQuestionCorrectAnswers>> element in dummyCorrectQuestionAnswers)
            {
                countQuestions++;
                KCQuestionDTO dummyKCQuestion = new KCQuestionDTO()
                {
                    KCId = 1,
                    QuestionId = element.Key,
                    Question = new QuestionDTO()
                    {
                        QuestionId = element.Key,
                        Weightage = 1,
                        QuestionTypeId = element.Value.Item1
                    }
                };

                switch (element.Value.Item1)
                {
                    case 1:
                    case 2:
                        dummyKCQuestion.Question.Answer = JsonConvert.SerializeObject(new Answers
                        {
                            CorrectAnswers = new List<string> { element.Value.Item2 }
                        });

                        break;
                    case 4:
                        dummyKCQuestion.Question.Answer = JsonConvert.SerializeObject(new TrueFalseQuestionCorrectAnswers
                        {
                            CorrectAnswers = element.Value.Item2 
                        });

                        break;
                    case 3:
                        dummyKCQuestion.Question.Answer = JsonConvert.SerializeObject(new FillBlankQuestionCorrectAnswers
                        {
                            CorrectAnswers = element.Value.Item3.CorrectAnswers
                        });

                        dummyKCQuestion.Question.AdditionalInfo = JsonConvert.SerializeObject(new AdditionalInfo
                        {
                            FillBlankInfo = new List<BlankInfo>() { { new BlankInfo() { BlankId = 1, BlankType = (int)BlankType.OpenEntry, MatchCriterion = (int)MatchCriterion.ExactMatch } }, { new BlankInfo() { BlankId = 2, BlankType = (int)BlankType.OpenEntry, MatchCriterion = (int)MatchCriterion.ExactMatch } } }
                        });

                        break;
                }

                dummyKC.KCQuestion.Add(dummyKCQuestion);
            }

            CourseItemsDTO dummyCourseItem = new CourseItemsDTO()
            {
                CourseItemId = 1,
                KC = new List<KCDTO>()
                {
                    dummyKC
                }
            };

            CourseDTO dummyCourse = new CourseDTO()
            {
                CourseID = 1,
                CourseItems = new List<CourseItemsDTO>()
                {
                    dummyCourseItem
                }
            };

            QuizSubmissionEntity quizSubmissionEntityModel = new QuizSubmissionEntity
            {
                ErrorCode = quizSubmissionErrorCode,
                QuizId = dummyQuizId,
                RemainingAttempts = 0,
                BestScore = "50",
                PreviousBestScore = "40",
                QuizType = QuizType.Practice.ToString(),
                IsCompleted = true
            };

            Mock<ICourse> courseMock = new Mock<ICourse>();
            Mock<ILearnerKCAnswers> learnerKCMock = new Mock<ILearnerKCAnswers>();
            courseMock.Setup(x => x.GetCourseIdCourseItemIdForQuizId(It.IsAny<int>(), It.IsAny<bool>())).Returns(dummyCourseIdCourseItemId);
            courseMock.Setup(x => x.GetAsync(It.IsAny<int>(), It.IsAny<bool>())).ReturnsAsync(dummyCourse);
            learnerKCMock.Setup(x => x.SubmitMultipleLearnerKCAnswers(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<double>(), It.IsAny<int>())).Returns(quizSubmissionEntityModel);
            mockUserProgressService.Setup(x => x.EnsureCompletionAndGetCertificateIfApplicableAsync(It.IsAny<MlxUser>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<Dictionary<string, object>>(), It.IsAny<bool>()));
            dataAccessFactoryMock.Setup(x => x.GetCourseInstance(It.IsAny<int?>())).Returns(courseMock.Object);
            dataAccessFactoryMock.Setup(x => x.GetLearnerKCAnswersInstance(It.IsAny<DatabaseType>())).Returns(learnerKCMock.Object);

            var learner = TestMockFactory.GetMockLearnerModel();
            string languageCode = "en-US";
            HttpException ex = await Assert.ThrowsAsync<HttpException>(() => quizServiceInternal.SubmitAnswersToQuizAsync(userQuestionAnswerModel, learner, languageCode));
            courseMock.Verify(x => x.GetCourseIdCourseItemIdForQuizId(dummyQuizId, false), Times.Once);           
            learnerKCMock.Verify(x => x.SubmitMultipleLearnerKCAnswers(dummyUserId, dummyCourseIdCourseItemId.Item1, dummyQuizId, It.IsAny<int>(), It.IsAny<string>(), It.IsAny<double>(), It.IsAny<int>()), Times.Once);
            mockUserProgressService.Verify(x => x.EnsureCompletionAndGetCertificateIfApplicableAsync(learner, dummyCourseIdCourseItemId.Item1, It.IsAny<string>(), true, It.IsAny<bool>(), It.IsAny<Dictionary<string, object>>(), It.IsAny<bool>()), Times.Once);
            Assert.Equal(string.Format(quizSubmissionErrorMessage, dummyQuizId), ex.Message);
            Assert.Equal(quizSubmissionStatusCode, ex.HttpStatus);
        }

        [Fact]
        public async Task SubmitUserImagesForQuiz_Success()
        {
            IFormFile file = new FormFile(new MemoryStream(Encoding.UTF8.GetBytes("This is a dummy file")), 0, 100, "Data", "dummy.jpg")
            {
                Headers = new HeaderDictionary()
            };
            file.Headers.Add("Content-Type", "text/plain");

            FormFileCollection files = new FormFileCollection();
            files.Add(file);
            
            var defaultContext = new DefaultHttpContext();
            var currentLoggedInUser = new MlxUser { Id = 2, EmailAddress = TestConstants.TestEmail1 };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;
            var mockUserDAO = new Mock<IUser>();
            dataAccessFactoryMock.Setup(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);

            int dummyQuizId = 1;
            Tuple<int, int> dummyCourseIdCourseItemId = new Tuple<int, int>(1, 1);
            List<int> dummyQuestionIds = new List<int> { 1, 2, 3, 4 };
            UserQuestionAnswerModel userQuestionAnswerModel = new UserQuestionAnswerModel
            {
                QuizId = dummyQuizId,
                SubmittedAnswers = dummyQuestionIds.Select(x => new LearnerAnswers { QuestionId = x }).ToList()
            };
            var mockCourse = new Mock<ICourse>();
            dataAccessFactoryMock.Setup(k => k.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourse.Object);

            mockCommonImageHelper.Setup(m => m.IsValidPictureForUpload(It.IsAny<IFormFile>())).Returns(true);
            mockCourse.Setup(x => x.GetCourseIdCourseItemIdForQuizId(It.IsAny<int>(), It.IsAny<bool>())).Returns(dummyCourseIdCourseItemId);

            KCDTO dummyKC = new KCDTO();
            CourseItemsDTO dummyCourseItem = new CourseItemsDTO()
            {
                CourseItemId = 1,
                KC = new List<KCDTO>()
                {
                    dummyKC
                }
            };
            CourseDTO dummyCourse = new CourseDTO()
            {
                CourseID = 1,
                CourseItems = new List<CourseItemsDTO>()
                {
                    dummyCourseItem
                }
            };
            mockCourse.Setup(x => x.GetAsync(It.IsAny<int>(), It.IsAny<bool>())).ReturnsAsync(dummyCourse);
            
            await quizServiceInternal.SubmitUserImagesForQuizAsync(files, currentLoggedInUser, dummyQuizId);
            mockCourse.Verify(x => x.GetAsync(It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            dataAccessFactoryMock.Verify(k => k.GetCourseInstance(It.IsAny<int?>()), Times.Once);
        }

        [Fact]
        public async Task SubmitUserImagesForQuiz_InvalidFile_Failure()
        {
            int userId = 2;
            int dummyQuizId = 1;
            IFormFile file = null;
            FormFileCollection files = new FormFileCollection();
            files.Add(file);

            var mockCourse = new Mock<ICourse>();
            var defaultContext = new DefaultHttpContext();
            var currentLoggedInUser = new MlxUser { Id = userId, EmailAddress = TestConstants.TestEmail1 };
            defaultContext.Items["ContextCurrentUser"] = currentLoggedInUser;
            var mockUserDAO = new Mock<IUser>();
            dataAccessFactoryMock.Setup(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);
            dataAccessFactoryMock.Setup(k => k.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourse.Object);

            HttpException ex = await Assert.ThrowsAsync<HttpException>(() => quizServiceInternal.SubmitUserImagesForQuizAsync(files, currentLoggedInUser, dummyQuizId));

            Assert.Equal(ErrorResource.ErrorInvalidFile, ex.Message);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
        }
        
        /// <summary>
        /// List of duplicate question identifier inputs
        /// </summary>
        public static IEnumerable<object[]> DuplicateQuestionIds => new List<object[]>
        {
            new object[] { new int[] { 1, 1, 2, 3 } },
            new object[] { new int[] { 1, 1, 1, 3 } },
            new object[] { new int[] { 2, 2, 2, 2 } },
            new object[] { new int[] { 3, 2, 2, 3 } }
        };

        /// <summary>
        /// List of serialized learner question answers
        /// </summary>
        public static IEnumerable<object[]> LearnerQuestionAnswers => new List<object[]>
        {
            new object[] { "{\"7\":{\"Item1\":\"True\",\"Item2\":null},\"8\":{\"Item1\":\"False\",\"Item2\":null}}" },
            new object[] { "{\"7\":{\"Item1\":\"True\",\"Item2\":null},\"8\":{\"Item1\":\"False\",\"Item2\":null},\"5\":{\"Item1\":null,\"Item2\":{\"fillBlankUserAnswers\":[{\"blankId\":1,\"answer\":\"Paris\"},{\"blankId\":2,\"answer\":\"Canberra\"}]}}}" },
            new object[] { "{\"1\":{\"Item1\":\"1\",\"Item2\":null},\"2\":{\"Item1\":\"4\",\"Item2\":null},\"3\":{\"Item1\":\"3\",\"Item2\":null},\"7\":{\"Item1\":\"True\",\"Item2\":null},\"8\":{\"Item1\":\"False\",\"Item2\":null}}" },
            new object[] { "{\"5\":{\"Item1\":null,\"Item2\":{\"fillBlankUserAnswers\":[{\"blankId\":1,\"answer\":\"Paris\"},{\"blankId\":2,\"answer\":\"Canberra\"}]}}}" },
            new object[] { "{\"6\":{\"Item1\":null,\"Item2\":{\"fillBlankUserAnswers\":[{\"blankId\":1,\"answer\":\"Asia\"},{\"blankId\":2,\"answer\":\"Australia\"}]}}}" },
            new object[] { "{\"6\":{\"Item1\":null,\"Item2\":{\"fillBlankUserAnswers\":[{\"blankId\":1,\"answer\":\"\"},{\"blankId\":2,\"answer\":\"Australia\"}]}}}" },
            new object[] { "{\"1\":{\"Item1\":\"1,3\",\"Item2\":null},\"2\":{\"Item1\":\"2\",\"Item2\":null},\"3\":{\"Item1\":\"3,4\",\"Item2\":null},\"4\":{\"Item1\":\"4\",\"Item2\":null},\"5\":{\"Item1\":null,\"Item2\":{\"fillBlankUserAnswers\":[{\"blankId\":1,\"answer\":\"Paris\"},{\"blankId\":2,\"answer\":\"Canberra\"}]}}}" },
            new object[] { "{\"1\":{\"Item1\":\"3,1\",\"Item2\":null},\"2\":{\"Item1\":\"2\",\"Item2\":null},\"3\":{\"Item1\":\"4,3\",\"Item2\":null},\"4\":{\"Item1\":\"4\",\"Item2\":null},\"5\":{\"Item1\":null,\"Item2\":{\"fillBlankUserAnswers\":[{\"blankId\":1,\"answer\":\"Paris\"},{\"blankId\":2,\"answer\":\"Canberra\"}]}}}" },
            new object[] { "{\"1\":{\"Item1\":\"1,3\",\"Item2\":null},\"2\":{\"Item1\":\"2\",\"Item2\":null},\"3\":{\"Item1\":\"3,4\",\"Item2\":null},\"4\":{\"Item1\":\"4\",\"Item2\":null},\"5\":{\"Item1\":null,\"Item2\":{\"fillBlankUserAnswers\":[{\"blankId\":1,\"answer\":\"Paris\"},{\"blankId\":2,\"answer\":\"Canberra\"}]}}, \"6\":{\"Item1\":null,\"Item2\":{\"fillBlankUserAnswers\":[{\"blankId\":1,\"answer\":\"Asia\"},{\"blankId\":2,\"answer\":\"Australia\"}]}}}" },
            new object[] { "{\"1\":{\"Item1\":\"1,3\",\"Item2\":null},\"2\":{\"Item1\":\"2\",\"Item2\":null},\"3\":{\"Item1\":\"3,4\",\"Item2\":null},\"4\":{\"Item1\":\"4\",\"Item2\":null}}" },        
            new object[] { "{\"1\":{\"Item1\":\"1\",\"Item2\":null},\"2\":{\"Item1\":\"2\",\"Item2\":null},\"3\":{\"Item1\":\"3,4\",\"Item2\":null},\"4\":{\"Item1\":\"4\",\"Item2\":null}}" },
            new object[] { "{\"1\":{\"Item1\":\"1,3\",\"Item2\":null},\"2\":{\"Item1\":\"2\",\"Item2\":null},\"3\":{\"Item1\":\"3\",\"Item2\":null},\"4\":{\"Item1\":\"4\",\"Item2\":null}}" },
            new object[] { "{\"1\":{\"Item1\":\"1,3,2\",\"Item2\":null},\"2\":{\"Item1\":\"2\",\"Item2\":null},\"3\":{\"Item1\":\"3,4\",\"Item2\":null},\"4\":{\"Item1\":\"4\",\"Item2\":null}}" },
            new object[] { "{\"1\":{\"Item1\":\"3,1\",\"Item2\":null},\"2\":{\"Item1\":\"2\",\"Item2\":null},\"3\":{\"Item1\":\"4,3\",\"Item2\":null},\"4\":{\"Item1\":\"4\",\"Item2\":null}}" },
            new object[] { "{\"1\":{\"Item1\":\"2\",\"Item2\":null},\"2\":{\"Item1\":\"1\",\"Item2\":null},\"3\":{\"Item1\":\"3\",\"Item2\":null},\"4\":{\"Item1\":\"4\",\"Item2\":null}}" },
            new object[] { "{\"1\":{\"Item1\":\"3\",\"Item2\":null},\"2\":{\"Item1\":\"2\",\"Item2\":null},\"3\":{\"Item1\":\"1\",\"Item2\":null},\"4\":{\"Item1\":\"4\",\"Item2\":null}}" },
            new object[] { "{\"1\":{\"Item1\":\"4\",\"Item2\":null},\"2\":{\"Item1\":\"2\",\"Item2\":null},\"3\":{\"Item1\":\"3\",\"Item2\":null},\"4\":{\"Item1\":\"1\",\"Item2\":null}}" },
            new object[] { "{\"1\":{\"Item1\":\"1\",\"Item2\":null},\"2\":{\"Item1\":\"4\",\"Item2\":null},\"3\":{\"Item1\":\"3\",\"Item2\":null}}" },
            new object[] { "{\"1\":{\"Item1\":\"1\",\"Item2\":null},\"2\":{\"Item1\":\"1\",\"Item2\":null}}" },
            new object[] { "{\"2\":{\"Item1\":\"2\",\"Item2\":null}}" },
            new object[] { "{}" }
        };

        /// <summary>
        /// List of quiz submission database error codes
        /// </summary>
        public static IEnumerable<object[]> QuizSubmissionErrorCodes => new List<object[]>
        {
            new object[] { ErrorResourceCode.ErrorUserAttemptsExceededAllowedAttempts, HttpStatusCode.Forbidden, ErrorResource.ErrorUserAttemptsExceededAllowedAttempts },
            new object[] { ErrorResourceCode.ErrorCourseModuleNotFound, HttpStatusCode.NotFound, ErrorResource.ErrorCourseModuleNotFound },
            new object[] { ErrorResourceCode.ErrorOccuredWhileSubmittingAnswers, HttpStatusCode.InternalServerError, ErrorResource.ErrorOccuredWhileSubmittingAnswers }
        };

        [Fact]
        public async Task ValidateQuestionDuplicacy_Success()
        {
            Dictionary<int, Tuple<string, FillBlankQuestionUserAnswers>> dummyLearnerQuestionAnswers = JsonConvert.DeserializeObject<Dictionary<int, Tuple<string, FillBlankQuestionUserAnswers>>>("{\"5\":{\"Item1\":null,\"Item2\":{\"fillBlankUserAnswers\":[{\"blankId\":1,\"answer\":\"Paris\"},{\"blankId\":2,\"answer\":\"Canberra\"}]}}}");
            
            UserQuestionAnswerModel userQuestionAnswerModel = new UserQuestionAnswerModel
            {
                SubmittedAnswers = dummyLearnerQuestionAnswers.Select(x => new LearnerAnswers { QuestionId = x.Key, Answer = x.Value.Item1, FillBlankAnswers = x.Value.Item2 }).ToList()
            };

            quizServiceInternal.ValidateQuestionDuplicacy(userQuestionAnswerModel.SubmittedAnswers);
        }

        [Fact]
        public async Task ImportProgress_Success()
        {
            int dummyQuizId = 1, dummyUserId = 1, dummyCourseId = 1, dummyCourseItemId = 1;
            Tuple<int, int> dummyCourseIdCourseItemId = new Tuple<int, int>(dummyCourseId, dummyCourseItemId);

            // Create test course
            Dictionary<int, Tuple<int, string, FillBlankQuestionCorrectAnswers>> dummyCorrectQuestionAnswers = new Dictionary<int, Tuple<int, string, FillBlankQuestionCorrectAnswers>>
            {
                { 1, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(1, "1,3", null) },
                { 2, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(2, "2", null) },
                { 3, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(1, "3,4", null) },
                { 4, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(2, "4", null) },
                { 5, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(3, null, new FillBlankQuestionCorrectAnswers() { CorrectAnswers = new List<BlankAnswers>() { { new BlankAnswers() { BlankId = 1, Answers = new List<string>() { "Paris"} } }, { new BlankAnswers() { BlankId = 2, Answers = new List<string>() { "Canberra" } } } } }) },
                { 6, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(3, null, new FillBlankQuestionCorrectAnswers() { CorrectAnswers = new List<BlankAnswers>() { { new BlankAnswers() { BlankId = 1, Answers = new List<string>() { "Asia"} } }, { new BlankAnswers() { BlankId = 2, Answers = new List<string>() { "Australia" } } } } }) },
                { 7, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(4, "True", null) },
                { 8, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(4, "False", null) }
            };

            CourseDTO dummyCourse = GetCourseWithQuiz(dummyCourseId, dummyQuizId, dummyCorrectQuestionAnswers);

            // Create test learner
            var learner = TestMockFactory.GetMockLearnerModel();

            // Create test request
            ImportQuizProgressHolder quizProgress = new ImportQuizProgressHolder();
            quizProgress.UserContact = learner.EmailAddress;
            quizProgress.QuizProgress = new List<QuizData>();

            quizProgress.QuizProgress.Add(new QuizData()
            {
                Id = dummyQuizId,
                QuestionProgress = new List<QuestionData>()
                {
                    new QuestionData() { Id = 1, IsCorrect = true },
                    new QuestionData() { Id = 2, IsCorrect = true },
                    new QuestionData() { Id = 3, IsCorrect = true },
                    new QuestionData() { Id = 4, IsCorrect = true },
                    new QuestionData() { Id = 5, IsCorrect = true },
                    new QuestionData() { Id = 6, IsCorrect = true },
                    new QuestionData() { Id = 7, IsCorrect = true },
                    new QuestionData() { Id = 8, IsCorrect = true }
                } 
            });

            List<int> questionIdsCorrectlyAttempted = quizProgress.QuizProgress.Where(quiz => quiz.Id == dummyQuizId).FirstOrDefault().QuestionProgress.Where(x => x.IsCorrect == true).Select(x => x.Id).ToList();

            int totalCorrectAnswers = questionIdsCorrectlyAttempted.Count;

            // Create test status response
            QuizSubmissionEntity quizSubmissionEntityModel = new QuizSubmissionEntity
            {
                ErrorCode = 0,
                QuizId = dummyQuizId,
                RemainingAttempts = 1,
                BestScore = null,
                PreviousBestScore = null,
                QuizType = QuizType.Practice.ToString(),
                IsCompleted = true
            };

            // Mock the course and quiz
            Mock<ICourse> courseMock = new Mock<ICourse>();
            courseMock.Setup(x => x.GetAsync(It.IsAny<int>(), It.IsAny<bool>())).ReturnsAsync(dummyCourse);
            courseMock.Setup(x => x.GetCourseIdCourseItemIdForQuizId(It.IsAny<int>(), It.IsAny<bool>())).Returns(dummyCourseIdCourseItemId);
            dataAccessFactoryMock.Setup(x => x.GetCourseInstance(It.IsAny<int?>())).Returns(courseMock.Object);

            Mock<ILearnerKCAnswers> learnerKCMock = new Mock<ILearnerKCAnswers>();
            learnerKCMock.Setup(x => x.SubmitMultipleLearnerKCAnswers(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<double>(), It.IsAny<int>())).Returns(quizSubmissionEntityModel);
            dataAccessFactoryMock.Setup(x => x.GetLearnerKCAnswersInstance(It.IsAny<DatabaseType>())).Returns(learnerKCMock.Object);

            // Mock the user
            var mockUserDAO = new Mock<IUser>();

            MLXUser user = new MLXUser()
            {
                RoleTypeBitMaskList = learner.RoleBitmask,
                FirstName = learner.FirstName,
                LastName = learner.LastName,
                UserID = learner.Id,
                EmailAddress = learner.EmailAddress,
                OrganizationID = learner.OrganizationId,
            };

            // Mock the user service
            mockUserDAO.Setup(m => m.GetUserBasedOnContactAsync(It.IsAny<string>())).ReturnsAsync(user);
            dataAccessFactoryMock.Setup(x => x.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);

            // Call the service to be tested
            QuizSubmissionStatusResponseList quizSubmissionResponseList = await quizServiceInternal.ImportQuizProgressAsync(dummyCourseId, quizProgress, It.IsAny<string>());

            // Test the responses
            courseMock.Verify(x => x.GetCourseIdCourseItemIdForQuizId(dummyQuizId, false), Times.Once);
            learnerKCMock.Verify(x => x.SubmitMultipleLearnerKCAnswers(dummyUserId, dummyCourseIdCourseItemId.Item1, dummyQuizId, It.IsAny<int>(), It.IsAny<string>(), It.IsAny<double>(), It.IsAny<int>()), Times.Once);
 
            QuizSubmissionResponse quizSubmissionResponse = quizSubmissionResponseList.QuizSubmissionResponseItemList.Where(quiz => quiz.Id == dummyQuizId).Select(quiz => quiz.SubmissionResponse).FirstOrDefault();

            Assert.Equal(dummyQuizId, quizSubmissionResponse.QuizId);
            Assert.Equal(quizSubmissionEntityModel.RemainingAttempts, quizSubmissionResponse.RemainingAttempts);
            Assert.Equal(quizSubmissionEntityModel.BestScore, quizSubmissionResponse.BestScore);
            Assert.Equal(quizSubmissionEntityModel.QuizType, quizSubmissionResponse.QuizType);
            Assert.Equal(totalCorrectAnswers, quizSubmissionResponse.TotalCorrectAnswers);
        }

        [Fact]
        public async Task ImportProgress_InvalidAnswersFailure()
        {
            int dummyQuizId = 1, dummyCourseId = 1, dummyQuestionId = 1;

            // Create the test course 
            Dictionary<int, Tuple<int, string, FillBlankQuestionCorrectAnswers>> dummyCorrectQuestionAnswers = new Dictionary<int, Tuple<int, string, FillBlankQuestionCorrectAnswers>>
            {
                { 1, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(1, "1,3", null) },
                { 2, new Tuple<int, string, FillBlankQuestionCorrectAnswers>(2, "2", null) }
            };

            List<string> answerOptions = new List<string>()
            {
                @"{
                    'answerOptions' : ['5']
                }",
                @"{
                    'answerOptions' : ['5', '6', '7', '4']
                }",
            };

            CourseDTO dummyCourse = GetCourseWithQuiz(dummyCourseId, dummyQuizId, dummyCorrectQuestionAnswers, answerOptions);

            // Create the test learner
            var learner = TestMockFactory.GetMockLearnerModel();

            // Create the invalid test request
            ImportQuizProgressHolder quizProgress = new ImportQuizProgressHolder();
            quizProgress.UserContact = learner.EmailAddress;
            quizProgress.QuizProgress = new List<QuizData>();

            quizProgress.QuizProgress.Add(new QuizData()
            {
                Id = dummyQuizId,
                QuestionProgress = new List<QuestionData>()
                {
                    new QuestionData() { Id = dummyQuestionId, IsCorrect = true, Answer = "1|2|3" },
                    new QuestionData() { Id = 2, IsCorrect = true }
                }
            });

            // Mock the user
            var mockUserDAO = new Mock<IUser>();

            MLXUser user = new MLXUser()
            {
                RoleTypeBitMaskList = learner.RoleBitmask,
                FirstName = learner.FirstName,
                LastName = learner.LastName,
                UserID = learner.Id,
                EmailAddress = learner.EmailAddress,
                OrganizationID = learner.OrganizationId,
            };

            // Mock the user service
            mockUserDAO.Setup(m => m.GetUserBasedOnContactAsync(It.IsAny<string>())).ReturnsAsync(user);
            dataAccessFactoryMock.Setup(x => x.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);

            // Mock the course
            Mock<ICourse> courseMock = new Mock<ICourse>();
            courseMock.Setup(x => x.GetAsync(It.IsAny<int>(), It.IsAny<bool>())).ReturnsAsync(dummyCourse);
            dataAccessFactoryMock.Setup(x => x.GetCourseInstance(It.IsAny<int?>())).Returns(courseMock.Object);

            // Call the service to be tested
            QuizSubmissionStatusResponseList quizSubmissionResponseList = await quizServiceInternal.ImportQuizProgressAsync(dummyCourseId, quizProgress, It.IsAny<string>());

            // Test the responses
            int responseQuizId = quizSubmissionResponseList.QuizSubmissionResponseItemList.Where(quiz => quiz.Id == dummyQuizId).Select(quiz => quiz.Id).FirstOrDefault();
            string errorMessage = quizSubmissionResponseList.QuizSubmissionResponseItemList.Where(quiz => quiz.Id == dummyQuizId).Select(quiz => quiz.ErrorMessage).FirstOrDefault();

            Assert.Equal(dummyQuizId, responseQuizId);
            Assert.Equal(string.Format("No. of answers for question id {0} do not match.", dummyQuestionId), errorMessage);
        }

        private CourseDTO GetCourseWithQuiz(int dummyCourseId, int dummyQuizId, Dictionary<int, Tuple<int, string, FillBlankQuestionCorrectAnswers>> dummyCorrectQuestionAnswers, List<string> answerOptions = null)
        {
            KCDTO dummyKC = new KCDTO()
            {
                KCId = dummyQuizId,
                KCQuestion = new List<KCQuestionDTO>()
                {
                }
            };

            int countQuestions = 0;

            foreach (var (element, index) in dummyCorrectQuestionAnswers.Select((v, i) => (v, i)))
            {
                countQuestions++;

                string answerOptionsString = string.Empty;

                if (answerOptions != null)
                {
                    answerOptionsString = answerOptions[index];
                }

                KCQuestionDTO dummyKCQuestion = new KCQuestionDTO()
                {
                    KCId = 1,
                    QuestionId = element.Key,
                    Question = new QuestionDTO()
                    {
                        QuestionId = element.Key,
                        Weightage = 1,
                        QuestionTypeId = element.Value.Item1,
                        AnswerOptions = answerOptionsString
                    }
                };

                switch (element.Value.Item1)
                {
                    case 1:
                    case 2:
                        dummyKCQuestion.Question.Answer = JsonConvert.SerializeObject(new Answers
                        {
                            CorrectAnswers = new List<string> { element.Value.Item2 }
                        });

                        break;
                    case 4:
                        dummyKCQuestion.Question.Answer = JsonConvert.SerializeObject(new TrueFalseQuestionCorrectAnswers
                        {
                            CorrectAnswers = element.Value.Item2
                        });

                        break;
                    case 3:
                        dummyKCQuestion.Question.Answer = JsonConvert.SerializeObject(new FillBlankQuestionCorrectAnswers
                        {
                            CorrectAnswers = element.Value.Item3.CorrectAnswers
                        });

                        dummyKCQuestion.Question.AdditionalInfo = JsonConvert.SerializeObject(new AdditionalInfo
                        {
                            FillBlankInfo = new List<BlankInfo>() { { new BlankInfo() { BlankId = 1, BlankType = (int)BlankType.OpenEntry, MatchCriterion = (int)MatchCriterion.ExactMatch } }, { new BlankInfo() { BlankId = 2, BlankType = (int)BlankType.OpenEntry, MatchCriterion = (int)MatchCriterion.ExactMatch } } }
                        });

                        break;
                }

                dummyKC.KCQuestion.Add(dummyKCQuestion);
            }

            CourseItemsDTO dummyCourseItem = new CourseItemsDTO()
            {
                CourseItemId = 1,
                KC = new List<KCDTO>()
                {
                    dummyKC
                }
            };

            CourseDTO dummyCourse = new CourseDTO()
            {
                CourseID = dummyCourseId,
                CourseItems = new List<CourseItemsDTO>()
                {
                    dummyCourseItem
                }
            };

            return dummyCourse;
        }
    }
}