param resourceNamePrefix string
param location string
param containerAppEnvironmentSubnetId string
param migrationDatabaseName string

resource cosmosDb 'Microsoft.DocumentDB/databaseAccounts@2023-11-15' = {
  name: '${resourceNamePrefix}-db'
  location: location
  kind: 'GlobalDocumentDB'
  properties: {
    databaseAccountOfferType: 'Standard'
    locations: [
      {
        locationName: location
        isZoneRedundant: false
        failoverPriority: 0
      }
    ]
    capabilities: [
      {
        name: 'EnableServerless'
      }
    ]
    publicNetworkAccess: 'Enabled'
    networkAclBypass: 'AzureServices'
    isVirtualNetworkFilterEnabled: true
    virtualNetworkRules: [
      {
        id: containerAppEnvironmentSubnetId
      }
    ]
  }
}

resource migrationDatabase 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases@2023-11-15' = {
  name: migrationDatabaseName
  parent: cosmosDb
  properties: {
    resource: {
      id: migrationDatabaseName
    }
  }
}

output cosmosDbName string = cosmosDb.name
