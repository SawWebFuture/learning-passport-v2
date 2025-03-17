// <copyright file="CacheCertificateTemplate.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations
{
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Implementation for ICCourse
    /// </summary>
    public class CacheCertificateTemplate : ICCertificateTemplate
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly ICache cacheService;

        /// <summary>
        /// Initializes a new instance of the <see cref="CacheCertificateTemplate"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="cacheService">Cache object by DI</param>
        public CacheCertificateTemplate(ILogger logger, ICache cacheService)
        {
            this.logger = logger;
            this.cacheService = cacheService;
        }

        /// <summary>
        /// Get Certificate Template Metadata from cache.
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <returns>The template data corresponding to the template Id</returns>
        public CertificateTemplate GetTemplate(int templateId)
        {
            return this.cacheService.Get<CertificateTemplate>(logger, this.CertificateTemplateIdKey(CacheConstants.CertificateTemplateDataKeynamePrefix, templateId));
        }

        /// <summary>
        /// Get Certificate Template binary data from cache.
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <returns>The template binary data corresponding to the template Id</returns>
        public byte[] GetTemplateBinaryData(int templateId)
        {
            return this.cacheService.Get<byte[]>(logger, this.CertificateTemplateIdKey(CacheConstants.CertificateTemplateBinaryKeynamePrefix, templateId));
        }

        /// <summary>
        /// Remove a certificate template from cache.
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        public void RemoveTemplate(int templateId)
        {
            this.cacheService.Remove(this.CertificateTemplateIdKey(CacheConstants.CertificateTemplateDataKeynamePrefix, templateId));
        }

        /// <summary>
        /// Remove a certificate template binary data from cache.
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        public void RemoveTemplateBinaryData(int templateId)
        {
            this.cacheService.Remove(this.CertificateTemplateIdKey(CacheConstants.CertificateTemplateBinaryKeynamePrefix, templateId));
        }

        /// <summary>
        /// Set certificate template in cache.
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <param name="templateData">The template data <see cref="CertificateTemplate"/></param>
        public void SetTemplate(int templateId, CertificateTemplate templateData)
        {
            this.cacheService.Add(logger, this.CertificateTemplateIdKey(CacheConstants.CertificateTemplateDataKeynamePrefix, templateId), templateData);
        }

        /// <summary>
        /// Set certificate template binary data in cache.
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <param name="templateData">The template binary data <see cref="CertificateTemplate"/></param>
        public void SetTemplateBinaryData(int templateId, byte[] templateData)
        {
            this.cacheService.Add(logger, this.CertificateTemplateIdKey(CacheConstants.CertificateTemplateBinaryKeynamePrefix, templateId), templateData);
        }

        /// <summary>
        /// Get cache key based on provided certificate template identifier.
        /// </summary>
        /// <param name="cacheKeyPrefix">The prefix to be used in cache key.</param>
        /// <param name="templateId">The certificate template identifier.</param>
        /// <returns>The cache key.</returns>
        private string CertificateTemplateIdKey(string cacheKeyPrefix, int templateId)
        {
            return string.Concat(cacheKeyPrefix, CacheConstants.CacheKeyNameDelimiter, templateId);
        }
    }
}