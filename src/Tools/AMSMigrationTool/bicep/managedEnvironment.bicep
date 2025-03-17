
param resourceNamePrefix string
param location string
param containerAppEnvironmentSubnetId string
param logAnalyticsWorkspaceName string
param storageAccountName string
param fileShareName string

resource logAnalyticsWorkspace 'Microsoft.OperationalInsights/workspaces@2023-09-01' existing = {
  name: logAnalyticsWorkspaceName
}

resource storageAccount 'Microsoft.Storage/storageAccounts@2023-01-01' existing = {
  name: storageAccountName
}

resource containerAppEnvironment 'Microsoft.App/managedEnvironments@2023-11-02-preview' = {
  name: '${resourceNamePrefix}-cae'
  location: location
  properties: {
    appLogsConfiguration: {
      destination: 'log-analytics'
      logAnalyticsConfiguration: {
        customerId: logAnalyticsWorkspace.properties.customerId
        sharedKey: logAnalyticsWorkspace.listKeys().primarySharedKey
      }
    }
    workloadProfiles: [
      {
        workloadProfileType: 'E4'
        name: 'Dedicated-E4'
        minimumCount: 1
        maximumCount: 5
      }
    ]
    vnetConfiguration: {
      infrastructureSubnetId: containerAppEnvironmentSubnetId
    }
  }
}

resource managedEnvStorage 'Microsoft.App/managedEnvironments/storages@2023-05-01' = {  
  name: 'salink-${uniqueString(storageAccountName)}'  
  parent: containerAppEnvironment  
  properties: {  
    azureFile: {  
      accessMode: 'ReadWrite'
      accountName: storageAccountName 
      shareName: fileShareName
      accountKey: storageAccount.listKeys().keys[0].value
    }
  }
}

output containerAppEnvironmentName string = containerAppEnvironment.name
output containerAppEnvironmentStaticIp string = containerAppEnvironment.properties.staticIp
output managedEnvStorageName string = managedEnvStorage.name
