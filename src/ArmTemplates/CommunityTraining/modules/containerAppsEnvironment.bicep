param location string = resourceGroup().location
param containerAppEnvName string
param storageAccountName string
param fileShareName string
param logAnalyticsWorkspaceName string
param subnetId string

var salink = 'salink'

resource logAnalyticsWorkspace 'Microsoft.OperationalInsights/workspaces@2023-09-01' existing = {
  name: logAnalyticsWorkspaceName
}

resource storageAccount 'Microsoft.Storage/storageAccounts@2023-01-01' existing = {
  name: storageAccountName
}

resource containerAppEnvironment 'Microsoft.App/managedEnvironments@2024-03-01' = {
  name: containerAppEnvName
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
      infrastructureSubnetId: subnetId
      internal: true
    }
  }
  tags: {
    'skip-CloudGov-CAE-FPTag': 'false'
  }
}

resource containerAppEnvironmentStorage 'Microsoft.App/managedEnvironments/storages@2023-05-01' = {
  name: salink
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
output containerAppEnvironmentStorage string = containerAppEnvironmentStorage.name
