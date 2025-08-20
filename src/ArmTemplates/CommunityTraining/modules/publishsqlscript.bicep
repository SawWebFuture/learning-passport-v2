param location string = resourceGroup().location
param utcValue string = utcNow()
param deploymentScriptIdentityName string
param storageAccountName string
param subnetId string
param sqlServerName string
param sqlDatabaseName string

@secure()
param sqlPackageUrl string

@secure()
param dacpacUrl string

param portalAdminEmailAddress string

@secure()
param sqlAdministratorLogin string

@secure()
param sqlDatabasePassword string

resource dsUserAssignedIdentity 'Microsoft.ManagedIdentity/userAssignedIdentities@2023-01-31' existing = {
  name: deploymentScriptIdentityName
}

resource publishSqlDeploymentScript 'Microsoft.Resources/deploymentScripts@2023-08-01' = {
  name: 'sql-publish-script'
  location: location
  kind: 'AzurePowerShell'
  identity: {
    type: 'UserAssigned'
    userAssignedIdentities: {
      '${dsUserAssignedIdentity.id}': {}
    }
  }  
  properties: {
    forceUpdateTag: utcValue
    storageAccountSettings: {
      storageAccountName: storageAccountName
    }
    containerSettings: {
      subnetIds: [
        {
          id: subnetId
        }
      ]
    }        
    azPowerShellVersion: '10.3.0'
    timeout: 'PT1H'
    retentionInterval: 'P1D'
    scriptContent: loadTextContent('publishsql.ps1') // [WARNING]: loadTextContent() has maximum character limit of 131072
    arguments: '-SubscriptionId ${subscription().id} -ResourceGroupName ${resourceGroup().name} -UAMIAppId ${dsUserAssignedIdentity.properties.clientId} -UAMIDisplayName ${dsUserAssignedIdentity.name} -SqlServerName ${sqlServerName} -SqlDatabaseName ${sqlDatabaseName}'
    environmentVariables: [
      {
        name: 'sqlPackageUrl'
        value: sqlPackageUrl
      }
      {
        name: 'dacpacUrl'
        value: dacpacUrl
      }
      {
        name: 'sqlAdministratorLogin'
        value: sqlAdministratorLogin
      }
      {
        name: 'databasePassword'
        secureValue: sqlDatabasePassword
      }
      {
        name: 'portalAdminEmailAddress'
        value: portalAdminEmailAddress
      }
    ]
  }
}
