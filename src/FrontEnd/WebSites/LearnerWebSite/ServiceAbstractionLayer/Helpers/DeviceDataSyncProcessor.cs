// <copyright file="DeviceDataSyncProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.SqlClient;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Threading;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Extensions;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.SAL.BackgroundJobs;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Newtonsoft.Json;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// DAO class that provides functionality to export the user progress from a deployment instance (Used in case of offline scenarios)
    /// and import user progress to a deployment.
    /// </summary>
    public class DeviceDataSyncProcessor
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<DeviceDataSyncProcessor> logger;

        /// <summary>
        /// Instance of IDataAcccessFactory.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of UserDataImportHelper class.
        /// </summary>
        private readonly UserDataImportHelper userDataImportHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeviceDataSyncProcessor"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of IDataAcccessFactory.</param>
        /// <param name="userDataImportHelper">Instance of UserDataImportHelper.</param>
        public DeviceDataSyncProcessor(ILogger<DeviceDataSyncProcessor> logger, IDataAccessFactory dataAccessFactory, UserDataImportHelper userDataImportHelper)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.userDataImportHelper = userDataImportHelper;
        }

        /// <summary>
        /// Exports the progress of all users on the instance.
        /// </summary>
        /// <returns>UsersProgress object with details of progress for all the users.</returns>
        public UsersProgress ExportUserProgress()
        {
            return new UsersProgress(
                new UsersProgressMetadata(
                    dataAccessFactory.GetUserInstance().GetAllUsersMappingMetadata(),
                    dataAccessFactory.GetLessonInstance().GetAllLessonsMappingMetadata(),
                    dataAccessFactory.GetKCInstance().GetAllKCsMappingMetadata(),
                    dataAccessFactory.GetQuestionInstance().GetAllQuestionsMappingMetadata()),
                dataAccessFactory.GetLearnerModuleProgressInstance().GetAllUsersLessonProgress(),
                dataAccessFactory.GetLearnerKCAnswersInstance().GetAllUsersKCQuestionsProgress(),
                dataAccessFactory.GetLearnerModuleProgressInstance().GetAllUsersKCAttempts());
        }

        /// <summary>
        /// Used to upload user progress data on the cloud instance.
        /// </summary>
        /// <param name="inputFileStrem">Stream representing file content that needs to be uploaded.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Task representing user upload progress activity.</returns>
        public async Task UploadUserProgressDataAsync(Stream inputFileStrem, int userId)
        {
            string progressFileData = string.Empty;
            using (StreamReader streamReader = new StreamReader(inputFileStrem))
            {
                progressFileData = await streamReader.ReadToEndAsync();
            }

            UsersProgress usersProgress;
            try
            {
                usersProgress = JsonConvert.DeserializeObject<UsersProgress>(progressFileData);
            }
            catch (Exception ex)
            {
                throw new SangamException(ErrorResource.ErrorInvalidFile, ErrorResourceCode.ErrorInvalidFile, HttpStatusCode.BadRequest, Severity.Ordinary, ex);
            }

            Dictionary<int, int> lessonIdMappings = this.GetMetadataIdMappings(
                                                        dataAccessFactory.GetLessonInstance().GetAllLessonsMappingMetadata(),
                                                        usersProgress.Metadata.LessonIdMapping);

            Dictionary<int, int> kcIdMappings = this.GetMetadataIdMappings(
                                                            dataAccessFactory.GetKCInstance().GetAllKCsMappingMetadata(),
                                                            usersProgress.Metadata.KCIdMapping);

            Dictionary<int, int> questionIdMappings = this.GetMetadataIdMappings(
                                                            dataAccessFactory.GetQuestionInstance().GetAllQuestionsMappingMetadata(),
                                                            usersProgress.Metadata.QuestionIdMapping);

            await this.SyncUsersProgressAsync(usersProgress, lessonIdMappings, kcIdMappings, questionIdMappings, userId);
        }

        /// <summary>
        /// Syncs progress data of specified users
        /// </summary>
        /// <param name="usersProgress">The users progress data model object</param>
        /// <param name="lessonIdMappings">Dictionary containing mappings of lesson ids from hub device to that of cloud instance</param>
        /// <param name="kcIdMappings">Dictionary containing mappings of quiz ids from hub device to that of cloud instance</param>
        /// <param name="questionIdMappings">Dictionary containing mappings of question ids from hub device to that of cloud instance</param>
        /// <param name="currentUserId">The current users id</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.SpacingRules", "SA1009:ClosingParenthesisMustBeSpacedCorrectly", Justification = "Requires StyleCop Update.")]
        private async Task SyncUsersProgressAsync(UsersProgress usersProgress, Dictionary<int, int> lessonIdMappings, Dictionary<int, int> kcIdMappings, Dictionary<int, int> questionIdMappings, int currentUserId)
        {
            try
            {
                List<CsvUserData> userList = usersProgress.Metadata.UserIdMapping.Select(x =>
                {
                    string[] userMetadata = x.Item2.Split(new string[] { Constants.ProgressSyncMetadataDelimiter }, StringSplitOptions.None);
                    return new CsvUserData
                    {
                        FirstName = userMetadata[1],
                        LastName = userMetadata[2],
                        Contact = userMetadata[0]
                    };
                }).ToList();

                await userDataImportHelper.ImportUserAsync(userList, currentUserId);

                Dictionary<int, int> userIdMappings = this.GetMetadataIdMappings(
                                                            dataAccessFactory.GetUserInstance().GetAllUsersMappingMetadata(),
                                                            usersProgress.Metadata.UserIdMapping);

                usersProgress.UsersLessonProgress = usersProgress.UsersLessonProgress.Select(x => new { x.Item1, x.Item2, x.Item3 })
                                                                                     .AsEnumerable()
                                                                                     .Where(progress => lessonIdMappings.ContainsKey(progress.Item2) )
                                                                                     .Select(x => (userIdMappings[x.Item1], lessonIdMappings[x.Item2], x.Item3))
                                                                                     .ToList();

                usersProgress.UsersKCQuestionsProgress = usersProgress.UsersKCQuestionsProgress.Select(x => new { x.Item1, x.Item2, x.Item3, x.Item4, x.Item5 })
                                                                                               .AsEnumerable()
                                                                                               .Where(x => questionIdMappings.ContainsKey(x.Item3) && kcIdMappings.ContainsKey(x.Item2))
                                                                                               .Select(x => (userIdMappings[x.Item1], kcIdMappings[x.Item2], questionIdMappings[x.Item3], x.Item4, x.Item5))
                                                                                               .ToList();

                Dictionary<(int, int), int> usersKCAttemptMappings = usersProgress.UsersKCAttempts.Select(x => new { x.Item1, x.Item2, x.Item3 })
                                                                                  .AsEnumerable()
                                                                                  .Where(x => kcIdMappings.ContainsKey(x.Item2))
                                                                                  .ToDictionary(x => (userIdMappings[x.Item1], kcIdMappings[x.Item2]), y => y.Item3);

                Dictionary<int, (int, int)> lessonIdCourseIdMappings = dataAccessFactory.GetCourseItemInstance().GetCourseItemsByLessonIds();

                Dictionary<int, int> kcIdCourseIdMappings = dataAccessFactory.GetCourseItemInstance().GetCourseIdsForKCIds();

                List<CourseUsers> requiredCourseRegistrations = usersProgress.UsersLessonProgress
                                                                            .Select(x => new { userId = x.Item1, courseId = lessonIdCourseIdMappings[x.Item2].Item2 })
                                                                            .GroupBy(x => new { x.userId, x.courseId })
                                                                            .Select(x => new CourseUsers()
                                                                            {
                                                                                CourseId = x.Key.courseId,
                                                                                UserId = x.Key.userId,
                                                                                CreatedDate = DateTime.UtcNow
                                                                            })
                                                                            .ToList();

                requiredCourseRegistrations.AddRange(usersProgress.UsersKCQuestionsProgress
                                                                  .Select(x => new { userId = x.Item1, courseId = kcIdCourseIdMappings[x.Item2] })
                                                                  .GroupBy(x => new { x.userId, x.courseId })
                                                                  .AsEnumerable()
                                                                  .Select(x => new CourseUsers()
                                                                  {
                                                                      CourseId = x.Key.courseId,
                                                                      UserId = x.Key.userId,
                                                                      CreatedDate = DateTime.UtcNow
                                                                  })
                                                                  .ToList());

                _ = Task.Run(() => this.BootstrapUsersLessonProgressAsync(usersProgress.UsersLessonProgress, currentUserId, lessonIdCourseIdMappings));

                IEnumerable<(int, int, int, Dictionary<int, Tuple<string, FillBlankQuestionUserAnswers>>)> userAnswersToKC = usersProgress.UsersKCQuestionsProgress
                                                                                                .GroupBy(x => new { x.Item1, x.Item2 })
                                                                                                .Select(x => (
                                                                                                    x.Key.Item1,
                                                                                                    x.Key.Item2,
                                                                                                    usersKCAttemptMappings[(x.Key.Item1, x.Key.Item2)],
                                                                                                    x.ToDictionary(y => y.Item3, y => new Tuple<string, FillBlankQuestionUserAnswers>(y.Item4, y.Item5))));

                _ = Task.Run(() => this.BootstrapUserAnswersToKCAsync(userAnswersToKC, kcIdCourseIdMappings, currentUserId));

                _ = Task.Run(() => this.BootstrapUsersCourseRegistrationAsync(requiredCourseRegistrations));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.ImportProgress));
            }
        }

        /// <summary>
        /// Recursive method to register the course users
        /// </summary>
        /// <param name="requiredCourseRegistrations">List of all course registration</param>
        /// <param name="retryCount">Retry count</param>
        private async Task BootstrapUsersCourseRegistrationAsync(
            List<CourseUsers> requiredCourseRegistrations,
            int retryCount = Constants.BulkUploadMaxRetryCount)
        {
            // For parallely collecting exceptions in all threads
            ConcurrentQueue<Exception> exceptions = new ConcurrentQueue<Exception>();
            ConcurrentQueue<CourseUsers> failedCourseUserRegistrationEntries = new ConcurrentQueue<CourseUsers>();

            ICourseUser courseUserDAO = dataAccessFactory.GetCourseUserInstance();

            await requiredCourseRegistrations.ForEachAsync(
                2,
                async courseUser =>
                {
                    try
                    {
                        if (!courseUserDAO.CheckIfCourseUsersExists(courseUser.UserId, courseUser.CourseId))
                        {
                            courseUserDAO.AddCourseUsers(new List<CourseUsers> { courseUser });
                        }
                    }
                    catch (Exception ex)
                    {
                        exceptions.Enqueue(ex);
                        failedCourseUserRegistrationEntries.Enqueue(courseUser);
                    }
                });

            if (exceptions.Count > 0)
            {
                // Logging corresponding aggregate exception if any TODO: Chnage Sangam Exception to HttpException
                logger.LogError(
                    new SangamException(
                    string.Format(ErrorResource.ErrorBootstrapCourseUserRegistrationProgress, failedCourseUserRegistrationEntries.Count, Constants.BulkUploadMaxRetryCount - retryCount),
                    ErrorResourceCode.ErrorBootstrapCourseUserRegistrationProgress,
                    HttpStatusCode.InternalServerError,
                    retryCount == 0 ? Severity.Critical : Severity.Significant,
                    new AggregateException(exceptions)),
                    ErrorResource.ErrorBootstrapCourseUserRegistrationProgress);

                if (retryCount > 0 && failedCourseUserRegistrationEntries.Count > 0)
                {
                    await this.BootstrapUsersCourseRegistrationAsync(failedCourseUserRegistrationEntries.ToList(), retryCount - 1);
                }
            }
        }

        /// <summary>
        /// Recursive method to bootstrap lesson completion progress for imported users
        /// </summary>
        /// <param name="usersLessonProgress">Tuple holding users lesson completion progress</param>
        /// <param name="currentUserId">The current users id</param>
        /// <param name="lessonIdCourseIdMappings">Mapping on lesson id to course id.</param>
        /// <param name="retryCount">Remaining retry count for current recursion stack</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.SpacingRules", "SA1009:ClosingParenthesisMustBeSpacedCorrectly", Justification = "Requires StyleCop Update.")]
        private async Task BootstrapUsersLessonProgressAsync(
            List<(int, int, bool)> usersLessonProgress,
            int currentUserId,
            Dictionary<int, (int, int)> lessonIdCourseIdMappings,
            int retryCount = Constants.BulkUploadMaxRetryCount)
        {
            // For parallely collecting exceptions in all threads
            ConcurrentQueue<Exception> exceptions = new ConcurrentQueue<Exception>();
            ConcurrentQueue<(int, int, bool)> failedLessonProgressEntries = new ConcurrentQueue<(int, int, bool)>();

            await usersLessonProgress.ForEachAsync(
                2,
                async userLessonProgress =>
                {
                    try
                    {
                        bool isComplete = Convert.ToBoolean(userLessonProgress.Item3 ? CourseModuleStatus.completed : CourseModuleStatus.notCompleted);

                        SqlParameter isLCAUpdatedParam = new SqlParameter("@IsLCAUpdated", SqlDbType.Bit)
                        {
                            Direction = ParameterDirection.Output
                        };

                        int lessonId = userLessonProgress.Item2;
                       
                        await this.dataAccessFactory.GetLearnerModuleProgressInstance().UpdateLessonCompletionStatusAsync(
                            userLessonProgress.Item1, 
                            lessonIdCourseIdMappings[lessonId].Item2,
                            lessonIdCourseIdMappings[lessonId].Item1,
                            isComplete,
                            null,
                            0.0,
                            string.Empty,
                            isLCAUpdatedParam);
                    }
                    catch (ThreadAbortException)
                    {
                    }
                    catch (Exception ex)
                    {
                        exceptions.Enqueue(ex);
                        failedLessonProgressEntries.Enqueue(userLessonProgress);
                    }
                });

            if (exceptions.Count > 0)
            {
                // Logging corresponding aggregate exception if any TODO: Chnage Sangam Exception to HttpException
                logger.LogError(
                    new SangamException(
                    string.Format(ErrorResource.ErrorBootstrapUsersLessonProgress, failedLessonProgressEntries.Count, Constants.BulkUploadMaxRetryCount - retryCount),
                    ErrorResourceCode.ErrorBootstrapUsersLessonProgress,
                    HttpStatusCode.InternalServerError,
                    retryCount == 0 ? Severity.Critical : Severity.Significant,
                    new AggregateException(exceptions)),
                    ErrorResource.ErrorBootstrapUsersLessonProgress);

                if (retryCount > 0 && failedLessonProgressEntries.Count > 0)
                {
                    await this.BootstrapUsersLessonProgressAsync(failedLessonProgressEntries.ToList(), currentUserId, lessonIdCourseIdMappings, retryCount - 1);
                }
            }
        }

        /// <summary>
        /// Recursive method to bootstrap user answers to KC for imported users
        /// </summary>
        /// <param name="userAnswersToKC">Tuple holding users answers to quizzes</param>
        /// <param name="kcIdCourseIdMappings">Dictionary containing mappings of quiz ids to their corresponding course ids on the cloud instance</param>
        /// <param name="currentUserId">The current users id</param>
        /// <param name="retryCount">Remaining retry count for current recursion stack</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.SpacingRules", "SA1009:ClosingParenthesisMustBeSpacedCorrectly", Justification = "Requires StyleCop Update.")]
        private async Task BootstrapUserAnswersToKCAsync(
            IEnumerable<(int, int, int, Dictionary<int, Tuple<string, FillBlankQuestionUserAnswers>>)> userAnswersToKC,
            Dictionary<int, int> kcIdCourseIdMappings,
            int currentUserId,
            int retryCount = Constants.BulkUploadMaxRetryCount)
        {
            // For parallely collecting exceptions in all threads
            ConcurrentQueue<Exception> exceptions = new ConcurrentQueue<Exception>();
            ConcurrentQueue<(int, int, int, Dictionary<int,  Tuple<string, FillBlankQuestionUserAnswers>>)> failedUserAnswerToKC = new ConcurrentQueue<(int, int, int, Dictionary<int, Tuple<string, FillBlankQuestionUserAnswers>>)>();

            await userAnswersToKC.ForEachAsync(
                2,
                async userAnswerToKC =>
                {
                    try
                    {
                        IUser userDAO = dataAccessFactory.GetUserInstance();
                        var user = userDAO.Get(userAnswerToKC.Item1);

                        ////List<QuestionDetail> allQuestions = dataAccessFactory.GetQuestionDetailInstance().GetAllQuestionDetailsForKCId(userAnswerToKC.Item2);

                        ICourse courseDao = dataAccessFactory.GetCourseInstance();
                        CourseDTO courseInfo = await courseDao.GetAsync(kcIdCourseIdMappings[userAnswerToKC.Item2]);

                        List<QuestionDTO> allQuestions = courseInfo.CourseItems
                                                                                       .Select(ci => ci.KC.Where(kcid => kcid.KCId == userAnswerToKC.Item2)
                                                                                       .FirstOrDefault())
                                                                                       .Where(x => x != null)
                                                                                       .FirstOrDefault()
                                                                                       .KCQuestion.Select(x => x.Question)
                                                                                       .ToList();

                        ILearnerKCAnswers learnerKC = dataAccessFactory.GetLearnerKCAnswersInstance();
                        List<LearnerAnswers> detailedQuestionAnswer = new List<LearnerAnswers>();
                        foreach (var question in allQuestions)
                        {
                            if (userAnswerToKC.Item4.ContainsKey(question.QuestionId))
                            {
                                DataAccess.Entities.Question questionInfo = new DataAccess.Entities.Question()
                                {
                                    QuestionId = question.QuestionId,
                                    QuestionContent = question.QuestionContent,
                                    AnswerComments = question.AnswerComments,
                                    Answer = question.Answer,
                                    AnswerOptions = question.AnswerOptions,
                                    QuestionTypeId = question.QuestionTypeId,
                                    AdditionalInfo = question.AdditionalInfo
                                };
                                LearnerAnswers quesAns = ServiceHelper.ValidatePopulateLearnerAnswerSubmission(questionInfo, userAnswerToKC.Item4);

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
                        learnerKC.SubmitMultipleLearnerKCAnswers(user.UserID, kcIdCourseIdMappings[userAnswerToKC.Item2], userAnswerToKC.Item2, userAnswerToKC.Item3, questionAnswerJson, correctlyAnsweredWeightage, numberQuestionsAttempted);
                    }
                    catch (ThreadAbortException)
                    {
                    }
                    catch (SangamException ex)
                    {
                        exceptions.Enqueue(ex);
                        if (ex.ErrorCode != ErrorResourceCode.ErrorUserAttemptsExceededAllowedAttempts)
                        {
                            failedUserAnswerToKC.Enqueue(userAnswerToKC);
                        }
                    }
                    catch (Exception ex)
                    {
                        exceptions.Enqueue(ex);
                        failedUserAnswerToKC.Enqueue(userAnswerToKC);
                    }
                });

            if (exceptions.Count > 0)
            {
                // Logging corresponding aggregate exception if any TODO: Chnage Sangam Exception to HttpException
                logger.LogError(
                    new SangamException(
                    string.Format(ErrorResource.ErrorBootstrapUserAnswersToKC, failedUserAnswerToKC.Count, Constants.BulkUploadMaxRetryCount - retryCount),
                    ErrorResourceCode.ErrorBootstrapUserAnswersToKC,
                    HttpStatusCode.InternalServerError,
                    retryCount == 0 ? Severity.Critical : Severity.Significant,
                    new AggregateException(exceptions)),
                    ErrorResource.ErrorBootstrapUserAnswersToKC);

                if (retryCount > 0 && failedUserAnswerToKC.Count > 0)
                {
                    await this.BootstrapUserAnswersToKCAsync(failedUserAnswerToKC.ToList(), kcIdCourseIdMappings, currentUserId, retryCount - 1);
                }
            }
        }

        /// <summary>
        /// Gets mapping of data ids based on metadata unique to sync
        /// </summary>
        /// <param name="existingMetadata">Metadata of existing items</param>
        /// <param name="uploadedMetadata">Metadata of items being imported</param>
        /// <returns>Dictionary to represent these mappings</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.SpacingRules", "SA1009:ClosingParenthesisMustBeSpacedCorrectly", Justification = "Requires StyleCop Update.")]
        private Dictionary<int, int> GetMetadataIdMappings(List<(int, string)> existingMetadata, List<(int, string)> uploadedMetadata)
        {
            Dictionary<int, int> metadataIdMappings = new Dictionary<int, int>();
            Dictionary<string, int> existingMetadataReversed = new Dictionary<string, int>();

            existingMetadata.ForEach(metadata =>
            {
                if (!existingMetadataReversed.ContainsKey(metadata.Item2))
                {
                    existingMetadataReversed.Add(metadata.Item2, metadata.Item1);
                }
            });

            uploadedMetadata.ForEach(metadata =>
            {
                if (existingMetadataReversed.ContainsKey(metadata.Item2))
                {
                    metadataIdMappings.Add(metadata.Item1, existingMetadataReversed[metadata.Item2]);
                }
            });

            return metadataIdMappings;
        }
    }
}
