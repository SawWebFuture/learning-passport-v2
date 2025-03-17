// ***********************************************************************
// <copyright file="SmartGroupMembershipRectifierQueueConsumer.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace SmartGroupMembershipRectifierJob
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Extensions;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using SmartGroupMembershipRectifierWebjob;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class SmartGroupMembershipRectifierQueueConsumer
    /// </summary>
    public class SmartGroupMembershipRectifierQueueConsumer
    {
        /// <summary>
        /// Batch size constant
        /// </summary>
        private const int BatchSize = 1000;

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<SmartGroupMembershipRectifierQueueConsumer> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="SmartGroupMembershipRectifierQueueConsumer"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory class.</param>
        public SmartGroupMembershipRectifierQueueConsumer(ILogger<SmartGroupMembershipRectifierQueueConsumer> logger, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// Process messages in async task executor queue.
        /// </summary>
        /// <param name="message">The message read from queue.</param>
        public async Task ProcessQueueMessageAsync([QueueTrigger(Constants.SmartGroupRectifierQueue)] SmartGroupRectifierDTO message)
        {
            logger.LogInformation("SGUR_Job triggererd for userId from " + message.StartUserId + " till " + message.EndUserId);
            int currentBatchStartUserID = message.StartUserId, currentBatchEndUserID = currentBatchStartUserID + BatchSize;
            
            try
            {
                using var dbContext = CommonHelper.GetDatabaseContext();
                int maxUserID = Math.Min(message.EndUserId, dbContext.MLXUser.Where(u => u.UserID >= currentBatchStartUserID && u.ObjectType == (short)ObjectType.User).Max(u => u.UserID));
                bool lastBatch = false;
                ConcurrentDictionary<int, List<GroupInfo>> organizationToSmartGroupsMap = new ConcurrentDictionary<int, List<GroupInfo>>();

                if (maxUserID != message.EndUserId)
                {
                    logger.LogInformation("SGUR_Job has rectified maxdUserID to " + maxUserID);
                }

                currentBatchEndUserID = Math.Min(currentBatchEndUserID, maxUserID);

                while (currentBatchStartUserID <= maxUserID)
                {
                    List<MLXUser> batchedUsers = dbContext.MLXUser.Where(u => u.UserID > currentBatchStartUserID &&
                                                                u.UserID <= currentBatchEndUserID &&
                                                                u.ObjectType == (short)ObjectType.User).
                                                                ToList();

                    logger.LogInformation("SGUR_Job started for batch of userId starting from " + currentBatchStartUserID + " till " + currentBatchEndUserID);
                    if (batchedUsers.Any())
                    {
                        // For parallely collecting exceptions in all threads
                        ConcurrentQueue<Exception> exceptions = new ConcurrentQueue<Exception>();

                        await batchedUsers.ForEachAsync(message.Concurrency, async user =>
                        {
                            try
                            {
                                bool isRectificationRequired = false;
                                IUser userInstance = dataAccessFactory.GetUserInstance(Constants.DbConnectionTimeoutForAsync);
                                IGroup groupInstance = dataAccessFactory.GetGroupInstance(Constants.DbConnectionTimeoutForAsync);
                                ILearningPathGroup learningPathGroupDAO = dataAccessFactory.GetLearningPathGroupInstance(dataAccessFactory, Constants.DbConnectionTimeoutForAsync);
                                ILearningPathUser learningPathUserInstance = dataAccessFactory.GetLearningPathUserInstance(Constants.DbConnectionTimeoutForAsync);
                                ICourseUser courseuserInstance = dataAccessFactory.GetCourseUserInstance(Constants.DbConnectionTimeoutForAsync);

                                List<GroupInfo> ruleBasedGroupsInOrg = organizationToSmartGroupsMap.GetValueOrDefault(user.OrganizationID);
                                if (ruleBasedGroupsInOrg == null)
                                {
                                    ruleBasedGroupsInOrg = groupInstance.GetAllRuleBasedGroups(user.OrganizationID);
                                    organizationToSmartGroupsMap.TryAdd(user.OrganizationID, ruleBasedGroupsInOrg);
                                }

                                // Add user to Smart groups
                                List<GroupInfo> groupsUserEnrolled = groupInstance.GetGroupsForUser(user.UserID);

                                // Remove user for ineligible smart groups
                                List<int> smartGroupsUserEnrolled = new List<int>();
                                if (groupsUserEnrolled != null && groupsUserEnrolled.Any())
                                {
                                    smartGroupsUserEnrolled = groupsUserEnrolled.Where(x => !string.IsNullOrWhiteSpace(x.Rules)).Select(x => x.GroupId).ToList();
                                }

                                List<int> eligibleSmartGroups = userInstance.FilterSmartGroupsForUser(ruleBasedGroupsInOrg, user.CustomProfileFields);

                                if (eligibleSmartGroups.Any())
                                {
                                    List<int> currentlyEnrolledGroupIds = groupsUserEnrolled.Select(groupInfo => groupInfo.GroupId).ToList();
                                    List<int> newlyElligibleSmartGroups = eligibleSmartGroups.Except(currentlyEnrolledGroupIds).ToList();

                                    if (newlyElligibleSmartGroups.Any())
                                    {
                                        isRectificationRequired = true;
                                        string groupIds = string.Join<int>(',', newlyElligibleSmartGroups);
                                        smartGroupsUserEnrolled.AddRange(newlyElligibleSmartGroups);
                                        logger.LogInformation("SGUR_Job will add smart group membership of user having ID: " + user.UserID + " to groups having IDs " + groupIds);
                                        if (message.Command == CommandType.Rectify)
                                        {
                                            groupInstance.ImportUserIntoGroups(-1, groupIds, user.UserID);
                                        }
                                    }
                                }

                                if (smartGroupsUserEnrolled != null && smartGroupsUserEnrolled.Any())
                                {
                                    HashSet<int> smartGroupsToRemove = smartGroupsUserEnrolled.Except(eligibleSmartGroups).ToHashSet();

                                    if (smartGroupsToRemove != null && smartGroupsToRemove.Any())
                                    {
                                        isRectificationRequired = true;
                                        string groupIdsForRemoval = string.Join<int>(',', smartGroupsToRemove);
                                        logger.LogInformation("SGUR_Job will remove smart group membership of user having ID: " + user.UserID + " from groups having IDs " + groupIdsForRemoval);

                                        if (message.Command == CommandType.Rectify)
                                        {
                                            HashSet<int> learningPathsInRemovedGroups = learningPathGroupDAO.GetAssignedLearningPaths(smartGroupsToRemove).ToHashSet();

                                            //// Get the course ids assigned to the group from which the user has been removed.
                                            HashSet<int> courseIdDeAssign = groupInstance.GetAdminEnrollSelfEnrollCoursesAssignedToGroups(smartGroupsToRemove);

                                            groupInstance.DeleteUserFromGroups(smartGroupsToRemove, user.UserID);

                                            //// Calculate the list of groups in which the user continues to remain enrolled.
                                            HashSet<int> groupIdsCurrentlyEnrolled = groupsUserEnrolled.Select(x => x.GroupId).ToList().Except(smartGroupsToRemove).ToHashSet();

                                            if (groupIdsCurrentlyEnrolled != null && groupIdsCurrentlyEnrolled.Count() > 0)
                                            {
                                                HashSet<int> learningPathsInGroupsCurrentlyEnrolled = learningPathGroupDAO.GetAssignedLearningPaths(groupIdsCurrentlyEnrolled).ToHashSet();
                                                HashSet<int> learningPathsToRemove = learningPathsInRemovedGroups.Except(learningPathsInGroupsCurrentlyEnrolled).ToHashSet();

                                                //// Remove entries related to learning path activity for the user.
                                                learningPathUserInstance.RemoveLearningPathsUser(user.UserID, learningPathsToRemove);

                                                //// Get the union of course ids assigned to the groups in which the user continues to remain enrolled.
                                                HashSet<int> courseIdEnrolled = groupInstance.GetAdminEnrollSelfEnrollCoursesAssignedToGroups(groupIdsCurrentlyEnrolled);

                                                //// Take the difference of the two above sets of courses to get the list of courses for the user which should be deassined.
                                                courseIdDeAssign = courseIdDeAssign.Except(courseIdEnrolled).ToHashSet();
                                            }

                                            //// Deassign the courses for the user
                                            foreach (int courseId in courseIdDeAssign)
                                            {
                                                int errorCode = courseuserInstance.RemoveUserFromCourse(courseId, user.UserID, -1);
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

                                if (isRectificationRequired)
                                {
                                    logger.LogInformation("SGUR_Job has rectified smart group membership of user having ID: " + user.UserID + ", last updated at: " + user.ChangeDatetime);
                                }
                            }
                            catch (Exception ex)
                            {
                                exceptions.Enqueue(ex);
                            }
                        });

                        if (exceptions.Count > 0)
                        {
                            Dictionary<string, string> exceptionMessage = new Dictionary<string, string>
                                {
                                    { "startUserID", message.StartUserId.ToString() },
                                    { "endUserId", currentBatchEndUserID.ToString() },
                                    { "Job", "SGUR_Job" }
                                };

                            logger.LogInformation("SGUR_Job failed with error for batch of userId starting from " + currentBatchStartUserID + " till " + currentBatchEndUserID);

                            foreach (Exception ex in exceptions)
                            {
                                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, exceptionMessage, null));
                            }
                        }
                    }

                    logger.LogInformation("SGUR_Job completed sucessfully for batch of userId starting from " + currentBatchStartUserID + " till " + currentBatchEndUserID);

                    if (lastBatch == true)
                    {
                        logger.LogInformation("SGUR_Job completed");
                        break;
                    }

                    currentBatchStartUserID = currentBatchEndUserID;
                    currentBatchEndUserID = Math.Min(currentBatchEndUserID + BatchSize, maxUserID);

                    if (currentBatchEndUserID == maxUserID)
                    {
                        lastBatch = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Dictionary<string, string> exceptionMessage = new Dictionary<string, string>
                {
                    { "startUserID", message.StartUserId.ToString() },
                    { "endUserId", currentBatchEndUserID.ToString() },
                    { "Job", "SGUR_Job" }
                };

                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, exceptionMessage, null));
            }
        }
    }
}
