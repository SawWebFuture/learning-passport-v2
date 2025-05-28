// <copyright file="KeyVaultService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Services
{
    using System;
    using System.Security.Cryptography.X509Certificates;
    using System.Threading.Tasks;
    using Azure.Identity;
    using Azure.Security.KeyVault.Certificates;
    using Azure.Security.KeyVault.Secrets;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// KeyVaultService declares functions
    /// which are used to interact with Azure KeyVaultService.
    /// </summary>
    public class KeyVaultService : IKeyVaultService
    {
        private readonly ILogger<KeyVaultService> log;
        private readonly string uri = Environment.GetEnvironmentVariable(EnvironmentVariableName.KeyVaultUri);

        private CertificateClient certificateClient;
        private SecretClient secretClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="KeyVaultService"/> class.
        /// </summary>
        /// <param name="log">Logger instance.</param>
        public KeyVaultService(ILogger<KeyVaultService> log)
        {
            this.log = log;
            this.PopulateCertificateClient();
            this.PopulateSecretClient();
        }

        /// <summary>
        /// Fetch certificate from keyVault.
        /// </summary>
        /// <param name="certificateName">Name of the certificate.</param>
        /// <returns>Returns KeyVaultCertificateWithPolicy.</returns>
        public async Task<KeyVaultCertificateWithPolicy> GetCertificateAsync(string certificateName)
        {
            this.log.LogInformation($"Retrieving certificate {certificateName} from {this.uri}.");
            var certificate = await this.certificateClient.GetCertificateAsync(certificateName);
            this.log.LogInformation($"Retrieved certificate {certificateName} version {certificate.Value.Properties.Version}.");
            return certificate;
        }

        /// <summary>
        /// Fetches secret from keyVault.
        /// </summary>
        /// <param name="secretName">Name of the secret.</param>
        /// <returns>Returns KeyVaultSecret.</returns>
        public async Task<KeyVaultSecret> GetSecretAsync(string secretName)
        {
            this.log.LogInformation($"Retrieving secret {secretName} from {this.uri}.");
            var secret = await this.secretClient.GetSecretAsync(secretName);
            this.log.LogInformation($"Retrieved secret {secretName} version {secret.Value.Properties.Version}.");
            return secret;
        }

        /// <summary>
        /// Fetches pfx x509 certificate from keyVault.
        /// </summary>
        /// <param name="certificateName">Name of the certificate.</param>
        /// <returns>Returns X509Certificate2.</returns>
        public async Task<X509Certificate2> GetPfxX509CertificateAsync(string certificateName)
        {
            var certificate = await this.GetCertificateAsync(certificateName);
            if (certificate.Policy.Exportable != true)
            {
                throw new Exception(string.Format("Certificates private key is not exportable. CertificateName: {0}. KeyVaultUri: {1}.", certificateName, this.uri));
            }

            // Form secret path.
            var secretName = certificate.SecretId.LocalPath.Replace("/secrets/", string.Empty, StringComparison.InvariantCultureIgnoreCase);
            var secret = await this.GetSecretAsync(secretName);

            var pfx = Convert.FromBase64String(secret.Value);
            this.log.LogInformation($"Retrieved pfx certificate.");

            return new X509Certificate2(
                    pfx,
                    string.Empty,
                    X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet | X509KeyStorageFlags.Exportable);
        }

        private void PopulateCertificateClient()
        {
            if (this.certificateClient == null)
            {
                this.certificateClient = new CertificateClient(new Uri(this.uri), new ManagedIdentityCredential()); // Change it to DefaultAzureCredential() when testing locally as the ManagedIdentityCredential will not work outside of Azure environment.
            }
        }

        private void PopulateSecretClient()
        {
            if (this.secretClient == null)
            {
                this.secretClient = new SecretClient(new Uri(this.uri), new ManagedIdentityCredential()); // Change it to DefaultAzureCredential() when testing locally as the ManagedIdentityCredential will not work outside of Azure environment.
            }
        }
    }
}
