param location string = resourceGroup().location
param jobName string
param containerAppsEnvironmentName string
param containerAppsEnvironmentStorageName string
param storageAccountName string
param fileShareName string
param appInsightsName string
param sqlServerName string
param sqlDatabaseName string
param sqlServerAdminLogin string
@secure()
param sqlServerAdminPassword string
param acrName string
param containerImageName string
param containerImageTag string
param serviceBusNamespace string
param serviceBusQueueName string
param userAssignedIdentityId string
param userAssignedIdentityClientId string
param keyVaultIntegrated bool = false

var mountPath = '/mnt/share'
var storageAccountConnectionStringSecretName = 'sg-connection-string-secret'
var sqlConnectionStringSecretName = 'sql-connection-string-secret'

@description('Container app job working directory')
var workingDirectory = '/mnt/share'

@description('Flag that indicate if the container should redirect FFMpeg output to stdout')
var logFFMpegOutputToSdtOut = false

@description('SQL Server Databse Connection String')
var sqlConnectionString = 'metadata=res://*/Mlx.csdl|res://*/Mlx.ssdl|res://*/Mlx.msl;provider=System.Data.SqlClient;provider connection string="Data Source=tcp:${sqlServerName},1433;Initial Catalog=${sqlDatabaseName};Persist Security Info=False;User Id=MLXSQLService@${sqlServerAdminLogin};Password=${sqlServerAdminPassword}MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;App=EntityFramework;Max Pool Size=100;"'

resource applicationInsights 'Microsoft.Insights/components@2020-02-02' existing = {
  name: appInsightsName
}

resource acr 'Microsoft.ContainerRegistry/registries@2023-07-01' existing = {
  name: acrName
}

// We don't want to expose the storage account connection string as an output of the storage account module
// So we get the reference to the existing storage account and get the connection string here
resource storageAccount 'Microsoft.Storage/storageAccounts@2023-05-01' existing = {
  name: storageAccountName
}

var storageAccountConnectionString = 'DefaultEndpointsProtocol=https;AccountName=${storageAccount.name};EndpointSuffix=${environment().suffixes.storage};AccountKey=${storageAccount.listKeys().keys[0].value}'

resource containerAppsEnvironment 'Microsoft.App/managedEnvironments@2023-11-02-preview' existing = {
  name: containerAppsEnvironmentName
}

resource ffmpegEncodingContainerAppJob 'Microsoft.App/jobs@2024-02-02-preview' = {
  name: jobName
  location: location
  identity: {
    type: 'UserAssigned'
    userAssignedIdentities: {
      '${userAssignedIdentityId}': {}
    }
  }
  properties: {
    environmentId: containerAppsEnvironment.id
    configuration: {
      triggerType: 'Event'
      replicaRetryLimit: 0
      replicaTimeout: 36000
      eventTriggerConfig: {
        parallelism: 1
        replicaCompletionCount: 1
        scale: {
          maxExecutions: 1
          minExecutions: 0
          pollingInterval: 60
          rules: [
            {
              name: 'servicebuscalingrule'
              type: 'azure-servicebus'
              metadata: {
                queueName: serviceBusQueueName
                namespace: serviceBusNamespace
                messageCount: '1'
              }
              identity: userAssignedIdentityId
            }
          ]
        }
      }
      registries: [
        {
          server: acr.properties.loginServer
          identity: userAssignedIdentityId
        }
      ]
      secrets: [
        {
          name: storageAccountConnectionStringSecretName
          value: storageAccountConnectionString
        }
        {
          name: sqlConnectionStringSecretName
          value: sqlConnectionString
        }
      ]
    }
    workloadProfileName: 'Consumption'
    template: {
      containers: [
        {
          env: [
            {
              name: 'AZURE_CLIENT_ID'
              value: userAssignedIdentityClientId
            }
            {
              name: 'MlxStorageConnectionString'
              secretRef: storageAccountConnectionStringSecretName
            }
            {
              name: 'ConnectionStrings__MlxContainer'
              secretRef: sqlConnectionStringSecretName
            }
            {
              name: 'Settings__ServiceBusSettings__Namespace'
              value: serviceBusNamespace
            }
            {
              name: 'Settings__WorkingDirectory'
              value: workingDirectory
            }
            {
              name: 'Settings__AzureStorageSettings__FileShareName'
              value: fileShareName
            }
            {
              name: 'Settings__EncoderSettings__LogFFMpegOutputToStdOut'
              value: '${logFFMpegOutputToSdtOut}'
            }
            {
              name: 'KeyVaultIntegrated'
              value: '${keyVaultIntegrated}'
            }
            {
              name: 'APPLICATIONINSIGHTS_CONNECTION_STRING'
              value: applicationInsights.properties.ConnectionString
            }
          ]
          image: '${acr.properties.loginServer}/${containerImageName}:${containerImageTag}'
          name: containerImageName
          resources: {
            cpu: json('4')
            memory: '8Gi'
          }
          volumeMounts: [
            {
              volumeName: 'azure-files-volume'
              mountPath: mountPath
            }
          ]
        }
      ]
      volumes: [
        {
          name: 'azure-files-volume'
          storageName: containerAppsEnvironmentStorageName
          storageType: 'AzureFile'
          mountOptions: 'dir_mode=0777,file_mode=0777,mfsymlinks'
        }
      ]
    }
  }
}
