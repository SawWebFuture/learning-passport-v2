param location string = resourceGroup().location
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
param logAnalyticsWorkspaceId string

param sqlAdministratorLogin string

@secure()
param sqlAdministratorLoginPassword string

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

    minimalTlsVersion: '1.2'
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

resource masterdatabase 'Microsoft.Sql/servers/databases@2023-08-01' = {
  parent: azSqlServer
  location: location
  name: 'master'
  properties: {}
}

resource diagnosticSettings 'Microsoft.Insights/diagnosticSettings@2021-05-01-preview' = {
  scope: masterdatabase
  name: 'SQLSecurityAuditEvents'
  properties: {
    workspaceId: logAnalyticsWorkspaceId
    logs: [
      {
        category: 'SQLSecurityAuditEvents'
        enabled: true
        retentionPolicy: {
          days: 90
          enabled: false
        }
      }
    ]
  }
}

resource auditSettings 'Microsoft.Sql/servers/auditingSettings@2023-08-01' = {
  name: 'default'
  parent: azSqlServer
  properties: {
    state: 'Enabled'
    isAzureMonitorTargetEnabled: true
  }
}

output sqlServerName string = azSqlServer.name
output sqlDatabaseName string = azSqlServerDbName
output sqlServerId string = azSqlServer.id
