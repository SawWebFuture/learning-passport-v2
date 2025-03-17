// ***********************************************************************
// <copyright file="ICertificateTemplate.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL
{
    using System.Collections.Generic;    
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface ICertificateTemplate
    /// </summary>
    public interface ICertificateTemplate
    {
        /// <summary>
        /// Gets the certificate templates
        /// </summary>
        /// <returns>Enumerator of all certificate templates</returns>
        IEnumerable<CertificateTemplate> GetAllTemplates();

        /// <summary>
        /// Get Certificate Template metadata
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <returns>The template data corresponding to the template Id</returns>
        CertificateTemplate GetTemplate(int templateId);

        /// <summary>
        /// Checks whether there exists a certificate template with given identifier
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <returns>Whether a template exists with given identifier</returns>
        bool IsValidTemplate(int templateId);

        /// <summary>
        /// Add a new certificate template
        /// </summary>
        /// <param name="templateData">The template data <see cref="CertificateTemplate"/></param>
        /// <returns>The template identifier of the newly created template</returns>
        int AddTemplate(CertificateTemplate templateData);

        /// <summary>
        /// Update a certificate template
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <param name="templateData">The template data <see cref="CertificateTemplate"/></param>
        void UpdateTemplate(int templateId, CertificateTemplate templateData);

        /// <summary>
        /// Delete a certificate template
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <param name="userId">The user identifier.</param>
        void DeleteTemplate(int templateId, int userId);

        /// <summary>
        /// Get Certificate Template binary data.
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <returns>The template binary data corresponding to the template Id.</returns>
        byte[] GetTemplateBinaryData(int templateId);

        /// <summary>
        /// Set certificate template binary data.
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <param name="templateData">The template binary data.</param>
        void SetTemplateBinaryData(int templateId, byte[] templateData);
    }
}
