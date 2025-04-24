param location string = resourceGroup().location
param storageEndpointName string = ''
param azSqlServerName string
param azSqlServerDbName string
param azSqlServerDbSku string
param maxDbSizeInBytes int = 107374182400
param umiDisplayName string
param umiObjectId string
param umiTenantId string
param appServiceSubnetId string
param containerInstanceSubnetId string
param containerAppEnvSubnetId string

param sqlAdministratorLogin string

@secure()
param sqlAdministratorLoginPassword string

resource blobContributorRoleDefinition 'Microsoft.Authorization/roleDefinitions@2022-04-01' existing = {
  name: 'ba92f5b4-2d11-453d-a403-e96b0029c9fe'
}

resource azSqlServer 'Microsoft.Sql/servers@2021-11-01' = {
  name: azSqlServerName
  location: location
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    administrators: {
      administratorType: 'ActiveDirectory'
      azureADOnlyAuthentication: false
      login: umiDisplayName
      principalType: 'Application'
      sid: umiObjectId
      tenantId: umiTenantId
    }
    publicNetworkAccess: 'Enabled'

    minimalTlsVersion: '1.3'
    administratorLogin: sqlAdministratorLogin
    administratorLoginPassword: sqlAdministratorLoginPassword
  }

  resource azSqlServerDb 'databases' = {
    name: azSqlServerDbName
    location: location
    sku: {
      name: azSqlServerDbSku
    }
    properties: {
      catalogCollation: 'SQL_Latin1_General_CP1_CI_AS'
      maxSizeBytes: maxDbSizeInBytes
      requestedBackupStorageRedundancy: 'Local'
    }

    resource dbDataEncryption 'transparentDataEncryption' = {
      name: 'current'
      properties: {
        state: 'Enabled'
      }
    }
  }

  resource appServiceVNetConnection 'virtualNetworkRules@2022-05-01-preview' = {
    name: 'appServiceVNetConnection'
    properties: {
      virtualNetworkSubnetId: appServiceSubnetId
    }
  }

  resource containerInstanceVNetConnection 'virtualNetworkRules@2022-05-01-preview' = {
    name: 'containerInstanceVNetConnection'
    properties: {
      virtualNetworkSubnetId: containerInstanceSubnetId
    }
  }

  resource containerAppEnvVNetConnection 'virtualNetworkRules@2022-05-01-preview' = {
    name: 'containerAppEnvVNetConnection'
    properties: {
      virtualNetworkSubnetId: containerAppEnvSubnetId
    }
  }

  resource threatProtection 'advancedThreatProtectionSettings@2021-11-01' = {
    name: '${azSqlServerDbName}-protection'
    properties: {
      state: 'Enabled'
    }
  }

  resource trustedAzureServiceFirewallException 'firewallRules' = {
    name: 'AllowAllWindowsAzureIps'
    properties: {
      startIpAddress: '0.0.0.0'
      endIpAddress: '0.0.0.0'
    }
  }
}

resource sqlServerBlobContributor 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(resourceGroup().id, azSqlServer.id, blobContributorRoleDefinition.id)
  properties: {
    principalId: azSqlServer.identity.principalId
    roleDefinitionId: blobContributorRoleDefinition.id
    principalType: 'ServicePrincipal'
  }
}

resource auditingSettings 'Microsoft.Sql/servers/auditingSettings@2021-11-01' = {
  name: 'default'
  parent: azSqlServer
  properties: {
    state: 'Enabled'
    storageEndpoint: storageEndpointName
    storageAccountSubscriptionId: subscription().subscriptionId
    isManagedIdentityInUse: true
  }
}

output sqlServerName string = azSqlServer.name
output sqlDatabaseName string = azSqlServerDbName
output sqlServerId string = azSqlServer.id
