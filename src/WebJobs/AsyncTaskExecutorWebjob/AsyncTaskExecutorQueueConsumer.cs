// ***********************************************************************
// <copyright file="AsyncTaskExecutorQueueConsumer.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace AsyncTaskExecutorJob
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class AsyncTaskExecutorJob
    /// </summary>
    public class AsyncTaskExecutorQueueConsumer
    {
        /// <summary>
        /// Operation not supported text for exception.
        /// </summary>
        private const string OperationNotSupportedText = "Operation not supported.";

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<AsyncTaskExecutorQueueConsumer> logger;

        /// <summary>
        /// Instance of GroupCourseAdditionAsyncProcessor class.
        /// </summary>
        private readonly GroupCourseUserAdditionAsyncProcessor groupCourseAdditionAsyncProcessor;

        /// <summary>
        /// Instance of CourseDeletionAsyncProcessor class.
        /// </summary>
        private readonly CourseDeletionAsyncProcessor courseDeletionAsyncProcessor;

        /// <summary>
        /// Instance of smartGroupUserUpdationAsyncProcessor class.
        /// </summary>
        private readonly SmartGroupUserUpdationAsyncProcessor smartGroupUserUpdationAsyncProcessor;

        /// <summary>
        /// Instance of UserAdditionAsyncProcessor class.
        /// </summary>
        private readonly UserAdditionAsyncProcessor userAdditionAsyncProcessor;

        /// <summary>
        /// Instance of UserDeletionAsyncProcessor class.
        /// </summary>
        private readonly UserDeletionAsyncProcessor userDeletionAsyncProcessor;

        /// <summary>
        /// Instance of GroupLearningPathUpdationAsyncProcessor class.
        /// </summary>
        private readonly GroupLearningPathUpdationAsyncProcessor groupLearningPathAdditionAsyncProcessor;

        /// <summary>
        /// Instance of LearningPathCourseAssignmentAsyncProcessor class.
        /// </summary>
        private readonly LearningPathCourseAssignmentAsyncProcessor learningPathCourseAssignmentAsyncProcessor;

        /// <summary>
        /// Instance of GroupCourseRemovalAsyncProcessor class.
        /// </summary>
        private readonly GroupCourseRemovalAsyncProcessor groupCourseRemovalAsyncProcessor;

        /// <summary>
        /// Instance of GroupUserRemovalAsyncProcessor class.
        /// </summary>
        private readonly GroupUserRemovalAsyncProcessor groupUserRemovalAsyncProcessor;

        /// <summary>
        /// Instance of LearningPathCourseRemovalAsyncProcessor class.
        /// </summary>
        private readonly LearningPathCourseRemovalAsyncProcessor learningPathCourseRemovalAsyncProcessor;

        /// <summary>
        /// Instance of CourseUpdateAsyncProcessor class.
        /// </summary>
        private readonly CourseUpdateAsyncProcessor courseUpdateAsyncProcessor;

        /// <summary>
        /// Instance of CourseUpdateAsyncProcessor class.
        /// </summary>
        private readonly UserContentProgressDeletionAsyncProcessor userContentProgressDeletionAsyncProcessor;

        /// <summary>
        /// Instance of CertificateResetAsyncProcessor class.
        /// </summary>
        private readonly CertificateResetAsyncProcessor certificateResetAsyncProcessor;

        /// <summary>
        /// Instance of CourseNotificationGenerationAsyncProcessor class.
        /// </summary>
        private readonly CourseNotificationGenerationAsyncProcessor courseNotificationGenerationAsyncProcessor;

        /// <summary>
        /// Instance of LearningPathCourseUserAdditionAsyncProcessor class.
        /// </summary>
        private readonly LearningPathCourseUserAdditionAsyncProcessor learningPathCourseUserAdditionAsyncProcessor;

        /// <summary>
        /// Instance of RestrictedCourseGroupCopyAsyncProcessor class.
        /// </summary>
        private readonly RestrictedCourseGroupCopyAsyncProcessor restrictedCourseGroupCopyAsyncProcessor;

        /// <summary>
        /// Instance of LearnerSmartGroupMembershipUpdateAsyncProcessor class.
        /// </summary>
        private readonly LearnerSmartGroupMembershipUpdateAsyncProcessor learnerSmartGroupMembershipUpdateAsyncProcessor;

        /// <summary>
        /// Instance of UpdateCourseCompletionAsyncProcessor class.
        /// </summary>
        private readonly CourseCompletionUpdateAsyncProcessor updateCourseCompletionAsyncProcessor;

        /// <summary>
        /// Instance of UpdateLearningPathCompletionAsyncProcessor class.
        /// </summary>
        private readonly LearningPathCompletionUpdateAsyncProcessor updateLearningPathCompletionAsyncProcessor;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of UpsertUsersAsyncProcessor class.
        /// </summary>
        private readonly UpsertUsersAsyncProcessor upsertUsersAsyncProcessor;

        /// <summary>
        /// Instance of AssignCourseToUsersAsyncProcessor class.
        /// </summary>
        private readonly AssignCourseToUsersAsyncProcessor assignCourseToUsersAsyncProcessor;

        /// <summary>
        /// Instance of AddUsersToAGroupAsyncProcessor class.
        /// </summary>
        private readonly AddUsersToAGroupAsyncProcessor addUsersToAGroupAsyncProcessor;

        /// <summary>
        /// Instance of UpdateCategoryOrganizationAsyncProcessor class.
        /// </summary>
        private readonly UpdateCategoryOrganizationAsyncProcessor updateCategoryOrganizationAsyncProcessor;

        /// <summary>
        /// Instance of SummaryGenerationAsyncProcessor class.
        /// </summary>
        private readonly SummaryGenerationAsyncProcessor summaryGenerationAsyncProcessor;

        /// <summary>
        /// Instance of IndexDocFilesAsyncProcessor class.
        /// </summary>
        private readonly IndexDocFilesAsyncProcessor indexDocFilesAsyncProcessor;

        /// <summary>
        /// Instance of IndexMediaFileAsyncProcessor class.
        /// </summary>
        private readonly IndexMediaFileAsyncProcessor indexMediaFileAsyncProcessor;

        /// <summary>
        /// Instance of UserContactMigrationAsyncProcessor class.
        /// </summary>
        private readonly UserContactMigrationAsyncProcessor userContactMigrationAsyncProcessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="AsyncTaskExecutorQueueConsumer"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="groupCourseAdditionAsyncProcessor">Instance of GroupCourseAdditionAsyncProcessor class.</param>
        /// <param name="courseDeletionAsyncProcessor">Instance of CourseDeletionAsyncProcessor class.</param>
        /// <param name="smartGroupUserUpdationAsyncProcessor">Instance of SmartGroupUserUpdationAsyncProcessor class.</param>
        /// <param name="userAdditionAsyncProcessor">Instance of UserAdditionAsyncProcessor class.</param>
        /// <param name="userDeletionAsyncProcessor">Instance of UserDeletionAsyncProcessor class.</param>
        /// <param name="groupLearningPathAdditionAsyncProcessor">Instance of GroupLearningPathUpdationAsyncProcessor class.</param>
        /// <param name="learningPathCourseAssignmentAsyncProcessor">Instance of LearningPathCourseAssignmentAsyncProcessor class.</param>
        /// <param name="groupCourseRemovalAsyncProcessor">Instance of GroupCourseRemovalAsyncProcessor class.</param>
        /// <param name="groupUserRemovalAsyncProcessor">Instance of GroupUserRemovalAsyncProcessor class.</param>\
        /// <param name="learningPathCourseRemovalAsyncProcessor">Instance of LearningPathCourseRemovalAsyncProcessor class.</param>
        /// <param name="courseUpdateAsyncProcessor">Instance of CourseUpdateAsyncProcessor class.</param>
        /// <param name="userContentProgressDeletionAsyncProcessor">Instance of ContentProgressDeletionAsyncProcessor class.</param>
        /// <param name="certificateResetAsyncProcessor">Instance of CertificateResetAsyncProcessor class.</param>
        /// <param name="courseNotificationGenerationAsyncProcessor">Instance of CourseNotificationGenerationAsyncProcessor class.</param>
        /// <param name="learningPathCourseUserAdditionAsyncProcessor">Instance of LearningPathCourseUserAdditionAsyncProcessor class.</param>
        /// <param name="restrictedCourseGroupCopyAsyncProcessor">Instance of RestrictedCourseGroupCopyAsyncProcessor class.</param>
        /// <param name="learnerSmartGroupMembershipUpdateAsyncProcessor">Instance of LearnerSmartGroupMembershipUpdateAsyncProcessor class.</param>
        /// <param name="updateCourseCompletionAsyncProcessor">Instance of UpdateCourseCompletionAsyncProcessor class.</param>
        /// <param name="updateLearningPathCompletionAsyncProcessor">Instance of UpdateLearningPathCompletionAsyncProcessor class.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory.</param>
        /// <param name="upsertUsersAsyncProcessor">Instance of UpsertUsersAsyncProcessor.</param>
        /// <param name="assignCourseToUsersAsyncProcessor">Instance of AssignCourseToUsersAsyncProcessor.</param>
        /// <param name="addUsersToAGroupAsyncProcessor">Instance of AssignCourseToUsersAsyncProcessor.</param>
        /// <param name="updateCategoryOrganizationAsyncProcessor">Instance of UpdateCategoryOrganizationAsyncProcessor.</param> 
        /// <param name="summaryGenerationAsyncProcessor">Instance of SummaryGenerationAsyncProcessor</param>
        /// <param name="indexDocFilesAsyncProcessor">Instance of IndexDocFilesAsyncProcessor</param>
        /// <param name="indexMediaFileAsyncProcessor">Instance of IndexMediaFileAsyncProcessor</param>
        /// <param name="userContactMigrationAsyncProcessor">Instance of UserContactMigrationAsyncProcessor</param>
        public AsyncTaskExecutorQueueConsumer(
            ILogger<AsyncTaskExecutorQueueConsumer> logger, 
            GroupCourseUserAdditionAsyncProcessor groupCourseAdditionAsyncProcessor,
            CourseDeletionAsyncProcessor courseDeletionAsyncProcessor,
            SmartGroupUserUpdationAsyncProcessor smartGroupUserUpdationAsyncProcessor,
            UserAdditionAsyncProcessor userAdditionAsyncProcessor,
            UserDeletionAsyncProcessor userDeletionAsyncProcessor,
            GroupLearningPathUpdationAsyncProcessor groupLearningPathAdditionAsyncProcessor,
            LearningPathCourseAssignmentAsyncProcessor learningPathCourseAssignmentAsyncProcessor,
            GroupCourseRemovalAsyncProcessor groupCourseRemovalAsyncProcessor,
            GroupUserRemovalAsyncProcessor groupUserRemovalAsyncProcessor,
            LearningPathCourseRemovalAsyncProcessor learningPathCourseRemovalAsyncProcessor,
            CourseUpdateAsyncProcessor courseUpdateAsyncProcessor,
            UserContentProgressDeletionAsyncProcessor userContentProgressDeletionAsyncProcessor,
            CertificateResetAsyncProcessor certificateResetAsyncProcessor,
            CourseNotificationGenerationAsyncProcessor courseNotificationGenerationAsyncProcessor,
            LearningPathCourseUserAdditionAsyncProcessor learningPathCourseUserAdditionAsyncProcessor,
            RestrictedCourseGroupCopyAsyncProcessor restrictedCourseGroupCopyAsyncProcessor,
            LearnerSmartGroupMembershipUpdateAsyncProcessor learnerSmartGroupMembershipUpdateAsyncProcessor,
            CourseCompletionUpdateAsyncProcessor updateCourseCompletionAsyncProcessor,
            LearningPathCompletionUpdateAsyncProcessor updateLearningPathCompletionAsyncProcessor,
            IDataAccessFactory dataAccessFactory,
            UpsertUsersAsyncProcessor upsertUsersAsyncProcessor,
            AssignCourseToUsersAsyncProcessor assignCourseToUsersAsyncProcessor,
            AddUsersToAGroupAsyncProcessor addUsersToAGroupAsyncProcessor,
            UpdateCategoryOrganizationAsyncProcessor updateCategoryOrganizationAsyncProcessor,
            SummaryGenerationAsyncProcessor summaryGenerationAsyncProcessor,
            IndexDocFilesAsyncProcessor indexDocFilesAsyncProcessor,
            IndexMediaFileAsyncProcessor indexMediaFileAsyncProcessor,
            UserContactMigrationAsyncProcessor userContactMigrationAsyncProcessor)
        {
            this.logger = logger;
            this.groupCourseAdditionAsyncProcessor = groupCourseAdditionAsyncProcessor;
            this.courseDeletionAsyncProcessor = courseDeletionAsyncProcessor;
            this.smartGroupUserUpdationAsyncProcessor = smartGroupUserUpdationAsyncProcessor;
            this.userAdditionAsyncProcessor = userAdditionAsyncProcessor;
            this.userDeletionAsyncProcessor = userDeletionAsyncProcessor;
            this.groupLearningPathAdditionAsyncProcessor = groupLearningPathAdditionAsyncProcessor;
            this.learningPathCourseAssignmentAsyncProcessor = learningPathCourseAssignmentAsyncProcessor;
            this.groupCourseRemovalAsyncProcessor = groupCourseRemovalAsyncProcessor;
            this.groupUserRemovalAsyncProcessor = groupUserRemovalAsyncProcessor;
            this.learningPathCourseRemovalAsyncProcessor = learningPathCourseRemovalAsyncProcessor;
            this.courseUpdateAsyncProcessor = courseUpdateAsyncProcessor;
            this.userContentProgressDeletionAsyncProcessor = userContentProgressDeletionAsyncProcessor;
            this.certificateResetAsyncProcessor = certificateResetAsyncProcessor;
            this.courseNotificationGenerationAsyncProcessor = courseNotificationGenerationAsyncProcessor;
            this.learningPathCourseUserAdditionAsyncProcessor = learningPathCourseUserAdditionAsyncProcessor;
            this.restrictedCourseGroupCopyAsyncProcessor = restrictedCourseGroupCopyAsyncProcessor;
            this.learnerSmartGroupMembershipUpdateAsyncProcessor = learnerSmartGroupMembershipUpdateAsyncProcessor;
            this.updateCourseCompletionAsyncProcessor = updateCourseCompletionAsyncProcessor;
            this.updateLearningPathCompletionAsyncProcessor = updateLearningPathCompletionAsyncProcessor;
            this.dataAccessFactory = dataAccessFactory;
            this.upsertUsersAsyncProcessor = upsertUsersAsyncProcessor;
            this.assignCourseToUsersAsyncProcessor = assignCourseToUsersAsyncProcessor;
            this.addUsersToAGroupAsyncProcessor = addUsersToAGroupAsyncProcessor;
            this.updateCategoryOrganizationAsyncProcessor = updateCategoryOrganizationAsyncProcessor;
            this.summaryGenerationAsyncProcessor = summaryGenerationAsyncProcessor;
            this.indexDocFilesAsyncProcessor = indexDocFilesAsyncProcessor;
            this.indexMediaFileAsyncProcessor = indexMediaFileAsyncProcessor;
            this.userContactMigrationAsyncProcessor = userContactMigrationAsyncProcessor;
        }

        /// <summary>
        /// Process messages in async task executor queue.
        /// </summary>
        /// <param name="asyncTaskExecutorMessage">The async task executor queue data.</param>
        public async Task ProcessQueueMessageAsync([QueueTrigger(Constants.AsyncTaskExecutorQueue)] AsyncTaskExecutorMessage asyncTaskExecutorMessage)
        {
            try
            {
                if (asyncTaskExecutorMessage != null)
                {
                    logger.LogInformation("Received message from queue of Action type: " + asyncTaskExecutorMessage.AsyncTaskActionType);
                    switch (asyncTaskExecutorMessage.AsyncTaskActionType)
                    {
                        case AsyncTaskActionType.AddCoursesToGroup:
                            await groupCourseAdditionAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.UpdateLearningPathsInGroup:
                            await groupLearningPathAdditionAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.DeleteUsers:
                            await userDeletionAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.AddUsers:
                            await userAdditionAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.SmartGroupUserAddition:
                            await smartGroupUserUpdationAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.LearningPathCourseAddition:
                            await learningPathCourseAssignmentAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.DeleteCourse:
                            await courseDeletionAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.RemoveUsersFromGroup:
                            await groupUserRemovalAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.RemoveCoursesFromGroup:
                            await groupCourseRemovalAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.SmartGroupUserDeletion:
                            await smartGroupUserUpdationAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.LearningPathCourseRemoval:
                            await learningPathCourseRemovalAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.CourseUpdate:
                            await courseUpdateAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.UserContentProgressDeletion:
                            await userContentProgressDeletionAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.LearnerCertificateReset:
                            await certificateResetAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.RestrictedCourseGroupCopy:
                            await restrictedCourseGroupCopyAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.LearningPathCourseUserAddition:
                            await learningPathCourseUserAdditionAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.CourseNotificationGeneration:
                            await courseNotificationGenerationAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.CourseCompletionUpdate:
                            await updateCourseCompletionAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        // TODO: Mayukh => move into separate job as these are learner operations
                        case AsyncTaskActionType.LearningPathCompletion:
                            await updateLearningPathCompletionAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.LearnerSmartGroupMembershipUpdate:
                            await learnerSmartGroupMembershipUpdateAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.UpsertUsers:
                            await upsertUsersAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.AssignCourseToUsers:
                            await assignCourseToUsersAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.AddUsersToAGroup:
                            await addUsersToAGroupAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.UpdateCategoryOrganization:
                            await updateCategoryOrganizationAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.SmartGroupUserUpdation:
                            await smartGroupUserUpdationAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.SummaryGeneration:
                            await summaryGenerationAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.IndexDocFiles:
                            await indexDocFilesAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.IndexMediaFile:
                            await indexMediaFileAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.MigrateUserContact:
                            await userContactMigrationAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        default:
                            throw new Exception(OperationNotSupportedText);
                    }

                    // Save success status in database
                    IAsyncJobProgress asyncJobProgressDao = this.dataAccessFactory.GetAsyncJobProgressInstance();
                    await asyncJobProgressDao.UpdateJobStatusAsync(asyncTaskExecutorMessage.MessageId, 100.0d, AsyncJobStatus.Succeeded);
                }
            }
            catch (Exception ex)
            {
                Dictionary<string, string> exceptionMetaData = new Dictionary<string, string>()
                {
                    { "ActionType",  asyncTaskExecutorMessage.AsyncTaskActionType.ToString() },
                    { "ErrorMessage", ex.Message }
                };

                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, exceptionMetaData, ScenarioTags.AsyncTaskExecutorJob));

                if (asyncTaskExecutorMessage != null)
                {
                    // Save failure status in database
                    IAsyncJobProgress asyncJobProgressDao = this.dataAccessFactory.GetAsyncJobProgressInstance();
                    await asyncJobProgressDao.UpdateJobStatusAsync(asyncTaskExecutorMessage.MessageId, 0.0d, AsyncJobStatus.Failed, exceptionMetaData);
                }

                // throwing exception to trigger retry
                throw;
            }
        }
    }
}
