// <copyright file="IKeyVaultService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Services
{
    using System.Security.Cryptography.X509Certificates;
    using System.Threading.Tasks;
    using Azure.Security.KeyVault.Certificates;
    using Azure.Security.KeyVault.Secrets;

    /// <summary>
    /// IKeyVaultService defines functions
    /// which are used to interact with Azure KeyVaultService.
    /// </summary>
    public interface IKeyVaultService
    {
        /// <summary>
        /// Fetch certificate from keyVault.
        /// </summary>
        /// <param name="certificateName">Name of the certificate.</param>
        /// <returns>Returns KeyVaultCertificateWithPolicy.</returns>
        public Task<KeyVaultCertificateWithPolicy> GetCertificateAsync(string certificateName);

        /// <summary>
        /// Fetches secret from keyVault.
        /// </summary>
        /// <param name="secretName">Name of the secret.</param>
        /// <returns>Returns KeyVaultSecret.</returns>
        public Task<KeyVaultSecret> GetSecretAsync(string secretName);

        /// <summary>
        /// Fetches pfx x509 certificate from keyVault.
        /// </summary>
        /// <param name="certificateName">Name of the certificate.</param>
        /// <returns>Returns X509Certificate2.</returns>
        public Task<X509Certificate2> GetPfxX509CertificateAsync(string certificateName);
    }
}
