using Azure.Storage.Blobs;

namespace AMSMigrate.Contracts
{
    interface ICloudProvider
    {
        IFileUploader GetStorageProvider(MigratorOptions migratorOptions);

        ISecretUploader GetSecretProvider(KeyVaultOptions keyOptions);

        BlobServiceClient GetBlobServiceClient();
    }
}
