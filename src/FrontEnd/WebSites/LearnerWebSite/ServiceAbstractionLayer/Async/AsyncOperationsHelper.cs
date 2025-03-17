// ***********************************************************************
// <copyright file="AsyncOperationsHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Async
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
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models.Enums;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// The Class <!--AsyncOperationsHelper-->.
    /// </summary>
    public class AsyncOperationsHelper
    {
        /// <summary>
        /// Deassign content - courses and learning paths from user in context of
        /// direct/ indirect removal of courses from group.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="model">Group course removal model object.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        public static void DeassignCoursesFromUser(ILogger logger, CourseUserDeassignmentModel model, IDataAccessFactory dataAccessFactory)
        {
            IGroup groupInstance = dataAccessFactory.GetGroupInstance(Constants.DbConnectionTimeoutForAsync);
            ICourse courseInstance = dataAccessFactory.GetCourseInstance(Constants.DbConnectionTimeoutForAsync);
            ILearningPathUser learningPathUserInstance = dataAccessFactory.GetLearningPathUserInstance(Constants.DbConnectionTimeoutForAsync);

            //// Filter admin enroll and self enroll courses as auto enroll courses should not be de-assigned.
            HashSet<int> courseIdDeAssignInput;
            int currentUserId;
            if ((UserCourseDeassignmentScenario)Enum.Parse(typeof(UserCourseDeassignmentScenario), model.UserCourseDeassignmentScenario) == UserCourseDeassignmentScenario.GROUP_COURSE)
            {
                courseIdDeAssignInput = model.Message.CourseIdsToRemove.ToHashSet();
                currentUserId = model.Message.CurrentUserId;
            }
            else
            {
                courseIdDeAssignInput = model.LPMessage.CourseIdsRemoved.ToHashSet();
                currentUserId = model.LPMessage.CurrentUserId;
            }

            courseIdDeAssignInput = courseInstance.FilterAdminEnrollSelfEnrollCourses(courseIdDeAssignInput);

            if (courseIdDeAssignInput != null && courseIdDeAssignInput.Any())
            {
                int skip = 0, batchSize = AppConstants.ContentDeassignmentBatchSize,              
                totalSize = 0;
                List<int> userList;

                if ((UserCourseDeassignmentScenario)Enum.Parse(typeof(UserCourseDeassignmentScenario), model.UserCourseDeassignmentScenario) == UserCourseDeassignmentScenario.GROUP_COURSE)
                {
                    totalSize = groupInstance.GetTotalUsersInGroup(model.Message.GroupId);
                }
                else
                {
                    totalSize = learningPathUserInstance.GetUsersCountInLearningPath(model.LPMessage.LearningPathId);
                }

                while (skip < totalSize)
                {
                    if ((UserCourseDeassignmentScenario)Enum.Parse(typeof(UserCourseDeassignmentScenario), model.UserCourseDeassignmentScenario) == UserCourseDeassignmentScenario.GROUP_COURSE)
                    {
                        userList = groupInstance.GetUsersInGroup(model.Message.GroupId, skip, batchSize).ToList();
                    }
                    else
                    {
                        userList = learningPathUserInstance.GetLearningPathUsers(model.LPMessage.LearningPathId, skip, batchSize)
                                                                 .Select(x => x.Id)
                                                                 .ToList();
                    }

                    // For parallely collecting exceptions in all threads
                    ConcurrentQueue<Exception> exceptions = new ConcurrentQueue<Exception>();

                    Parallel.ForEach(
                    userList,
                    new ParallelOptions { MaxDegreeOfParallelism = ConfigHelper.MaxParallelismForAsync },
                    userId =>
                    {
                        try
                        {
                            IGroup groupInstance = dataAccessFactory.GetGroupInstance(Constants.DbConnectionTimeoutForAsync);
                            ICourseUser courseUserInstance = dataAccessFactory.GetCourseUserInstance(Constants.DbConnectionTimeoutForAsync);
                            ICourse courseInstance = dataAccessFactory.GetCourseInstance(Constants.DbConnectionTimeoutForAsync);
                            ILearningPathCourse learningPathCourseInstance = dataAccessFactory.GetLearningPathCourseInstance(dataAccessFactory, Constants.DbConnectionTimeoutForAsync);
                            ILearningPathUser learningPathUserInstance = dataAccessFactory.GetLearningPathUserInstance(Constants.DbConnectionTimeoutForAsync);

                            HashSet<int> courseIdDeAssign = courseIdDeAssignInput;
                            HashSet<int> learningPathsForUser = learningPathUserInstance.GetUserLearningPaths(userId).ToHashSet();

                            if (learningPathsForUser != null && learningPathsForUser.Any())
                            {
                                HashSet<int> coursesViaLearningPaths = learningPathCourseInstance.GetLearningPathCourses(learningPathsForUser).ToHashSet();

                                if (coursesViaLearningPaths != null && coursesViaLearningPaths.Any())
                                {
                                    courseIdDeAssign = courseIdDeAssign.Except(coursesViaLearningPaths).ToHashSet();
                                }
                            }

                            if (courseIdDeAssign != null && courseIdDeAssign.Any())
                            {
                                //// Get the list of groups in which the user continues to remain enrolled.
                                var groupsCurrentlyEnrolled = groupInstance.GetGroupsForUser(userId);

                                if (groupsCurrentlyEnrolled != null && groupsCurrentlyEnrolled.Count() > 0)
                                {
                                    HashSet<int> groupIdsCurrentlyEnrolled = groupsCurrentlyEnrolled.Select(x => x.GroupId).ToHashSet();

                                    //// Get the union of course ids assigned to the groups in which the user continues to remain enrolled.
                                    HashSet<int> courseIdEnrolled = groupInstance.GetAdminEnrollSelfEnrollCoursesAssignedToGroups(groupIdsCurrentlyEnrolled);

                                    if (courseIdEnrolled != null && courseIdEnrolled.Any())
                                    {
                                        //// Take the difference of the two above sets of courses to get the list of courses for the user which should be deassined.
                                        courseIdDeAssign = courseIdDeAssign.Except(courseIdEnrolled).ToHashSet();
                                    }
                                }

                                if (courseIdDeAssign != null && courseIdDeAssign.Any())
                                {
                                    //// Deassign the courses for the user
                                    foreach (int courseId in courseIdDeAssign)
                                    {
                                        int errorCode = courseUserInstance.RemoveUserFromCourse(courseId, userId, currentUserId);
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
                        }
                        catch (Exception ex)
                        {
                            exceptions.Enqueue(ex);
                        }
                    });

                    if (exceptions.Count > 0)
                    {
                        throw exceptions.First();
                    }

                    logger.LogInformation("Processing event of " + model.UserCourseDeassignmentScenario + ", processed " + skip + " out of " + totalSize + " events.");
                    skip += batchSize;
                }
            }
        }
    }
}