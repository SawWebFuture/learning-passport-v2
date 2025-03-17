using Azure.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using shared;
using shared.Models;
using shared.Services;

namespace MigrationCronJob
{
    class Program
    {
        private static ILogger? _logger;
        private static ICosmosService? _cosmosService;
        private static IBatchService? _batchService;
        private static IMigrationConfiguration? _configuration;

        static async Task Main(string[] args)
        {
            var services = new ServiceCollection();
            var startup = new Startup();
            startup.ConfigureServices(services);
            var serviceProvider = services.BuildServiceProvider();

            _logger = serviceProvider.GetRequiredService<ILogger<Program>>();
            _cosmosService = serviceProvider.GetRequiredService<ICosmosService>();
            _batchService = serviceProvider.GetRequiredService<IBatchService>();
            _configuration = serviceProvider.GetRequiredService<IMigrationConfiguration>();
            _logger.LogInformation("START");

            try
            {
                if (_configuration == null)
                {
                    _logger.LogError("Configuration settings not found! ConfigurationName: {appName}", Constants.ConfigurationName);
                    return;
                }

                var defaultAzureCredential = new DefaultAzureCredential();
                var mediaService = new AmsService(defaultAzureCredential, _configuration.SUBSCRIPTION_ID, _configuration.RESOURCE_GROUP_NAME);

                _logger.LogInformation("Running scheduled migration for AMS account: {amsAccountName}", _configuration.AMS_ACCOUNT_NAME);

                var amsAssets = await mediaService.GetAssets(_configuration.AMS_ACCOUNT_NAME);

                var joinedAssets = _batchService.PrepareAssetsFromAms(
                        _configuration.SUBSCRIPTION_ID,
                        _configuration.RESOURCE_GROUP_NAME,
                        _configuration.AMS_ACCOUNT_NAME,
                        _configuration.TARGET_STORAGE_ACCOUNT_NAME,
                        _configuration.TARGET_CONTAINER_NAME_PREFIX,
                        _configuration.OUTPUT_TYPE,
                        amsAssets);


                var assetsForBatching = await _batchService.FilterExistingNonErrorAssets(_configuration.MAX_ALLOWED_ATTEMPTS_PER_ASSET, _configuration.SERVICEBUS_MESSAGES_TTL, joinedAssets);

                if (assetsForBatching.Count() > 0)
                {
                    var batches = await _batchService.BuildBatchesAndAssets(_configuration.BATCH_SIZE, -1, assetsForBatching);

                    _logger.LogInformation("Created {batchesCount} batches for {assetsForBatchingCount} assets.", batches.Count, assetsForBatching.Count);

                    var firstBatch = batches.First();

                    var result = await _batchService.QueueBatch(firstBatch, _configuration.ENABLE_PROCESS_NEXT_BATCH);

                    if (result == null)
                    {
                        _logger.LogError("There was an error setting the batch for queue - Batch {batchId}", firstBatch.Id);
                    }

                    _logger.LogInformation("Queued batch {batchId} for account {amsAccountName}", firstBatch.Id, _configuration.AMS_ACCOUNT_NAME);
                }
                else
                {
                    _logger.LogInformation("Found no new assets for AMS account: {amsAccountName}", _configuration.AMS_ACCOUNT_NAME);
                }
                _logger.LogInformation($"COMPLETED");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error running scheduled migration job: {message}", ex.Message);
                throw;
            }
        }
    }
}
