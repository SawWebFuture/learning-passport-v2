using AMSMigrate.Ams;
using AMSMigrate.Contracts;
using AMSMigrate.Transform;
using Azure.Core;
using Azure.Storage.Blobs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Identity.Client.Extensions.Msal;
using shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AMSMigrate
{
    internal class MigrationHandler
    {
        private readonly IMigrationTracker<BlobContainerClient, AssetMigrationResult> _tracker;
        private readonly TokenCredential _credential;
        private readonly TransformFactory _transformFactory;
        private readonly ILogger<StorageMigrator> _logger;
        private readonly IMigrationConfiguration _configuration;

        public MigrationHandler(
            IMigrationTracker<BlobContainerClient, AssetMigrationResult> tracker,
            TokenCredential credential,
            TransformFactory transformFactory,
            ILogger<StorageMigrator> logger,
            IMigrationConfiguration configuration) 
        {
            _tracker = tracker;
            _credential = credential;
            _transformFactory = transformFactory;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<AssetMigrationResult> Migrate(
            string workingDirectory,
            string subscriptionId,
            string resourceGroup,
            OutputType outputType,
            string accountName, 
            string targetStorageName, 
            string containerName,
            string fileShareKey,
            string fileShareAccountName,
            string fileShareContainerName,
            string baseWorkingDir,
            string? targetContainerName)
        {
            var globaloptions = new GlobalOptions(subscriptionId, resourceGroup, CloudType.Azure, LogLevel.Debug, "");

            var storageOptions = new StorageOptions
            (
                accountName,
                targetStorageName,
                Contracts.Packager.Shaka,
                string.IsNullOrEmpty(targetContainerName) ? "${ContainerName}" : string.Empty,
                "manifest",
                containerName,
                targetContainerName,
                Path.Combine(workingDirectory, "AMSMigrate"),
                true,
                true,
                true,
                false,
                false,
                2,
                1,
                false,
                null,
                outputType,
                fileShareKey, 
                fileShareAccountName, 
                fileShareContainerName, 
                baseWorkingDir
            );

            var cancelationToken = new CancellationToken();

            var storageMigrator = new StorageMigrator(globaloptions, storageOptions, _tracker, _credential, _transformFactory, _logger, _configuration);
            var result = await storageMigrator.MigrateAsync(cancelationToken);

            return result;
        }
    }
}
