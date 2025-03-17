param managedIdentityPrincipalId string
param migrationDatabaseName string
param migrationTrackingContainerName string
param cosmosDbName string

var storedProcedures = [
  {
    id: 'updateCompletedAsset'
    filePath: loadTextContent('./storedProcedures/updateCompletedAsset.js')
  }
  {
    id: 'updateErrorAsset'
    filePath: loadTextContent('./storedProcedures/updateErrorAsset.js')
  }
  {
    id: 'updateErrorCounter'
    filePath: loadTextContent('./storedProcedures/updateErrorCounter.js')
  }
  {
    id: 'updateSuccessCounter'
    filePath: loadTextContent('./storedProcedures/updateSuccessCounter.js')
  }
]

resource cosmosdb 'Microsoft.DocumentDB/databaseAccounts@2023-11-15' existing = {
  name: cosmosDbName
}

resource migrationDatabase 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases@2023-11-15' existing = {
  name: migrationDatabaseName
  parent: cosmosdb
}

resource migrationTrackingContainer 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases/containers@2023-11-15' = {
  name: migrationTrackingContainerName
  parent: migrationDatabase
  properties: {
    resource: {
      id: migrationTrackingContainerName
      partitionKey: {
        kind: 'Hash'
        paths: [
          '/pk'
        ]
      }
    }
  }
}

resource roleDefinition_ContainerDataContributor 'Microsoft.DocumentDB/databaseAccounts/sqlRoleDefinitions@2023-11-15' existing = {
  name: '00000000-0000-0000-0000-000000000002'
  parent: cosmosdb
}

resource roleAssignmentContainerDataContributor 'Microsoft.DocumentDB/databaseAccounts/sqlRoleAssignments@2023-09-15' = {
  name: guid(managedIdentityPrincipalId, cosmosdb.id, roleDefinition_ContainerDataContributor.id)
  parent: cosmosdb
  properties: {
    principalId: managedIdentityPrincipalId
    roleDefinitionId: roleDefinition_ContainerDataContributor.id
    scope: cosmosdb.id
  }
}

// Stored procedure definitions

resource cosmosDbStoredProcedures 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases/containers/storedProcedures@2023-04-15' = [for sp in storedProcedures: {
  parent: migrationTrackingContainer
  name: sp.id
  properties: {
    resource: {
      id: sp.id 
      body: sp.filePath
    }
  }
}]

