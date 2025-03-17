using './main.bicep'

param projectName = 'amsmigration'

param environment = readEnvironmentVariable('ENVIRONMENT', '')
param containerRegistryName = readEnvironmentVariable('CONTAINER_REGISTRY', '')

param cosmosDbContainerName = readEnvironmentVariable('COSMOS_DB_CONTAINER', '')
param cosmosDbResourceGroup = readEnvironmentVariable('COSMOS_DB_RG', '')
param useExistingCosmosDb = bool(readEnvironmentVariable('USE_EXISTING_COSMOS_DB', 'false'))
param existingCosmosDbName  = readEnvironmentVariable('EXISTING_COSMOS_DB_NAME', '')

param sbMessagesTTLHours = readEnvironmentVariable('SERVICEBUS_MESSAGES_TTL', '10')

param containerAppJobMigrate = {
  imageName: readEnvironmentVariable('CONTAINER_APP_JOB_IMAGE_NAME', '')
  imageTag: readEnvironmentVariable('CONTAINER_APP_JOB_IMAGE_TAG', '')
}

param containerAppApi = {
  imageName: readEnvironmentVariable('CONTAINER_APP_API_IMAGE_NAME', '')
  imageTag: readEnvironmentVariable('CONTAINER_APP_API_IMAGE_TAG', '')
  authApiKey: readEnvironmentVariable('CONTAINER_APP_API_AUTH_API_KEY', '')
}

param containerAppJobScheduled = {
  imageName: readEnvironmentVariable('CONTAINER_APP_JOB_SCHEDULED_IMAGE_NAME', '')
  imageTag: readEnvironmentVariable('CONTAINER_APP_JOB_SCHEDULED_IMAGE_TAG', '')
}

param sqlDatabaseParameters = {
  sqlSchemaName: readEnvironmentVariable('AZURE_SQL_SCHEMA_NAME', 'MSLCatalog')
  sqlTableName: readEnvironmentVariable('AZURE_SQL_TABLE_NAME', 'Lesson')
  sqlColumnName: readEnvironmentVariable('AZURE_SQL_COLUMN_NAME', 'DownloadUrl')
  sqlMigrationColumnName: readEnvironmentVariable('AZURE_SQL_MIGRATION_COLUMN_NAME', 'MigrationUrl')
}

param amsAccountName = readEnvironmentVariable('AMS_ACCOUNT_NAME', '')
param mainResourceGroupName = readEnvironmentVariable('MAIN_RESOURCE_GROUP_NAME', '')
param mainSubscriptionId = readEnvironmentVariable('MAIN_SUBSCRIPTION_ID', '')
param targetStorageAccountName = readEnvironmentVariable('TARGET_STORAGE_ACCOUNT_NAME', '')

param sqlConnectionString = readEnvironmentVariable('SQL_CONNECTION_STRING', '')
param targetStorageConnectionString = readEnvironmentVariable('TARGET_STORAGE_CONNECTION_STRING', '')
