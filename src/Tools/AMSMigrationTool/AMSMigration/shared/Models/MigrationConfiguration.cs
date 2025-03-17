namespace shared.Models
{
    public interface IMigrationConfiguration
    {
        /// <summary>
        /// Connection string to the Azure SQL database where the assets/lessons are stored
        /// </summary>
        string AZURE_SQL_CONNECTION_STRING { get; set; }
        /// <summary>
        /// Schema name of the Azure SQL database where the assets/lessons are stored
        /// </summary>
        string AZURE_SQL_SCHEMA_NAME { get; set; }
        /// <summary>
        /// Table name of the Azure SQL database where the assets/lessons are stored
        /// </summary>
        string AZURE_SQL_TABLE_NAME { get; set; }
        /// <summary>
        /// TODO
        /// </summary>
        string AZURE_SQL_COLUMN_NAME { get; set; }
        /// <summary>
        /// Name of the column in the Azure SQL database where the playback URL is stored
        /// </summary>
        string AZURE_SQL_MIGRATION_COLUMN_NAME { get; set; }
        /// <summary>
        /// TODO
        /// </summary>
        string AZURE_SQL_CONTENT_PLACEHOLDER { get; set; }
        /// <summary>
        /// TODO
        /// </summary>
        string WORKING_DIRECTORY { get; set; }
        /// <summary>
        /// Key of the file share used to link the storage account with the container app. Not required for local development
        /// </summary>
        string FILE_SHARE_KEY { get; set; }
        /// <summary>
        /// Account name of the file share used to link the storage account with the container app. Not required for local development
        /// </summary>
        string FILE_SHARE_ACCOUNT_NAME { get; set; }
        /// <summary>
        /// Name of the file share used to link the storage account with the container app. Not required for local development
        /// </summary>
        string FILE_SHARE_NAME { get; set; }
        /// <summary>
        /// Service bus namespace the solution uses to communicate between services
        /// </summary>
        string SERVICEBUS_NAMESPACE { get; set; }
        /// <summary>
        /// Service bus messages tTL
        /// </summary>
        int SERVICEBUS_MESSAGES_TTL { get; set; }
        /// <summary>
        /// Service bus queue the solution uses to communicate between services
        /// </summary>
        string SERVICEBUS_QUEUE { get; set; }
        /// <summary>
        /// Endpoint of the Cosmos DB instance where the solution stores the status of the migration
        /// </summary>
        string COSMOS_DB_ENDPOINT { get; set; }
        /// <summary>
        /// Connection string to the Cosmos DB instance where the solution stores the status of the migration
        /// </summary>
        string COSMOS_DB_CONNECTION_STRING { get; set; }
        /// <summary>
        /// Container name in the Cosmos DB instance where the solution stores the status of the migration
        /// </summary>
        string COSMOS_DB_CONTAINER { get; set; }
        /// <summary>
        /// API key used to authenticate against the Migration API
        /// </summary>
        string AUTH_API_KEY { get; set; }
        /// <summary>
        /// Name of the Azure Media Services account where the assets to be migrated are stored
        /// </summary>
        string AMS_ACCOUNT_NAME { get; set; }
        /// <summary>
        /// Batch size of assets to be processed in a single batch by the Migration Cron Job
        /// </summary>
        int BATCH_SIZE { get; set; }
        /// <summary>
        /// Flag to enable/disable the processing of the next batch of assets by the Migration Cron Job
        /// </summary>
        bool ENABLE_PROCESS_NEXT_BATCH { get; set; }
        /// <summary>
        /// Max number of attempts to process an asset before marking it as failed
        /// </summary>
        int MAX_ALLOWED_ATTEMPTS_PER_ASSET { get; set; }
        /// <summary>
        /// Shaka packager output type
        /// </summary>
        string OUTPUT_TYPE { get; set; }
        /// <summary>
        /// Name of the resource group where the Azure Media Services account is located
        /// </summary>
        string RESOURCE_GROUP_NAME { get; set; }
        /// <summary>
        /// Subscription Id where the Azure Media Services account is located
        /// </summary>
        string SUBSCRIPTION_ID { get; set; }
        /// <summary>
        /// Prefix for the container name where the assets are migrated to
        /// </summary>
        string TARGET_CONTAINER_NAME_PREFIX { get; set; }
        /// <summary>
        /// Name of the storage account where the assets are migrated to
        /// </summary>
        string TARGET_STORAGE_ACCOUNT_NAME { get; set; }
        
        /// <inheritdoc />
        string TARGET_STORAGE_CONNECTION_STRING { get; set; }
    }

    public class MigrationConfiguration : IMigrationConfiguration
    {
        /// <summary>
        /// Connection string to the Azure SQL database where the assets/lessons are stored
        /// </summary>
        public string AZURE_SQL_CONNECTION_STRING { get; set; } = string.Empty;
        /// <summary>
        /// Schema name of the Azure SQL database where the assets/lessons are stored
        /// </summary>
        public string AZURE_SQL_SCHEMA_NAME { get; set; } = "MSLCatalog";
        /// <summary>
        /// Table name of the Azure SQL database where the assets/lessons are stored
        /// </summary>
        public string AZURE_SQL_TABLE_NAME { get; set; } = "Lesson";
        /// <summary>
        /// TODO
        /// </summary>
        public string AZURE_SQL_COLUMN_NAME { get; set; } = "DownloadUrl";
        /// <summary>
        /// Name of the column in the Azure SQL database where the playback URL is stored
        /// </summary>
        public string AZURE_SQL_MIGRATION_COLUMN_NAME { get; set; } = "PlaybackUrl";
        /// <summary>
        /// TODO
        /// </summary>
        public string AZURE_SQL_CONTENT_PLACEHOLDER { get; set; } = "{ContentEndpoint}";
        /// <summary>
        /// TODO
        /// </summary>
        public string WORKING_DIRECTORY { get; set; } = string.Empty;
        /// <summary>
        /// TODO
        /// </summary>
        public string FILE_SHARE_KEY { get; set; } = string.Empty;
        /// <summary>
        /// TODO
        /// </summary>
        public string FILE_SHARE_ACCOUNT_NAME { get; set; } = string.Empty;
        /// <summary>
        /// TODO
        /// </summary>
        public string FILE_SHARE_NAME { get; set; } = string.Empty;
        /// <summary>
        /// Service bus namespace the solution uses to communicate between services
        /// </summary>
        public string SERVICEBUS_NAMESPACE { get; set; } = string.Empty;
        /// <summary>
        /// Service bus queue the solution uses to communicate between services
        /// </summary>
        public string SERVICEBUS_QUEUE { get; set; } = string.Empty;
        /// <summary>
        /// Service bus messages TTL
        /// </summary>
        public int SERVICEBUS_MESSAGES_TTL { get; set; } = 10;
        /// <summary>
        /// Endpoint of the Cosmos DB instance where the solution stores the status of the migration
        /// </summary>
        public string COSMOS_DB_ENDPOINT { get; set; } = string.Empty;
        /// <summary>
        /// Connection string to the Cosmos DB instance where the solution stores the status of the migration
        /// </summary>
        public string COSMOS_DB_CONNECTION_STRING { get; set; } = string.Empty;
        /// <summary>
        /// Container name in the Cosmos DB instance where the solution stores the status of the migration
        /// </summary>
        public string COSMOS_DB_CONTAINER { get; set; } = string.Empty;
        /// <summary>
        /// API key used to authenticate against the Migration API
        /// </summary>
        public string AUTH_API_KEY { get; set; } = string.Empty;
        /// <summary>
        /// Flag to enable/disable the processing of the next batch of assets by the Migration Cron Job
        /// </summary>
        public bool ENABLE_PROCESS_NEXT_BATCH { get; set; } = true;
        /// <summary>
        /// Batch size of assets to be processed in a single batch by the Migration Cron Job
        /// </summary>
        public int BATCH_SIZE { get; set; } = 1000;
        /// <summary>
        /// Max number of attempts to process an asset before marking it as failed
        /// </summary>
        public int MAX_ALLOWED_ATTEMPTS_PER_ASSET { get; set; } = 3;
        /// <summary>
        /// Subscription Id where the Azure Media Services account is located
        /// </summary>
        public string SUBSCRIPTION_ID { get; set; } = string.Empty;
        /// <summary>
        /// Name of the resource group where the Azure Media Services account is located
        /// </summary>
        public string RESOURCE_GROUP_NAME { get; set; } = string.Empty;
        /// <summary>
        /// Name of the Azure Media Services account where the assets to be migrated are stored
        /// </summary>
        public string AMS_ACCOUNT_NAME { get; set; } = string.Empty;
        /// <summary>
        /// Name of the storage account where the assets are migrated to
        /// </summary>
        public string TARGET_STORAGE_ACCOUNT_NAME { get; set; } = string.Empty;
        /// <summary>
        /// Prefix for the container name where the assets are migrated to
        /// </summary>
        public string TARGET_CONTAINER_NAME_PREFIX { get; set; } = Constants.DefaultTargetContainerNamePrefix;
        /// <summary>
        /// Shaka packager output type
        /// </summary>
        public string OUTPUT_TYPE { get; set; } = "Segments";

        /// <summary>
        /// Gets or sets the target storage account connection string
        /// </summary>
        public string TARGET_STORAGE_CONNECTION_STRING { get; set; } = string.Empty;
    }
}
