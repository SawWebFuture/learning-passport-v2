// ***********************************************************************
// <copyright file="ILearnerCourseActivity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface for Learner Course Activity
    /// </summary>
    public interface ILearnerCourseActivity
    {
        /// <summary>
        /// Get learner course activity.
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="courseId">Course Id</param>
        /// <returns>LearnerCourseActivity object</returns>
        LearnerCourseActivity GetLearnerCourseActivity(int userId, int courseId);

        /// <summary>
        /// Gets the learner course certificate.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>Learner Course Certificate</returns>
        Task<LearnerCourseCertificate> GetLearnerCourseCertificateAsync(int userId, int courseId);

        /// <summary>
        /// Update certificate URL.
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="courseId">Course Id</param>
        /// <param name="certificateUrl">Certificate URL</param>
        /// <param name="certificateStatus">Certificate Status</param>
        void UpdateCertificate(int userId, int courseId, string certificateUrl, byte certificateStatus);

        /// <summary>
        /// Update certificate status.
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="courseId">Course Id</param>
        /// <param name="certificateStatus">Certificate Status</param>
        Task UpdateCertificateStatusAsync(int userId, int courseId, byte certificateStatus);

        /// <summary>
        /// Update course completion status
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="completionStatus">Completion status</param>
        void UpdateCourseCompletionStatus(int courseId, byte completionStatus);

        /// <summary>
        /// Get list of course certificates a user has received.
        /// </summary>
        /// <param name="userId">User Identifier.</param>
        /// <returns>List of course certificates a user has received.</returns>
        Task<List<CourseCertificateDTO>> GetAllCourseCertificatesAsync(int userId);

        /// <summary>
        /// Set Certificate status dirty bit for every learners
        /// </summary>
        void MarkLearnerCertificatesDirty();

        /// <summary>
        /// Mark user's all course certificates for regeneration
        /// </summary>
        /// <param name="userId">User ID</param>
        Task MarkCourseCertificatesDirtyForUserAsync(int userId);

        /// <summary>
        /// Gets all courseUsers to process certificates for
        /// </summary>
        /// <param name="limit">Limit</param>
        /// <returns>List of CourseUsers</returns>
        Task<List<CourseUsers>> GetAllCertificatesToProcessAsync(int limit);

        /// <summary>
        /// Marks all course certificates in queue back to regenerate
        /// </summary>
        Task MarkAllCertificatesInQueueBackToRegenerateAsync();

        /// <summary>
        /// Gets count of user course certificates
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <returns>count of user course certificates</returns>
        Task<int> GetCourseCertificatesCountAsync(int userId);
    }
}