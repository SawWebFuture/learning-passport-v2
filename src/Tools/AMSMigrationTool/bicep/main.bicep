@description('Environment name. e.g. dev, prod.')
param environment string

@description('Project name to include in the resources name.')
param projectName string

@description('Resource name of the container registry.')
param containerRegistryName string

@description('Name of the CosmosDb container to work with. A container per MigrationTool')
param cosmosDbContainerName string
var cosmodDbContainerName = useExistingCosmosDb ? cosmosDbContainerName : '${resourceNamePrefix}-container'

@description('Name of the Resource Group where the CosmosDb instance resides.')
param cosmosDbResourceGroup string

@description('CosmosDb name of the existing instance.')
param existingCosmosDbName string

@description('Indicates whether the existing CosmosDb instance is used.')
param useExistingCosmosDb bool

@description('Container image of the migration api.')
param containerAppApi {
  imageName: string
  imageTag: string
  authApiKey: string
}

@description('Container image of the migration job.')
param containerAppJobMigrate {
  imageName: string
  imageTag: string
}

@description('Container image of the scheduled job that monitors AMS for new assets.')
param containerAppJobScheduled {
  imageName: string
  imageTag: string
}

@description('Sql database configuration params.')
param sqlDatabaseParameters {
  sqlSchemaName: string
  sqlTableName: string
  sqlColumnName: string
  sqlMigrationColumnName: string
}

@description('AMS Account Name.')
param amsAccountName string

@description('Resource group name where the main resources where created. E.g.: AMS, key vault, etc.')
param mainResourceGroupName string

@description('Subscription Id where the main resources where created.')
param mainSubscriptionId string

@description('Resource name prefix: {environment}-{projectName}.')
var resourceNamePrefix = '${environment}-${projectName}'

@description('Target storage account name')
param targetStorageAccountName string

@description('Default service bus message TTL')
param sbMessagesTTLHours string

@secure()
param sqlConnectionString string

@secure()
param targetStorageConnectionString string

@description('Default name for the CosmosDb database')
var migrationDatabaseName = 'ams-migration'

module userAssignedIdentity 'userAssignedIdentity.bicep' = {
  name: 'userAssignedIdentity-module'
  params: {
    userAssignedIdentityName: '${resourceNamePrefix}-umi'
    location: resourceGroup().location
  }
}

module userAssignedIdentityMaingRGRoleAssignments 'userAssignedIdentityMainRGRoleAssignments.bicep' = {
  name: 'userAssignedIdentityMainRGRoleAssignments-module'
  scope: resourceGroup(mainSubscriptionId, mainResourceGroupName)
  params: {
    userAssignedIdentity: {
      identityObjectId: userAssignedIdentity.outputs.identityObjectId
      identityPrincipalId: userAssignedIdentity.outputs.identityPrincipalId
      identityResourceId: userAssignedIdentity.outputs.identityResourceId
      identityTenantId: userAssignedIdentity.outputs.identityTenantId
    }
  }
}
 
module containerRegistry 'containerRegistry.bicep' = {
  name: 'container-registry-module'
  params: {
    containerRegistryName: containerRegistryName
    managedIdentityPrincipalId: userAssignedIdentity.outputs.identityPrincipalId
  }
}

module logAnalytics 'logAnalytics.bicep' = {
  name: 'log-analytics-module'
  params: {
    resourceNamePrefix: resourceNamePrefix
    location: resourceGroup().location
  }
}

module servicebus 'servicebus.bicep' = {
  name: 'servicebus-module'
  params: {
    resourceNamePrefix: resourceNamePrefix
    location: resourceGroup().location
    managedIdentityPrincipalId: userAssignedIdentity.outputs.identityPrincipalId
    sbMessagesTTLHours: sbMessagesTTLHours
    workspaceId: logAnalytics.outputs.workspaceId
  }
} 

module fileShare 'fileShare.bicep' = {
  name: 'fileshare-module'
  params: {
    resourceNamePrefix: resourceNamePrefix
    location: resourceGroup().location
  }
}

module vnet 'vnet.bicep' = {
  name: 'vnet-module'
  params: {
    resourceNamePrefix: resourceNamePrefix
    location: resourceGroup().location
  }
}

module managedEnvironment 'managedEnvironment.bicep' = {
  name: 'managedenvironment-module'
  params: {
    containerAppEnvironmentSubnetId: vnet.outputs.vnetProperties.containerAppEnvironmentSubnetId
    storageAccountName: fileShare.outputs.storageAccountName
    fileShareName: fileShare.outputs.fileShareName
    logAnalyticsWorkspaceName: logAnalytics.outputs.workspaceName
    location: resourceGroup().location
    resourceNamePrefix: resourceNamePrefix
  }
}


module existingCosmosDb 'existingcosmosdb.bicep' = if (useExistingCosmosDb) {
  name: 'existingcosmosdb-module'
  scope: resourceGroup(cosmosDbResourceGroup)
  params: {
    cosmosDbName: existingCosmosDbName
    resourceNamePrefix: resourceNamePrefix
    containerAppEnvironmentSubnetId: vnet.outputs.vnetProperties.containerAppEnvironmentSubnetId
    managedIdentityPrincipalId: userAssignedIdentity.outputs.identityPrincipalId
    managedIdentityResourceId: userAssignedIdentity.outputs.identityResourceId
  }
}

module cosmosDb 'cosmosDb.bicep' = if (!useExistingCosmosDb) {
  name: 'cosmosDb-module'
  params: {
    containerAppEnvironmentSubnetId: vnet.outputs.vnetProperties.containerAppEnvironmentSubnetId
    resourceNamePrefix: resourceNamePrefix
    location: resourceGroup().location
    migrationDatabaseName: migrationDatabaseName
  }
}


var cosmosDbResourceGroupName = useExistingCosmosDb ? cosmosDbResourceGroup : resourceGroup().name
var cosmosDbName = useExistingCosmosDb ? existingCosmosDbName : cosmosDb.outputs.cosmosDbName
module cosmosDbRoleAssignments 'cosmosdbRoleAssignments.bicep' = {
  name: 'cosmosdbRoleAssignments-module'
  scope: resourceGroup(cosmosDbResourceGroupName)
  params: {
    cosmosDbName: cosmosDbName
    managedIdentityPrincipalId: userAssignedIdentity.outputs.identityPrincipalId
    migrationTrackingContainerName: cosmodDbContainerName
    migrationDatabaseName: migrationDatabaseName
  }
}

module containerApps 'containerApps.bicep' = {
  name: 'containerapps-module'
  params: {
    resourceNamePrefix: resourceNamePrefix
    location: resourceGroup().location
    amsAccountName: amsAccountName
    mainResourceGroupName: mainResourceGroupName
    customerSubscriptionId: mainSubscriptionId
    containereRegistryLoginServer: containerRegistry.outputs.loginServer
    applicationInsightsName: logAnalytics.outputs.applicationInsightsName
    storageAccountParams:{
      storageAccountName: fileShare.outputs.storageAccountName
      targetStorageAccountName: targetStorageAccountName
    }
    fileShareName: fileShare.outputs.fileShareName
    containerAppEnvironmentName: managedEnvironment.outputs.containerAppEnvironmentName
    managedEnvStorageName: managedEnvironment.outputs.managedEnvStorageName
    managedIdentity: {
      id: userAssignedIdentity.outputs.identityResourceId
      clientId: userAssignedIdentity.outputs.identityObjectId
    }
    servicebus: {
      namespaceName: servicebus.outputs.namespaceName
      queueBatchesName: servicebus.outputs.queueBatchesName
      sbMessagesTTLHours: sbMessagesTTLHours
    }
    containerAppApiParams: {
      imageName: containerAppApi.imageName
      imageTag: containerAppApi.imageTag
      authApiKey: containerAppApi.authApiKey
    }
    containerAppJobMigrateParams: {
      imageName: containerAppJobMigrate.imageName
      imageTag: containerAppJobMigrate.imageTag
    }
    containerAppJobScheduledParams: {
      imageName: containerAppJobScheduled.imageName
      imageTag: containerAppJobScheduled.imageTag
    }
    sqlDatabaseParams: {
      sqlSchemaName: sqlDatabaseParameters.sqlSchemaName
      sqlTableName: sqlDatabaseParameters.sqlTableName
      sqlColumnName: sqlDatabaseParameters.sqlColumnName
      sqlMigrationColumnName: sqlDatabaseParameters.sqlMigrationColumnName
    }
    cosmosDbParams: {
      cosmosDbName: cosmosDbName
      cosmosDbContainerName: cosmodDbContainerName
    }
    sqlConnectionString: sqlConnectionString
    targetStorageConnectionString: targetStorageConnectionString
  }
} 
