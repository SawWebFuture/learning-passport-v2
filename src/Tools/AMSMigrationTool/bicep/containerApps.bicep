param resourceNamePrefix string
param location string
param containereRegistryLoginServer string
param applicationInsightsName string
param fileShareName string
param containerAppEnvironmentName string
param managedEnvStorageName string
param amsAccountName string
param mainResourceGroupName string
param customerSubscriptionId string

param managedIdentity {
  id: string
  clientId: string
}

param servicebus {
  queueBatchesName: string
  namespaceName: string
  sbMessagesTTLHours: string
}

param containerAppApiParams {
  imageName: string
  imageTag: string
  authApiKey: string
}

param containerAppJobMigrateParams {
  imageName: string
  imageTag: string
}

param containerAppJobScheduledParams {
  imageName: string
  imageTag: string
}

param sqlDatabaseParams {
  sqlSchemaName: string
  sqlTableName: string
  sqlColumnName: string
  sqlMigrationColumnName: string
}

param cosmosDbParams {
  cosmosDbName: string
  cosmosDbContainerName: string
}

param storageAccountParams {
  storageAccountName: string
  targetStorageAccountName: string
}

@secure()
param sqlConnectionString string

@secure()
param targetStorageConnectionString string

var mountPath = '/mnt/share'

// import resources
resource applicationInsights 'Microsoft.Insights/components@2020-02-02' existing = {
  name: applicationInsightsName
}

resource cosmosdb 'Microsoft.DocumentDB/databaseAccounts@2023-11-15' existing = {
  name: cosmosDbParams.cosmosDbName
}

resource storageAccount 'Microsoft.Storage/storageAccounts@2023-01-01' existing = {
  name: storageAccountParams.storageAccountName
}

resource containerAppEnvironment 'Microsoft.App/managedEnvironments@2023-11-02-preview' existing = {
  name: containerAppEnvironmentName
}

var containerAppJobMigrateFileShareKeySecretName = 'file-share-key'
var containerAppsSqlConnectionStringSecretName = 'sql-connection-string'
var containerAppApiAuthApiKeySecretName = 'auth-api-key'
var storageConnectionStringSecretName = 'storage-connection-string'

resource containerAppJobMigrate 'Microsoft.App/jobs@2024-02-02-preview' = {
  name: take('migratejob-${uniqueString(resourceNamePrefix)}', 32)
  location: location
  identity: {
    type: 'UserAssigned'
    userAssignedIdentities: {
      '${managedIdentity.id}': {}
    }
  }
  properties: {
    environmentId: containerAppEnvironment.id
    workloadProfileName: 'Consumption'
    configuration: {
      triggerType: 'Event'
      eventTriggerConfig: {
        parallelism: 1
        replicaCompletionCount: 1
        scale: {
          maxExecutions: 10
          minExecutions: 0
          pollingInterval: 60
          rules: [
            {
              name: 'servicebuscalingrule'
              type: 'azure-servicebus'
              metadata: {
                queueName: servicebus.queueBatchesName
                namespace: servicebus.namespaceName
                messageCount: '1'
              }
              identity: managedIdentity.id
            }
          ]
        }
      }
      replicaTimeout: 14400
      replicaRetryLimit: 0
      registries: [
        {
          server: containereRegistryLoginServer
          identity: managedIdentity.id
        }
      ]
      secrets: [
        {
          name: containerAppJobMigrateFileShareKeySecretName
          value: storageAccount.listKeys().keys[0].value
        }
        {
          name: containerAppsSqlConnectionStringSecretName
          value: sqlConnectionString
        }
        {
          name: storageConnectionStringSecretName
          value: targetStorageConnectionString
        }
      ]
    }
    template: {
      containers: [
        {
          name: containerAppJobMigrateParams.imageName
          image: '${containereRegistryLoginServer}/${containerAppJobMigrateParams.imageName}:${containerAppJobMigrateParams.imageTag}'
          resources: {
            cpu: json('4')
            memory: '8Gi'
          }
          env: [
            {
              name: 'SERVICEBUS_NAMESPACE'
              value: servicebus.namespaceName
            }
            {
              name: 'SERVICEBUS_QUEUE'
              value: servicebus.queueBatchesName
            }
            {
              name: 'AZURE_CLIENT_ID'
              value: managedIdentity.clientId
            }
            {
              name: 'COSMOS_DB_ENDPOINT'
              value: cosmosdb.properties.documentEndpoint
            }
            {
              name: 'APPLICATIONINSIGHTS_CONNECTION_STRING'
              value: applicationInsights.properties.ConnectionString
            }
            {
              name: 'WORKING_DIRECTORY'
              value: mountPath
            }
            {
              name: 'FILE_SHARE_ACCOUNT_NAME'
              value: storageAccount.name
            }
            {
              name: 'FILE_SHARE_NAME'
              value: fileShareName
            }
            {
              name: 'FILE_SHARE_KEY'
              secretRef: containerAppJobMigrateFileShareKeySecretName
            }
            {
              name: 'AZURE_SQL_CONNECTION_STRING'
              secretRef: containerAppsSqlConnectionStringSecretName
            }
            {
              name: 'TARGET_STORAGE_CONNECTION_STRING'
              secretRef: storageConnectionStringSecretName
            }
            {
              name: 'AZURE_SQL_SCHEMA_NAME'
              value: sqlDatabaseParams.sqlSchemaName
            }
            {
              name: 'AZURE_SQL_TABLE_NAME'
              value: sqlDatabaseParams.sqlTableName
            }
            {
              name: 'AZURE_SQL_COLUMN_NAME'
              value: sqlDatabaseParams.sqlColumnName
            }
            {
              name: 'AZURE_SQL_MIGRATION_COLUMN_NAME'
              value: sqlDatabaseParams.sqlMigrationColumnName
            }
            {
              name: 'COSMOS_DB_CONTAINER'
              value: cosmosDbParams.cosmosDbContainerName
            }
            {
              name: 'TARGET_STORAGE_ACCOUNT_NAME'
              value: storageAccountParams.targetStorageAccountName
            }
          ]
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
          storageName: managedEnvStorageName
          storageType: 'AzureFile'
          mountOptions: 'dir_mode=0777,file_mode=0777,mfsymlinks'
        }
      ]
    }
  }
}

@description('Batch size for processing ams assets in the job')
var batchSize = 1000
@description('Max allowed attempts per asset')
var maxAllowedAttemptsPerAsset = 5

resource containerAppJobScheduled 'Microsoft.App/jobs@2023-05-01' = {
  name: take('cronjob-${uniqueString(resourceNamePrefix)}', 32)
  location: location
  identity: {
    type: 'UserAssigned'
    userAssignedIdentities: {
      '${managedIdentity.id}': {}
    }
  }
  properties: {
    environmentId: containerAppEnvironment.id
    workloadProfileName: 'Consumption'
    configuration: {
      scheduleTriggerConfig: {
        cronExpression: '0 * * * *'
        parallelism: 1
        replicaCompletionCount: 1
      }
      replicaRetryLimit: 0
      replicaTimeout: 1800
      triggerType: 'Schedule'
      registries: [
        {
          server: containereRegistryLoginServer
          identity: managedIdentity.id
        }
      ]
      secrets: [
        {
          name: containerAppsSqlConnectionStringSecretName
          value: sqlConnectionString
        }
      ]
    }
    template: {
      containers: [
        {
          name: containerAppJobScheduledParams.imageName
          image: '${containereRegistryLoginServer}/${containerAppJobScheduledParams.imageName}:${containerAppJobScheduledParams.imageTag}'
          resources: {
            cpu: json('2')
            memory: '4Gi'
          }
          env: [
            {
              name: 'AMS_ACCOUNT_NAME'
              value: amsAccountName
            }
            {
              name: 'SUBSCRIPTION_ID'
              value: customerSubscriptionId
            }
            {
              name: 'RESOURCE_GROUP_NAME'
              value: mainResourceGroupName
            }
            {
              name: 'BATCH_SIZE'
              value: '${batchSize}'
            }
            {
              name: 'MAX_ALLOWED_ATTEMPTS_PER_ASSET'
              value: '${maxAllowedAttemptsPerAsset}'
            }
            {
              name: 'APPLICATIONINSIGHTS_CONNECTION_STRING'
              value: applicationInsights.properties.ConnectionString
            }
            {
              name: 'SERVICEBUS_NAMESPACE'
              value: servicebus.namespaceName
            }
            {
              name: 'SERVICEBUS_QUEUE'
              value: servicebus.queueBatchesName
            }
            {
              name: 'SERVICEBUS_MESSAGES_TTL'
              value: servicebus.sbMessagesTTLHours
            }
            {
              name: 'AZURE_CLIENT_ID'
              value: managedIdentity.clientId
            }
            {
              name: 'COSMOS_DB_ENDPOINT'
              value: cosmosdb.properties.documentEndpoint
            }
            {
              name: 'AZURE_SQL_CONNECTION_STRING'
              secretRef: containerAppsSqlConnectionStringSecretName
            }
            {
              name: 'AZURE_SQL_SCHEMA_NAME'
              value: sqlDatabaseParams.sqlSchemaName
            }
            {
              name: 'AZURE_SQL_TABLE_NAME'
              value: sqlDatabaseParams.sqlTableName
            }
            {
              name: 'AZURE_SQL_COLUMN_NAME'
              value: sqlDatabaseParams.sqlColumnName
            }
            {
              name: 'AZURE_SQL_MIGRATION_COLUMN_NAME'
              value: sqlDatabaseParams.sqlMigrationColumnName
            }
            {
              name: 'COSMOS_DB_CONTAINER'
              value: cosmosDbParams.cosmosDbContainerName
            }
            {
              name: 'TARGET_STORAGE_ACCOUNT_NAME'
              value: storageAccountParams.targetStorageAccountName
            }
          ]
        }
      ]
    }
  }
}

resource containerAppApi 'Microsoft.App/containerApps@2023-08-01-preview' = {
  name: take('api-${uniqueString(resourceNamePrefix)}', 32)
  location: location
  identity: {
    type: 'UserAssigned'
    userAssignedIdentities: {
      '${managedIdentity.id}': {}
    }
  }
  properties: {
    environmentId: containerAppEnvironment.id
    workloadProfileName: 'Consumption'
    configuration: {
      ingress: {
        external: true
        targetPort: 8080
        traffic: [
          {
            weight: 100
            latestRevision: true
          }
        ]
      }
      registries: [
        {
          server: containereRegistryLoginServer
          identity: managedIdentity.id
        }
      ]
      secrets: [
        {
          name: containerAppApiAuthApiKeySecretName
          value: containerAppApiParams.authApiKey
        }
        {
          name: containerAppsSqlConnectionStringSecretName
          value: sqlConnectionString
        }
      ]
    }
    template: {
      containers: [
        {
          name: containerAppApiParams.imageName
          image: '${containereRegistryLoginServer}/${containerAppApiParams.imageName}:${containerAppApiParams.imageTag}'
          resources: {
            cpu: json('2')
            memory: '4Gi'
          }
          env: [
            {
              name: 'AMS_ACCOUNT_NAME'
              value: amsAccountName
            }
            {
              name: 'AUTH_API_KEY'
              secretRef: containerAppApiAuthApiKeySecretName
            }
            {
              name: 'AZURE_CLIENT_ID'
              value: managedIdentity.clientId
            }
            {
              name: 'AZURE_SQL_COLUMN_NAME'
              value: sqlDatabaseParams.sqlColumnName
            }
            {
              name: 'AZURE_SQL_CONNECTION_STRING'
              secretRef: containerAppsSqlConnectionStringSecretName
            }
            {
              name: 'AZURE_SQL_SCHEMA_NAME'
              value: sqlDatabaseParams.sqlSchemaName
            }
            {
              name: 'AZURE_SQL_MIGRATION_COLUMN_NAME'
              value: sqlDatabaseParams.sqlMigrationColumnName
            }
            {
              name: 'AZURE_SQL_TABLE_NAME'
              value: sqlDatabaseParams.sqlTableName
            }
            {
              name: 'COSMOS_DB_CONTAINER'
              value: cosmosDbParams.cosmosDbContainerName
            }
            {
              name: 'COSMOS_DB_ENDPOINT'
              value: cosmosdb.properties.documentEndpoint
            }
            {
              name: 'RESOURCE_GROUP_NAME'
              value: mainResourceGroupName
            }
            {
              name: 'SERVICEBUS_NAMESPACE'
              value: servicebus.namespaceName
            }
            {
              name: 'SERVICEBUS_QUEUE'
              value: servicebus.queueBatchesName
            }
            {
              name: 'SUBSCRIPTION_ID'
              value: customerSubscriptionId
            }
            {
              name: 'TARGET_STORAGE_ACCOUNT_NAME'
              value: storageAccountParams.targetStorageAccountName
            }
          ]
          probes: [
            {
              type: 'Startup'
              httpGet: {
                path: '/health'
                port: 8080
              }
              initialDelaySeconds: 10
              periodSeconds: 3
            }
            {
              type: 'Readiness'
              httpGet: {
                path: '/health'
                port: 8080
              }
              initialDelaySeconds: 10
              periodSeconds: 3
            }
            {
              type: 'Liveness'
              httpGet: {
                path: '/health'
                port: 8080
              }
              initialDelaySeconds: 10
              periodSeconds: 3
            }
          ]
        }
      ]
      scale: {
        maxReplicas: 5
        minReplicas: 0
        rules: [
          {
            name: 'http-scale-rule'
            http: {
              metadata: {
                concurrentRequests: '100'
              }
            }
          }
        ]
      }
    }
  }
}

output containerAppMigrationCronJobName string = containerAppJobScheduled.name
