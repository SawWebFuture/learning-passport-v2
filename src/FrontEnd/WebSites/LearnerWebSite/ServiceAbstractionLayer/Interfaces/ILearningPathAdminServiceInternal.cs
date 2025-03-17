// ***********************************************************************
// <copyright file="ILearningPathAdminServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;

    /// <summary>
    /// Interface for Learning path admin Service.
    /// </summary>
    public interface ILearningPathAdminServiceInternal
    {
        /// <summary>
        /// Get list of learning paths for an Administrator.
        /// </summary>
        /// <param name="currentUser"> Current User Object.</param>
        /// <param name="isSuperAdmin"> Flag stating whether the calling user is super administrator or not.</param>
        /// <returns>List of learning paths available for the admininstrator.</returns>
        List<LearningPathMetadataResponseEntity> GetLearningPaths(MlxUser currentUser, bool isSuperAdmin);

        /// <summary>
        /// Get list of learning paths for an Administrator.
        /// </summary>
        /// <param name="currentUser"> Current User Object.</param>
        /// <param name="isSuperAdmin"> Flag stating whether the calling user is super administrator or not.</param>
        /// <returns>List of learning paths available for the admininstrator.</returns>
        List<LearningPathLocalizedUIMetadataResponseEntity> GetLearningPathsV2(MlxUser currentUser, bool isSuperAdmin);

        /// <summary>
        /// Add new learning path.
        /// </summary>
        /// <param name="currentUser"> Current User Object.</param>
        /// <param name="learningPathMetadata">Learning path metadata.</param>
        /// <returns>Identifier for newly created learning path.</returns>
        int AddLearningPath(MlxUser currentUser, LearningPathMetadata learningPathMetadata);

        /// <summary>
        /// Add new learning path.
        /// </summary>
        /// <param name="currentUser"> Current User Object.</param>
        /// <param name="learningPathLocalizedUIMetadata">Learning path metadata.</param>
        /// <returns>Identifier for newly created learning path.</returns>
        int AddLearningPathV2(MlxUser currentUser, LearningPathLocalizedUIMetadata learningPathLocalizedUIMetadata);

        /// <summary>
        /// Gets the list of administrators for a learning path.
        /// </summary>
        /// <param name="currentUser"> Current User Object.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="version">The API version.</param>
        /// <returns>List of administrators for a learning path.</returns>
        List<LearningPathAdministrator> GetLearningPathAdministrators(MlxUser currentUser, int learningPathId, string version = null);

        /// <summary>
        /// Add a list of administrators for a learning path.
        /// </summary>
        /// <param name="currentUser"> Current User Object.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="adminContacts">The list of administrator contacts.</param>
        Task AddLearningPathAdministratorsAsync(MlxUser currentUser, int learningPathId, ContactsDataHolder adminContacts);

        /// <summary>
        /// Delete a list of administrators for a learning path.
        /// </summary>
        /// <param name="currentUser"> Current User Object.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="adminContacts">The list of admin contacts.</param>
        Task RemoveLearningPathAdministratorsAsync(MlxUser currentUser, int learningPathId, ContactsDataHolder adminContacts);

        /// <summary>
        /// Delete an administrator for a learning path.
        /// </summary>
        /// <param name="currentUser"> Current User Object.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="adminUserId">The user Id of the admin.</param>
        Task RemoveLearningPathAdministratorAsync(MlxUser currentUser, int learningPathId, int adminUserId);

        /// <summary>
        /// Update learning path metadata.
        /// </summary>
        /// <param name="currentUser"> Current User Object.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="learningPathMetadata">Learning path metadata.</param>
        void UpdateLearningPathMetadata(MlxUser currentUser, int learningPathId, LearningPathMetadata learningPathMetadata);

        /// <summary>
        /// Update learning path metadata.
        /// </summary>
        /// <param name="currentUser"> Current User Object.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="learningPathLocalizedUIMetadata">Learning path metadata.</param>
        void UpdateLearningPathMetadataV2(MlxUser currentUser, int learningPathId, LearningPathLocalizedUIMetadata learningPathLocalizedUIMetadata);

        /// <summary>
        /// Delete a learning path.
        /// </summary>
        /// <param name="currentUser"> Current User Object.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        void DeleteLearningPath(MlxUser currentUser, int learningPathId);

        /// <summary>
        /// Get courses assigned to a learning path.
        /// </summary>
        /// <param name="currentUser"> Current User Object.</param>
        /// <param name="learningPathId">Learning path Id</param>
        /// <param name="currentLanguageCode">Cureent Language Code</param>
        /// <returns>List of Courses assigned to the learning path.</returns>
        List<LearningPathCourse> GetLearningPathCourses(MlxUser currentUser, int learningPathId, string currentLanguageCode = "");

        /// <summary>
        /// Gets list of assignable learning path to the selected group
        /// and already assigned learner paths to the selected group.
        /// </summary>
        /// <param name="org">Group organization.</param>
        /// <param name="groupId"> Group identifier.</param>
        /// <param name="currentLanguageCode">Current Language Code</param>
        LearningPathGroupAssignmentResponse GetAllAssignableAndAssignedLearningPathsForAGroup(OrganizationDTO org, int groupId, string currentLanguageCode = "");

        /// <summary>
        /// Update courses assigned to a learning path.
        /// </summary>
        /// <param name="currentUser"> Current User Object.</param>
        /// <param name="learningPathId">Learning path Identifier.</param>
        /// <param name="courseMapUpdateRequest">COurse map update request entity.</param>
        Task UpdateLearningPathCoursesAsync(MlxUser currentUser, int learningPathId, LearningPathCourseUpdateRequest courseMapUpdateRequest);

        /// <summary>
        /// Delete a list of administrators for a learning path.
        /// </summary>
        /// <param name="currentUser"> Current User Object.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="userIdList">The list of user identifiers.</param>
        void RemoveLearningPathUsers(MlxUser currentUser, int learningPathId, UserIdDataHolder userIdList);

        /// <summary>
        /// Get the users enrolled for a learning path
        /// </summary>
        /// <param name="currentUser"> Current User Object.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="searchTerm">Search token.</param>
        /// <param name="skip">Number of rows to skip.</param>
        /// <param name="pageSize">Required page size.</param>
        /// <returns>List of Users with total user count.</returns>
        UsersModel GetLearningPathUsers(MlxUser currentUser, int learningPathId, string searchTerm, int skip, int pageSize);

        /// <summary>
        /// Get groups for the learning path
        /// </summary>
        /// <param name="learningPathId">The learning path identifier</param>
        /// <returns>Groups for the learning path</returns>
        Task<List<GroupInfo>> GetLearningPathGroupsAsync(int learningPathId);

        /// <summary>
        /// Delete progress of a user from a learning path
        /// </summary>
        /// <param name="currentUserId">Current User ID.</param>
        /// <param name="learningPathId">The learning path identifier</param>
        /// <param name="userContact">User identifier whose progress is to be deleted</param>
        Task DeleteLearningPathUserProgressAsync(int currentUserId, int learningPathId, ContactsDataHolder userContact);

        /// <summary>
        /// Fetch all categories and courses that can be added to the current learning path.
        /// That ie categories and courses belong to the same organization as the learning path.
        /// Additionally if multi org and global content is switched on, add categories and courses from default organization.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="currentLanguageCode">Current Language Code</param>
        /// <returns>
        /// Model containing Categories and modules
        /// </returns>
        Task<HomeModel> GetCategoriesAndCoursesAsync(int learningPathId, string currentLanguageCode = "");

        /// <summary>
        /// Assigns a learning path to list of users.
        /// </summary>
        /// <param name="learningPath">Learning path identifier.</param>
        /// <param name="users">List of users.</param>
        /// <param name="apiCaller">Api caller.</param>
        /// <param name="isAsync">Flag to indicate whether the operation should be done asynchronously or not. Defaults to true.</param>
        /// <param name="errorLimit">After encountering 'errorLimit' number of errors. Stop processing.</param>
        Task AssignLearningPathToUsersAsync(
            int learningPath,
            List<Mlx.Models.Users.UserDto> users,
            MlxUser apiCaller,
            bool isAsync,
            int errorLimit);
    }
}