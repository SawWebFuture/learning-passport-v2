using Azure;
using Azure.Data.Tables;
using Azure.Identity;
using Azure.ResourceManager.Media;
using Microsoft.Azure.Cosmos.Linq;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using shared.Models;

namespace shared.Services
{
    public class StorageTableService
    {
        private readonly string _tableName = "UnilyVideos";
        private readonly string _jobIdentifier = "JobIdentifiers";
        private readonly string _partitionKey = "MediaContent";
        private readonly string _outputStorageAccountNameField = "OutputStorageAccountName";
        private readonly string _outputContainerNameField = "OutputContainerName";
        private readonly int _maxRetries = 3;
        private readonly TableClient _tableClient;
        private readonly ILogger _logger;

        public StorageTableService(string storageAccount, ILogger logger)
        {
            _tableClient = new TableClient(new Uri($"https://{storageAccount}.table.core.windows.net"), _tableName, new DefaultAzureCredential());
            _logger = logger;
        }

        public async Task<Dictionary<string, List<string>>> GetTableData(bool filterAlreadyMigratedAssets = true)
        {
            var queryResultsFilter = _tableClient.QueryAsync<TableEntity>(filter: $"PartitionKey eq '{_partitionKey}'");
            var rowData = new Dictionary<string, List<string>>();

            await foreach (Page<TableEntity> page in queryResultsFilter.AsPages())
            {
                foreach (TableEntity qEntity in page.Values)
                {
                    var jobIdentifierString = qEntity.GetString(_jobIdentifier);
                    var outputContainerName = qEntity.GetString(_outputContainerNameField);
                    var outputStorageAccountName = qEntity.GetString(_outputStorageAccountNameField);

                    var validJobIdentifier = !string.IsNullOrEmpty(jobIdentifierString) && jobIdentifierString != "null";
                    var assetIsNotMigrated = string.IsNullOrEmpty(outputContainerName) && string.IsNullOrEmpty(outputStorageAccountName);

                    if (validJobIdentifier)
                    {
                        if (filterAlreadyMigratedAssets)
                        {
                            if (assetIsNotMigrated)
                            {
                                ProcessRowData(rowData, qEntity, jobIdentifierString);
                            }
                        }
                        else
                        {
                            ProcessRowData(rowData, qEntity, jobIdentifierString);
                        }
                    }
                }
            }

            return rowData;
        }

        public List<string> GetMigratedAssets()
        {
            var queryResultsFilter = _tableClient.Query<TableEntity>(filter: $"PartitionKey eq '{_partitionKey}'").ToList();
            var migratedAssets = new List<string>();

            foreach (TableEntity qEntity in queryResultsFilter)
            {
                GetOutputData(migratedAssets, qEntity);
            }

            return migratedAssets;
        }

        public List<TableEntity> GetAllTableData()
        {
            var queryResultsFilter = _tableClient.Query<TableEntity>(filter: $"PartitionKey eq '{_partitionKey}'").ToList();
            var rowData = new List<TableEntity>();

            foreach (TableEntity qEntity in queryResultsFilter)
            {
                rowData.Add(qEntity);
            }

            return rowData;
        }

        public async Task UpdateMigrationOutput(string rowKey, string targetStorageAccountName, string targetContainerName)
        {
            var retryCount = 0;

            while (retryCount < _maxRetries)
            {
                try
                {
                    var response = await _tableClient.GetEntityAsync<TableEntity>(_partitionKey, rowKey);

                    if (response != null)
                    {
                        var entity = response.Value;

                        entity[_outputStorageAccountNameField] = targetStorageAccountName;
                        entity[_outputContainerNameField] = targetContainerName;
  
                        var result = await _tableClient.UpdateEntityAsync(entity, entity.ETag, TableUpdateMode.Merge);

                        if (result != null)
                        {
                            _logger.LogInformation($"Updated entity {result.Status} {result.ReasonPhrase}");
                        }
                        else
                        {
                            _logger.LogInformation($"Update result was null");
                        }

                        return;
                    }
                    else
                    {
                        _logger.LogInformation($"Entity not found in table storage - rowKey: {rowKey}.");
                    }
                }
                catch (RequestFailedException ex) when (ex.Status == 412 && retryCount < _maxRetries - 1)
                {  
                    retryCount++;

                    _logger.LogInformation($"ETag mismatch detected. Retrying update attempt {retryCount} of {_maxRetries}.");
                    await Task.Delay(TimeSpan.FromSeconds(1));
                }
                catch (RequestFailedException ex) when (ex.Status == 412)
                { 
                    _logger.LogError($"ETag mismatch error after {_maxRetries} attempts: {ex.Message}");
                    throw;
                }
                catch (Exception ex)
                { 
                    _logger.LogError($"An error occurred while updating the entity: {ex.Message}");
                    throw;
                }
            }
        }

        public async Task InsertTableRow(Dictionary<string, object> row)
        {
            await _tableClient.AddEntityAsync(new TableEntity(row));
        }

        private void ProcessRowData(Dictionary<string, List<string>> rowData, TableEntity qEntity, string jobIdentifierString)
        {
            try
            {
                var outputAssets = JsonConvert.DeserializeObject<List<JobIdentifier>>(jobIdentifierString)
                    .GroupBy(jobIdentifier => jobIdentifier.OutputAssetName)
                    .Select(jobIdentifier => jobIdentifier.First())
                    .Where(outputAsset => !string.IsNullOrEmpty(outputAsset.OutputAssetName) && 
                        outputAsset.OutputAssetName != "null" &&
                        !string.IsNullOrEmpty(outputAsset.TransformName) &&
                        outputAsset.TransformName.StartsWith("Encode-MediaAdaptiveStreaming"))
                    .Select(asset => asset.OutputAssetName).ToList();

                if (outputAssets.Any())
                {
                    rowData.Add(qEntity.RowKey, outputAssets);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error processing or parsing the job identifiers: {ex.Message}");
            }
        }

        private void GetOutputData(List<string> outputData, TableEntity qEntity)
        {
            if (qEntity.ContainsKey(_outputStorageAccountNameField) && qEntity.ContainsKey(_outputContainerNameField))
            {
                var outputContainerName = qEntity.GetString(_outputContainerNameField);

                if (!string.IsNullOrEmpty(outputContainerName))
                {
                    outputData.Add(outputContainerName);
                }
            }
        }
    }
}
