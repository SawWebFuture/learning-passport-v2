// ***********************************************************************
// <copyright file="CertificateServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;
    using System.Web;
    using LocResources;
    using Microsoft.ApplicationInsights;
    using Microsoft.ApplicationInsights.DataContracts;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Contracts;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Offline;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Class Certificate Service Internal
    /// </summary>
    public class CertificateServiceInternal : ICertificateServiceInternal
    {
        /// <summary>
        /// Fetches the list of custom profile field names
        /// </summary>
        /// <returns>List of strings of custom profile field names</returns>
        internal List<string> GetCustomProfileFieldsList()
        {
            IOrganizationConfig organizationConfig = dataAccessFactory.GetOrganizationConfigInstance();
            OrganizationConfig currentOrganizationConfig = organizationConfig.GetOrganizationConfig();

            string customProfileFieldKeysString = currentOrganizationConfig.CustomProfileFields;
            JArray customProfileFieldKeys = JArray.Parse(customProfileFieldKeysString);

            List<string> customProfileFieldsList = new List<string>();

            foreach (JObject customProfileFieldKey in customProfileFieldKeys)
            {
                string customProfileFieldName = customProfileFieldKey.GetValue("Name", StringComparison.OrdinalIgnoreCase)?.Value<string>();
                customProfileFieldsList.Add(customProfileFieldName);
            }

            return customProfileFieldsList;
        }

        /// <summary>
        /// Html template for default certificate text.
        /// </summary>
        private const string DefaultCertificateTextTemplate = @"<div style='line-height:1.9em'>
                                                                    {0}
                                                                    <div style='font-size:1.54em'><b>{1}</b></div>
                                                                    {2}
                                                                    <div><b>{3}</b></div>
                                                                    {4}
                                                                </div>";

        /// <summary>
        /// Primary font family
        /// </summary>
        private const string PrimaryFont = "Segoe UI";

        /// <summary>
        /// Font family for indic scripts 
        /// </summary>
        private const string IndicScriptsFont = "Nirmala UI";

        /// <summary>
        /// Default certificate template
        /// </summary>
        private const string DefaultCertificateTemplate = "DefaultCertificateTemplate.pdf";

        /// <summary>
        /// Certificate logo
        /// </summary>
        private const string CertificateLogo = "certificate_logo_{0}.png";

        /// <summary>
        /// Default logo
        /// </summary>
        private const string DefaultLogoPath = "Content/images/default_logo.png";

        /// <summary>
        /// Certificate template name
        /// </summary>
        private const string CertificateTemplate = "certificate_template_{0}.pdf";

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<CertificateServiceInternal> logger;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Private instance of the injected BlobOperation.
        /// </summary>
        private readonly BlobOperation blobOperation;

        /// <summary>
        /// Private reference of injected IPDFHelper instance.
        /// </summary>
        private readonly IPDFHelper pdfHelper;

        /// <summary>
        /// Instance of SecureAccessHelper
        /// </summary>
        private readonly SecureAccessHelper secureAccessHelper;

        /// <summary>
        /// Org setting Async processor
        /// </summary>
        private readonly OrgSettingSyncAsyncProcess orgSettingSyncAsyncProcess;

        /// <summary>
        /// Instance of IHttpClientFactory
        /// </summary>
        private readonly IHttpClientFactory httpClientFactory;

        /// <summary>
        /// Creates certificate using IronPDF Library
        /// If a custom certificate template is provided in the web.config file as a blob URL, it is used for generating the certificate
        /// If a custom certificate template is not provided, the default certificate template is used for generating the certificate which is stored locally in the code
        /// </summary>
        /// <param name="certificate">Certificate details</param>
        /// <param name="certificateTextString">The string of text that is to be processed and printed on the certificate</param>
        /// <returns>Path of certificate generated</returns>        
        internal string CreateDefaultTemplateString(CertificateDetailsModel certificate, string certificateTextString)
        {
            // Inserting '\n' before and after userName and courseName to later use for splitting certificate string
            var userNameSplitter = "\n" + certificate.UserName + "\n";
            var certificateNameSplitter = "\n" + certificate.CertificateName + "\n";

            // Replace placeholders - username, certificate name, organization name, date and score in the string.
            certificateTextString = string.Format(certificateTextString, userNameSplitter, certificateNameSplitter, certificate.OrganizationName, certificate.CertificateDate, certificate.Score.ToString());

            string[] displayTextList = certificateTextString.Split('\n');
            return string.Format(DefaultCertificateTextTemplate, displayTextList);
        }

        /// <summary>
        /// Gets replacement for a placeholder
        /// </summary>
        /// <param name="placeholder">The placeholder string</param>
        /// <param name="language">The certificate language</param>
        /// <param name="currentUser">The user data. It is equal to null when fetching preview</param>
        /// <param name="currentCourse">The course data. It is equal to null when fetching preview or when NOT fetching certificate for a course</param>
        /// <param name="currentLearnerProgress">The learner course activity data</param>
        /// <param name="currentLearningPath">The learning path data. It is equal to null when fetching preview or when NOT fetching certificate for a learning path</param>
        /// <param name="currentLearningPathUserProgress">The learning path user activity data</param>
        /// <param name="organizationSetting">The organization settings</param>
        /// <param name="customProfileFieldNames">The organization customProfileField names.</param>
        /// <param name="customProfileFields">The organization customProfileFields</param>
        /// <param name="showPreview">Value indicating whether Certificate is being previewed</param>
        /// <param name="currentLanguageCode">The language code for the current request context</param>
        /// <returns>The replacement string for the placeholder</returns>
        internal string GetPlaceholderReplacement(
            string placeholder,
            string language,
            MLXUser currentUser,
            CourseDTO currentCourse,
            LearnerCourseCertificateProgress currentLearnerProgress,
            LearningPath currentLearningPath,
            LearningPathUserCertificate currentLearningPathUserProgress,
            OrganizationSetting organizationSetting,
            List<string> customProfileFieldNames,
            List<ProfileField> customProfileFields,
            bool showPreview,
            string currentLanguageCode)
        {
            string prefix = string.Empty;
            string fieldName;

            // To check if placeholder has a prefix
            string[] placeholderParts = placeholder.Split(':');

            // If it has a prefix
            if (placeholderParts.Length > 1)
            {
                prefix = placeholderParts[0];
                fieldName = placeholderParts[1];
            }
            else
            {
                fieldName = placeholderParts[0];
            }

            fieldName = fieldName.Trim();

            // In case of preview, placeholders of standard fields are replaced with sample values.
            // Validity is checked and sample placeholder value is returned for standard fields.
            // Custom profile fields are returned without "FIELD:" prefix
            if (showPreview)
            {
                string fieldValue = CheckValidPlaceholderAndGetSampleValue(placeholder, language, customProfileFieldNames);
                if (!string.IsNullOrWhiteSpace(fieldValue))
                {
                    return fieldValue;
                }
                else
                {
                    return string.Empty;
                }
            }

            string placeholderReplacement = prefix.ToUpper() switch
            {
                "FIELD" => GetCustomProfileFieldValue(fieldName, currentUser, customProfileFields),
                _ => GetStandardFieldValue(fieldName, language, currentUser, currentCourse, currentLearnerProgress, currentLearningPath, currentLearningPathUserProgress, organizationSetting, currentLanguageCode),
            };
            return placeholderReplacement;
        }

        /// <summary>
        /// Checks whether a placeholder is valid and gets sample value for the placeholder
        /// </summary>
        /// <param name="placeholder">The placeholder string</param>
        /// <param name="language">Language of the placeholder</param>
        /// <param name="customProfileFieldNames">Custom profile field names.</param>
        /// <returns>Sample placeholder value. Null if placeholder is invalid.</returns>
        internal string CheckValidPlaceholderAndGetSampleValue(string placeholder, string language, List<string> customProfileFieldNames)
        {
            IOrganization organizationDAO = this.dataAccessFactory.GetOrganizationInstance();
            OrganizationSetting organizationSetting = organizationDAO.GetOrganizationSettings(Constants.DefaultOrganizationId);

            Dictionary<string, string> standardPlaceholders = new Dictionary<string, string>
            {
                { Constants.FirstNamePlaceholder, Constants.FirstNamePlaceholderSampleText },
                { Constants.LastNamePlaceholder, Constants.LastNamePlaceholderSampleText },
                { Constants.UniqueIdentityPlaceholder, Constants.UniqueIdentityPlaceholderSampleText },
                { Constants.CourseNamePlaceholder, Constants.CourseNamePlaceholderSampleText },
                { Constants.AverageExamScorePlaceholder, Constants.ExamScorePlaceholderSampleText },
                { Constants.MaximumExamScorePlaceholder, Constants.ExamScorePlaceholderSampleText },
                { Constants.CourseCompletionDatePlaceholder, DateTime.UtcNow.ToString(Constants.CertificateDataFormat, new CultureInfo(language)) },
                { Constants.LearningPathNamePlaceholder, Constants.LearningPathNamePlaceholderSampleText },
                { Constants.LearningPathCompletionDatePlaceholder, DateTime.UtcNow.ToString(Constants.CertificateDataFormat, new CultureInfo(language)) },
                { Constants.InstanceNamePlaceholder, HttpUtility.HtmlDecode(organizationSetting.AppTitle) }
            };

            // To check if placeholder has a prefix
            string[] placeholderParts = placeholder.Split(':');

            // If it has a prefix
            if (placeholderParts.Length > 1)
            {
                string fieldName = placeholderParts[1];
                string prefix = placeholderParts[0];
                fieldName = fieldName.Trim();

                switch (prefix.ToUpper())
                {
                    case "FIELD":
                        if (customProfileFieldNames.Contains(fieldName))
                        {
                            return fieldName;
                        }

                        break;

                    default: return null;
                }
            }
            else
            {
                string fieldName = placeholderParts[0];
                fieldName = fieldName.Trim();

                // Allow case insensitivity for standard placeholders
                fieldName = fieldName.ToUpper();
                if (standardPlaceholders.ContainsKey(fieldName))
                {
                    return standardPlaceholders[fieldName];
                }
            }

            return null;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CertificateServiceInternal"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of IDataAcessFactory.</param>
        /// <param name="blobOperation">Instance of BlobOperation.</param>
        /// <param name="pdfHelper">Instance of IPDFHelper.</param>
        /// <param name="secureAccessHelper"> Secure Access Helper</param>
        /// <param name="orgSettingSyncAsyncProcess">Org settings sync process</param>
        /// <param name="httpClientFactory">http client factory</param>
        public CertificateServiceInternal(
            ILogger<CertificateServiceInternal> logger,
            IDataAccessFactory dataAccessFactory,
            BlobOperation blobOperation,
            IPDFHelper pdfHelper,
            SecureAccessHelper secureAccessHelper,
            OrgSettingSyncAsyncProcess orgSettingSyncAsyncProcess,
            IHttpClientFactory httpClientFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.blobOperation = blobOperation;
            this.pdfHelper = pdfHelper;
            this.secureAccessHelper = secureAccessHelper;
            this.orgSettingSyncAsyncProcess = orgSettingSyncAsyncProcess;
            this.httpClientFactory = httpClientFactory;
        }

        #region Public

        /// <summary>
        /// Get all certificate templates
        /// </summary>
        /// <returns>List of Certificate Templates for the Organization</returns>
        public List<CertificateTemplate> GetAllTemplates()
        {
            ICertificateTemplate certificateTemplateDAO = dataAccessFactory.GetCertificateTemplateInstance();
            List<CertificateTemplate> templateList = new List<CertificateTemplate>();
            templateList.AddRange(certificateTemplateDAO.GetAllTemplates());

            foreach (CertificateTemplate template in templateList)
            {
                if (template != null && !string.IsNullOrWhiteSpace(template.TemplateUrl))
                {
                    template.TemplateUrl = secureAccessHelper.GetBlobSasUri(template.TemplateUrl);
                }
            }

            return templateList;
        }

        /// <summary>
        /// Get Certificate Template Metadata
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <returns>The certificate template data</returns>
        public CertificateTemplate GetTemplate(int templateId)
        {
            ICertificateTemplate certificateTemplateDAO = dataAccessFactory.GetCertificateTemplateInstance();
            CertificateTemplate certificateTemplate = certificateTemplateDAO.GetTemplate(templateId);

            if (certificateTemplate != null && !string.IsNullOrWhiteSpace(certificateTemplate.TemplateUrl))
            {
                certificateTemplate.TemplateUrl = secureAccessHelper.GetBlobSasUri(certificateTemplate.TemplateUrl);
            } 

            return certificateTemplate;
        }

        /// <summary>
        /// Add a new certificate template
        /// </summary>        
        /// <param name="templateData">The template data <see cref="CertificateTemplate"/></param>
        /// <param name="userId">The context userId</param>
        /// <returns>The template identifier of the newly created template</returns>
        public int AddTemplate(CertificateTemplate templateData, int userId)
        {
            // TODO check, whether we should track who has added cert template
            ICertificateTemplate certificateTemplateDAO = dataAccessFactory.GetCertificateTemplateInstance();
            int templateId = certificateTemplateDAO.AddTemplate(templateData);
            _ = orgSettingSyncAsyncProcess.UploadOrgBrandingDataToBlobAsync();
            return templateId;
        }

        /// <summary>
        /// Update a certificate template
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <param name="templateData">The template data <see cref="CertificateTemplate"/></param>
        /// <param name="userId">The context userId</param>
        public void UpdateTemplate(int templateId, CertificateTemplate templateData, int userId)
        {
            // TODO check, whether we should track who has added cert template
            ICertificateTemplate certificateTemplateDAO = dataAccessFactory.GetCertificateTemplateInstance();
            certificateTemplateDAO.UpdateTemplate(templateId, templateData);
            _ = orgSettingSyncAsyncProcess.UploadOrgBrandingDataToBlobAsync();
        }

        /// <summary>
        /// Delete a certificate template
        /// </summary>
        /// <param name="templateId">The template identifier</param>
        /// <param name="userId">The user identifier.</param>
        public void DeleteTemplate(int templateId, int userId)
        {
            ICertificateTemplate certificateTemplateDAO = dataAccessFactory.GetCertificateTemplateInstance();
            certificateTemplateDAO.DeleteTemplate(templateId, userId);
            _ = orgSettingSyncAsyncProcess.UploadOrgBrandingDataToBlobAsync();
        }

        /// <summary>
        /// Generate Certificate Preview
        /// </summary>
        /// <param name="templateData">The template data</param>
        /// <param name="isDefaultCertificatePreview">Flag for whether it is for default certificate preview generation or not</param>
        /// <returns>The preview certificate url</returns>
        public async Task<string> GetPreviewCertificateAsync(CertificateTemplate templateData, bool isDefaultCertificatePreview = false)
        {
            if (string.IsNullOrWhiteSpace(templateData.TemplateUrl) && !isDefaultCertificatePreview)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorInvalidParameterValue, Constants.TemplateURLString));
            }

            if (string.IsNullOrWhiteSpace(templateData.Language) && !isDefaultCertificatePreview)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorInvalidParameterValue, Constants.Language));
            }

            IOrganization organizationDAO = this.dataAccessFactory.GetOrganizationInstance();
            OrganizationSetting organizationSetting = organizationDAO.GetOrganizationSettings(Constants.DefaultOrganizationId);
            CertificateDetailsModel certificate = new CertificateDetailsModel()
            {
                OrganizationLogo = secureAccessHelper.GetBlobSasUri(organizationSetting.LogoUrl),
                UserName = Constants.CertificateTemplateUserName,
                CertificateName = Constants.CertificateTemplateCourseName,
                OrganizationName = HttpUtility.HtmlDecode(organizationSetting.AppTitle),
                CertificateDate = DateTime.UtcNow.ToString(Constants.CertificateDataFormat, new CultureInfo(templateData.Language)),
                Score = Constants.CertificateTemplateExamScore
            };

            byte[] pdfTemplate = await GetCertificateTemplateBinaryDataAsync(templateData, certificate, true);
            string blobName = string.Format(Constants.CertificatePreviewString, CommonHelper.GenerateRandomString(8));
            if (!templateData.UseTemplateString)
            {
                var resourceManager = GenericResource.ResourceManager;
                string certificateTextString = resourceManager.GetString("CertificateTextWithScoreString", CultureInfo.CreateSpecificCulture(templateData.Language));
                templateData.TemplateString = CreateDefaultTemplateString(certificate, certificateTextString);
            }

            string certificateUrl;

            using (var operation = AppInsightsTelemetryHelper.StandardTelemetryClient.StartOperation<DependencyTelemetry>(Constants.CertificateGenerationTimeTracker))
            {
                certificateUrl = await CreateCustomCertificateAsync(pdfTemplate, templateData.TemplateString, true, blobName, templateData.Language);
            }

            return secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(certificateUrl));
        }

        /// <summary>
        /// Get binary data of a certificate template from its provided metadata.
        /// </summary> 
        /// <param name="template">The certificate template metadata.</param>
        /// <param name="certificate">The learner certificate metadata.</param>
        /// <param name="isPreview">Flag stating whether it is for preview certificate or not.</param>
        /// <returns>The binary data.</returns>
        public async Task<byte[]> GetCertificateTemplateBinaryDataAsync(CertificateTemplate template, CertificateDetailsModel certificate, bool isPreview = false)
        {
            byte[] pdfTemplate = dataAccessFactory.GetCertificateTemplateInstance().GetTemplateBinaryData(template.TemplateId);
            if (!Directory.Exists(Constants.CertificateTemplateFilePath))
            {
                Directory.CreateDirectory(Constants.CertificateTemplateFilePath);
            }

            if (pdfTemplate == null || pdfTemplate.Length == 0 || isPreview == true)
            {
                if (template.TemplateId != Constants.DefaultCertificateTemplateId)
                {
                    string templatePath = Path.Combine(Constants.CertificateTemplateFilePath, string.Format(CertificateTemplate, CommonHelper.GenerateRandomString(8)));
                    ServicePointManager.CheckCertificateRevocationList = true;
                    using (HttpClient client = httpClientFactory.CreateClient(Constants.CertificateHttpClient))
                    {
                        string blobSasUri = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(template.TemplateUrl));

                        // replacing for offline hub
                        if (ConfigHelper.HubDevice)
                        {
                            blobSasUri = blobSasUri.Replace(ConfigHelper.ContentEndpoint, ConfigHelper.HubDeviceContentDownloadEndpoint);
                        }

                        if (Uri.IsWellFormedUriString(blobSasUri, UriKind.Absolute))
                        {
                            using HttpResponseMessage response = await client.GetAsync(blobSasUri); // CodeQL [SM03781] - This URI is fetched from the database, not directly provided by the user; safe to ignore.
                            response.EnsureSuccessStatusCode();
                            pdfTemplate = await response.Content.ReadAsByteArrayAsync();
                        }
                    }
                }
                else
                {
                    string logoPath = DefaultLogoPath;
                    certificate.OrganizationLogo = ContentDeliveryHelper.GetAbsoluteContentUrl(certificate.OrganizationLogo);

                    // Organization logo
                    if (!string.IsNullOrWhiteSpace(certificate.OrganizationLogo))
                    {
                        // Download logo file from blob
                        if (CommonsHelper.IsValidUrl(certificate.OrganizationLogo))
                        {
                            logoPath = Path.Combine(Constants.CertificateTemplateFilePath, string.Format(CertificateLogo, CommonHelper.GenerateRandomString(8)));

                            string blobSasUri = secureAccessHelper.GetBlobSasUri(certificate.OrganizationLogo);

                            // replacing for offline hub
                            if (ConfigHelper.HubDevice)
                            {
                                blobSasUri = blobSasUri.Replace(ConfigHelper.ContentEndpoint, ConfigHelper.HubDeviceContentDownloadEndpoint);
                            }

                            ServicePointManager.CheckCertificateRevocationList = true;

                            using HttpClient httpClient = httpClientFactory.CreateClient(Constants.CertificateHttpClient);
                            using HttpResponseMessage response = await httpClient.GetAsync(blobSasUri);
                            response.EnsureSuccessStatusCode();
                            await using var fs = new FileStream(logoPath, FileMode.Create, FileAccess.Write, FileShare.None);
                            await response.Content.CopyToAsync(fs);
                        }
                    }

                    string defaultCertificateTemplateFilePath = Path.Combine(Constants.CertificateTemplateFilePath, DefaultCertificateTemplate);

                    if (!File.Exists(defaultCertificateTemplateFilePath))
                    {
                        File.Copy(Path.Combine(Constants.RelativePathAppServiceRoot, defaultCertificateTemplateFilePath), defaultCertificateTemplateFilePath);
                    }

                    if (!File.Exists(logoPath))
                    {
                        File.Copy(Path.Combine(Constants.RelativePathAppServiceRoot, DefaultLogoPath), logoPath);
                    }

                    pdfTemplate = await pdfHelper.StampImageOnPDFAsync(defaultCertificateTemplateFilePath, logoPath);

                    if (!logoPath.Equals(DefaultLogoPath))
                    {
                        File.Delete(logoPath);
                    }
                }

                dataAccessFactory.GetCertificateTemplateInstance().SetTemplateBinaryData(template.TemplateId, pdfTemplate);
            }

            return pdfTemplate;
        }

        /// <summary>
        /// Method for creating or updating certificate
        /// The editable fields to be added to the certificate template are present in the CertificateDetailsModel
        /// The CreateCertificate method generates the certificate using the IronPDF library and stores is locally
        /// If the certificate template has changed (marked by CertificateStatus in LCA) and the CertificateURL is not null, then certificate is regenerated using the same blob name
        /// The certificate is uploaded to azure blob storage and the CertificateURL is updated in the LCA table (for the given user and course) and CertificateStatus is set to 0
        /// </summary>
        /// <param name="userContact">Contact of the user</param>
        /// <param name="courseId">Course Id</param>
        /// <param name="certificateEligibilityCriteria">Certificate eligibility criteria</param>
        /// <param name="currentLearnerProgress">Current Learner progress</param>
        /// <returns>Certificate URL</returns>
        public virtual async Task<string> GenerateCourseCertificateAsync(string userContact, int courseId, CertificateStatus certificateEligibilityCriteria, LearnerCourseCertificateProgress currentLearnerProgress)
        {
            if (!string.IsNullOrWhiteSpace(currentLearnerProgress.CurrentCertificateUrl))
            {
                await blobOperation.RemoveBlobDataAsync(currentLearnerProgress.CurrentCertificateUrl);
            }

            MLXUser currentUser = await dataAccessFactory.GetUserInstance().GetUserBasedOnContactAsync(userContact);
            CourseDTO currentCourse = await dataAccessFactory.GetCourseInstance().GetAsync(courseId);
            CertificateTemplate template = dataAccessFactory.GetCertificateTemplateInstance().GetTemplate(currentCourse.CertificateTemplateId);
            IOrganization organizationDAO = this.dataAccessFactory.GetOrganizationInstance();
            OrganizationSetting organizationSetting = organizationDAO.GetOrganizationSettings(Constants.DefaultOrganizationId);

            // Updating LCA's certificate status to 'Generating'
            ILearnerCourseActivity learnerCourseActivity = dataAccessFactory.GetLearnerCourseActivityInstance();
            LearnerCourseCertificate learnerCourseCertificate = await learnerCourseActivity.GetLearnerCourseCertificateAsync(currentUser.UserID, courseId);

            string certificateUrl = learnerCourseCertificate.CertificateUrl ?? string.Empty;

            try
            {
                await learnerCourseActivity.UpdateCertificateStatusAsync(currentUser.UserID, courseId, (byte)CertificateGenerationStatus.Generating);

                string certificateLanguage = template.Language;
                CertificateDetailsModel certificate = new CertificateDetailsModel()
                {
                    OrganizationLogo = organizationSetting.LogoUrl,
                    UserName = string.Format("{0} {1}", currentUser.FirstName, currentUser.LastName),
                    CertificateName = currentCourse.CourseName,
                    OrganizationName = HttpUtility.HtmlDecode(organizationSetting.AppTitle),
                    CertificateDate = currentLearnerProgress.ChangeDatetime != default ?
                        currentLearnerProgress.ChangeDatetime.ToString(Constants.CertificateDataFormat, new CultureInfo(certificateLanguage)) :
                        GenericResource.ResourceManager.GetString("NotAvailable", CultureInfo.CreateSpecificCulture(certificateLanguage)),
                    Score = (int)currentLearnerProgress.AverageExamScore
                };

                byte[] pdfTemplate = await GetCertificateTemplateBinaryDataAsync(template, certificate);
                string blobName = string.Format("Certificate_{0}_{1}", currentUser.UserID, currentCourse.CourseID);

                // Adding random string of lenmgth 5 to prevent caching isue in Azure FD
                blobName = string.Concat(blobName, "_", CommonHelper.GenerateRandomString(5));

                if (!template.UseTemplateString)
                {
                    var resourceManager = GenericResource.ResourceManager;
                    string certificateTextString = certificateEligibilityCriteria == CertificateStatus.CertificationQuiz ?
                        resourceManager.GetString("CertificateTextWithScoreString", CultureInfo.CreateSpecificCulture(certificateLanguage))
                        : resourceManager.GetString("CertificateTextString", CultureInfo.CreateSpecificCulture(certificateLanguage));

                    template.TemplateString = CreateDefaultTemplateString(certificate, certificateTextString);
                }

                using (var operation = AppInsightsTelemetryHelper.StandardTelemetryClient.StartOperation<DependencyTelemetry>(Constants.CertificateGenerationTimeTracker))
                {
                    certificateUrl = await CreateCustomCertificateAsync(pdfTemplate, template.TemplateString, false, blobName, certificateLanguage, currentUser, currentCourse, currentLearnerProgress);
                }

                // TODO: Handle case where certificate is again marked for regeneration during generation job
                // TODO: make this method asynchronous
                learnerCourseActivity.UpdateCertificate(currentUser.UserID, courseId, certificateUrl, (byte)CertificateGenerationStatus.NoActionNeeded);
            }
            catch (Exception exception)
            {
                logger.LogError(new Exception(string.Format("[CertificateService] Failed to generate certificate for course: {0} and user: {1}. Marking certificate status back to REGENERATE.", courseId, userContact)), null);
                await learnerCourseActivity.UpdateCertificateStatusAsync(currentUser.UserID, courseId, (byte)CertificateGenerationStatus.Regenerate);
                throw new HttpException(httpStatus: HttpStatusCode.InternalServerError, code: "CourseCertificateGenerationFailed", message: "Failed to generate the Course certificate.", innerException: exception);
            }

            return secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(certificateUrl));
        }

        /// <summary>
        /// Method for creating or updating certificate
        /// The editable fields to be added to the certificate template are present in the CertificateDetailsModel
        /// The CreateCertificate method generates the certificate using the IronPDF library and stores is locally
        /// If the certificate template has changed (marked by CertificateStatus in LearningPathUserActivity) and the CertificateURL is not null, then certificate is regenerated using the same blob name
        /// The certificate is uploaded to azure blob storage and the CertificateURL is updated in the LearningPathUserActivity table (for the given user and learning path) and CertificateStatus is set to 0
        /// </summary>
        /// <param name="userContact">Contact of the user</param>
        /// <param name="learningPathId">Learning Path identifier</param>
        /// <param name="currentLearningPathUserCertificate">Learning Path User Certificate object</param>
        /// <param name="currentLanguageCode">Cuttently active language</param>
        /// <returns>Certificate URL</returns>
        public virtual async Task<string> GenerateLearningPathCertificateAsync(string userContact, int learningPathId, LearningPathUserCertificate currentLearningPathUserCertificate, string currentLanguageCode)
        {
            string currentCertificateUrl = currentLearningPathUserCertificate.CertificateUrl;
            LearningPath learningPathData = await dataAccessFactory.GetLearningPathInstance(dataAccessFactory).GetLearningPathByIdAsync(learningPathId);
            int certificateTemplateId = 0;
            string certificateName = string.Empty;
            if (!string.IsNullOrWhiteSpace(learningPathData.LocalizedCertificateTemplateIds))
            {
                List<LocalizedCertificateTemplateData> certificateTemplateIds = JsonConvert.DeserializeObject<List<LocalizedCertificateTemplateData>>(learningPathData.LocalizedCertificateTemplateIds);
                if (certificateTemplateIds.Exists((item) => string.Equals(item.LanguageCode, currentLanguageCode)))
                {
                    certificateTemplateId = certificateTemplateIds.Find((item) => string.Equals(item.LanguageCode, currentLanguageCode)).CertificateTemplateId;                
                }
                else
                {
                    certificateTemplateId = learningPathData.CertificateTemplateId;      
                }
            }
            else
            {
                certificateTemplateId = learningPathData.CertificateTemplateId;
            }

            if (!string.IsNullOrWhiteSpace(learningPathData.LocalizedNames))
            {
                List<LocalizedData> localizedNames = JsonConvert.DeserializeObject<List<LocalizedData>>(learningPathData.LocalizedNames);
                if (localizedNames.Exists((item) => string.Equals(item.LanguageCode, currentLanguageCode)))
                {
                    certificateName = localizedNames.Find((item) => string.Equals(item.LanguageCode, currentLanguageCode)).Value;
                }
                else
                {
                    certificateName = learningPathData.Name;
                }
            }
            else
            {
                certificateName = learningPathData.Name;
            }

            if (!string.IsNullOrWhiteSpace(currentCertificateUrl))
            {
                await blobOperation.RemoveBlobDataAsync(currentCertificateUrl);
            }

            MLXUser currentUser = await dataAccessFactory.GetUserInstance().GetUserBasedOnContactAsync(userContact);
            CertificateTemplate template = dataAccessFactory.GetCertificateTemplateInstance().GetTemplate(certificateTemplateId);
            IOrganization organizationDAO = this.dataAccessFactory.GetOrganizationInstance();
            OrganizationSetting organizationSetting = organizationDAO.GetOrganizationSettings(Constants.DefaultOrganizationId);

            ILearningPathUser learningPathUser = dataAccessFactory.GetLearningPathUserInstance();
            LearningPathUserCertificate learningPathUserCertificate = await learningPathUser.GetLearningPathUserCertificateAsync(currentUser.UserID, learningPathId);

            string certificateUrl = learningPathUserCertificate.CertificateUrl ?? string.Empty;

            try
            {
                // Updating LPU's certificate status to 'Generating'
                await learningPathUser.UpdateCertificateStatusAsync(currentUser.UserID, learningPathId, (byte)CertificateGenerationStatus.Generating);

                string certificateLanguage = template.Language;
                CertificateDetailsModel certificate = new CertificateDetailsModel()
                {
                    OrganizationLogo = organizationSetting.LogoUrl,
                    UserName = string.Format("{0} {1}", currentUser.FirstName, currentUser.LastName),
                    CertificateName = certificateName,
                    OrganizationName = HttpUtility.HtmlDecode(organizationSetting.AppTitle),

                    // TODO mayukh verify this timestamp
                    CertificateDate = currentLearningPathUserCertificate.ChangeDatetime != default ?
                        currentLearningPathUserCertificate.ChangeDatetime.ToString(Constants.CertificateDataFormat, new CultureInfo(certificateLanguage)) :
                        GenericResource.ResourceManager.GetString("NotAvailable", CultureInfo.CreateSpecificCulture(certificateLanguage)),
                    Score = 0
                };

                string blobName = string.Format("LPCertificate_{0}_{1}", currentUser.UserID, learningPathId);

                // Adding random string of lenmgth 5 to prevent caching isue in Azure FD
                blobName = string.Concat(blobName, "_", CommonHelper.GenerateRandomString(5));

                byte[] pdfTemplate = await GetCertificateTemplateBinaryDataAsync(template, certificate);
                if (!template.UseTemplateString)
                {
                    var resourceManager = GenericResource.ResourceManager;
                    string certificateTextString = resourceManager.GetString("CertificateTextStringForLearningPath", CultureInfo.CreateSpecificCulture(certificateLanguage));
                    template.TemplateString = CreateDefaultTemplateString(certificate, certificateTextString);
                }

                using (var operation = AppInsightsTelemetryHelper.StandardTelemetryClient.StartOperation<DependencyTelemetry>(Constants.CertificateGenerationTimeTracker))
                {
                    certificateUrl = await CreateCustomCertificateAsync(pdfTemplate, template.TemplateString, false, blobName, certificateLanguage, currentUser, null, null, learningPathData, currentLearningPathUserCertificate, currentLanguageCode);
                }

                // TODO: Handle case where certificate is again marked for regeneration during generation job
                await dataAccessFactory.GetLearningPathUserInstance().UpdateCertificateAsync(currentUser.UserID, learningPathId, certificateUrl, (byte)CertificateGenerationStatus.NoActionNeeded);
            }
            catch (Exception exception)
            {
                logger.LogError(new Exception(string.Format("[CertificateService] Failed to generate certificate for learningPath: {0} and user: {1}. Marking certificate status back to REGENERATE.", learningPathId, userContact)), null);
                await learningPathUser.UpdateCertificateStatusAsync(currentUser.UserID, learningPathId, (byte)CertificateGenerationStatus.Regenerate);
                throw new HttpException(httpStatus: HttpStatusCode.InternalServerError, code: "LPCertificateGenerationFailed", message: "Failed to generate the LP certificate.", innerException: exception);
            }

            return secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(certificateUrl));
        }

        /// <summary>
        /// get all certifcates for a specific user
        /// </summary>
        /// <param name="userId">The user identifier</param>
        /// <param name="currentLanguageCode">Cuttently active language</param>
        /// <returns>All certifcates for a specific user</returns>
        public async Task<CertificatesResponseModel> GetAllCertificatesAsync(int userId, string currentLanguageCode)
        {
            var courseCertificateTask = dataAccessFactory.GetLearnerCourseActivityInstance().GetAllCourseCertificatesAsync(userId);
            var learningPathCertificateTask = dataAccessFactory.GetLearningPathUserInstance().GetAllLearningPathCertificatesAsync(userId);

            List<CourseCertificateDTO> CourseCertificates = await courseCertificateTask;
            CourseCertificates.ForEach(c => c.Url = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(c.Url)));

            List<LearningPathCertificateLocalizedDTO> LearningPathLocalizedCertificates = await learningPathCertificateTask;
            
            List<LearningPathCertificateDTO> LearningPathCertificates = new List<LearningPathCertificateDTO>();
            foreach (LearningPathCertificateLocalizedDTO learningPathLocalizedCertificate in LearningPathLocalizedCertificates)
            {
                string name = null;
                if (!string.IsNullOrWhiteSpace(learningPathLocalizedCertificate.LocalizedLearningPathNames))
                {
                    List<LocalizedData> learningPathNames = JsonConvert.DeserializeObject<List<LocalizedData>>(learningPathLocalizedCertificate.LocalizedLearningPathNames);
                    if (learningPathNames.Exists((item) => string.Equals(item.LanguageCode, currentLanguageCode)))
                    {
                        name = learningPathNames.Find((item) => string.Equals(item.LanguageCode, currentLanguageCode)).Value;
                    }
                    else
                    {
                        name = learningPathLocalizedCertificate.LearningPathName;
                    }
                }
                else
                {
                    name = learningPathLocalizedCertificate.LearningPathName;
                }

                LearningPathCertificateDTO learningPathCertificate = new LearningPathCertificateDTO
                {
                    LearningPathId = learningPathLocalizedCertificate.LearningPathId,
                    LearningPathName = name,
                    Url = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(learningPathLocalizedCertificate.Url)),
                    GeneratedAt = learningPathLocalizedCertificate.GeneratedAt,
                    CertificateStatus = learningPathLocalizedCertificate.CertificateStatus
                };

                LearningPathCertificates.Add(learningPathCertificate);
            }

            return new CertificatesResponseModel()
            {
                CourseCertificates = CourseCertificates,
                LearningPathCertificates = LearningPathCertificates
            };
        }

        /// <inheritdoc/>
        public async Task<int> GetAllCertificatesCountAsync(int userId)
        {
            var courseCertificates = await dataAccessFactory.GetLearnerCourseActivityInstance().GetCourseCertificatesCountAsync(userId);
            var learningPathCertificates = await dataAccessFactory.GetLearningPathUserInstance().GetLearningPathCertificatesCountAsync(userId);
            return courseCertificates + learningPathCertificates;
        }

        /// <inheritdoc/>
        public Task MarkAllCertificatesDirtyForUserAsync(int userId)
        {
            var courseCertificateUpdateTask = dataAccessFactory.GetLearnerCourseActivityInstance().MarkCourseCertificatesDirtyForUserAsync(userId);
            var lpCertificateUpdateTask = dataAccessFactory.GetLearningPathUserInstance().MarkLearningPathCertificatesDirtyForUserAsync(userId);
            return Task.WhenAll(courseCertificateUpdateTask, lpCertificateUpdateTask);
        }

        /// <summary>
        /// Checks Template String for placeholders and replaces them with data from database
        /// </summary>
        /// <param name="templateString">The admin written template string to be printed on the certificate</param>
        /// <param name="language">The certificate language</param>
        /// <param name="currentUser">The user data</param>
        /// <param name="currentCourse">The course data</param>
        /// <param name="currentLearnerProgress">The learner course activity data</param>
        /// <param name="currentLearningPath">The learning path data</param>
        /// <param name="currentLearningPathUserProgress">The learning path user activity</param>
        /// <param name="showPreview">Value indicating whether certificate is being previewed</param>
        /// <param name="currentLanguageCode">Cuttently active language</param>
        /// <returns>The Template String after replacing placeholders</returns>
        public async Task<string> FindAndReplaceTemplatePlaceholdersAsync(string templateString, string language, MLXUser currentUser, CourseDTO currentCourse, LearnerCourseCertificateProgress currentLearnerProgress, LearningPath currentLearningPath, LearningPathUserCertificate currentLearningPathUserProgress, bool showPreview, string currentLanguageCode)
        {
            OrganizationSetting organizationSetting = null;
            var custOrgNewDataAccessor = this.dataAccessFactory.GetOrganizationConfigNewInstance();
            var customProfileFieldNames = await custOrgNewDataAccessor.GetProfileFieldsNamesAsync(Constants.DefaultOrganizationId, ServiceHelper.GetUniqueIdName());
            var customProfileFields = await custOrgNewDataAccessor.GetCustomProfileFieldsAsync(Constants.DefaultOrganizationId);

            if (!showPreview)
            {
                IOrganization organizationDAO = this.dataAccessFactory.GetOrganizationInstance();
                organizationSetting = organizationDAO.GetOrganizationSettings(Constants.DefaultOrganizationId);
            }

            // Placeholders are enclosed in []. Example: [placeholder-field]
            Regex regex = new Regex(@"\[(.*?)\]");
            MatchCollection allMatches = regex.Matches(templateString);

            foreach (Match match in allMatches)
            {
                string fieldValue = GetPlaceholderReplacement(match.Groups[1].Value, language, currentUser, currentCourse, currentLearnerProgress, currentLearningPath, currentLearningPathUserProgress, organizationSetting, customProfileFieldNames, customProfileFields, showPreview, currentLanguageCode);
                templateString = templateString.Replace(match.ToString(), fieldValue);
            }

            return templateString;
        }

        /// <summary>
        /// Finds and gets the value of a custom profile field. 
        /// Custom profile fields of type "Multiple choice" are returned as a string of comma separated values.
        /// </summary>
        /// <param name="fieldName">The name of the custom profile field</param>
        /// <param name="currentUser">The user data</param>
        /// <param name="customProfileFields">The organization config</param>
        /// <returns>The value of the custom profile field of the user as a string</returns>
        public string GetCustomProfileFieldValue(string fieldName, MLXUser currentUser, List<ProfileField> customProfileFields)
        {
            // Get the list of custom profile fields to get relation of MappingId and Name for each custom profile field
            if (customProfileFields == null || customProfileFields.Count == 0)
            {
                return string.Empty;
            }

            // Get the custom profile field values of the user
            string userCPFValuesStr = currentUser.CustomProfileFields;

            if (string.IsNullOrWhiteSpace(currentUser.CustomProfileFields))
            {
                return string.Empty;
            }

            JObject userCPFValues = JObject.Parse(userCPFValuesStr);

            // Compare name of each custom profile field in the organizationConfig table to the name of required field and retrieve required field.
            foreach (var cpf in customProfileFields)
            {
                foreach (var name in cpf.Name)
                {
                    if (name.Value.Equals(fieldName))
                    {
                        // Check if MLXUser.CustomProfileFields has corresponding CustomProfileField value populated.
                        JToken token = userCPFValues[cpf.MappingId.ToString()];
                        if (token != null && token.Type != JTokenType.Null && token.ToString() != string.Empty)
                        {
                            // Check if custom profile field is a TextfieldType or DropdownType.
                            // In case custom profile field is MultiselectType return a string of comma separated values.
                            if (cpf.Type == ProfileFieldTypes.TextfieldType || cpf.Type == ProfileFieldTypes.DropdownType)
                            {
                                return token.ToString();
                            }
                            else if (cpf.Type == ProfileFieldTypes.MultiselectType)
                            {
                                List<string> multiSelectFieldArray = token.ToObject<List<string>>();
                                string multiSelectFieldValues = string.Empty;

                                if (multiSelectFieldArray != null)
                                {
                                    int count = multiSelectFieldArray.Count;
                                    for (int i = 0; i < (count - 1); i++)
                                    {
                                        multiSelectFieldValues = string.Concat(multiSelectFieldValues, (string)multiSelectFieldArray[i], ", ");
                                    }

                                    return string.Concat(multiSelectFieldValues, multiSelectFieldArray[count - 1]);
                                }

                                return multiSelectFieldValues;
                            }
                        }
                        else
                        {
                            // If custom profile field name match and no value is present return empty string.
                            return string.Empty;
                        }
                    }
                }
            }

            // Return empty string if field does not exist
            return string.Empty;
        }

        /// <summary>
        /// Gets the value for a standard field.
        /// </summary>
        /// <param name="fieldName">The name of the field</param>
        /// <param name="language">The certificate language</param>
        /// <param name="currentUser">The user data</param>
        /// <param name="currentCourse">The course data</param>
        /// <param name="currentLearnerProgress">The learner course activity data</param>
        /// <param name="currentLearningPath">The learning path data</param>
        /// <param name="currentLearningPathUserProgress">The user progress data for specified learning path.</param>
        /// <param name="organizationSetting">The organization settings</param>
        /// <param name="currentLanguageCode">Cuttently active language</param>
        /// <returns>Value of the standard field</returns>
        public string GetStandardFieldValue(string fieldName, string language, MLXUser currentUser, CourseDTO currentCourse, LearnerCourseCertificateProgress currentLearnerProgress, LearningPath currentLearningPath, LearningPathUserCertificate currentLearningPathUserProgress, OrganizationSetting organizationSetting, string currentLanguageCode)
        {
            fieldName = fieldName.ToUpper();
            
            switch (fieldName)
            {
                case Constants.FirstNamePlaceholder:
                    return currentUser != null && currentUser.FirstName != null ? currentUser.FirstName : string.Empty;

                case Constants.LastNamePlaceholder:
                    return currentUser != null && currentUser.LastName != null ? currentUser.LastName : string.Empty;

                case Constants.UniqueIdentityPlaceholder:
                    return currentUser != null && currentUser.EmailAddress != null ? currentUser.EmailAddress : string.Empty;

                case Constants.CourseNamePlaceholder:
                    return currentCourse != null && currentCourse.CourseName != null ? currentCourse.CourseName : string.Empty;

                case Constants.CourseCompletionDatePlaceholder:
                    return currentLearnerProgress != null && currentLearnerProgress.ChangeDatetime != default ?
                    currentLearnerProgress.ChangeDatetime.ToString(Constants.CertificateDataFormat, new CultureInfo(language)) : string.Empty;

                case Constants.MaximumExamScorePlaceholder:
                    return currentLearnerProgress != null ? Math.Round(currentLearnerProgress.MaximumExamScore, 2).ToString() : string.Empty;

                case Constants.AverageExamScorePlaceholder:
                    return currentLearnerProgress != null ? Math.Round(currentLearnerProgress.AverageExamScore, 2).ToString() : string.Empty;

                case Constants.LearningPathNamePlaceholder:
                    string name = string.Empty;
                    if (currentLearningPath != null)
                    {
                        if (!string.IsNullOrWhiteSpace(currentLearningPath.LocalizedNames))
                        {
                            List<LocalizedData> localizedNames = JsonConvert.DeserializeObject<List<LocalizedData>>(currentLearningPath.LocalizedNames);
                            if (localizedNames.Exists((item) => string.Equals(item.LanguageCode, currentLanguageCode)))
                            {
                                name = localizedNames.Find((item) => string.Equals(item.LanguageCode, currentLanguageCode)).Value;
                            }
                            else
                            {
                                name = currentLearningPath.Name;
                            }
                        }
                        else
                        {
                            name = currentLearningPath.Name;
                        }
                    }

                    return name;

                case Constants.LearningPathCompletionDatePlaceholder:
                    return currentLearningPathUserProgress != null && currentLearningPathUserProgress.ChangeDatetime != default ?
                    currentLearningPathUserProgress.ChangeDatetime.ToString(Constants.CertificateDataFormat, new CultureInfo(language)) : string.Empty;

                case Constants.InstanceNamePlaceholder:
                    string instanceName = HttpUtility.HtmlDecode(organizationSetting.AppTitle);
                    return instanceName ?? string.Empty;

                // return empty string if field name doesn't match with any of the standard fields
                default:
                    return string.Empty;
            }
        }
        #endregion

        /// <summary>
        /// Creates certificate using IronPDF Library
        /// If a custom certificate template string is present and set to be used in the CertificateTemplates table then it is used for generating the certificate
        /// </summary>
        /// <param name="pdfTemplate">PDF Template</param>
        /// <param name="templateString">The admin written template string to be printed on the certificate</param>
        /// <param name="showPreview">Value indicating whether a preview of certificate is being generated</param>
        /// <param name="blobName">The name of the generated certificate file in blob storage.</param>
        /// <param name="certificateLanguage">The admin selected certificate language</param>
        /// <param name="currentUser">The user related data. Default value (null) is used when fetching preview of certificate</param>
        /// <param name="currentCourse">The course related data. Default value (null) is used when - (1) fetching preview of certificate OR (2) when NOT fetching course level certificate</param>
        /// <param name="currentLearnerProgress">Learner course activity data</param>
        /// <param name="currentLearningPath">The learning path related data.  Default value (null) is used when - (1) fetching preview of certificate OR (2) when NOT fetching learning path level certificate</param>
        /// <param name="currentLearningPathUserProgress">Learning Path User activity data</param>
        /// <param name="currentLanguageCode">Cuttently active language</param>
        /// <returns>The generated certificate's URL</returns>
        [ExcludeFromCodeCoverage]
        private async Task<string> CreateCustomCertificateAsync(byte[] pdfTemplate, string templateString, bool showPreview, string blobName, string certificateLanguage = "en-US", MLXUser currentUser = null, CourseDTO currentCourse = null, LearnerCourseCertificateProgress currentLearnerProgress = null, LearningPath currentLearningPath = null, LearningPathUserCertificate currentLearningPathUserProgress = null, string currentLanguageCode = "")
        {
            templateString = await FindAndReplaceTemplatePlaceholdersAsync(templateString, certificateLanguage, currentUser, currentCourse, currentLearnerProgress, currentLearningPath, currentLearningPathUserProgress, showPreview, currentLanguageCode);
            string fontFamily = IsIndicScript(templateString) ? IndicScriptsFont : PrimaryFont;

            string fullyFormedTemplateString = string.Format(Constants.PdfHtmlWrapper, fontFamily, templateString);
            return await pdfHelper.StampHtmlOnCertificateTemplateAsync(pdfTemplate, fullyFormedTemplateString, blobName, fontFamily);
        }

        /// <summary>
        /// Checks whether a string unicode lies within Indic Scripts range
        /// </summary>
        /// <param name="str">Input String</param>
        /// <returns>Check Result</returns>
        [ExcludeFromCodeCoverage]
        private bool IsIndicScript(string str)
        {
            return str.Any(character => character >= 0x0900 && character <= 0x0DFF);
        }
    }
}
