// ***********************************************************************
// <copyright file="IGroupServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Users;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;

    /// <summary>
    /// Interface for Group Service
    /// </summary>
    public interface IGroupServiceInternal
    {
        /// <summary>
        /// Gets group corresponding to group Id.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        GroupInfo Get(int groupId);

        /// <summary>
        /// Validate group id.
        /// </summary>
        GroupInfo FindGroupById(int groupId);

        /// <summary>
        /// Gets the groups belonging to admin.
        /// </summary>
        /// <returns>List of Groups</returns>
        List<GroupInfo> GetGroupsBelongingToAdmin();

        /// <summary>
        /// Gets list of groups for an admin based on search term.
        /// </summary>
        /// <param name="currentUser">The current user object.</param>
        /// <param name="searchTerm">The Search Query.</param>
        /// <returns>Group Info Model</returns>
        Task<List<GroupInfo>> GetSearchGroupsForAdminAsync(MlxUser currentUser, string searchTerm);

        /// <summary>
        /// Gets the group learner performance grid.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="searchTerm">The search term</param>
        /// <param name="offset">The offset.</param>
        /// <returns>User Info Model</returns>
        UserInfoModel GetGroupLearnerPerformanceGrid(int groupId, string searchTerm, int offset = 0);

        /// <summary>
        /// Gets the group learner performance grid in course.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="courseId">the course identifier.</param>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="offset">The offset.</param>
        /// <returns>User Info Model</returns>
        UserInfoModel GetGroupLearnerPerformanceGridInCourse(int groupId, int courseId, string searchTerm, int offset = 0);

        /// <summary>
        /// Adds the group.
        /// </summary>
        /// <param name="groupData">The group data.</param>
        /// <returns>Group Info</returns>
        GroupInfo AddGroup(GroupMetadata groupData);

        /// <summary>
        /// Updates the group.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="groupData">The group data.</param>
        void UpdateGroup(int groupId, GroupMetadata groupData);

        /// <summary>
        /// Deletes the group.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        Task DeleteGroupAsync(int groupId);

        /// <summary>
        /// Add or update bulk users through csv file
        /// </summary>
        /// <param name="org">Group organization.</param>
        /// <param name="groupId">Group identifier.</param>
        /// <param name="users">List of users.</param>
        /// <param name="apiCaller">Api caller user id.</param>
        /// <param name = "errorLimit" > After encountering 'errorLimit' number of errors.Stop processing.</param>
        /// <param name="isAsync">Flag for forcefully making an operation asynchronous.</param>
        Task UpsertUsersAsync(OrganizationDTO org, int groupId, List<UserDto> users, int apiCaller, int errorLimit, bool isAsync = false);

        /// <summary>
        /// Removes the users from group.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="usersToRemove">The users to remove.</param>
        /// <param name="currentUserId">The current logged in user's identifier.</param>
        void RemoveUsersFromGroup(int groupId, UserIdDataHolder usersToRemove, int currentUserId);

        /// <summary>
        /// Gets the group admins.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <returns>List of Admins of Group</returns>
        List<GroupAdminInfo> GetGroupAdmins(int groupId);

        /// <summary>
        /// Adds group admins.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="adminsToAdd">The admins to add.</param>
        void AddGroupAdmins(int groupId, ContactsDataHolder adminsToAdd);

        /// <summary>
        /// Removes admins from group.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="adminsToRemove">The admins to remove.</param>
        /// <param name="userId">The user identifier.</param>
        Task RemoveAdminsFromGroupAsync(int groupId, UserIdDataHolder adminsToRemove, int userId);

        /// <summary>
        /// Gets the categories and courses in group.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="currentLanguageCode">Current Language code</param>
        /// <returns>Categories and Courses in Group</returns>
        CategoryCourseInfo GetCategoriesAndCoursesInGroup(int groupId, string currentLanguageCode = "");

        /// <summary>
        /// Adds the courses to group.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="courses">The course Ids with their priority in user group.</param>
        /// <param name="currentUser">The current user object.</param>
        void AddCoursesToGroup(int groupId, List<CoursePriorityDataHolder> courses, MlxUser currentUser);

        /// <summary>
        /// Adds Learning path's courses to group.
        /// </summary>
        /// <param name="currentUser">The current user object.</param>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="learningPathAssignmentRequest">The learning path's course assignment request.</param>
        void AssignLearningPathCoursesToGroup(MlxUser currentUser, int groupId, LearningPathGroupAssigmentRequest learningPathAssignmentRequest);

        /// <summary>
        /// Removes the courses from group.
        /// </summary>
        /// <param name="currentUser">The current user object.</param>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="courseIdsToRemove">The course identifiers to remove.</param>
        void RemoveCoursesFromGroup(MlxUser currentUser, int groupId, List<int> courseIdsToRemove);

        /// <summary>
        /// Gets the group rules.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <returns>Rules Object</returns>
        RulesObject GetGroupRules(int groupId);

        /// <summary>
        /// Updates the group rules.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="rules">The rules.</param>
        /// <param name="isEditRules">True, if rules of the group need to be edited, false otherwise.</param>
        Task UpdateGroupRulesAsync(int groupId, RulesObject rules, bool isEditRules);

        /// <summary>
        /// Checks whether current user has access to update group rules.
        /// </summary>
        /// <returns>Whether current admin has access to update group rules.</returns>
        bool CanCreateOrEditSmartGroup();

        /// <summary>
        /// Gets the groups synchronize status.
        /// </summary>
        /// <returns>Processing Status</returns>
        ProcessingStatus GetGroupsSyncStatus();

        /// <summary>
        /// Synchronizes the groups for admin.
        /// </summary>
        /// <returns>Processing Status</returns>
        ProcessingStatus SyncGroupsForAdmin();

        /// <summary>
        /// Gets the group users synchronize status.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <returns>Processing Status</returns>
        ProcessingStatus GetGroupUsersSyncStatus(int groupId);

        /// <summary>
        /// Synchronizes the users for group.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <returns>Processing Status</returns>
        ProcessingStatus SyncUsersForGroup(int groupId);

        /// <summary>
        /// Adds the courses to restrictedCourseGroup.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="coursesToAdd">The courses to add.</param>
        /// <param name="currentUser">The current user.</param>
        Task AddCoursesToRestrictedCourseGroupAsync(int groupId, CourseIdDataHolder coursesToAdd, MlxUser currentUser);

        /// <summary>
        /// Removes the courses from restrictedCourseGroup and courseGroup.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="coursesToRemove">The courses to remove.</param>
        void RemoveCoursesFromRestrictedCourseGroup(int groupId, CourseIdDataHolder coursesToRemove);

        /// <summary>
        /// Gets the categories and courses for a group.
        /// </summary>
        /// <param name="org">Organization.</param>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="currentLanguageCode">Current Language Code</param>
        /// <returns>
        /// Model containing Categories and modules
        /// </returns>
        Task<HomeModel> GetGroupCategoriesAndCoursesAsync(OrganizationDTO org, int groupId, string currentLanguageCode);

        /// <summary>Prepares the category course information response.</summary>
        /// <param name="modelEntity">The model entity.</param>
        /// <param name="restrictCourse">if set to <c>true</c> [restrict course].</param>
        /// <returns>The CategoryCourseInfo</returns>
        CategoryCourseInfo PrepareCategoryCourseInfoResponse(HomeModel modelEntity, bool restrictCourse);
    }
}