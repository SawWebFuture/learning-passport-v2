// ***********************************************************************
// <copyright file="VideoCertificateHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Helpers
{
    using System;
    using System.Security.Cryptography.X509Certificates;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Contracts.ServiceContracts;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Utility class for Video Certificate management
    /// </summary>
    public class VideoCertificateHelper
    {
        private readonly IDataAccessFactory dataAccessFactory;

        private readonly VideoCertificateRetrievalHelper videoCertificateRetrievalHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoCertificateHelper"/> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory.</param>
        /// <param name="videoCertificateRetrievalHelper">DI instance of VideoCertificateRetrievalHelper</param>
        public VideoCertificateHelper(
            IDataAccessFactory dataAccessFactory,
            VideoCertificateRetrievalHelper videoCertificateRetrievalHelper)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.videoCertificateRetrievalHelper = videoCertificateRetrievalHelper;
        }

        /// <summary>
        /// Get Video Certificate
        /// </summary>
        /// <returns>Value of Video certificate</returns>
        public virtual VideoCertificate GetVideoCertificate()
        {
            // WARNING: for aug'22 release, keeping the certificate fetch from orgconfig instead of global config
            // due to migration issues and the certificate information being required at startup of the application.
            // This should be changed to global config in subsequent releases.
            // [Todo]: kaustabh
            IOrganizationConfig organizationConfig = dataAccessFactory.GetOrganizationConfigInstance();
            VersionModel versionModel = JsonConvert.DeserializeObject<VersionModel>(organizationConfig.GetOrganizationConfig().Version);
            return versionModel.VideoCertificateVersion;
        }

        /// <summary>
        /// Updates the video certificate.
        /// </summary>
        /// <param name="videoCertificate">The video certificate.</param>
        public virtual async Task UpdateVideoCertificateAsync(VideoCertificate videoCertificate)
        {
            IOrganizationConfig organizationConfig = dataAccessFactory.GetOrganizationConfigInstance();
            IGlobalConfig globalConfig = dataAccessFactory.GetGlobalConfigInstance();

            // [WARNING]: update both global config and organization config for aug'22 release
            // [Todo]: kaustabh
            VersionModel versionModel = await globalConfig.GetVersionAsync();
            versionModel.VideoCertificateVersion = videoCertificate;
            globalConfig.UpdateVersion(versionModel);

            // [Todo]: remove in subsequent releases to aug'22 release
            var instanceVersionData = JsonConvert.DeserializeObject<VersionModel>(organizationConfig.GetOrganizationConfig().Version);
            instanceVersionData.VideoCertificateVersion = videoCertificate;
            organizationConfig.UpdateVersion(instanceVersionData);
        }

        /// <summary>
        /// Get x5t of certificate from Key Vault
        /// </summary>
        /// <returns>Value of x5t of certificate</returns>
        public async Task<string> GetX5TFromKeyVaultAsync()
        {
            string apiResponse = await SecretsHelper.GetValueFromKeyVaultAsync(GetVideoCertificate().Id, SecretsHelper.GetResourceAccessToken(ResourceType.KeyVault));
            var jsonObject = JObject.Parse(apiResponse);
            return jsonObject["x5t"].ToString();
        }

        /// <summary>
        /// Get certificate from Key Vault
        /// </summary>
        /// <returns>Certificate from Key Vault</returns>
        public async Task<X509Certificate2> GetPublicKeyCertificateFromKeyVaultAsync()
        {
            string apiResponse = await SecretsHelper.GetValueFromKeyVaultAsync(GetVideoCertificate().Id, SecretsHelper.GetResourceAccessToken(ResourceType.KeyVault));
            var jsonObject = JObject.Parse(apiResponse);
            return new X509Certificate2(Convert.FromBase64String(jsonObject["cer"].ToString()));
        }

        /// <summary>
        /// Set the RSA public key parameters in Secrets container
        /// </summary>
        /// <param name="logger">Logger.</param>   
        public async Task SetPublicKeyCertificateRSAParametersAsync(ILogger logger)
        {
            // [todo]: kaustabh - move to global config in later releases
            IOrganizationConfig orgConfigDataObj = dataAccessFactory.GetOrganizationConfigInstance();
            var orgConfig = orgConfigDataObj.GetOrganizationConfig(Constants.DefaultOrganizationId);

            X509Certificate2 videoCertificate;

            // if org config is null, it means it is a fresh deployment
            // and the default data creation has not gone through when the
            // application startup tries to configure the token validation parameters
            // for media token validation. therefore fetch latest key vault certificate            
            if (orgConfig == null)
            {
                (_, videoCertificate) = this.videoCertificateRetrievalHelper.GetLatestKeyvaultCertificate();
            }
            else
            {
                videoCertificate = await GetPublicKeyCertificateFromKeyVaultAsync();
            }

            var publicKey = videoCertificate.GetRSAPublicKey();
            Secrets.SetMediaServiceTokenSigningCertificatePublicKeyParameters(publicKey);

            logger.LogInformation("Startup Background Service: Public key set in secrets container");
        }

        /// <summary>
        /// Sign a string using keys in Key Vault
        /// </summary>
        /// <param name="valueToSign">String to be signed</param>
        /// <returns>Signature of input string</returns>
        public virtual async Task<string> SignUsingKeyVaultAsync(string valueToSign)
        {
            return await SecretsHelper.SignUsingKeyVaultAsync(valueToSign, GetVideoCertificate().KeyId);
        }
    }
}