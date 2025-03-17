// ***********************************************************************
// <copyright file="QuizServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
        
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;    
    using Microsoft.Learning.Mlx.DAL.Storage;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;

    using Newtonsoft.Json;

    /// <summary>
    /// QuizServiceInternal class
    /// </summary>
    public class QuizServiceInternal : IQuizServiceInternal
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<QuizServiceInternal> logger;

        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly IUserProgressService userProgressService;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>        
        /// Instance of BlobStore.
        /// </summary>
        private readonly BlobStore blobStore;

        /// <summary>
        /// Instance of CommonImageHelper class.
        /// </summary>
        private readonly CommonImageHelper imageHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="QuizServiceInternal" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="userProgressService">User Porgess service object by DI</param>
        /// <param name="dataAccessFactory">Instance of Data Access Factory injected via Dependency Injection</param>
        /// <param name="blobStore">Instance of blob store.</param>
        /// <param name="imageHelper">CommonImageHelper object.</param>
        public QuizServiceInternal(ILogger<QuizServiceInternal> logger, IUserProgressService userProgressService, IDataAccessFactory dataAccessFactory, BlobStore blobStore, CommonImageHelper imageHelper)
        {
            this.logger = logger;
            this.userProgressService = userProgressService;
            this.dataAccessFactory = dataAccessFactory;
            this.blobStore = blobStore;
            this.imageHelper = imageHelper;
        }

        #region Public methods

        /// <summary>
        /// Submits the answers to quiz.
        /// </summary>
        /// <param name="answer">User's answer</param>
        /// <param name="user">The user object.</param>
        /// <param name="currentLanguageCode">Currently active language</param>   
        /// <param name="quizId">The quiz identifier</param>     
        /// <param name="importProgress">Progress import flag</param>
        /// <returns>Http Response Message.</returns>
        public async Task<QuizSubmissionResponse> SubmitAnswersToQuizAsync(UserQuestionAnswerModel answer, MlxUser user, string currentLanguageCode, int quizId = -1, bool importProgress = false)
        {
            ICourse course = dataAccessFactory.GetCourseInstance();
            if (quizId == -1)
            {
                quizId = answer.QuizId;
            }

            Tuple<int, int> courseIdCourseItemId = course.GetCourseIdCourseItemIdForQuizId(quizId);
            int courseId = courseIdCourseItemId.Item1;
            int courseItemId = courseIdCourseItemId.Item2;               
            this.ValidateQuestionDuplicacy(answer.SubmittedAnswers);
            var learnerQuesAnsInputDict = answer.SubmittedAnswers.ToDictionary(x => x.QuestionId, x => new Tuple<string, FillBlankQuestionUserAnswers>(x.Answer, x.FillBlankAnswers));

            QuizSubmissionResponse quizSubmitResponse = null;

            if (!importProgress)
            {
                quizSubmitResponse = await this.SubmitAnswersToQuizAsync(user, courseId, quizId, learnerQuesAnsInputDict, Constants.DefaultUserAttemptsOverride, courseItemId, currentLanguageCode: currentLanguageCode);
            }
            else
            {
                quizSubmitResponse = await this.SubmitAnswersToQuizAsync(user, courseId, quizId, learnerQuesAnsInputDict, Constants.DefaultUserAttemptsOverride, courseItemId, currentLanguageCode: currentLanguageCode, importProgress: importProgress, submittedAnswers: answer.SubmittedAnswers);
            }
                
            return quizSubmitResponse;
        }

        /// <summary>
        /// Submits the answers to quiz.
        /// </summary>
        /// <param name="files">The files.</param>
        /// <param name="user">The user object.</param>
        /// <param name="quizId">The quiz identifier.</param>
        public async Task SubmitUserImagesForQuizAsync(IFormFileCollection files, MlxUser user, int quizId)
        {
            ICourse courseDAO = dataAccessFactory.GetCourseInstance();

            foreach (IFormFile file in files)
            {
                if (file != null && imageHelper.IsValidPictureForUpload(file))
                {
                    Tuple<int, int> courseIdCourseItemId = courseDAO.GetCourseIdCourseItemIdForQuizId(quizId, true);
                    int courseId = courseIdCourseItemId.Item1;
                    CourseDTO course = await courseDAO.GetAsync(courseId);
                    string courseName = course.CourseName;
                    string profileImageName = string.Format(CultureInfo.InvariantCulture, "Course_{0}_UserFirstName_{1}_UserLastName_{2}", courseName, user.FirstName, user.LastName);
                    await blobStore.UploadBlobAsync(profileImageName, file.ContentType, file.OpenReadStream(), Constants.BlobNameForUserExamQuizImages, false, string.Empty, Path.GetExtension(file.FileName), false, 16);
                }
                else
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.ErrorInvalidFile);
                }
            }
        }

        /// <summary>
        /// Submits the answers to quiz.
        /// </summary>
        /// <param name="user">The user object.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="quizId">Quiz Id.</param>
        /// <param name="learnerQuesAnsInputDict">List of questions and answers</param>
        /// <param name="userAttemptsOverride">Optional override value for number of user attempts on quiz</param>
        /// <param name="courseItemId">The course item identifier</param>
        /// <param name="sendEvents">if set to <c>true</c> [send events].</param>
        /// <param name="currentLanguageCode">Current Language Code</param>
        /// <param name="importProgress">Progress import flag</param>
        /// <param name="submittedAnswers">Submitted Answers</param>
        /// <returns> QuizId and Number of questions answered correctly by learner. </returns>
        public virtual async Task<QuizSubmissionResponse> SubmitAnswersToQuizAsync(MlxUser user, int courseId, int quizId, IDictionary<int, Tuple<string, FillBlankQuestionUserAnswers>> learnerQuesAnsInputDict, int userAttemptsOverride = -1, int courseItemId = -1, bool sendEvents = true, string currentLanguageCode = "", bool importProgress = false, List<LearnerAnswers> submittedAnswers = null)
        {
            ILearnerKCAnswers learnerKC = dataAccessFactory.GetLearnerKCAnswersInstance();
            ICourse courseDao = dataAccessFactory.GetCourseInstance();           

            CourseDTO courseInfo = await courseDao.GetAsync(courseId);

            HashSet<QuestionDTO> allQuestions = courseInfo.CourseItems
                                                            .Select(ci => ci.KC.Where(kcid => kcid.KCId == quizId)
                                                            .FirstOrDefault())
                                                            .Where(x => x != null)
                                                            .FirstOrDefault()
                                                            .KCQuestion.Select(x => x.Question)
                                                            .ToHashSet();

            if (allQuestions == null || !allQuestions.Any())
            {
                // question detail being null indicates a wrong courseId or quizId or questionId, throw exception
                throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.ErrorNoQuestionsFoundInQuiz);
            }

            HashSet<LearnerAnswers> detailedQuestionAnswer = new HashSet<LearnerAnswers>();
            foreach (var question in allQuestions)
            {
                if (learnerQuesAnsInputDict.ContainsKey(question.QuestionId))
                {
                    LearnerAnswers quesAns;

                    DataAccess.Entities.Question questionInfo = new DataAccess.Entities.Question()
                    {
                        QuestionId = question.QuestionId,
                        AnswerOptions = question.AnswerOptions,
                        Answer = question.Answer,
                        AnswerComments = question.AnswerComments,
                        AdditionalInfo = question.AdditionalInfo,
                        QuestionTypeId = question.QuestionTypeId
                    };

                    if (!importProgress)
                    {
                        quesAns = ServiceHelper.ValidatePopulateLearnerAnswerSubmission(questionInfo, learnerQuesAnsInputDict);
                    }
                    else
                    {
                        LearnerAnswers questionAnswer = submittedAnswers.Where(q => q.QuestionId == question.QuestionId).FirstOrDefault();

                        // Check if the answer has been provided and evaluate if provided
                        if (string.IsNullOrWhiteSpace(questionAnswer.Answer) && questionAnswer.FillBlankAnswers == null)
                        {
                            quesAns = new LearnerAnswers()
                            {
                                QuestionId = questionAnswer.QuestionId,
                                IsCorrect = questionAnswer.IsCorrect,
                                Answer = string.Concat(Constants.AnswerImportedTag, questionAnswer.IsCorrect.ToString())
                            };
                        }
                        else
                        {
                            quesAns = ServiceHelper.ValidatePopulateLearnerAnswerSubmission(questionInfo, learnerQuesAnsInputDict);
                        }

                        quesAns.AnswerImported = true;
                    }

                    quesAns.CorrectAnswer = string.Empty;
                    detailedQuestionAnswer.Add(quesAns);
                }
            }

            int totalQuestions = allQuestions.Count;
            List<int> questionIdsAttempted = detailedQuestionAnswer.Select(x => x.QuestionId).ToList();
            List<int> questionIdsCorrectlyAttempted = detailedQuestionAnswer.Where(x => x.IsCorrect == true).Select(x => x.QuestionId).ToList();
            double correctlyAnsweredWeightage = allQuestions.Where(q => questionIdsCorrectlyAttempted.Contains(q.QuestionId)).Sum(q => q.Weightage);
            int numberQuestionsAttempted = questionIdsAttempted.Count();

            string questionAnswerJson = JsonConvert.SerializeObject(detailedQuestionAnswer);
            QuizSubmissionEntity quizSubmissionEntity = learnerKC.SubmitMultipleLearnerKCAnswers(user.Id, courseId, quizId, userAttemptsOverride, questionAnswerJson, correctlyAnsweredWeightage, numberQuestionsAttempted);
            QuizSubmissionResponse quizResponseEntity = new QuizSubmissionResponse()
            {
                QuizId = quizId,
                TotalCorrectAnswers = (detailedQuestionAnswer != null && detailedQuestionAnswer.Any()) ? detailedQuestionAnswer.Count(x => x.IsCorrect) : 0,
                RemainingAttempts = quizSubmissionEntity.RemainingAttempts,
                BestScore = quizSubmissionEntity.BestScore,
                QuizType = quizSubmissionEntity.QuizType
            };

            bool hasExam = Constants.Exam.Equals(quizSubmissionEntity.QuizType);

            // Passing additional param for sending module completion event.
            Dictionary<string, object> additionalParams = new Dictionary<string, object>();
            additionalParams.Add(Constants.CourseItemId, new List<int>(new[] { courseItemId }));
            additionalParams.Add(Constants.ModuleType, hasExam ? Constants.Exam : Constants.PracticeQuiz);

            var bestScoreNum = !string.IsNullOrWhiteSpace(quizSubmissionEntity.BestScore) ? float.Parse(quizSubmissionEntity.BestScore, CultureInfo.InvariantCulture.NumberFormat) : 0f;
            var prevBestScoreNum = !string.IsNullOrWhiteSpace(quizSubmissionEntity.PreviousBestScore) ? float.Parse(quizSubmissionEntity.PreviousBestScore, CultureInfo.InvariantCulture.NumberFormat) : 0f;

            // Check for course completion only if the exam/quiz is completed
            if (quizSubmissionEntity.IsCompleted && bestScoreNum > prevBestScoreNum) 
            {
                // Regenerating certificate if current best score is greater than previous best score
                logger.LogInformation("[QuizService] Quiz submission score is greater than previous best score, marking course certificate for regeneration");
                ILearnerCourseActivity learnerCourseActivity = dataAccessFactory.GetLearnerCourseActivityInstance();
                await learnerCourseActivity.UpdateCertificateStatusAsync(user.Id, courseId, (byte)CertificateGenerationStatus.Regenerate);
            }

            if (quizSubmissionEntity.IsCompleted)
            {
                await userProgressService.EnsureCompletionAndGetCertificateIfApplicableAsync(user, courseId, currentLanguageCode, true /*log course completion*/, hasExam, additionalParams, sendEvents);
            }

            AppInsightsTelemetryHelper.TrackSubmitAnswersToKC(courseId, quizId, (quizSubmissionEntity.ErrorCode > 0) ? Status.Error : Status.Success);

            switch (quizSubmissionEntity.ErrorCode)
            {
                case (int)Status.Success:
                    return quizResponseEntity;
                case ErrorResourceCode.ErrorUserAttemptsExceededAllowedAttempts:
                    throw new HttpException(
                            httpStatus: HttpStatusCode.Forbidden,
                            code: ErrorCode.Forbidden.ToString(),
                            message: ErrorResource.ErrorUserAttemptsExceededAllowedAttempts);
                case ErrorResourceCode.ErrorCourseModuleNotFound:
                    throw new HttpException(
                            httpStatus: HttpStatusCode.NotFound,
                            code: ErrorCode.ResourseNotFound.ToString(),
                            message: string.Format(ErrorResource.ErrorCourseModuleNotFound, quizId));
                default:
                    throw new HttpException(
                            httpStatus: HttpStatusCode.InternalServerError,
                            code: ErrorCode.InternalServerError.ToString(),
                            message: ErrorResource.ErrorOccuredWhileSubmittingAnswers);
            }      
        }

        /// <summary>
        /// Import progress of quizzes
        /// </summary>
        /// <param name="courseId">Course Id whose progress has to be imported</param>
        /// <param name="quizProgress">Input modules statuses</param>
        /// <param name="currentLanguageCode">Currently active language</param>
        /// <returns>Http Response Message.</returns>
        public async Task<QuizSubmissionStatusResponseList> ImportQuizProgressAsync(int courseId, ImportQuizProgressHolder quizProgress, string currentLanguageCode)
        {
            MLXUser user = await dataAccessFactory.GetUserInstance().GetUserBasedOnContactAsync(quizProgress.UserContact);

            // Get all quiz ids for course
            CourseDTO course = await dataAccessFactory.GetCourseInstance().GetAsync(courseId);

            // Create quiz answers and user
            MlxUser mlxUser = UserMapperHelper.GetUserVmFromEntity(user);

            List<QuizSubmissionStatusResponse> quizSubmissionStatusResponses = new List<QuizSubmissionStatusResponse>();            
            foreach (QuizData quiz in quizProgress.QuizProgress)
            {
                try
                {                    
                    // Get the answers for the quiz
                    UserQuestionAnswerModel answer = GetAndTransformAnswersForQuiz(course, quiz);

                    QuizSubmissionResponse quizResponse = await this.SubmitAnswersToQuizAsync(answer, mlxUser, currentLanguageCode, quiz.Id, true);

                    quizSubmissionStatusResponses.Add(new QuizSubmissionStatusResponse()
                    {
                        Id = quiz.Id,
                        Status = ImportProgressStatus.Success.ToString(),
                        SubmissionResponse = quizResponse
                    });
                }
                catch (Exception ex)
                {
                    quizSubmissionStatusResponses.Add(new QuizSubmissionStatusResponse()
                    {
                        Id = quiz.Id,
                        Status = ImportProgressStatus.Failure.ToString(),
                        ErrorCode = ErrorResourceCode.ErrorFailedQuizProgressImport,
                        ErrorMessage = ex.Message
                    });
                }
            }

            QuizSubmissionStatusResponseList quizSubmissionStatusResponseList = new QuizSubmissionStatusResponseList();
            quizSubmissionStatusResponseList.QuizSubmissionResponseItemList = quizSubmissionStatusResponses;

            return quizSubmissionStatusResponseList;
        }
        #endregion

        #region Private methods

        /// <summary>
        /// Check for duplicate question ID error.
        /// </summary>
        /// <param name="questionAnswers">Submitted question answers.</param>
        internal void ValidateQuestionDuplicacy(List<LearnerAnswers> questionAnswers)
        {
            HashSet<int> uniqueQuestionIds = new HashSet<int>();
            foreach (LearnerAnswers questionAnswer in questionAnswers)
            {
                if (uniqueQuestionIds.Contains(questionAnswer.QuestionId))
                {
                    throw new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: ErrorResource.ErrorDuplicateQuestionSubmited);
                }

                uniqueQuestionIds.Add(questionAnswer.QuestionId);
            }
        }

        /// <summary>
        /// Get and transform answers for quiz
        /// </summary>
        /// <param name="course">Course details</param>
        /// <param name="quiz">Submitted answers for quiz.</param>
        /// <returns>Service layer model for answers</returns>
        internal UserQuestionAnswerModel GetAndTransformAnswersForQuiz(CourseDTO course, QuizData quiz)
        {
            UserQuestionAnswerModel answer = new UserQuestionAnswerModel();
            answer.SubmittedAnswers = new List<LearnerAnswers>();

            answer.QuizId = quiz.Id;

            foreach (QuestionData question in quiz.QuestionProgress)
            {
                // Get the question
                QuestionDTO courseQuestion = course.CourseItems.SelectMany(l => l.KC.Where(kc => kc.KCId == quiz.Id)
                                                                                    .SelectMany(kc => kc.KCQuestion.Where(kcq => kcq.Question.QuestionId == question.Id)
                                                                                    .Select(kcq => kcq.Question)
                                                                                    .ToList()).ToList()).FirstOrDefault();
                
                // Get the user submitted answer in the format required by the evaluation method
                (string answerString, FillBlankQuestionUserAnswers fillBlankAnswers) = GetAndTransformAnswersForQuestion(courseQuestion, question);

                // Create the answer service layer model
                answer.SubmittedAnswers.Add(new LearnerAnswers()
                {
                    QuestionId = question.Id,
                    IsCorrect = question.IsCorrect,
                    Answer = answerString,
                    FillBlankAnswers = fillBlankAnswers
                });
            }

            return answer;
        }

        /// <summary>
        /// Get and transform answers for question
        /// </summary>
        /// <param name="courseQuestion">Question details</param>
        /// <param name="question">Submitted answers for question.</param>
        /// <returns>Answer in the required format if the input contains answer, else null</returns>
        internal (string, FillBlankQuestionUserAnswers) GetAndTransformAnswersForQuestion(QuestionDTO courseQuestion, QuestionData question)
        {
            if (string.IsNullOrWhiteSpace(question.Answer))
            {
                return (null, null);
            }

            string userAnswerString = string.Empty;
            FillBlankQuestionUserAnswers fillBlankUserAnswers = null;

            List<int> userAnswer = new List<int>();

            // Get the user answers in the list
            List<string> answers = question.Answer.Split('|').ToList();

            switch (courseQuestion.QuestionTypeId)
            {
                case (int)QuestionType.SingleOptionCorrect:
                case (int)QuestionType.MultipleOptionsCorrect:

                    // Get answer options
                    QuestionAnswersOptions answerOptions = JsonConvert.DeserializeObject<QuestionAnswersOptions>(courseQuestion.AnswerOptions);

                    // Get the correct answers
                    Answers answer = JsonConvert.DeserializeObject<Answers>(courseQuestion.Answer);

                    // Check if the number of answers is greater than answer options
                    if (answerOptions.AnswersOptions.Count < answers.Count)
                    {
                        throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorAnswerMismatch, courseQuestion.QuestionId));
                    }

                    // Check if single correct question, more than one answer provided
                    if (courseQuestion.QuestionTypeId == (int)Mlx.Models.Enums.QuestionType.SingleOptionCorrect && answers.Count > 1)
                    {
                        throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorAnswerMismatch, courseQuestion.QuestionId));
                    }

                    // Check if answer is present in answer options and extract index
                    foreach (string answerString in answers)
                    {
                        // Duplicate answers need to be handled
                        int index = answerOptions.AnswersOptions.IndexOf(answerString);

                        // Check if the submitted answer is present in the answer options
                        if (index == -1)
                        {
                            throw new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: string.Format(ErrorResource.ErrorAbsentAnswer, courseQuestion.QuestionId));
                        }

                        // Adding one to the index as answers are stored from index 1
                        userAnswer.Add(index + 1);
                    }

                    userAnswer.Sort();

                    // Create the answer string
                    userAnswerString = string.Join(',', userAnswer);

                    break;

                case (int)QuestionType.FillBlank:

                    // Get the correct answers
                    FillBlankQuestionCorrectAnswers answerFillBlank = JsonConvert.DeserializeObject<FillBlankQuestionCorrectAnswers>(courseQuestion.Answer);

                    // Check if the number of answers match
                    if (answerFillBlank.CorrectAnswers.Count != answers.Count)
                    {
                        throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorAnswerMismatch, courseQuestion.QuestionId));
                    }

                    // Create the answer object
                    FillBlankQuestionUserAnswers userAnswersFillBlank = new FillBlankQuestionUserAnswers();
                    userAnswersFillBlank.FillBlankUserAnswers = new List<BlankUserAnswer>();
                    for (int i = 0; i < answers.Count; i++)
                    {
                        BlankUserAnswer blankUserAnswer = new BlankUserAnswer();
                        blankUserAnswer.BlankId = i + 1;
                        blankUserAnswer.Answer = answers[i];
                        userAnswersFillBlank.FillBlankUserAnswers.Add(blankUserAnswer);
                    }

                    fillBlankUserAnswers = userAnswersFillBlank;

                    break;

                case (int)QuestionType.TrueFalse:

                    // Check if the number of answers match
                    if (answers.Count > 1)
                    {
                        throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorAnswerMismatch, courseQuestion.QuestionId));
                    }

                    // Create the answer string
                    userAnswerString = answers.FirstOrDefault().ToUpper();

                    // Check if the answer is true or false
                    try
                    {
                        bool.Parse(userAnswerString);
                    }
                    catch
                    {
                        throw new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: string.Format(ErrorResource.ErrorAbsentAnswer, courseQuestion.QuestionId));
                    }

                    break;

                default:
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.ErrorInvalidQuestionType);
            }

            return (userAnswerString, fillBlankUserAnswers);
        }
        #endregion
    }
}
