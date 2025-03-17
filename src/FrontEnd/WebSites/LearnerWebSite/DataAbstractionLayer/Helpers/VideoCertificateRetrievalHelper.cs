// ***********************************************************************
// <copyright file="VideoCertificateRetrievalHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Helpers
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Security.Cryptography.X509Certificates;
    using Microsoft.Azure.KeyVault.Models;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Storage;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.StAL;
    using Newtonsoft.Json;
    using Serilog.Core;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Helper class for Certificate retrieval
    /// </summary>
    public class VideoCertificateRetrievalHelper
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<VideoCertificateRetrievalHelper> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoCertificateRetrievalHelper"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        public VideoCertificateRetrievalHelper(ILogger<VideoCertificateRetrievalHelper> logger)
        {
            this.logger = logger;
        }

        /// <summary>
        /// Gets the latest certificate instance and relevant metadata from keyvault
        /// </summary>
        /// <returns>Instance and relevant metadata of the latest keyvault certificate</returns>
        public virtual (VideoCertificate videoCertificate, X509Certificate2 x509Certificate) GetLatestKeyvaultCertificate()
        {
            string accessToken = SecretsHelper.GetResourceAccessToken(ResourceType.KeyVault);
            CertificateItem[] certificateVersions = GetCertificateVersions(accessToken);
            CertificateItem latestCertificateVersion = GetLatestEnabledCertificateVersion(certificateVersions);
            return GetCertificateVersionData(latestCertificateVersion.Id, accessToken);
        }

        /// <summary>
        /// Gets the instance and relevant metadata of the specified certificate from keyvault
        /// </summary>
        /// <param name="certificateVersionUrl">version of the certificate</param>
        /// <returns>Instance and relevant metadata of the specified keyvault certificate</returns>
        public virtual (VideoCertificate videoCertificate, X509Certificate2 x509Certificate) GetKeyvaultCertificate(string certificateVersionUrl)
        {
            string accessToken = SecretsHelper.GetResourceAccessToken(ResourceType.KeyVault);
            return GetCertificateVersionData(certificateVersionUrl, accessToken);
        }

        /// <summary>
        /// Gets the instance and relevant metadata of the specified certificate from keyvault
        /// </summary>
        /// <param name="certificateVersionUrl">version of the certificate</param>
        /// <param name="accessToken">Access token for key vault</param>
        /// <returns>Instance and relevant metadata of the specified keyvault certificate</returns>
        private (VideoCertificate videoCertificate, X509Certificate2 x509Certificate) GetCertificateVersionData(string certificateVersionUrl, string accessToken)
        {
            CertificateBundle certificateBundle;
            try
            {
                string url = string.Format(Commons.Constants.GetCertificateVersionURL, certificateVersionUrl, Commons.Constants.KeyVaultApiVersion);
                ServicePointManager.CheckCertificateRevocationList = true;
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";
                request.ContentType = "application/json";
                request.Headers.Add("Authorization", "Bearer " + accessToken);
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                HttpStatusCode statusCode = response.StatusCode;

                if (statusCode == HttpStatusCode.OK)
                {
                    var responseReader = new StreamReader(response.GetResponseStream());
                    var responseData = responseReader.ReadToEnd();
                    certificateBundle = JsonConvert.DeserializeObject<CertificateBundle>(responseData);
                }
                else
                {
                    logger.LogInformation(LoggerHelper.PrepareLogMessage(statusCode, ErrorResource.ErrorKeyVaultCertificateRetrieval));
                    throw new SangamException(
                        ErrorResource.ErrorKeyVaultCertificateRetrieval, ErrorResourceCode.ErrorKeyVaultCertificateRetrieval, HttpStatusCode.InternalServerError, Severity.Critical);
                }
            }
            catch (Exception)
            {
                throw;
            }

            VideoCertificate videoCertificate = new VideoCertificate
            {
                Id = certificateBundle.Id,
                KeyId = certificateBundle.Kid,
                SecretId = certificateBundle.Sid
            };

            X509Certificate2 x509Certificate = new X509Certificate2(certificateBundle.Cer);
            return (videoCertificate, x509Certificate);
        }

        /// <summary>
        /// Get the list of Certificate versions from the Key vault
        /// </summary>
        /// <param name="accessToken">Access token for key vault</param>
        /// <returns>List of Certificate versions</returns>
        private CertificateItem[] GetCertificateVersions(string accessToken)
        {
            CertificateItem[] certificates;
            try
            {
                string url = string.Format(Commons.Constants.GetCertificateVersionListURL, ConfigHelper.KeyVaultBaseUrl, ConfigHelper.CertificateName, Commons.Constants.KeyVaultApiVersion);
                ServicePointManager.CheckCertificateRevocationList = true;
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";
                request.ContentType = "application/json";
                request.Headers.Add("Authorization", "Bearer " + accessToken);

                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                HttpStatusCode statusCode = response.StatusCode;

                if (statusCode == HttpStatusCode.OK)
                {
                    var responseReader = new StreamReader(response.GetResponseStream());
                    var responseData = responseReader.ReadToEnd();
                    CertificateListResult listResult = JsonConvert.DeserializeObject<CertificateListResult>(responseData);
                    certificates = listResult.Value;
                }
                else
                {
                    logger.LogInformation(LoggerHelper.PrepareLogMessage(statusCode, ErrorResource.ErrorKeyVaultCertificateVersionListRetrieval));
                    throw new SangamException(
                        ErrorResource.ErrorKeyVaultCertificateVersionListRetrieval, ErrorResourceCode.ErrorKeyVaultCertificateVersionListRetrieval, HttpStatusCode.InternalServerError, Severity.Critical);
                }
            }
            catch (Exception)
            {
                throw;
            }

            return certificates;
        }

        /// <summary>
        /// Get latest enabled Certificate
        /// </summary>
        /// <param name="certificates">List of certificates</param>
        /// <returns>latest enabled Certificate</returns>
        private CertificateItem GetLatestEnabledCertificateVersion(CertificateItem[] certificates)
        {
            CertificateItem latestEnabledCertificate = certificates
                .Where(certificate => certificate.Attributes.Enabled == true && certificate.Attributes.NotBefore <= DateTime.UtcNow)
                .OrderByDescending(certificate => certificate.Attributes.Expires)
                .FirstOrDefault();

            return latestEnabledCertificate;
        }
    }
}
