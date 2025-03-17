param(
    [Parameter(Mandatory = $true)]
    [string]$customerSubscriptionId,
    
    [Parameter(Mandatory = $true)]
    [string]$migrationToolSubscriptionId,
    
    [Parameter(Mandatory = $true)]
    [string]$migrationToolResourceGroupName,
    
    [Parameter(Mandatory = $true)]
    [string]$containerRegistryName,
    
    [Parameter(Mandatory = $true)]
    [string]$resourcePrefix,
    
    [Parameter(Mandatory = $true)]
    [string]$mainResourceGroupName, 
    
    [Parameter(Mandatory = $false)]
    [string]$cosmosDbContainerName,
    
    [Parameter(Mandatory = $false)]
    [string]$cosmosDbResourceGroupName,
    
    [Parameter(Mandatory = $false)]
    [string]$existingCosmosDbName = '',
    
    [Parameter(Mandatory = $false)]
    [string]$useExistingCosmosDb = 'false',
    
    [Parameter(Mandatory = $true)]
    [string]$targetStorageAccountName,

    [Parameter(Mandatory = $true)]
    [string]$storageConnectionString,

    [Parameter(Mandatory = $true)]
    [string]$sqlConnectionString,
    
    [Parameter(Mandatory = $true)]
    [string]$containerAppApiAuthApiKey, 
    
    [Parameter(Mandatory = $false)]
    [string]$containerAppImageTag = 'latest',
    
    [Parameter(Mandatory = $false)]
    [string]$sbMessagesTTLHours = '10'
)

$ErrorActionPreference = "Stop"
$env:ENVIRONMENT = $resourcePrefix
$env:CONTAINER_REGISTRY = $containerRegistryName

$env:CONTAINER_APP_JOB_IMAGE_NAME = 'ams-migration-asset'
$env:CONTAINER_APP_JOB_IMAGE_TAG = $containerAppImageTag

$env:CONTAINER_APP_API_IMAGE_NAME = 'ams-migration-api'
$env:CONTAINER_APP_API_IMAGE_TAG = $containerAppImageTag
$env:CONTAINER_APP_API_AUTH_API_KEY = $containerAppApiAuthApiKey

$env:CONTAINER_APP_JOB_SCHEDULED_IMAGE_NAME = 'ams-migration-scheduled'
$env:CONTAINER_APP_JOB_SCHEDULED_IMAGE_TAG = $containerAppImageTag

az account set --subscription $customerSubscriptionId
Set-AzContext -Subscription $customerSubscriptionId
$mediaService = Get-AzMediaService -ResourceGroupName $mainResourceGroupName

$env:AMS_ACCOUNT_NAME = $mediaService.AccountName # Name of the Azure Media Services account
$env:MAIN_RESOURCE_GROUP_NAME = $mainResourceGroupName # Name of the resource group where main resources are located (e.g.: Azure Media Services, Key Vault, etc.)
$env:MIGRATION_TOOL_RESOURCE_GROUP_NAME = $migrationToolResourceGroupName # Name of the resource group where the resources will be created
$env:MAIN_SUBSCRIPTION_ID = $customerSubscriptionId # Subscription ID where the main resources are located

#SQL Server Configuration
$env:AZURE_SQL_SCHEMA_NAME = 'MSLCatalog'
$env:AZURE_SQL_TABLE_NAME = 'Lesson'
$env:AZURE_SQL_COLUMN_NAME = 'DownloadUrl'
$env:AZURE_SQL_MIGRATION_COLUMN_NAME = 'PlaybackUrl'
$env:SQL_CONNECTION_STRING = $sqlConnectionString

# CosmosDB
$env:COSMOS_DB_CONTAINER = $cosmosDbContainerName
$env:COSMOS_DB_RG = $cosmosDbResourceGroupName
$env:EXISTING_COSMOS_DB_NAME = $existingCosmosDbName
$env:USE_EXISTING_COSMOS_DB = $useExistingCosmosDb

# Storage
$env:TARGET_STORAGE_ACCOUNT_NAME = $targetStorageAccountName
$env:TARGET_STORAGE_CONNECTION_STRING = $storageConnectionString

# Service bus
$env:SERVICEBUS_MESSAGES_TTL = $sbMessagesTTLHours

az bicep build -f ..\bicep\main.bicep
az bicep build-params -f ..\bicep\main.bicepparam --outfile ..\bicep\main.parameters.json

az account set --subscription $migrationToolSubscriptionId
az stack group create --name $env:ENVIRONMENT --resource-group $env:MIGRATION_TOOL_RESOURCE_GROUP_NAME --template-file ..\bicep\main.json --deny-settings-mode none --parameters ..\bicep\main.parameters.json --action-on-unmanage deleteResources
if (-not $?) {
    throw "There was an error while trying to create the stack group $env:ENVIRONMENT in resource group $env:MIGRATION_TOOL_RESOURCE_GROUP_NAME."
}