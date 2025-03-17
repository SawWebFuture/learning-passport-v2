// ***********************************************************************
// <copyright file="SqlCertificateTemplate.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Core.Objects;
    using System.Globalization;
    using System.Linq;
    using System.Net;

    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// SQL Implementation for CertificateTemplates table
    /// </summary>
    public class SqlCertificateTemplate : SqlCommonTask, IDBCertificateTemplate
    {
        /// <summary>
        /// Instance of IDataAccessFactory.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlCertificateTemplate" /> class.
        /// </summary>
        /// <param name="dataAccessFactory">The data access factory.</param>
        public SqlCertificateTemplate(IDataAccessFactory dataAccessFactory)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.Init(null);
        }

        /// <summary>
        /// Gets all certificate templates
        /// </summary>
        /// <returns>Enumerator of all certificate templates</returns>
        public IEnumerable<CertificateTemplate> GetAllTemplates()
        {
            IEnumerable<CertificateTemplate> templateList = this.DbContext.CertificateTemplates.Where(t => t.TemplateId != Constants.DefaultCertificateTemplateId)
                                                                .AsEnumerable()
                                                                .Select(t => new CertificateTemplate
                                                                {
                                                                    TemplateId = t.TemplateId,
                                                                    Name = t.Name,
                                                                    TemplateUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(t.TemplateUrl),
                                                                    Language = t.Language,
                                                                    TemplateString = t.TemplateString,
                                                                    UseTemplateString = t.UseTemplateString
                                                                });

            return templateList;
        }

        /// <summary>
        /// Get Certificate Template data
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <returns>The certificate template data corresponding to template identifier</returns>
        public CertificateTemplate GetTemplate(int templateId)
        {
            var template = this.DbContext.CertificateTemplates.Where(t => t.TemplateId == templateId)
                                                              .AsEnumerable()
                                                              .Select(t => new CertificateTemplate
                                                              {
                                                                  TemplateId = t.TemplateId,
                                                                  Name = t.Name,
                                                                  TemplateUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(t.TemplateUrl),
                                                                  Language = t.Language,
                                                                  TemplateString = t.TemplateString,
                                                                  UseTemplateString = t.UseTemplateString
                                                              }).FirstOrDefault();

            return template;
        }

        /// <summary>
        /// Checks whether there exists a certificate template with given identifier
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <returns>Whether a template exists with given identifier</returns>
        public bool IsValidTemplate(int templateId)
        {
            return this.DbContext.CertificateTemplates.Any(t => t.TemplateId == templateId);
        }

        /// <summary>
        /// Add a new certificate template
        /// </summary>
        /// <param name="templateData">The template data <see cref="CertificateTemplate"/></param>
        /// <returns>The template identifier of the newly created template</returns>
        public int AddTemplate(CertificateTemplate templateData)
        {
            ObjectParameter errorCodeParam = new ObjectParameter("errorCode", typeof(int));
            ObjectParameter templateIdParam = new ObjectParameter("templateId", -1);

            // Store content urls in relative format
            templateData.TemplateUrl = ContentDeliveryHelper.GetRelativeContentUrl(templateData.TemplateUrl);

            this.DbContext.spAddUpdateCertificateTemplate(templateData.Name, templateData.TemplateUrl, templateData.Language, templateData.TemplateString, templateData.UseTemplateString, errorCodeParam, templateIdParam);
            int errorCode = errorCodeParam != null ? (int)errorCodeParam.Value : ErrorResourceCode.ErrorCertificateTemplateGeneric;

            if (errorCode == ErrorResourceCode.ErrorUniqueTemplateNameViolation)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Conflict,
                    code: ErrorCode.Conflict.ToString(),
                    message: ErrorResource.ErrorUniqueTemplateNameViolation);
            }

            return Convert.ToInt32(templateIdParam.Value, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Update a certificate template
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <param name="templateData">The template data <see cref="CertificateTemplate"/></param>        
        public void UpdateTemplate(int templateId, CertificateTemplate templateData)
        {
            ObjectParameter errorCodeParam = new ObjectParameter("errorCode", typeof(int));
            ObjectParameter templateIdParam = new ObjectParameter("templateId", templateId);

            // Store content urls in relative format
            templateData.TemplateUrl = ContentDeliveryHelper.GetRelativeContentUrl(templateData.TemplateUrl);

            this.DbContext.spAddUpdateCertificateTemplate(templateData.Name, templateData.TemplateUrl, templateData.Language, templateData.TemplateString, templateData.UseTemplateString, errorCodeParam, templateIdParam);
            int errorCode = errorCodeParam != null ? (int)errorCodeParam.Value : ErrorResourceCode.ErrorCertificateTemplateGeneric;

            if (errorCode == ErrorResourceCode.ErrorUniqueTemplateNameViolation)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Conflict,
                    code: ErrorCode.Conflict.ToString(),
                    message: ErrorResource.ErrorUniqueTemplateNameViolation);
            }
        }

        /// <summary>
        /// Delete a certificate template
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <param name="userId">The user identifier.</param>
        public void DeleteTemplate(int templateId, int userId)
        {
            CertificateTemplates templateForDeletion = this.DbContext.CertificateTemplates.SingleOrDefault(t => t.TemplateId == templateId);

            this.DbContext.CertificateTemplates.Remove(templateForDeletion);
            this.DbContext.SaveChanges();
                
            var auditLog = this.GetAuditLogObject(userId, 0, "Delete Certificate Template", "TemplateId", Convert.ToString(templateId), "Template Name", templateForDeletion.Name);
            this.dataAccessFactory.GetAuditLogInstance().InsertAuditLog(auditLog);
        }
    }
}
