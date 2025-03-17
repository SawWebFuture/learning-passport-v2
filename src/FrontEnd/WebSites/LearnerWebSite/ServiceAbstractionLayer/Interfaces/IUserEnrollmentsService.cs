// <copyright file="IUserEnrollmentsService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Threading.Tasks;

    /// <summary>
    /// Operations interface for user course enrollments
    /// </summary>
    public interface IUserEnrollmentsService
    {
        /// <summary>
        /// Removes the course enrollment for the specified userId
        /// </summary>
        /// <param name="courseId">The course identifier</param>
        /// <param name="userId">The userId to remove enrollment from the given course</param>
        /// <param name="currentContextUserId">The userId of the caller</param>
        Task RemoveUserCourseEnrollmentAsync(int courseId, int userId, int currentContextUserId);

        /// <summary>
        /// Removes the learning path enrollment for the specified userId
        /// </summary>
        /// <param name="learningPathId">The learning path identifier identifier</param>
        /// <param name="userId">The userId to remove enrollment from the given course</param>
        /// <param name="currentContextUserId">The userId of the caller</param>
        Task RemoveUserLearningPathEnrollmentAsync(int learningPathId, int userId, int currentContextUserId);

        /// <summary>
        /// Self-enrolls the user to the specified course
        /// </summary>
        /// <param name="userId">The user identifier</param>
        /// <param name="courseId">The course identifier</param>        
        Task SelfEnrollmentToCourseAsync(int userId, int courseId);

        /// <summary>
        /// Checks whether the user initiating the operation is a learning path admin
        /// and has administrative rights on the specified learning path
        /// </summary>
        /// <param name="learningPathId">The learning path identifier</param>
        /// <param name="currentContextUserId">The identifier of user initiating the operation.</param>
        Task<bool> IsAuthorizedForLearningPathOperationsAsync(int learningPathId, int currentContextUserId);
    }
}
