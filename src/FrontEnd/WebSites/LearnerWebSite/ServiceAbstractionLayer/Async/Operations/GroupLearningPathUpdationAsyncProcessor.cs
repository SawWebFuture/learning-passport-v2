//-------------------------------------------------------------------------------------
// <copyright file="GroupLearningPathUpdationAsyncProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Async.Operations
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Group Learning path Addition Async operation processor.
    /// </summary>
    /// <seealso cref="GroupLearningPathUpdationAsyncProcessor" />
    public class GroupLearningPathUpdationAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<GroupLearningPathUpdationAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupLearningPathUpdationAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        public GroupLearningPathUpdationAsyncProcessor(ILogger<GroupLearningPathUpdationAsyncProcessor> logger, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// execute the task defined as per message.
        /// </summary>
        /// <param name="message">Queue message object</param>
        public override Task ExecuteAsync(AsyncTaskExecutorMessage message)
        {
            try
            {
                GroupLearningPathUpdationMessage messageContent = JsonConvert.DeserializeObject<GroupLearningPathUpdationMessage>(message.Content);
                ILearningPathGroup learningPathGroupDAO = dataAccessFactory.GetLearningPathGroupInstance(dataAccessFactory, DbCommandTimeOut);
                IGroup groupInstance = dataAccessFactory.GetGroupInstance(DbCommandTimeOut);

                // For parallely collecting exceptions in all threads
                ConcurrentQueue<Exception> exceptions = new ConcurrentQueue<Exception>();

                //// Remove users to learning paths mapping between users in the group 
                //// and the learning paths that have been removed from the group.
                if (messageContent.LearningPathIdsRemoved.Count > 0)
                {
                    int skip = 0, batchSize = AppConstants.ContentDeassignmentBatchSize,
                    totalSize = groupInstance.GetTotalUsersInGroup(messageContent.GroupId);
                    List<int> userList;
                    HashSet<int> learningPathsToRemove = messageContent.LearningPathIdsRemoved.ToHashSet();

                    while (skip < totalSize)
                    {
                        userList = groupInstance.GetUsersInGroup(messageContent.GroupId, skip, batchSize);

                        Parallel.ForEach(
                        userList,
                        new ParallelOptions { MaxDegreeOfParallelism = ConfigHelper.MaxParallelismForAsync },
                        userId =>
                        {
                            try
                            {
                                ILearningPathGroup learningPathGroupDAO = dataAccessFactory.GetLearningPathGroupInstance(dataAccessFactory, DbCommandTimeOut);
                                ILearningPathUser learningPathUserInstance = dataAccessFactory.GetLearningPathUserInstance(DbCommandTimeOut);
                                IGroup groupInstance = dataAccessFactory.GetGroupInstance(DbCommandTimeOut);

                                //// Get the list of groups in which the user continues to remain enrolled.
                                HashSet<int> groupsCurrentlyEnrolled = groupInstance.GetGroupsForUser(userId).Select(x => x.GroupId).ToHashSet();
                                groupsCurrentlyEnrolled.Remove(messageContent.GroupId);

                                List<int> learningPathsInGroups = learningPathGroupDAO.GetAssignedLearningPaths(groupsCurrentlyEnrolled).ToList();

                                //// Minus those learning path ids in which the user continues to remain via any other 
                                //// groups from the learning path ids to be de-assigned from the user.
                                if (learningPathsInGroups != null && learningPathsInGroups.Any())
                                {
                                    learningPathsToRemove = messageContent.LearningPathIdsRemoved.Except(learningPathsInGroups).ToHashSet();
                                }

                                //// Remove entries related to learning path activity for the user.
                                learningPathUserInstance.RemoveLearningPathsUser(userId, learningPathsToRemove);
                            }
                            catch (Exception ex)
                            {
                                exceptions.Enqueue(ex);
                            }
                        });

                        logger.LogInformation("Processing event of GroupLearningPathUpdationMessage, processed " + skip + " out of " + totalSize + " events.");
                        skip += batchSize;
                    }
                }

                if (exceptions.Count > 0)
                {
                    throw exceptions.First();
                }

                //// Add the learning paths to users mapping between learning paths added and all users in the group
                if (messageContent.LearningPathIdsAdded != null && messageContent.LearningPathIdsAdded.Any())
                {
                    learningPathGroupDAO.AddLearningPathsToGroupUsers(messageContent.OrganizationId, messageContent.AdminUserId, messageContent.GroupId, messageContent.LearningPathIdsAdded);
                }               

                //// De-assign courses from all user in the group
                if (messageContent.CourseIdsToRemove.Count > 0)
                {
                    ILearningPathCourse learningPathCourseInstance = dataAccessFactory.GetLearningPathCourseInstance(dataAccessFactory, DbCommandTimeOut);
                    ICourse courseInstance = dataAccessFactory.GetCourseInstance(DbCommandTimeOut);
                    ICourseUser courseuserInstance = dataAccessFactory.GetCourseUserInstance(DbCommandTimeOut);
                    GroupCourseRemovalMessage groupCourseRemovalMessage = new GroupCourseRemovalMessage()
                    {
                        GroupId = messageContent.GroupId,
                        CurrentUserId = messageContent.AdminUserId,
                        CourseIdsToRemove = messageContent.CourseIdsToRemove
                    };

                    CourseUserDeassignmentModel model = new CourseUserDeassignmentModel()
                    {
                        Message = groupCourseRemovalMessage,
                        UserCourseDeassignmentScenario = UserCourseDeassignmentScenario.GROUP_COURSE.ToString()
                    };

                    AsyncOperationsHelper.DeassignCoursesFromUser(logger, model, dataAccessFactory);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.AddUpdateLearningPathCoursesToGroup));
                throw;
            }

            return Task.CompletedTask;
        }
    }
}
