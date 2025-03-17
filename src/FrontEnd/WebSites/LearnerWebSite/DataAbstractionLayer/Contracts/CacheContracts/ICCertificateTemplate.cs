// ***********************************************************************
// <copyright file="ICCertificateTemplate.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts
{
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface ICCertificateTemplate
    /// </summary>
    public interface ICCertificateTemplate
    {
        /// <summary>
        /// Get Certificate Template Metadata from cache.
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <returns>The template data corresponding to the template Id</returns>
        CertificateTemplate GetTemplate(int templateId);

        /// <summary>
        /// Set certificate template in cache.
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <param name="templateData">The template data <see cref="CertificateTemplate"/></param>
        void SetTemplate(int templateId, CertificateTemplate templateData);

        /// <summary>
        /// Remove a certificate template from cache.
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        void RemoveTemplate(int templateId);

        /// <summary>
        /// Get Certificate Template binary data from cache.
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <returns>The template binary data corresponding to the template Id</returns>
        byte[] GetTemplateBinaryData(int templateId);

        /// <summary>
        /// Set certificate template binary data in cache.
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <param name="templateData">The template binary data <see cref="CertificateTemplate"/></param>
        void SetTemplateBinaryData(int templateId, byte[] templateData);

        /// <summary>
        /// Remove a certificate template binary data from cache.
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        void RemoveTemplateBinaryData(int templateId);
    }
}