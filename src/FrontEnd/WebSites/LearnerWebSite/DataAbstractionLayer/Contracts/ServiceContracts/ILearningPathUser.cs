// ***********************************************************************
// <copyright file="ILearningPathUser.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface ILearningPathUser.
    /// </summary>
    public interface ILearningPathUser
    {
        /// <summary>
        /// Adds list of users to a learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="userContacts">List of user contacts.</param>
        void AddLearningPathUsers(int learningPathId, List<string> userContacts);

        /// <summary>
        /// Adds list of users to a learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="userIds">List of user ids.</param>
        public void AssignLearningPathToUsers(int learningPathId, List<int> userIds);

        /// <summary>
        /// Get number of users in the learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path Identifier.</param>
        /// <returns>Number of users in the learning path.</returns>
        int GetUsersCountInLearningPath(int learningPathId);

        /// <summary>
        /// Get paginated list of users in the learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path Identifier.</param>
        /// <param name="skip">Initial Offset in the list.</param>
        /// <param name="pageSize">Number of users to be fetched.</param>
        /// <returns>Paginated list of users in the learning path.</returns>
        IEnumerable<User> GetLearningPathUsers(int learningPathId, int skip, int pageSize);

        /// <summary>
        /// Search users matching with the search term from the list of users enrolled in a learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path Identifier.</param>
        /// <param name="searchTerm">Search token.</param>
        /// <param name="skip">Initial Offset in the list.</param>
        /// <param name="pageSize">Number of users to be fetched.</param>
        /// <returns>Paginated list of users in the learning path.</returns>
        /// <returns>List of users matching with the search term from the list of users enrolled in a learning path.</returns>
        IEnumerable<User> SearchLearningPathUsers(int learningPathId, string searchTerm, int skip, int pageSize);

        /// <summary>
        /// Remove list of users from a learning path.
        /// </summary>
        /// <param name="learningPathId">Learning path Identifier.</param>
        /// <param name="userIds">List of user identifiers.</param>
        void RemoveLearningPathUsers(int learningPathId, List<int> userIds);

        /// <summary>
        /// Remove user from learning paths.
        /// </summary>
        /// <param name="userId">User Identifier.</param>
        /// <param name="learningPathIds">Hashset of learning path identifiers.</param>
        void RemoveLearningPathsUser(int userId, HashSet<int> learningPathIds);

        /// <summary>
        /// Adds course-user mapping for existing Learning path users.
        /// </summary>
        /// <param name="currentUserId">Current user identifier.</param>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <param name="orgId">The organization identifier.</param>
        /// <param name="courseIdsToBeAdded">List of course identifiers, for which the course mapping needs to be added.</param>
        void AddCourseMappingForLearningPathUsers(int currentUserId, int learningPathId, int orgId, List<int> courseIdsToBeAdded);

        /// <summary>
        /// Gets the learning path user certificate.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <returns>Learning path user Certificate</returns>
        Task<LearningPathUserCertificate> GetLearningPathUserCertificateAsync(int userId, int learningPathId);

        /// <summary>
        /// Gets the learning path user activity
        /// </summary>
        /// <param name="userId">User identifier</param>
        /// <param name="learningPathId">Learning Path identifier</param>
        /// <returns>LearningPathUserActivity object</returns>
        Task<LearningPathUserActivity> GetLearningPathUserActivityAsync(int userId, int learningPathId);

        /// <summary>
        /// Update certificate URL.
        /// </summary>
        /// <param name="userId">User Identifier</param>
        /// <param name="learningPathId">Learning Path Identifier</param>
        /// <param name="certificateUrl">Certificate URL</param>
        /// <param name="certificateStatus">Certificate Status</param>
        Task UpdateCertificateAsync(int userId, int learningPathId, string certificateUrl, byte certificateStatus);

        /// <summary>
        /// Update certificate status
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <param name="learningPathId">LearningPath ID</param>
        /// <param name="certificateStatus">Learner Certificate Status</param>
        Task UpdateCertificateStatusAsync(int userId, int learningPathId, byte certificateStatus);

        /// <summary>
        /// Get list of learning path identifiers in which a user is enrolled.
        /// </summary>
        /// <param name="userId">User Identifier.</param>
        /// <returns>List of learning path identifiers in which a user is enrolled.</returns>
        IEnumerable<int> GetUserLearningPaths(int userId);

        /// <summary>
        /// Get list of learning path certificates a user has received.
        /// </summary>
        /// <param name="userId">User Identifier.</param>
        /// <returns>List of learning path certificates a user has received.</returns>
        Task<List<LearningPathCertificateLocalizedDTO>> GetAllLearningPathCertificatesAsync(int userId);

        /// <summary>
        /// Get number of instances, where Learning Path and user's organization do not match and 
        /// the learning path is not in default Organization
        /// </summary>
        Task<int> GetLearningPathUserOrgMismatchCountAsync();

        /// <summary>
        /// Mark user's all learning path certificates for regeneration
        /// </summary>
        /// <param name="userId">User ID</param>
        Task MarkLearningPathCertificatesDirtyForUserAsync(int userId);

        /// <summary>
        /// Gets all LearningPath Users to process certificates for
        /// </summary>
        /// <param name="limit">Limit</param>
        /// <returns>List of LearningPathUserActivity</returns>
        Task<List<LearningPathUserActivity>> GetAllCertificatesToProcessAsync(int limit);

        /// <summary>
        /// Marks all course certificates in queue back to regenerate
        /// </summary>
        Task MarkAllCertificatesInQueueBackToRegenerateAsync();

        /// <summary>
        /// Gets count of user LP certificates
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <returns>count of user LP certificates</returns>
        Task<int> GetLearningPathCertificatesCountAsync(int userId);
    }
}
