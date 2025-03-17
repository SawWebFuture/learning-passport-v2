// ***********************************************************************
// <copyright file="ICertificateServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Models;

    /// <summary>
    /// Interface for certificate service
    /// </summary>
    public interface ICertificateServiceInternal
    {
        /// <summary>
        /// Get all certificate templates
        /// </summary>
        /// <returns>List of all certificate template uploaded in the instance</returns>
        List<CertificateTemplate> GetAllTemplates();

        /// <summary>
        /// Get certificate template metadata
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <returns>The certificate template data corresponding to given template Id</returns>
        CertificateTemplate GetTemplate(int templateId);

        /// <summary>
        /// Add a new certificate template
        /// </summary>
        /// <param name="templateData">The template data <see cref="CertificateTemplate"/></param>
        /// <param name="userId">The context user Id</param>
        /// <returns>The template identifier of the newly created template</returns>
        int AddTemplate(CertificateTemplate templateData, int userId);

        /// <summary>
        /// Update a certificate template
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <param name="templateData">The template data <see cref="CertificateTemplate"/></param>
        /// <param name="userId">The context user Id</param>
        void UpdateTemplate(int templateId, CertificateTemplate templateData, int userId);

        /// <summary>
        /// Delete a certificate template
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <param name="userId">The user identifier.</param>
        void DeleteTemplate(int templateId, int userId);

        /// <summary>
        /// Get Preview Certificate
        /// </summary>
        /// <param name="templateData">The template data</param>
        /// <param name="isDefaultCertificatePreview">Flag for whether it is for default certificate preview generation or not</param>
        /// <returns>The preview certificate url</returns>
        Task<string> GetPreviewCertificateAsync(CertificateTemplate templateData, bool isDefaultCertificatePreview = false);

        /// <summary>
        /// Method for creating or updating certificate
        /// The editable fields to be added to the certificate template are present in the CertificateDetailsModel
        /// The CreateCertificate method generates the certificate using the PDFSharp library and stores is locally
        /// If the certificate template has changed (marked by CertificateStatus in LCA) and the CertificateURL is not null, then certificate is regenerated using the same blob name
        /// The certificate is uploaded to azure blob storage and the CertificateURL is updated in the LCA table (for the given user and course) and CertificateStatus is set to 0
        /// </summary>
        /// <param name="userContact">Contact of the user</param>
        /// <param name="courseId">Course Id</param>
        /// <param name="certificateEligibilityCriteria">Certificate eligibility criteria</param>
        /// <param name="currentLearnerProgress">Current Learner progress</param>
        /// <returns>Certificate URL</returns>
        Task<string> GenerateCourseCertificateAsync(string userContact, int courseId, CertificateStatus certificateEligibilityCriteria, LearnerCourseCertificateProgress currentLearnerProgress);

        /// <summary>
        /// Method for creating or updating certificate
        /// The editable fields to be added to the certificate template are present in the CertificateDetailsModel
        /// The CreateCertificate method generates the certificate using the PDFSharp library and stores is locally
        /// If the certificate template has changed (marked by CertificateStatus in LearningPathUserActivity) and the CertificateURL is not null, then certificate is regenerated using the same blob name
        /// The certificate is uploaded to azure blob storage and the CertificateURL is updated in the LearningPathUserActivity table (for the given user and learning path) and CertificateStatus is set to 0
        /// </summary>
        /// <param name="userContact">Contact of the user</param>
        /// <param name="learningPathId">Learning Path identifier</param>
        /// <param name="currentLearningPathUserCertificate">Learning Path User Certificate object</param>
        /// <param name="currentLanguageCode">Language Code</param>
        /// <returns>Certificate URL</returns>
        Task<string> GenerateLearningPathCertificateAsync(string userContact, int learningPathId, LearningPathUserCertificate currentLearningPathUserCertificate, string currentLanguageCode);

        /// <summary>
        /// get all certifcates for a specific user
        /// </summary>
        /// <param name="userId">The user identifier</param>
        /// <param name="currentLanguageCode">Cuttently active language</param>
        /// <returns>All certifcates for a specific user</returns>
        Task<CertificatesResponseModel> GetAllCertificatesAsync(int userId, string currentLanguageCode);

        /// <summary>
        /// Gets count of all user certificates
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <returns>count of all user certificates</returns>
        Task<int> GetAllCertificatesCountAsync(int userId);

        /// <summary>
        /// Mark user's all course and learning Path certificates for regeneration
        /// </summary>
        /// <param name="userId">User Id</param>
        Task MarkAllCertificatesDirtyForUserAsync(int userId);
    }
}
