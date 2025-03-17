// ***********************************************************************
// <copyright file="ILearningPathLearnerServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Models;

    /// <summary>
    /// Interface for Learning path admin Service.
    /// </summary>
    public interface ILearningPathLearnerServiceInternal
    {
        /// <summary>
        /// Get courses assigned to a learning path.
        /// </summary>
        /// <param name="currentUser">Current User object.</param>
        /// <param name="learningPathId">Learning path Id</param>
        /// <param name="contentLanguage">Content language</param>
        /// <returns>List of Courses assigned to the user through the specified learning path along with learning path information and content language.</returns>
        Task<LearningPathResponseEntity> GetLearningPathCoursesAsync(MlxUser currentUser, int learningPathId, string contentLanguage);

        /// <summary>
        /// The Certificate URL is generated for all the learning paths that contain the course with courseID and have been marked as completed.
        /// </summary>
        /// <param name="userId">User identifier</param>
        /// <param name="emailAddress">User email address</param>
        /// <param name="courseId">Course Id</param>
        /// <param name="currentLanguageCode">Currently active language</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        Task EnsureCompletionAndUpdateAllCertificatesApplicableAsync(int userId, string emailAddress, int courseId, string currentLanguageCode, int? connectionTimeout = null);

        /// <summary>
        /// Generates Certificate URL if the Learning Path has a certificate and Learning Path is completed.
        /// </summary>
        /// <param name="userId">User identifier</param>
        /// <param name="emailAddress">User email address</param>
        /// <param name="learningPathId">Learning Path Identifier</param>
        /// <param name="currentLanguageCode">Currently active language</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <returns>Learning Path User Certificate</returns>
        Task<LearningPathUserCertificate> EnsureAndGetCertificateIfApplicableAsync(int userId, string emailAddress, int learningPathId, string currentLanguageCode, int? connectionTimeout = null);

        /// <summary>
        /// Get the LearningPathUserCertificate details
        /// </summary>
        /// <param name="userId">User identifier</param>
        /// <param name="learningPathId">Learning Path Identifier</param>
        /// <param name="currentLanguageCode">Currently active language</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <returns>Learning Path User Certificate</returns>
        Task<LearningPathUserCertificate> GetLearningPathUserCertificateAsync(int userId, int learningPathId, string currentLanguageCode, int? connectionTimeout = null);

        /// <summary>
        /// Generates Certificate URL if the Learning Path has a certificate and Learning Path is completed.
        /// </summary>
        /// <param name="userId">User identifier</param>
        /// <param name="userContact">User contact</param>
        /// <param name="learningPathId">Learning Path Identifier</param>
        /// <param name="learningPathUserCertificate">LearningPathUserCertificate object</param>
        /// <param name="currentLanguageCode">Currently active language</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        Task EnsureCertificateIfApplicableAsync(int userId, string userContact, int learningPathId, LearningPathUserCertificate learningPathUserCertificate, string currentLanguageCode, int? connectionTimeout = null);
    }
}