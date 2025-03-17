# Infrastructure Deployment With Bicep

The deployment of the migration tool consists of a series of steps that can be performed by running some powershell scripts.

## 0. Create Resource Group

Create the Resource group where all the resources will be created

Script: [scripts\0-create-rg.ps1](scripts\0-create-rg.ps1)

### Parameters

| Parameter     | Description   | Type      |
| ------------- | ------------- |------------- |
| resourceGroupName | Name for the Resource Group that will be created |Required |
| location | Location where the resoure group will be created |Required |

## 1. Create Container Registry and Push images

The migration tool uses 3 Docker images. These images are for the monitoring API, the image that processes the migration and a Cron task that is responsible for queuing the assets to be migrated.

We store the images in this Container Registry. We create this resource independently from others as it can be used for multiple environments, or you may want to use an existing one.

This script will create the ACR, build and push the docker images to the created ACR

[scripts\1-create-acr.ps1](scripts\1-create-acr.ps1)

| Parameter     | Description   | Type      |
| ------------- | ------------- |------------- |
| containerRegistryName | Name for the container registry that will be created |Required |
| resourceGroupName | Resource group name where the ACR will be created |Required |
| imageTag | Tag for to push the docker image |Optional, default: "latest" |

## 2. Deploy Migration Resources

This will create all the required infrastructure to run the solution. You will need to have installed the Azure CLI, Bicep CLI, and sufficient permissions to provision everything. We recommend to have `Owner` role over the Resource Group being used.

[scripts\2-deploy-migration-resources.ps1](scripts\2-deploy-migration-resources.ps1)

| Parameter     | Description   | Type      |
| ------------- | ------------- |------------- |
| migrationToolResourceGroupName | Name of the resource group where the resources will be deployed |Required |
| containerRegistryName | Name of the container registry created in the previous step |Required |
| resourcePrefix | Prefix for the all resources and stack name |Required |
| mainResourceGroupName | Name of the resource group where the CT platform is deployed |Required |
| amsAccountName | Azure Media Services Account name |Required |
| azureSqlServerName | Name of the SQL server copied from Azure. Eg:'servername.database.windows.net' |Required |
| azureSqlDbName | Name of the SQL database |Required |
| storageTargetAccountName | Name of the storage account where all the migrated assets will be stored |Required |
| containerAppApiAuthApiKey | Auth API key used to authenticate to the monitoring API |Required |
| cosmosDBContainerName | Name of the CosmosDB Container that will be created for the migration of this environment | Optional |
| useExistingCosmosDB | True if you want to use an already created Cosmos DB account |Optional, Defaut: "false"  |
| existingCosmosDBName | Name of the existing Cosmos DB (if useExistingCosmosDB true) |Optional|
| cosmosDBResourceGroupName | Name of the resource group where the CosmosDb was created (if useExistingCosmosDB true) |Optional |
| azureSqlSchemaName | Name of Schema in SQL database |Optional, default: "MSLCatalog" |
| azureSqlTableName | Name of the Lesson table in SQL database |Optional, default: "Lesson" |
| azureSqlColumnName | Name of the column used to identify the container name of the Lesson |Optional, default: "DownloadUrl" |
| azureSqlMigrationColumnName | Name of the column to update with the migrated asset manifest URL |Optional, default: "PlaybackUrl" |
| containerAppImageTag | Docker image tag |Optional, Default: "latest" |
| sbMessagesTTLHours | Service Bus TTL in hours of messages in the queue. Assets in not completed status will be queued again after this time. |Optional, default: 10 |

### Permissions

The Monitoring API, the Cron Job and the Migration Tool use the same Managed Identity to access the required resources to run. It needs the following permissions for each of the AMS resources / Storage Accounts that need to be migrated.

> The Permissions are already added after executing the deployment script

- Reader
  - To be able to list all Storage Accounts when using the resource manager
- AMS MediaService Operator
  - To access the Assets from AMS.
- Storage blob data contributor
  - To read the containers and set a flag in the container metadata that flags it as migrated.

## 3- Grant Managed Identity permissions in SQL Server database

Execute the following command on the SQL Server to grant permissions to the user-managed identity. Replace the value in square brackets with the name of the user-managed identity created after deployment.

```sql
DROP USER IF EXISTS [name-of-the-user-managed-identity]
CREATE USER [name-of-the-user-managed-identity] FROM EXTERNAL PROVIDER;
 
GRANT SELECT TO [name-of-the-user-managed-identity]
GRANT UPDATE TO [name-of-the-user-managed-identity]
```

## 4- Add PlaybackUrl Column to Lesson table

Once an asset is successfully migrated, the migration tool will update the PlaybackUrl in the Lesson table (SQL Server database). It is necessary to add the PlaybackUrl column to the lesson table.

```sql
ALTER TABLE [MSLCatalog].[Lesson]
ADD PlaybackUrl VARCHAR(255)
```

## 5- Run the Cron Job

The Cron Job process runs every hour and is in charge of queuing the assets that need to be migrated and those that failed and need to be reprocessed. In order to avoid waiting an hour, you can execute the Cron Job manually using the following script:

[scripts\3-run-cron-job.ps1](scripts\3-run-cron-job.ps1)

| Parameter     | Description   | Type      |
| ------------- | ------------- |------------- |
| resourceGroupName | Name of the resource group where the migration tool was deployed |Required |
| resourceNamePrefix | Prefix used when deployed the migration tool |Required |
