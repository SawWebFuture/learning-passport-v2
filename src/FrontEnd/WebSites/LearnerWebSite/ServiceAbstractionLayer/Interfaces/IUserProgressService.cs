// <copyright file="IUserProgressService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Operations interface for user course progress management
    /// </summary>
    public interface IUserProgressService
    {
        /// <summary>
        /// The Certificate URL is generated if the course has a certificate
        /// and the certificate eligibility criteria is met.
        /// The certificate eligibility criteria are:
        /// 1. Course completion
        /// 2. Certificate quiz
        /// 3. Course completion and certificate quiz
        /// </summary>
        /// <param name="user">User object</param>
        /// <param name="courseId">Course Id</param>
        /// <param name="currentLanguageCode">Cuttently active language</param>
        /// <param name="logCourseCompletion">log course completion?</param>
        /// <param name="hasExam">if set to <c>true</c> [has exam].</param>
        /// <param name="additionalParamas">Additional parameters required to send events.</param>
        /// <param name="sendEvent">if set to <c>true</c> [send event].</param>
        /// <returns>Learner Course Certificate</returns>
        Task<LearnerCourseCertificate> EnsureCompletionAndGetCertificateIfApplicableAsync(MlxUser user, int courseId, string currentLanguageCode, bool logCourseCompletion, bool hasExam = false, Dictionary<string, object> additionalParamas = null, bool sendEvent = true);
    }
}
