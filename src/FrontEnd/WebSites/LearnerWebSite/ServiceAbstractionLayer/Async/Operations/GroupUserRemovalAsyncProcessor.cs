//-------------------------------------------------------------------------------------
// <copyright file="GroupUserRemovalAsyncProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Async.Operations
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Group User removal Async operation processor.
    /// </summary>
    /// <seealso cref="GroupUserRemovalAsyncProcessor" />
    public class GroupUserRemovalAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<GroupUserRemovalAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupUserRemovalAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        public GroupUserRemovalAsyncProcessor(ILogger<GroupUserRemovalAsyncProcessor> logger, IDataAccessFactory dataAccessFactory)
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
                GroupUserRemovalMessage messageContent = JsonConvert.DeserializeObject<GroupUserRemovalMessage>(message.Content);
                IGroup groupInstance = this.dataAccessFactory.GetGroupInstance(DbCommandTimeOut);
                ILearningPathGroup learningPathGroupDAO = dataAccessFactory.GetLearningPathGroupInstance(dataAccessFactory, DbCommandTimeOut);
                
                HashSet<int> groupIdsToRemove = new HashSet<int> { messageContent.GroupId };
                HashSet<int> learningPathsDeAssignInput = learningPathGroupDAO.GetAssignedLearningPaths(messageContent.GroupId).ToHashSet();

                //// Get the course ids (non auto-enroll) assigned to the group from which the user has been removed.
                HashSet<int> courseIdDeAssignInput = groupInstance.GetAdminEnrollSelfEnrollCoursesAssignedToGroups(groupIdsToRemove);

                // For parallely collecting exceptions in all threads
                ConcurrentQueue<Exception> exceptions = new ConcurrentQueue<Exception>();

                Parallel.ForEach(
                messageContent.UserIds,
                new ParallelOptions { MaxDegreeOfParallelism = ConfigHelper.MaxParallelismForAsync },
                userId =>
                {
                    try
                    {
                        IGroup groupInstance = this.dataAccessFactory.GetGroupInstance(DbCommandTimeOut);
                        ICourseUser courseuserInstance = this.dataAccessFactory.GetCourseUserInstance(DbCommandTimeOut);
                        ILearningPathGroup learningPathGroupDAO = dataAccessFactory.GetLearningPathGroupInstance(dataAccessFactory, DbCommandTimeOut);
                        ILearningPathUser learningPathUserInstance = dataAccessFactory.GetLearningPathUserInstance(DbCommandTimeOut);
                        ILearningPathCourse learningPathCourseInstance = dataAccessFactory.GetLearningPathCourseInstance(dataAccessFactory, DbCommandTimeOut);

                        HashSet<int> courseIdDeAssign = courseIdDeAssignInput;
                        HashSet<int> learningPathsDeAssign = learningPathsDeAssignInput;

                        //// Get the list of groups in which the user continues to remain enrolled.
                        var groupsCurrentlyEnrolled = groupInstance.GetGroupsForUser(userId);

                        if (groupsCurrentlyEnrolled != null && groupsCurrentlyEnrolled.Count() > 0)
                        {
                            HashSet<int> groupIdsCurrentlyEnrolled = groupsCurrentlyEnrolled.Select(x => x.GroupId).ToHashSet();

                            //// Minus those learning path ids in which the user continues to remain enrolled via other groups from the learning path ids to be removed 
                            if (learningPathsDeAssign != null && learningPathsDeAssign.Any())
                            {
                                HashSet<int> learningPathsInGroupsCurrentlyEnrolled = learningPathGroupDAO.GetAssignedLearningPaths(groupIdsCurrentlyEnrolled).ToHashSet();
                                if (learningPathsInGroupsCurrentlyEnrolled != null && learningPathsInGroupsCurrentlyEnrolled.Any())
                                {
                                    learningPathsDeAssign = learningPathsDeAssign.Except(learningPathsInGroupsCurrentlyEnrolled).ToHashSet();
                                }
                            }

                            if (courseIdDeAssign != null && courseIdDeAssign.Any())
                            {
                                //// Get the union of course ids assigned to the groups in which the user continues to remain enrolled.
                                HashSet<int> courseIdEnrolled = groupInstance.GetAdminEnrollSelfEnrollCoursesAssignedToGroups(groupIdsCurrentlyEnrolled);
                                if (courseIdEnrolled != null && courseIdEnrolled.Any())
                                {
                                    //// Take the difference of the two above sets of courses to get the list of courses for the user which should be deassigned.
                                    courseIdDeAssign = courseIdDeAssign.Except(courseIdEnrolled).ToHashSet();
                                }
                            }
                        }

                        if (learningPathsDeAssign != null && learningPathsDeAssign.Any())
                        {
                            //// Remove entries related to learning path activity for the user.
                            learningPathUserInstance.RemoveLearningPathsUser(userId, learningPathsDeAssign);
                        }

                        //// Minus those courses in which the user continues to remain enrolled via learning paths from the courses which are to be deassigned.
                        if (courseIdDeAssign != null && courseIdDeAssign.Any())
                        {
                            HashSet<int> learningPathsEnrolled = learningPathUserInstance.GetUserLearningPaths(userId).ToHashSet();
                            if (learningPathsEnrolled != null && learningPathsEnrolled.Any())
                            {
                                HashSet<int> coursesEnrolledViaLearningPaths = learningPathCourseInstance.GetLearningPathCourses(learningPathsEnrolled).ToHashSet();
                                if (coursesEnrolledViaLearningPaths != null && coursesEnrolledViaLearningPaths.Any())
                                {
                                    courseIdDeAssign = courseIdDeAssign.Except(coursesEnrolledViaLearningPaths).ToHashSet();
                                }
                            }
                        }
                   
                        if (courseIdDeAssign != null && courseIdDeAssign.Any())
                        {
                            //// Deassign the courses for the user
                            foreach (int courseId in courseIdDeAssign)
                            {
                                int errorCode = courseuserInstance.RemoveUserFromCourse(courseId, userId, messageContent.CurrentUserId);
                                if (errorCode != 0)
                                {
                                    if (errorCode == ErrorResourceCode.ErrorAutoEnrollCourseUserDeletion)
                                    {
                                        throw new SangamException(ErrorResource.ErrorAutoEnrollCourseUserDeletion, ErrorResourceCode.ErrorAutoEnrollCourseUserDeletion, HttpStatusCode.MethodNotAllowed, Severity.Minor);
                                    }
                                    else
                                    {
                                        throw new SangamException(ErrorResource.ErrorCourseUserDeletionGeneric, ErrorResourceCode.ErrorCourseUserDeletionGeneric, HttpStatusCode.InternalServerError, Severity.Significant);
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        exceptions.Enqueue(ex);
                    }
                });

                if (exceptions.Count > 0)
                {
                    foreach (Exception ex in exceptions)
                    {
                        logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.DeassignCoursesUsersRemovedFromGroup));
                    }
                    
                    throw exceptions.First();
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.DeassignCoursesUsersRemovedFromGroup));
                throw;
            }

            return Task.CompletedTask;
        }
    }
}