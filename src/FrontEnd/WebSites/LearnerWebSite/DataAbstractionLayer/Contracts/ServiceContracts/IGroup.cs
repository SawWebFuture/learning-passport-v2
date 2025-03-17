//-------------------------------------------------------------------------------------
// <copyright file="IGroup.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface for group related functions
    /// </summary>
    public interface IGroup
    {
        /// <summary>
        /// Gets group corresponding to group Id.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        GroupInfo Get(int groupId);

        /// <summary>
        /// Gets group corresponding to group Id.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <returns>True, if group exists in the database.</returns>
        Task<bool> IsValidGroupAsync(int groupId);

        /// <summary>
        /// Check whether an user is an administrator of a group or not.
        /// </summary>
        /// <param name="groupId">Group identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Flag indicating whether an user is an administrator of a group or not.</returns>
        bool IsGroupAdmin(int groupId, int userId);

        /// <summary>
        /// Gets groups that the user is enrolled in.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Groups that the user is enrolled in.</returns>
        List<GroupInfo> GetGroupsForUser(int userId);

        /// <summary>
        /// Gets smart groups that the user is enrolled in.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Smart Groups that the user is enrolled in.</returns>
        List<GroupInfo> GetSmartGroupsForUser(int userId);

        /// <summary>
        /// Gets admin managed and self sign up courses assigned to specified Groups.
        /// </summary>
        /// <param name="groupIds">The group identifier hashset.</param>
        /// <returns>Hashset of courses in specified group</returns>
        HashSet<int> GetAdminEnrollSelfEnrollCoursesAssignedToGroups(HashSet<int> groupIds);

        /// <summary>
        /// Gets admin managed and self sign up courses assigned to specified Groups.
        /// </summary>
        /// <param name="groupIds">The group identifier hashset.</param>
        /// <returns>Hashset of courses in specified group</returns>
        Dictionary<int, List<int>> GetNonAutoEnrollCoursesAssignedToGroups(HashSet<int> groupIds);

        /// <summary>
        /// Deletes specified user from specified groups.
        /// </summary>
        /// <param name="groupIds">The group indentifier hashset.</param>
        /// <param name="userId">The user identifier.</param>
        void DeleteUserFromGroups(HashSet<int> groupIds, int userId);

        /// <summary>
        /// Get organization identifier of group.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <returns>The organization identifier of the group.</returns>
        int GetGroupOrganizationId(int groupId);

        /// <summary>
        /// Gets group rules corresponding to group Id.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <returns>The group rules string.</returns>
        string GetGroupRules(int groupId);

        /// <summary>
        /// Gets list of rule based groups.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <returns>Returns list of rule based groups in the system.</returns>
        List<GroupInfo> GetAllRuleBasedGroups(int orgId);

        /// <summary>
        /// Creates a group
        /// </summary>
        /// <param name="name">Group Name.</param>
        /// <param name="adminEmail">Admin email address.</param>
        /// <param name="description">Group Description.</param>
        /// <param name="creatorId">User Id of Creator of Group.</param>
        /// <param name="orgId">Organization Id.</param>
        /// <returns>Group Added.</returns>
        GroupInfo AddGroup(string name, string adminEmail, string description, int creatorId, int orgId);

        /// <summary>
        /// Associates rules with a group.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <param name="rules">Rules JSON string.</param>
        void UpdateRulesInGroup(int groupId, string rules);

        /// <summary>
        /// Adds users to group.
        /// </summary>
        /// <param name="loggedInId">The Id of currently logged in user.</param>
        /// <param name="userIds">The string of concatenated user Ids.</param>
        /// <param name="groupId">The Group Id.</param>
        void AddUsersToGroup(int loggedInId, string userIds, int groupId);

        /// <summary>
        /// Imports users into system and group.
        /// </summary>
        /// <param name="loggedInId">The Id of currently logged in user.</param>
        /// <param name="input">The XML user string.</param>
        /// <param name="groupId">The Group Id.</param>
        /// <param name="orgId">The Organization Id.</param>
        void ImportUsersIntoGroup(int loggedInId, string input, int groupId, int orgId = 1);

        /// <summary>
        /// Imports a single user into multiple group(s).
        /// </summary>
        /// <param name="loggedInId">The Id of currently logged in user.</param>
        /// <param name="groupIds">The concatenated string of user ids.</param>
        /// <param name="userId">The User Id.</param>
        void ImportUserIntoGroups(int loggedInId, string groupIds, int userId);

        /// <summary>
        /// Adds courses to group.
        /// </summary>
        /// <param name="loggedInId">The Id of currently logged in user.</param>
        /// <param name="coursePriorities">The XML string of course Id and priority mapping.</param>
        /// <param name="groupId">The Group Id.</param>
        void AddCourseGroupMapping(int loggedInId, string coursePriorities, int groupId);

        /// <summary>
        /// Adds courses to group.
        /// </summary>
        /// <param name="loggedInId">The Id of currently logged in user.</param>
        /// <param name="courseIds">The string of concatenated course Ids.</param>
        /// <param name="groupId">The Group Id.</param>
        void AssignCoursesToGroupUsers(int loggedInId, string courseIds, int groupId);

        /// <summary>
        /// Adds the courses to restrictedCourseGroup.
        /// </summary>
        /// <param name="loggedInId">The Id of currently logged in user.</param>
        /// <param name="courseIds">The list of course Ids.</param>
        /// <param name="groupId">The Group Id.</param>
        void AddCoursesToRestrictedCourseGroup(int loggedInId, List<int> courseIds, int groupId);

        /// <summary>
        /// Adds group admin.
        /// </summary>
        /// <param name="adminEmail">The Admin's Email Id.</param>
        /// <param name="groupId">The Group Id.</param>
        /// <param name="loggedInId">The Id of currently logged in user.</param>
        void AddGroupAdmin(string adminEmail, int groupId, int loggedInId);

        /// <summary>
        /// Gets total number of users in group.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <returns>The total number of users in group.</returns>
        int GetTotalUsersInGroup(int groupId);

        /// <summary>
        /// Gets Learner Performance Grid of specified Group in batches.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <param name="firstRowIndex">The first row index.</param>
        /// <param name="pageSize">The page size.</param>
        /// <param name="searchTerm">The Search Query.</param>
        /// <returns>Learner Performance Grid of specified group in batches.</returns>
        List<UserInfo> GetGroupLearnerPerformanceGrid(int groupId, int firstRowIndex, int pageSize, string searchTerm = null);

        /// <summary>
        /// Gets Learner Performance Grid of specified Group and Course in batches.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <param name="courseId">The course Id.</param>
        /// <param name="firstRowIndex">The first row index.</param>
        /// <param name="pageSize">The page size.</param>
        /// <param name="searchTerm">The Search Query.</param>
        /// <returns>Learner Performance Grid of specified group and course in batches and Analytics.</returns>
        GroupCourseUserAnalytics GetGroupLearnerPerformanceGridInCourse(int groupId, int courseId, int firstRowIndex, int pageSize, string searchTerm = null);

        /// <summary>
        /// Gets batch of users in specified Group.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <returns>List of users in specified group</returns>
        List<int> GetUsersInGroup(int groupId);

        /// <summary>
        /// Gets batch of users in specified Group.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <param name="skip">Number of elements skipped.</param>
        /// <param name="take">Number of elements taken.</param>
        /// <returns>List of batch of users in specified group</returns>
        List<int> GetUsersInGroup(int groupId, int skip, int take);

        /// <summary>
        /// Gets batch of users in specified Group.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <param name="firstUserID">First User ID.</param>
        /// <param name="lastUserID">Last User ID.</param>
        /// <returns>List of batch of users in specified group</returns>
        List<int> GetUsersBatchInGroup(int groupId, int firstUserID, int lastUserID);

        /// <summary>
        /// Gets all categories in group.
        /// </summary>
        /// <param name="groupId">The Group Id.</param>
        /// <returns>List of CategoryInfo</returns>
        List<CategoryLocalizedInfo> GetCategoriesInGroup(int groupId);

        /// <summary>
        /// Gets courses in specified Group.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <returns>List of courses in specified group</returns>
        List<CourseInfo> GetCoursesInGroup(int groupId);

        /// <summary>
        /// Get admins of a Group.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <returns>List of Admins Of group</returns>
        List<GroupAdminInfo> GetAdminsOfGroup(int groupId);

        /// <summary>
        /// Gets list of groups for an admin.
        /// </summary>
        /// <param name="adminId">The admin Id.</param>
        /// <param name="isSuperAdministrator">Boolean value defining whether the user is Super Administrator</param>
        /// <returns>List of Groups associated to the admin</returns>
        List<GroupInfo> GetGroupsBelongingToAdmin(int adminId, bool isSuperAdministrator);

        /// <summary>
        /// Gets list of groups for an admin based on search term.
        /// </summary>
        /// <param name="adminId">The admin Id.</param>
        /// <param name="isSuperAdministrator">Boolean value defining whether the user is Super Administrator</param>
        /// <param name="searchTerm">The Search Query.</param>
        Task<List<spSearchGroups_Result>> SearchGroupsAsync(int adminId, bool isSuperAdministrator, string searchTerm);

        /// <summary>
        /// Edits Group Details.
        /// </summary>
        /// <param name="name">The group name.</param>
        /// <param name="description">The description.</param>
        /// <param name="groupId">The id of group.</param>
        /// <param name="orgId">The org identifier.</param>
        void EditGroupDetails(string name, string description, int groupId, int orgId);

        /// <summary>
        /// Deletes specified group.
        /// </summary>
        /// <param name="groupId">The Group Id.</param>
        /// <param name="isSuperAdministrator">Boolean value defining whether the user is Super Administrator</param>
        Task DeleteGroupAsync(int groupId, bool isSuperAdministrator);

        /// <summary>
        /// Deletes users from specified group.
        /// </summary>
        /// <param name="userIdList">The List of GroupIds.</param>
        /// <param name="groupId">The Group Id.</param>
        void DeleteUsersInGroup(List<int> userIdList, int groupId);

        /// <summary>
        /// Deletes courses from specified group.
        /// </summary>
        /// <param name="courseIdList">The List of CourseIds.</param>
        /// <param name="groupId">The Group Id.</param>
        void DeleteCoursesInGroup(List<int> courseIdList, int groupId);

        /// <summary>
        /// Deletes courses from restricted course group.
        /// </summary>
        /// <param name="courseIdList">The List of CourseIds.</param>
        /// <param name="groupId">The Group Id.</param>
        void DeleteCoursesFromRestrictedCourseGroup(List<int> courseIdList, int groupId);

        /// <summary>
        /// Deletes group admin.
        /// </summary>
        /// <param name="adminId">The Admin's User Id.</param>
        /// <param name="groupId">The Group Id.</param>
        /// <returns> True, if the admin is mapped to another existing group, false otherwise.</returns>
        bool DeleteGroupAdmin(int adminId, int groupId);

        /// <summary>
        /// Gets the groups created by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of group names</returns>
        List<GroupInfo> GetGroupsCreatedByUser(int userId);

        /// <summary>
        /// Gets the group users added by this user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of GroupInfo</returns>
        List<GroupInfo> GetGroupUsersAddedByThisUser(int userId);

        /// <summary>
        /// If the restrictedGroupCourse flag is enabled, then select only those courses from <paramref name="courseIds"/>
        /// which are present in restrictedCourseGroup table and the courses for which the user is added as an admin. This is
        /// done to select only allowed courses for the user.
        /// Else return the same <paramref name="courseIds"/>
        /// </summary>
        /// <param name="courseIds">The course ids.</param>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="roles">The role of the user.</param>
        /// <returns>The list of course ids.</returns>
        List<int> FilterCoursesInCourseIds(List<int> courseIds, int groupId, string userId, HashSet<string> roles);

        /// <summary>
        /// Copy Group course information from CourseGroup table to RestrictedCourseGroup table
        /// This method is in place to maintain consistency.
        /// When the "Restricted Course Assignment Access" is enabled from UI, 
        /// we also want to copy courses from CourseGroup to RestrictedCourseGroup, 
        /// so that at least the courses that are initially allowed, remains enabled.
        /// </summary>
        /// <param name="userId">User id to log who enables the flag to restrict course flag</param>
        void CopyCourseFromCourseGroupToRestrictedCourseGroup(int userId);

        /// <summary>
        /// Given group identifier and a list of course identifiers, return the list of courses, which are assigned to the group
        /// </summary>
        /// <param name="groupId">Group identifier.</param>
        /// <param name="courseIds">List of Course identifiers.</param>
        /// <returns>The list of assigned course identifiers.</returns>
        IEnumerable<int> GetAssignedCourses(int groupId, List<int> courseIds);

        /// <summary>
        /// Gets max priorities of courses assigned to the specified user via groups
        /// </summary>
        /// <param name="userId">The users identifier</param>
        Task<Dictionary<int, int>> GetCoursePrioritiesForUserAsync(int userId);

        /// <summary>
        /// Remove course entries from 'CourseGroup' table
        /// for all the courses identified by 'courseIds'.
        /// </summary>
        /// <param name="courseIds">Courses to be removed.</param>
        Task DeleteAsync(List<int> courseIds);

        /// <summary>
        /// Get number of instances, where course and group's organization do not match and 
        /// neither the group is not in default Organization nor the course is in default Organization
        /// </summary>
        Task<int> GetGroupCourseOrgMismatchCountAsync();

        /// <summary>
        /// Get number of instances, where user and group's organization do not match and 
        /// the group is not in default Organization
        /// </summary>
        Task<int> GetGroupUserOrgMismatchCountAsync();
    }
}
