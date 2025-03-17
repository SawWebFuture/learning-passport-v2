// ***********************************************************************
// <copyright file="SmartGroupOperationHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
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
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class SmartGroupOperationHelper.
    /// </summary>
    public class SmartGroupOperationHelper
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<SmartGroupOperationHelper> logger;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="SmartGroupOperationHelper"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of Data Access Factory injected via Dependency Injection</param>
        public SmartGroupOperationHelper(ILogger<SmartGroupOperationHelper> logger, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// Enrolls a user into relevant rule based groups when the user updates profile.
        /// </summary>
        /// <param name="user">The user object.</param>
        /// <param name="currentLoggedIn">The current logged in user Id.</param>
        /// <param name="dbCommandTimeOut">The timeout for database commands.</param>
        /// <param name="isNewAddition">True if new user is added else false.</param>
        public virtual void UpdateUserToSmartGroups(MLXUser user, int currentLoggedIn, int? dbCommandTimeOut = null, bool isNewAddition = false)
        {
            IUser userInstance = dataAccessFactory.GetUserInstance(dbCommandTimeOut);
            IGroup groupInstance = dataAccessFactory.GetGroupInstance(dbCommandTimeOut);
            ILearningPathGroup learningPathGroupInstance = dataAccessFactory.GetLearningPathGroupInstance(dataAccessFactory, dbCommandTimeOut);
            ILearningPathUser learningPathUserInstance = dataAccessFactory.GetLearningPathUserInstance(dbCommandTimeOut);
            ICourseUser courseUserInstance = this.dataAccessFactory.GetCourseUserInstance(dbCommandTimeOut);
            ILearningPathCourse learningPathCourseInstance = dataAccessFactory.GetLearningPathCourseInstance(dataAccessFactory, dbCommandTimeOut);

            // Get all the smart groups in an organization.
            List<GroupInfo> ruleBasedGroupsInOrg = groupInstance.GetAllRuleBasedGroups(user.OrganizationID);

            List<int> eligibleSmartGroups = userInstance.FilterSmartGroupsForUser(ruleBasedGroupsInOrg, user.CustomProfileFields);

            // Add user to Smart groups
            if (eligibleSmartGroups != null && eligibleSmartGroups.Any())
            {
                string groupIds = string.Join<int>(',', eligibleSmartGroups);
                groupInstance.ImportUserIntoGroups(currentLoggedIn, groupIds, user.UserID);
            }

            if (!isNewAddition)
            {
                // Remove user for ineligible smart groups
                List<GroupInfo> groupsUserEnrolled = groupInstance.GetGroupsForUser(user.UserID);
                List<int> smartGroupsUserEnrolled = new List<int>();
                if (groupsUserEnrolled != null && groupsUserEnrolled.Any())
                {
                    smartGroupsUserEnrolled = groupsUserEnrolled.Where(x => !string.IsNullOrWhiteSpace(x.Rules)).Select(x => x.GroupId).ToList();
                }

                if (smartGroupsUserEnrolled != null && smartGroupsUserEnrolled.Any())
                {
                    HashSet<int> smartGroupsToRemove = smartGroupsUserEnrolled.Except(eligibleSmartGroups).ToHashSet();

                    if (smartGroupsToRemove != null && smartGroupsToRemove.Any())
                    {
                        HashSet<int> learningPathsInRemovedGroups = learningPathGroupInstance.GetAssignedLearningPaths(smartGroupsToRemove).ToHashSet();

                        //// Get the course ids assigned to the group from which the user has been removed.
                        HashSet<int> courseIdDeAssign = groupInstance.GetAdminEnrollSelfEnrollCoursesAssignedToGroups(smartGroupsToRemove);

                        groupInstance.DeleteUserFromGroups(smartGroupsToRemove, user.UserID);

                        //// Calculate the list of groups in which the user continues to remain enrolled.
                        HashSet<int> groupIdsCurrentlyEnrolled = groupsUserEnrolled.Select(x => x.GroupId).ToList().Except(smartGroupsToRemove).ToHashSet();

                        if (groupIdsCurrentlyEnrolled != null && groupIdsCurrentlyEnrolled.Count() > 0)
                        {
                            HashSet<int> learningPathsInGroupsCurrentlyEnrolled = learningPathGroupInstance.GetAssignedLearningPaths(groupIdsCurrentlyEnrolled).ToHashSet();
                            learningPathsInRemovedGroups = learningPathsInRemovedGroups.Except(learningPathsInGroupsCurrentlyEnrolled).ToHashSet();

                            //// Get the union of course ids assigned to the groups in which the user continues to remain enrolled.
                            HashSet<int> courseIdEnrolled = groupInstance.GetAdminEnrollSelfEnrollCoursesAssignedToGroups(groupIdsCurrentlyEnrolled);

                            //// Take the difference of the two above sets of courses to get the list of courses for the user which should be deassined.
                            courseIdDeAssign = courseIdDeAssign.Except(courseIdEnrolled).ToHashSet();
                        }

                        //// Remove entries related to learning path activity for the user.
                        learningPathUserInstance.RemoveLearningPathsUser(user.UserID, learningPathsInRemovedGroups);

                        //// Minus those courses in which the user continues to remain enrolled via learning paths from the courses which are to be deassigned.
                        if (courseIdDeAssign != null && courseIdDeAssign.Any())
                        {
                            HashSet<int> learningPathsEnrolled = learningPathUserInstance.GetUserLearningPaths(user.UserID).ToHashSet();
                            if (learningPathsEnrolled != null && learningPathsEnrolled.Any())
                            {
                                HashSet<int> coursesEnrolledViaLearningPaths = learningPathCourseInstance.GetLearningPathCourses(learningPathsEnrolled).ToHashSet();
                                if (coursesEnrolledViaLearningPaths != null && coursesEnrolledViaLearningPaths.Any())
                                {
                                    courseIdDeAssign = courseIdDeAssign.Except(coursesEnrolledViaLearningPaths).ToHashSet();
                                }
                            }
                        }

                        //// Deassign the courses for the user
                        foreach (int courseId in courseIdDeAssign)
                        {
                            int errorCode = courseUserInstance.RemoveUserFromCourse(courseId, user.UserID, currentLoggedIn);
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
        }

        /// <summary>
        /// Enrolls all the relevant users into a smart group when any rule is updated.
        /// </summary>
        /// <param name="messageContent">The message content object.</param>
        /// <param name="dbCommandTimeOut">The timeout for database commands.</param>
        public virtual void UpdateSmartGroupToUsers(SmartGroupUserAdditionDeletionMessage messageContent, int? dbCommandTimeOut = null)
        {
            IUser userInstance = dataAccessFactory.GetUserInstance(dbCommandTimeOut);
            IGroup groupInstance = dataAccessFactory.GetGroupInstance(dbCommandTimeOut);
            ILearningPathGroup learningPathGroupInstance = dataAccessFactory.GetLearningPathGroupInstance(dataAccessFactory, dbCommandTimeOut);
            ILearningPathUser learningPathUserInstance = dataAccessFactory.GetLearningPathUserInstance(dbCommandTimeOut);
            ILearningPathCourse learningPathCourseInstance = dataAccessFactory.GetLearningPathCourseInstance(dataAccessFactory, dbCommandTimeOut);
            ICourseUser courseUserInstance = this.dataAccessFactory.GetCourseUserInstance(dbCommandTimeOut);
            HashSet<int> usersInGroup = new HashSet<int>();

            //// Fetch batch of users ordered by UserId.
            var batchUsers = userInstance.GetOrderedUsers(messageContent.OrgId, messageContent.FirstRowIndex, messageContent.PageSize);
            List<int> groupUsersIds = new List<int>();

            if (batchUsers != null && batchUsers.Any())
            {
                groupUsersIds = groupInstance.GetUsersBatchInGroup(messageContent.GroupId, batchUsers.First().Id, batchUsers.Last().Id).ToList();

                //// Filter to get users that satisfy the rules.
                List<int> eligibleUsers = userInstance.RuleBasedUserFiltration(batchUsers, messageContent.RulesJsonString)?.Select(x => x.Id).ToList();
                List<int> usersToRemove = eligibleUsers != null ? groupUsersIds.Except(eligibleUsers).ToList() : groupUsersIds.ToList();

                // Remove ineligible usrs from smart group
                if (usersToRemove != null && usersToRemove.Any())
                {
                    groupInstance.DeleteUsersInGroup(usersToRemove, messageContent.GroupId);

                    Parallel.ForEach(
                    usersToRemove,
                    new ParallelOptions { MaxDegreeOfParallelism = ConfigHelper.MaxParallelismForAsync },
                    userId =>
                    {
                        HashSet<int> groupIdsToRemove = new HashSet<int> { messageContent.GroupId };

                        //// Get the course ids (non auto-enroll) and learning path ids assigned to the group from which the user has been removed.
                        HashSet<int> courseIdDeAssign = groupInstance.GetAdminEnrollSelfEnrollCoursesAssignedToGroups(groupIdsToRemove);
                        HashSet<int> learningPathsDeAssign = learningPathGroupInstance.GetAssignedLearningPaths(messageContent.GroupId).ToHashSet();

                        //// Get the list of groups in which the user continues to remain enrolled.
                        var groupsCurrentlyEnrolled = groupInstance.GetGroupsForUser(userId);

                        if (groupsCurrentlyEnrolled != null && groupsCurrentlyEnrolled.Count() > 0)
                        {
                            HashSet<int> groupIdsCurrentlyEnrolled = groupsCurrentlyEnrolled.Select(x => x.GroupId).ToHashSet();

                            //// Minus those learning path ids in which the user continues to remain enrolled via other groups from the learning path ids to be removed 
                            if (learningPathsDeAssign != null && learningPathsDeAssign.Any())
                            {
                                HashSet<int> learningPathsInGroupsCurrentlyEnrolled = learningPathGroupInstance.GetAssignedLearningPaths(groupIdsCurrentlyEnrolled).ToHashSet();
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
                                courseUserInstance.RemoveUserFromCourse(courseId, userId, messageContent.CreatorId);
                            }
                        }
                    });
                }

                // Add users to smart group
                if (eligibleUsers != null && eligibleUsers.Any())
                {
                    List<int> usersToAdd = groupUsersIds != null && groupUsersIds.Any() ? eligibleUsers.Except(groupUsersIds).ToList() : eligibleUsers.ToList();

                    if (usersToAdd != null && usersToAdd.Any())
                    {
                        // Insert the mapping between UserIds and GroupId.
                        string userIds = string.Join<int>(",", usersToAdd);
                        groupInstance.AddUsersToGroup(messageContent.CreatorId, userIds, messageContent.GroupId);
                    }
                }
            }
        }

        /// <summary>
        /// From all the smart groups in an organization. Filter out smart groups for which user is eligible.
        /// Eligibility criteria being group rule matches the update custom profile field. 
        /// </summary>
        /// <param name="smartGroups">The group name.</param>
        /// <param name="userCPFs">The group description.</param>
        /// <param name="updatedCPFMappingId">The id of group creator.</param>
        /// <param name="profileFields">Organization ProfileFields</param>
        /// <param name="enrollGroupsScenario">True, if scenario is enrolling user into groups, false if scenario is deassignment from groups and courses for user.</param>
        /// <returns>List of rule based groups filtered based on user's custom ProfileFields.</returns>
        private List<int> GetRuleBasedGroupsForUser(List<GroupInfo> smartGroups, JObject userCPFs, List<string> updatedCPFMappingId, List<ProfileField> profileFields, bool enrollGroupsScenario)
        {
            List<int> groupFiltered = new List<int>();
            List<string> userProfileFields = new List<string>();

            if (userCPFs != null && userCPFs.Count != 0)
            {
                userProfileFields = new List<string>(userCPFs.Properties().Select(p => p.Name).ToList());
            }

            if (enrollGroupsScenario == true)
            {
                if (userProfileFields != null && userProfileFields.Any() && updatedCPFMappingId != null && updatedCPFMappingId.Any())
                {
                    groupFiltered = this.GetGroupIdsPostRuleProcessingForUserEnrollmentAndDeassignment(smartGroups, userCPFs, updatedCPFMappingId, profileFields, enrollGroupsScenario);
                }
            }
            else
            {
                groupFiltered = this.GetGroupIdsPostRuleProcessingForUserEnrollmentAndDeassignment(smartGroups, userCPFs, null, profileFields, enrollGroupsScenario);
            }

            return groupFiltered;
        }

        /// <summary>
        /// Gets list of group ids after processing their rules for group enrollment or group removal for user.
        /// </summary>
        /// <param name="smartGroups">The parent list of group ids which needs to be processed.</param>
        /// <param name="userCPFs">The custom ProfileFields of user.</param>
        /// <param name="updatedCPFMappingId">The updated ProfileFields of user.</param>
        /// <param name="profileFields">The custom ProfileFields in the organization.</param>
        /// <param name="enrollGroupsScenario">True, if scenario is enrolling user into groups, false if scenario is deassignment from groups and courses for user.</param>
        /// <returns>Processed list of group ids.</returns>
        private List<int> GetGroupIdsPostRuleProcessingForUserEnrollmentAndDeassignment(List<GroupInfo> smartGroups, JObject userCPFs, List<string> updatedCPFMappingId, List<ProfileField> profileFields, bool enrollGroupsScenario)
        {
            List<string> userCPFsMappingIds = new List<string>();

            if (userCPFs != null && userCPFs.Count != 0)
            {
                userCPFsMappingIds = new List<string>(userCPFs.Properties().Select(p => p.Name).ToList());
            }

            List<int> groupFiltered = new List<int>();
            //// Iterate over each rule based group in the list.
            foreach (var group in smartGroups)
            {
                if (group != null && group.RulesObj != null && group.RulesObj.Query != null && group.RulesObj.Query.Any())
                {
                    // Mapping ids of custom profile fields on which smart group rules were created.
                    List<string> groupdRuleMappingIds = group.RulesObj.Query.Select(x => x.FieldKey).ToList();

                    // Check if any of the updated custom profile fields have a matching mapping id with group rules field key.
                    if (enrollGroupsScenario)
                    {
                        if (!updatedCPFMappingId.Intersect(groupdRuleMappingIds).Any())
                        {
                            continue;
                        }
                    }

                    //// If smart group has at least one rule based on a custom profile field that is not part of user's custom ProfileFields
                    //// Add it to the filtered list if scenario is group deassignment of user, skip it if scenario is group enrollment
                    if (groupdRuleMappingIds.Except(userCPFsMappingIds).Any())
                    {
                        if (!enrollGroupsScenario)
                        {
                            groupFiltered.Add(group.GroupId);
                        }

                        continue;
                    }

                    //// Process the rule by comparing it with the user's custom ProfileFields
                    bool filter = this.ProcessRule(group, profileFields, userCPFs);

                    //// If any of its rules is based on a profile field whose value does not match user's corresponding profile field's value.
                    //// Add it to the filtered list if scenario is group deassignment of user, skip it if scenario is group enrollment
                    if (!filter)
                    {
                        if (!enrollGroupsScenario)
                        {
                            groupFiltered.Add(group.GroupId);
                        }

                        continue;
                    }

                    ///// If scenario is group enrollment, add this group to filtered list if all its rules match the user's custom ProfileFields.
                    if (enrollGroupsScenario)
                    {
                        groupFiltered.Add(group.GroupId);
                    }
                }
            }

            return groupFiltered;
        }

        /// <summary>
        /// Processes a rule to calculate if the rule matches with the specified custom profile field values.
        /// </summary>
        /// <param name="group">Smart group.</param>
        /// <param name="profileFields">The custom ProfileFields of the organization.</param>
        /// <param name="profileObj">The custom ProfileFields of the user.</param>
        /// <returns>True, if the rule matches with the specified custom profile field values, false otherwise.</returns>
        private bool ProcessRule(GroupInfo group, List<ProfileField> profileFields, JObject profileObj)
        {
            logger.LogInformation(string.Format("Processing rules for groupId: {0}", group.GroupId));

            bool filter = true;

            //// Iterate over each rule of this group.
            foreach (var elem in group.RulesObj.Query)
            {
                var cpf = profileFields.Where(pf => pf.MappingId.ToString().Equals(elem.FieldKey)).FirstOrDefault();
                if (cpf == null)
                {
                    //// logger.LogWarning(
                    //// string.Format("No custom profile field found mapped to smart group {0} rule field key {1}.", group.GroupId, elem.FieldKey),
                    //// new object[] { JsonConvert.SerializeObject(profileFields), JsonConvert.SerializeObject(elem) });
                }
                else if (cpf.Type == ProfileFieldTypes.MultiselectType)
                {
                    logger.LogInformation(string.Format("Processing rules on {0}", cpf.Type));
                    JArray cpfValues = JArray.Parse(profileObj[elem.FieldKey].ToString());
                    bool itemExistsFlag = false;
                    if (cpfValues != null)
                    {
                        foreach (var item in cpfValues.Children())
                        {
                            if (elem.Expr.Operands.Contains((string)item, StringComparer.OrdinalIgnoreCase))
                            {
                                itemExistsFlag = true;
                                break;
                            }
                        }
                    }

                    if (!itemExistsFlag)
                    {
                        filter = false;
                        break;
                    }
                }
                else
                {
                    JToken cpfValue = profileObj[elem.FieldKey];

                    if (cpfValue != null)
                    {
                        logger.LogInformation(string.Format("Processing rules on {0}", cpf.Type));
                        if (!elem.Expr.Operands.Contains(cpfValue.ToString(), StringComparer.OrdinalIgnoreCase))
                        {
                            filter = false;
                            break;
                        }
                    }
                    else
                    {
                        filter = false;
                        break;
                    }
                }
            }

            return filter;
        }

        /// <summary>
        /// Processes a rule to calculate if the rule matches with the specified custom profile field values.
        /// </summary>
        /// <param name="contentIdsByGroup">Dictionary of content Ids and group Ids.</param>
        /// <param name="groupIds">The list of group Identifiers.</param>
        /// <returns>.</returns>
        private HashSet<int> GetContentIdsForGroups(Dictionary<int, List<int>> contentIdsByGroup, HashSet<int> groupIds)
        {
            HashSet<int> contentIds = new HashSet<int>();
            foreach (var entry in contentIdsByGroup)
            {
                if (groupIds.Contains(entry.Key))
                {
                    contentIds.UnionWith(entry.Value);
                }
            }

            return contentIds;
        }
    }
}
