using AMSMigrate.Contracts;
using Azure.Core;
using Azure.Storage.Blobs;
using Microsoft.Extensions.Logging;
using shared.Models;

namespace AMSMigrate.Azure
{
    internal class AzureProvider : ICloudProvider
    {
        private readonly ILoggerFactory _loggerFactory;
        private readonly TokenCredential _credentials;
        private readonly IMigrationConfiguration _migrationConfiguration;

        public AzureProvider(
            ILoggerFactory loggerFactory,
            TokenCredential credentials,
            IMigrationConfiguration migrationConfiguration)
        {
            _credentials = credentials;
            _loggerFactory = loggerFactory;
            _migrationConfiguration = migrationConfiguration;
        }

        public IFileUploader GetStorageProvider(MigratorOptions migratorOptions)
            => new AzureStorageUploader(migratorOptions, _migrationConfiguration.TARGET_STORAGE_CONNECTION_STRING, _loggerFactory.CreateLogger<AzureStorageUploader>());

        public ISecretUploader GetSecretProvider(KeyVaultOptions keyOptions)
            => new KeyVaultUploader(keyOptions, _credentials, _loggerFactory.CreateLogger<KeyVaultUploader>());

        public BlobServiceClient GetBlobServiceClient()
            => new(_migrationConfiguration.TARGET_STORAGE_CONNECTION_STRING);
    }
}
