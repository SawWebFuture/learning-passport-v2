param location string = resourceGroup().location
param jobName string
param containerAppsEnvironmentName string
param containerAppsEnvironmentStorageName string
param fileShareName string
param appInsightsName string
@secure()
param acrName string
param containerImageName string
param containerImageTag string
param serviceBusNamespace string
param serviceBusQueueName string
param userAssignedIdentityId string
param userAssignedIdentityClientId string
param keyVaultIntegrated bool = false
param storageConnectionStringSecretUri string
param sqlConnectionStringSecretUri string
param cacheConnectionStringSecretUri string

var mountPath = '/mnt/share'
var storageAccountConnectionStringSecretName = 'sg-connection-string-secret'
var sqlConnectionStringSecretName = 'sql-connection-string-secret'
var cacheConnectionStringSecretName = 'cache-connection-string-secret'

@description('Container app job working directory')
var workingDirectory = '/mnt/share'

@description('Flag that indicate if the container should redirect FFMpeg output to stdout')
var logFFMpegOutputToSdtOut = false

resource applicationInsights 'Microsoft.Insights/components@2020-02-02' existing = {
  name: appInsightsName
}

resource acr 'Microsoft.ContainerRegistry/registries@2023-07-01' existing = {
  name: acrName
}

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
      replicaTimeout: 18000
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
            keyVaultUrl: storageConnectionStringSecretUri
            identity: userAssignedIdentityId
          }
          {
            name: sqlConnectionStringSecretName
            keyVaultUrl: sqlConnectionStringSecretUri
            identity: userAssignedIdentityId
          }
          {
            name: cacheConnectionStringSecretName
            keyVaultUrl: cacheConnectionStringSecretUri
            identity: userAssignedIdentityId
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
              name: 'DistributedCacheEnabled'
              value: 'true'
            }
            {
              name: 'ConnectionStrings__CacheConnectionString'
              secretRef: cacheConnectionStringSecretName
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
