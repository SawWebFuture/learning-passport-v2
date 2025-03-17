// <copyright file="UserProgressService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.MCTEventFramework.Interface;
    using Microsoft.Learning.Mlx.MCTEventFramework.Models.MessageBody;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;

    /// <summary>
    /// Operations interface for user course progress management
    /// </summary>
    public class UserProgressService : IUserProgressService
    {
        /// <summary>
        /// Readonly instance of <see cref="IDataAccessFactory"/> from services container
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Private instance of the injected AsyncOperationOrchestrator
        /// </summary>
        private readonly AsyncOperationOrchestrator asyncOrchestrator;

        /// <summary>
        /// Instace of secure SecureAccessHelper
        /// </summary>
        private readonly SecureAccessHelper secureAccessHelper;

        /// <summary>
        /// Instance of ConfigHelper
        /// </summary>
        private readonly ConfigHelper configHelper;

        /// <summary>
        /// The event processor client
        /// </summary>
        private readonly IEventProcessorClient eventProcessorClient;

        /// <summary>
        /// Instance of LearningPathCompletionUpdateAsyncProcessor class.
        /// </summary>
        private readonly LearningPathCompletionUpdateAsyncProcessor updateLearningPathCompletionAsyncProcessor;

        /// <summary>
        /// Private instance of the injected CourseCertificateGenerationAsyncProcessor
        /// </summary>
        private readonly CourseCertificateGenerationAsyncProcessor courseCertificateGenerationAsyncProcessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserEnrollmentsService"/>
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAcessFactory.</param>
        /// <param name="asyncOrchestrator">Async Operation Orchestrator</param>
        /// <param name="secureAccessHelper">Instance of secure access helper</param>
        /// <param name="configHelper">The Config helper.</param>
        /// <param name="eventProcessorClient">The event processor client.</param>
        /// <param name="updateLearningPathCompletionAsyncProcessor">Instance of UpdateLearningPathCompletionAsyncProcessor class.</param>
        /// <param name="courseCertificateGenerationAsyncProcessor"> Instance of CourseCertificateGenerationAsyncProcessor.</param>
        public UserProgressService(
            IDataAccessFactory dataAccessFactory,
            AsyncOperationOrchestrator asyncOrchestrator,
            SecureAccessHelper secureAccessHelper,
            ConfigHelper configHelper,
            IEventProcessorClient eventProcessorClient,
            LearningPathCompletionUpdateAsyncProcessor updateLearningPathCompletionAsyncProcessor,
            CourseCertificateGenerationAsyncProcessor courseCertificateGenerationAsyncProcessor)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.asyncOrchestrator = asyncOrchestrator;
            this.secureAccessHelper = secureAccessHelper;
            this.configHelper = configHelper;
            this.eventProcessorClient = eventProcessorClient;
            this.updateLearningPathCompletionAsyncProcessor = updateLearningPathCompletionAsyncProcessor;
            this.courseCertificateGenerationAsyncProcessor = courseCertificateGenerationAsyncProcessor;
        }

        /// <summary>
        /// The Certificate URL is generated if the course has a certificate
        /// and the certificate eligibility criteria is met.
        /// The certificate eligibility criteria are:
        /// 1. Course completion
        /// 2. Certificate quiz
        /// 3. Course completion and certificate quiz
        /// </summary>
        /// <param name="user">User object</param>
        /// <param name="courseId">Course Id</param>
        /// <param name="currentLanguageCode">Cuttently active language</param>
        /// <param name="logCourseCompletion">log course completion?</param>
        /// <param name="hasExam">if set to <c>true</c> [has exam].</param>
        /// <param name="additionalParams">Additional parameters required to send events.</param>
        /// <param name="sendEvent">if set to <c>true</c> [send event].</param>
        /// <returns>Learner Course Certificate</returns>
        public async Task<LearnerCourseCertificate> EnsureCompletionAndGetCertificateIfApplicableAsync(MlxUser user, int courseId, string currentLanguageCode, bool logCourseCompletion, bool hasExam = false, Dictionary<string, object> additionalParams = null, bool sendEvent = true)
        {
            ILearnerCourseActivity learnerCourseActivity = dataAccessFactory.GetLearnerCourseActivityInstance();
            ICourse courseDAO = dataAccessFactory.GetCourseInstance();
            CourseDTO courseData = await courseDAO.GetAsync(courseId);
            int parentCourseId = courseData.ParentCourseId;
            LearnerCourseCertificate learnerCourseCertificate = await learnerCourseActivity.GetLearnerCourseCertificateAsync(user.Id, courseId);

            if (learnerCourseCertificate == null)
            {
                return null;
            }

            learnerCourseCertificate.CourseName = courseData.CourseName;
            learnerCourseCertificate.CourseCertificateStatus = courseData.CertificateStatus;

            if (logCourseCompletion && sendEvent)
            {
                // send lesson/exam/quiz completion event
                this.SendModuleCompletionEvent(user, parentCourseId, learnerCourseCertificate, hasExam, additionalParams);
            }

            if (learnerCourseCertificate.CourseCompletionStatus == (byte)CourseCompletionStatus.Completed)
            {
                //// 1. Certificate eligibility criteria - course completion
                //// If the course has a certificate and the eligibility criteria is course completion, we generate a new certificate if the certificate URL is null or the certificate template has changed
                //// 2. Certificate eligibility criteria - exam quiz
                //// If the course has a certificate and the eligibility criteria is exam quiz, we generate a new certificate if the certificate URL is null or the certificate template has changed
                if (learnerCourseCertificate.CourseCertificateStatus == (byte)CertificateStatus.CompletionStatus || learnerCourseCertificate.CourseCertificateStatus == (byte)CertificateStatus.CertificationQuiz)
                {
                    if (learnerCourseCertificate.LearnerCourseCertificateStatus == (byte)CertificateGenerationStatus.Regenerate || string.IsNullOrEmpty(learnerCourseCertificate.CertificateUrl))
                    {
                        LearnerCourseCertificateProgress currentLearnerProgress = await GetCurrentLearnerCourseProgressAsync(user.Id, courseId);
                        CourseCertificateGenerationMessage certificateGenerationMessage = new CourseCertificateGenerationMessage
                        {
                            CourseId = courseId,
                            UserContact = user.EmailAddress,
                            AverageExamScore = currentLearnerProgress.AverageExamScore,
                            MaximumExamScore = currentLearnerProgress.MaximumExamScore,
                            CurrentCertificateUrl = learnerCourseCertificate.CertificateUrl,
                            CertificateEligibilityCriteria = currentLearnerProgress.ExamCount > 0 ? CertificateStatus.CertificationQuiz : CertificateStatus.CompletionStatus,
                            CertificateDateTime = currentLearnerProgress.ChangeDatetime
                        };

                        // Marking Certificate Status as Generating
                        await learnerCourseActivity.UpdateCertificateStatusAsync(user.Id, courseId, (byte)CertificateGenerationStatus.Generating);

                        await asyncOrchestrator.ProcessAsync(courseCertificateGenerationAsyncProcessor, certificateGenerationMessage, AsyncTaskActionType.CourseCertificateGeneration);
                    }
                }

                //// Log course completion and send course completion event
                if (logCourseCompletion)
                {
                    AppInsightsTelemetryHelper.TrackCourseCompletion(courseId, user.Id, user.EmailAddress);

                    if (learnerCourseCertificate.CourseCertificateStatus == (byte)CertificateStatus.CompletionStatus || learnerCourseCertificate.CourseCertificateStatus == (byte)CertificateStatus.CertificationQuiz)
                    {
                        if (string.IsNullOrEmpty(learnerCourseCertificate.CertificateUrl) || learnerCourseCertificate.LearnerCourseCertificateStatus == 1)
                        {
                            AppInsightsTelemetryHelper.TrackCourseCertificateGeneration(courseId, user.Id, user.EmailAddress);
                        }
                    }

                    // send course completion event
                    if (sendEvent)
                    {
                        this.SendCourseCompletionEvent(user, parentCourseId, learnerCourseCertificate, hasExam);
                    }

                    // Update Learning path completion
                    UpdateLearningPathCompletionMessage learningPathCompletionMessage = new UpdateLearningPathCompletionMessage
                    {
                        UserId = user.Id,
                        EmailAddress = user.EmailAddress,
                        ParentCourseId = parentCourseId,
                        CurrentLanguageCode = currentLanguageCode
                    };

                    await asyncOrchestrator.ProcessAsync(updateLearningPathCompletionAsyncProcessor, learningPathCompletionMessage, AsyncTaskActionType.LearningPathCompletion);
                }
            }

            learnerCourseCertificate.CertificateUrl = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(learnerCourseCertificate.CertificateUrl));

            return learnerCourseCertificate;
        }

        /// <summary>
        /// Get learner course Progress details.
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="courseId">Course Id</param>
        /// <returns>LearnerCourseModuleProgress object</returns>
        internal async Task<LearnerCourseCertificateProgress> GetCurrentLearnerCourseProgressAsync(int userId, int courseId)
        {
            ILearnerCourseActivity learnerCourseActivityDao = dataAccessFactory.GetLearnerCourseActivityInstance();
            LearnerCourseActivity currentLearnerCourseProgress = learnerCourseActivityDao.GetLearnerCourseActivity(userId, courseId);
            LearnerCourseCertificateProgress currentLearnerProgress = null;

            if (currentLearnerCourseProgress != null)
            {
                ILearnerModuleProgress learnerModuleProgressDao = dataAccessFactory.GetLearnerModuleProgressInstance();
                List<double> currentExamScores = await learnerModuleProgressDao.GetExamProgressForUserAsync(userId, courseId);
                double maxScore = -1, avgScore = -1, scoreSum = 0;

                foreach (float score in currentExamScores)
                {
                    maxScore = Math.Max(maxScore, score);
                    scoreSum += score;
                }

                if (currentExamScores.Count > 0)
                {
                    //// This logic for exam count will work here, as this method is called only when the course is completed
                    //// Once the course is completed and then in this method call, LMP table will have entry for all exams
                    avgScore = scoreSum / currentExamScores.Count;
                }

                currentLearnerProgress = new LearnerCourseCertificateProgress()
                {
                    ChangeDatetime = currentLearnerCourseProgress.ChangeDatetime,
                    CurrentCertificateUrl = currentLearnerCourseProgress.CertificateUrl,
                    MaximumExamScore = maxScore,
                    AverageExamScore = avgScore,
                    ExamCount = currentExamScores.Count
                };
            }

            return currentLearnerProgress;
        }

        /// <summary>
        /// Sends the module completion event.
        /// </summary>
        /// <param name="user">The user object.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="learnerCourseCertificate">The learner course certificate.</param>
        /// <param name="hasExam">if set to <c>true</c> [has exam].</param>
        /// <param name="additionalParams">Additional parameter for sending event</param>
        internal void SendModuleCompletionEvent(MlxUser user, int courseId, LearnerCourseCertificate learnerCourseCertificate, bool hasExam, Dictionary<string, object> additionalParams)
        {
            List<int> courseItemIds = (List<int>)additionalParams.GetValueOrDefault(Constants.CourseItemId);
            string moduleType = (string)additionalParams.GetValueOrDefault(Constants.ModuleType);
            string courseName = dataAccessFactory.GetCourseInstance().Get(courseId).CourseName;
            foreach (int courseItemId in courseItemIds)
            {
                if (configHelper.ShouldSendModuleCompletionEvent())
                {
                    this.eventProcessorClient.SendModuleCompletionEvent(new ModuleCompletionEvent(user.FirstName, user.LastName, user.Id, user.EmailAddress, courseName, courseId, courseItemId, moduleType, learnerCourseCertificate.ChangeDatetime, hasExam ? learnerCourseCertificate.ExamScore.ToString() : Constants.NotApplicable));
                }

                AppInsightsTelemetryHelper.TrackModuleCompletion(courseId, courseItemId);
            }
        }

        /// <summary>
        /// Sends the course completion event.
        /// </summary>
        /// <param name="user">The user object.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="learnerCourseCertificate">The learner course certificate.</param>
        /// <param name="hasExam">if set to <c>true</c> [has exam].</param>
        internal void SendCourseCompletionEvent(MlxUser user, int courseId, LearnerCourseCertificate learnerCourseCertificate, bool hasExam)
        {
            if (configHelper.ShouldSendCourseCompletionEvent())
            {
                string courseName = dataAccessFactory.GetCourseInstance().Get(courseId).CourseName;
                this.eventProcessorClient.SendCourseCompletionEvent(new CourseCompletionEvent(user.FirstName, user.LastName, user.Id, user.EmailAddress, courseName, courseId, learnerCourseCertificate.ChangeDatetime, hasExam ? learnerCourseCertificate.ExamScore.ToString() : Constants.NotApplicable));
            }
        }
    }
}
