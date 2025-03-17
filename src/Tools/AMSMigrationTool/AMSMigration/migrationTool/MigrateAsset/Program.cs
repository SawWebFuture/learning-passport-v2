using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using shared.Models;
using shared.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using AMSMigrate.Ams;
using Microsoft.ApplicationInsights;
using Spectre.Console;

namespace MigrateAsset
{
    class Program
    {
        private static ILogger? _logger;
        private static TelemetryClient? _telemetryClient;
        private static IMigrationConfiguration? _configuration;
        private static ServiceBusReceiver? _servicebusReceiver;
        private static ICosmosService? _cosmosService;
        private static IBatchService? _batchService;
        private static ISqlService? _sqlService;

        static async Task Main(string[] args)
        {
            IServiceCollection services = new ServiceCollection();
            Startup startup = new();
            startup.ConfigureServices(services);
            IServiceProvider serviceProvider = services.BuildServiceProvider();

            _logger = serviceProvider.GetRequiredService<ILogger<Program>>();
            _telemetryClient = serviceProvider.GetRequiredService<TelemetryClient>();
            _configuration = serviceProvider.GetRequiredService<IMigrationConfiguration>();
            _servicebusReceiver = serviceProvider.GetRequiredService<ServiceBusReceiver>();
            _cosmosService = serviceProvider.GetRequiredService<ICosmosService>();
            _batchService = serviceProvider.GetRequiredService<IBatchService>();
            _sqlService = serviceProvider.GetRequiredService<ISqlService>();

            _logger.LogInformation("START");

            ServiceBusReceivedMessage? message = null;
            string? assetId = null;
            string? batchId = null;
            string? sourceStorageAccountName = null;
            try
            {
                message = await _servicebusReceiver.ReceiveMessageAsync();

                _logger.LogDebug(JsonConvert.SerializeObject(message));

                string body = message.Body.ToString();
                _logger.LogDebug($"MESSAGE RECEIVED - message: {body}");
                var content = JsonConvert.DeserializeObject<MigrateAssetMessage>(body);

                //var content = new MigrateAssetMessage
                //{
                //    SubscriptionId = "8b2d9c90-1d70-496f-a77a-f3433eb32999",
                //    ResourceGroup = "sloth-rg",
                //    SourceStorageAccountName = "slothmedia",
                //    TargetStorageAccountName = "slothmedia",
                //    SourceContainerName = "asset-7cfa9c74-617b-4e8e-8f42-ab92b68e8547",
                //    TargetContainerName = "migrated-asset-7cfa9c74-617b-4e8e-8f42-ab92b68e8547",
                //    AssetId = "ASSET$slothmedia$asset-7cfa9c74-617b-4e8e-8f42-ab92b68e8547",
                //    BatchId = "BATCH$a336b1bd-6c37-4eac-98b3-c8f628462af2",
                //    ProcessNextBatch = false,
                //    OutputType = 0
                //};

                var subscriptionId = content.SubscriptionId;
                var resourceGroup = content.ResourceGroup;
                sourceStorageAccountName = content.SourceStorageAccountName;
                var targetStorageAccountName = content.TargetStorageAccountName;
                var sourceContainerName = content.SourceContainerName;
                var targetContainerName = content.TargetContainerName;
                var outputType = content.OutputType ?? OutputType.Segments;

                assetId = content.AssetId;
                batchId = content.BatchId;
                var processNextBatchIfComplete = content.ProcessNextBatch;

                await _cosmosService.SetAssetRunning(assetId, batchId);

                _logger.LogDebug($"CALL MIGRATOR - message: {body}");

                if (sourceStorageAccountName == targetStorageAccountName && sourceContainerName == targetContainerName)
                {
                    throw new Exception("AssetName and targetContainerName values must be different when using the same Storage Account as source and target for the asset migration.");
                }

                var workingDirectory = _configuration.WORKING_DIRECTORY;
                workingDirectory = !string.IsNullOrEmpty(workingDirectory) ? workingDirectory : Path.GetTempPath();

                var fileShareKey = _configuration.FILE_SHARE_KEY ?? string.Empty;
                var fileShareAccountName = _configuration.FILE_SHARE_ACCOUNT_NAME ?? string.Empty;
                var fileShareContainerName = _configuration.FILE_SHARE_NAME ?? string.Empty;

                AssetMigrationResult result = await AMSMigrate.ContainerMigrator.MigrateAsset(
                    _configuration,
                    workingDirectory, 
                    subscriptionId, 
                    resourceGroup, 
                    outputType, 
                    sourceStorageAccountName, 
                    targetStorageAccountName, 
                    sourceContainerName,
                    fileShareKey,
                    fileShareAccountName,
                    fileShareContainerName,
                    workingDirectory,
                    targetContainerName);

                TrackAssetMigration(assetId, batchId, result.Status, sourceStorageAccountName);

                if (result.Status == AMSMigrate.Contracts.MigrationStatus.Failed
                    || result.Status == AMSMigrate.Contracts.MigrationStatus.Skipped
                    || result.Status == AMSMigrate.Contracts.MigrationStatus.AlreadyMigrated)
                {
                    await _cosmosService.SetAssetError(assetId, batchId, result.Error);
                }
                else if (result.Status == AMSMigrate.Contracts.MigrationStatus.Completed)
                {
                    await _cosmosService.SetAssetCompleted(assetId, batchId, result.OutputPath.ToString(), result.AssetType, result.ManifestName, result.AssetFiles);
                    var batchAsset = await _cosmosService.getItem<BatchAsset>(assetId, assetId);

                    try
                    {
                        if (batchAsset != null)
                        {
                            _logger.LogInformation($"Updating entity with assetId: {assetId}");
                            _sqlService.UpdateAssetUrl(batchAsset);
                        }
                        else
                        {
                            throw new Exception($"BatchAsset {assetId} was not found in cosmos DB");
                        }
                    }
                    catch (Exception ex)
                    {
                        var error = $"An error ocurred while trying to update SQL Database for asset id {assetId} (batch id {batchId}): {ex.Message}";
                        _logger.LogError(ex, error);
                        _logger.LogDebug(error, batchId, assetId);
                        await _cosmosService.SetAssetError(assetId,batchId,error);
                        throw new Exception(error, ex);
                    }

                }

                if (processNextBatchIfComplete)
                {
                    try
                    {
                        var batch = await _cosmosService.getItem<Batch>(batchId, batchId);

                        // Process next batch if sum of counters is equal to number of assets for the batch
                        if (batch.Status != MigrationStatus.Completed)
                        {
                            try
                            {
                                var totalProcessedAssets = 0;

                                var successCounter = await _cosmosService.getItem<SuccessCounter>("SUCCESS", batchId);
                                totalProcessedAssets += successCounter.Count;

                                try
                                {
                                    var errorCounter = await _cosmosService.getItem<ErrorCounter>("ERROR", batchId);
                                    totalProcessedAssets += errorCounter.Count;
                                }
                                catch (Exception ex)
                                {
                                    _logger.LogInformation(ex, $"No errors items found for batch id {batchId}: {ex.Message}");
                                }

                                if (totalProcessedAssets == batch.AssetNumber)
                                {
                                    batch.Status = MigrationStatus.Completed;
                                }
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, $"No success items found for batch id {batchId}: {ex.Message}");
                            }
                        }

                        if (batch.Status == MigrationStatus.Completed)
                        {
                            await _batchService.QueueNextBatch(enableAutoProcessNextBatch: true);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Failed to queue next batch {ex.Message}");
                    }
                }

                TrackMigrationProcess(assetId, batchId, result.Status, sourceStorageAccountName);
                _telemetryClient.TrackException(new Exception("Testing track exception."));
                _logger.LogInformation($"COMPLETE MESSAGE - result: {result.OutputPath}");
            }
            catch (Exception ex)
            {
                _logger.LogError("An error occurred: " + ex.Message);
                _logger.LogError("Stack Trace: " + ex.StackTrace);
                _telemetryClient.TrackException(ex);

                TrackAssetMigration(assetId ?? "<unknown>", batchId ?? "<unknown>", AMSMigrate.Contracts.MigrationStatus.NotMigrated, sourceStorageAccountName ?? "<unknown>");

                throw;
            }
            finally
            {
                await _telemetryClient.FlushAsync(new CancellationToken());
                await _servicebusReceiver.DisposeAsync().ConfigureAwait(false);
            }
        }

        private static void TrackAssetMigration(
            string assetId,
            string batchId,
            AMSMigrate.Contracts.MigrationStatus status,
            string sourceStorageAccount)
        {
            TrackAsset("MigrationJob_AssetMigration", assetId, batchId, status, sourceStorageAccount);
        }

        private static void TrackMigrationProcess(
            string assetId,
            string batchId,
            AMSMigrate.Contracts.MigrationStatus status,
            string sourceStorageAccount)
        {
            TrackAsset("MigrationJob_MigrationProcessEnd", assetId, batchId, status, sourceStorageAccount);
        }

        private static void TrackAsset(
            string metricName,
            string assetId,
            string batchId,
            AMSMigrate.Contracts.MigrationStatus status,
            string sourceStorageAccount)
        {
            var dimensions = new Dictionary<string, string>();
            dimensions["assetId"] = assetId;
            dimensions["batchId"] = batchId;
            dimensions["status"] = status.ToString();
            dimensions["sourceStorageAccount"] = sourceStorageAccount;

            _telemetryClient?.TrackEvent(metricName, dimensions);
        }
    }
}
