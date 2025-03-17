// <copyright file="CertificateTemplateDataAccessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.DataAccessors
{
    using System.Collections.Generic;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// SQL Implementation for Certificate Template Table
    /// </summary>
    public class CertificateTemplateDataAccessor : ICertificateTemplate
    {
        /// <summary>
        /// Instance of DB CertificateTemplate service
        /// </summary>
        private readonly IDBCertificateTemplate databaseCertificateTemplate;

        /// <summary>
        /// Instance of Cache CertificateTemplate service
        /// </summary>
        private readonly ICCertificateTemplate cacheCertificateTemplate;

        /// <summary>
        /// Initializes a new instance of the <see cref="CertificateTemplateDataAccessor" /> class.
        /// </summary>
        /// <param name="logger">The logger instance.</param>
        /// <param name="dataAccessFactory">The data access factory.</param>
        /// <param name="type">Database type</param>
        public CertificateTemplateDataAccessor(ILogger logger, IDataAccessFactory dataAccessFactory, DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                this.databaseCertificateTemplate = new SqlCertificateTemplate(dataAccessFactory);
            }

            this.cacheCertificateTemplate = new CacheCertificateTemplate(logger, CacheFactory.GetCacheInstance());
        }

        /// <summary>
        /// Gets all certificate templates
        /// </summary>
        /// <returns>Enumerator of all certificate templates</returns>
        public IEnumerable<CertificateTemplate> GetAllTemplates()
        {
            return this.databaseCertificateTemplate.GetAllTemplates();
        }

        /// <summary>
        /// Get Certificate Template Metadata
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <returns>The template data corresponding to the template Id</returns>
        public CertificateTemplate GetTemplate(int templateId)
        {
            CertificateTemplate certificateTemplate = this.cacheCertificateTemplate.GetTemplate(templateId);
            if (certificateTemplate == null)
            {
                certificateTemplate = this.databaseCertificateTemplate.GetTemplate(templateId);
                this.cacheCertificateTemplate.SetTemplate(templateId, certificateTemplate);
            }

            return certificateTemplate;
        }

        /// <summary>
        /// Checks whether there exists a certificate template with given identifier
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <returns>Whether a template exists with given identifier</returns>
        public bool IsValidTemplate(int templateId)
        {
            return this.databaseCertificateTemplate.IsValidTemplate(templateId);
        }

        /// <summary>
        /// Add a new certificate template
        /// </summary>
        /// <param name="templateData">The template data <see cref="CertificateTemplate"/></param>        
        /// <returns>The template identifier of the newly created template</returns>
        public int AddTemplate(CertificateTemplate templateData)
        {
            return this.databaseCertificateTemplate.AddTemplate(templateData);
        }

        /// <summary>
        /// Update a certificate template
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <param name="templateData">The template data <see cref="CertificateTemplate"/></param>
        public void UpdateTemplate(int templateId, CertificateTemplate templateData)
        {
            this.databaseCertificateTemplate.UpdateTemplate(templateId, templateData);
            this.cacheCertificateTemplate.RemoveTemplate(templateId);
            this.cacheCertificateTemplate.RemoveTemplateBinaryData(templateId);
        }

        /// <summary>
        /// Delete a certificate template
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <param name="userId">The user identifier.</param>
        public void DeleteTemplate(int templateId, int userId)
        {
            this.databaseCertificateTemplate.DeleteTemplate(templateId, userId);
            this.cacheCertificateTemplate.RemoveTemplate(templateId);
            this.cacheCertificateTemplate.RemoveTemplateBinaryData(templateId);
        }

        /// <summary>
        /// Get Certificate Template binary data.
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <returns>The template binary data corresponding to the template Id.</returns>
        public byte[] GetTemplateBinaryData(int templateId)
        {
            return this.cacheCertificateTemplate.GetTemplateBinaryData(templateId);
        }

        /// <summary>
        /// Set certificate template binary data.
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <param name="templateData">The template binary data.</param>
        public void SetTemplateBinaryData(int templateId, byte[] templateData)
        {
            this.cacheCertificateTemplate.SetTemplateBinaryData(templateId, templateData);
        }
    }
}