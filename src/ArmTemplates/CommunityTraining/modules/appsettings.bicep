param appServiceName string
param storageAccountName string
param keyVaultName string
param dotnetFunctionAppName string
param teamsEnabled bool
param appInsightsConnectionString string
param frontDoorEndpointHostName string
param serviceBusNameSpaceName string

@allowed([
  'AzureADB2C'
  'AzureAD'
  'ExternalID'
])
param identityType string
param identityConfiguration object

resource appServiceProd 'Microsoft.Web/sites@2022-09-01' existing = {
  name: appServiceName
}

resource appServiceStaging 'Microsoft.Web/sites/slots@2022-09-01' existing = {
  parent: appServiceProd
  name: 'staging'
}

resource dotnetFunctionApp 'Microsoft.Web/sites@2022-09-01' existing = {
  name: dotnetFunctionAppName
}

resource keyVault 'Microsoft.KeyVault/vaults@2023-02-01' existing = {
  name: keyVaultName
}

resource b2ClientSecret 'Microsoft.KeyVault/vaults/secrets@2023-02-01' existing = {
  parent: keyVault
  name: 'AzureADB2CExternalAuthClientSecret'
}

resource adClientSecret 'Microsoft.KeyVault/vaults/secrets@2023-02-01' existing = {
  parent: keyVault
  name: 'AzureADExternalAuthClientSecret'
}

resource sqlConnectionStringSecret 'Microsoft.KeyVault/vaults/secrets@2023-02-01' existing = {
  parent: keyVault
  name: 'MlxContainer'
}

resource redisConnectionStringSecret 'Microsoft.KeyVault/vaults/secrets@2023-02-01' existing = {
  parent: keyVault
  name: 'CacheConnectionString'
}

resource storageConnectionStringSecret 'Microsoft.KeyVault/vaults/secrets@2023-02-01' existing = {
  parent: keyVault
  name: 'MlxStorage'
}

var baseAppSettings = {
  StorageAccountName: storageAccountName
  ContentMarketplaceStorageAccountName: 'ctmarketplacecontent'
  ContentEndpoint: 'https://${frontDoorEndpointHostName}/storage'
  WebsiteName: appServiceName
  KeyVaultIntegrated: 'true'
  KeyVaultBaseUrl: keyVault.properties.vaultUri
  ResourceGroupName: resourceGroup().name
  SubscriptionId: subscription().subscriptionId
  deploymentType: teamsEnabled
  DistributedCacheEnabled: 'true'
  idpSelection: identityType == 'AzureAD' ? '4' : '1'
  MlxStorageConnectionString: storageConnectionStringSecret.properties.secretUriWithVersion
  AppInsightsInstrumentationKey: appInsightsConnectionString
  APPLICATIONINSIGHTS_CONNECTION_STRING: appInsightsConnectionString
  FFMpegEncodingServiceBusNamespace: serviceBusNameSpaceName
}

var b2cIdentitySettings = {
  AzureAdb2c__Instance: 'https://${identityConfiguration.domainName}.b2clogin.com'
  AzureAdb2c__Domain: '${identityConfiguration.domainName}.onmicrosoft.com'
  AzureAdb2c__ClientId: identityConfiguration.clientId
  AzureAdb2c__TenantId: identityConfiguration.tenantId
  AzureAdb2c__ClientSecret: '@Microsoft.KeyVault(SecretUri=${b2ClientSecret.properties.secretUriWithVersion})'
  AzureAdb2c__SignUpSignInPolicyId: identityConfiguration.b2cAuthenticationPolicy
  AzureAdb2c__Scope__0: identityConfiguration.clientId
}

var externalIDIdentitySettings = {
  AzureAdb2c__Instance: 'https://${identityConfiguration.domainName}.ciamlogin.com'
  AzureAdb2c__Domain: '${identityConfiguration.domainName}.onmicrosoft.com'
  AzureAdb2c__ClientId: identityConfiguration.clientId
  AzureAdb2c__TenantId: identityConfiguration.tenantId
  AzureAdb2c__ClientSecret: '@Microsoft.KeyVault(SecretUri=${b2ClientSecret.properties.secretUriWithVersion})'
  AzureAdb2c__Scope__0: 'api://${identityConfiguration.clientId}/access_as_user'
}

var adIdentitySettings = {
  AzureAd__TenantId: length(split(identityConfiguration.tenantId, ';')) > 1 ? 'organizations' : identityConfiguration.tenantId
  AzureAd__ClientId: identityConfiguration.clientId
  AzureAd__ClientSecret: '@Microsoft.KeyVault(SecretUri=${adClientSecret.properties.secretUriWithVersion})'
  AzureAd__Audience: 'api://${identityConfiguration.clientId}'
  AzureAd__Scope__0: 'api://${identityConfiguration.clientId}/access_as_user'
  AzureAd__AllowedTenantIds: identityConfiguration.tenantId
}

var mergedAppSettings = (identityType == 'AzureADB2C') ? union(baseAppSettings, b2cIdentitySettings)
  : ((identityType == 'AzureAD') ? union(baseAppSettings, adIdentitySettings) : union(baseAppSettings, externalIDIdentitySettings))

resource prodAppsettings 'Microsoft.Web/sites/config@2022-09-01' = {
  parent: appServiceProd
  name: 'appsettings'
  properties: mergedAppSettings
}

resource stagingAppSettings 'Microsoft.Web/sites/slots/config@2022-09-01' = {
  parent: appServiceStaging
  name: 'appsettings'
  properties: mergedAppSettings
}

resource tfaAppSettings 'Microsoft.Web/sites/config@2022-09-01' = {
  parent: dotnetFunctionApp
  name: 'appsettings'
  properties: {
    FUNCTIONS_WORKER_RUNTIME: 'dotnet-isolated'
    FUNCTIONS_EXTENSION_VERSION: '~4'
    WebsiteName: appServiceName
    ResourceGroupName: resourceGroup().name
    SubscriptionId: subscription().subscriptionId
    AzureWebJobsStorage__accountName: storageAccountName
    KeyVaultIntegrated: 'true'
    KeyVaultBaseUrl: keyVault.properties.vaultUri
    MlxStorageConnectionString: storageConnectionStringSecret.properties.secretUriWithVersion
    AzureWebJobsStorage: '@Microsoft.KeyVault(SecretUri=${storageConnectionStringSecret.properties.secretUriWithVersion})'
    APPLICATIONINSIGHTS_CONNECTION_STRING: appInsightsConnectionString
    FFMpegEncodingServiceBusNamespace: serviceBusNameSpaceName
  }
}

resource prodConnectionStrings 'Microsoft.Web/sites/config@2022-09-01' = {
  parent: appServiceProd
  name: 'connectionstrings'
  properties: {
    MlxContainer: {
      value: sqlConnectionStringSecret.properties.secretUriWithVersion
      type: 'Custom'
    }
    CacheConnectionString: {
      value: redisConnectionStringSecret.properties.secretUriWithVersion
      type: 'Custom'
    }
  }
}

resource tfaConnectionStrings 'Microsoft.Web/sites/config@2022-09-01' = {
  parent: dotnetFunctionApp
  name: 'connectionstrings'
  properties: {
    MlxContainer: {
      value: sqlConnectionStringSecret.properties.secretUriWithVersion
      type: 'Custom'
    }
    CacheConnectionString: {
      value: redisConnectionStringSecret.properties.secretUriWithVersion
      type: 'Custom'
    }
  }
}

resource stagingConnectionStrings 'Microsoft.Web/sites/slots/config@2022-09-01' = {
  parent: appServiceStaging
  name: 'connectionstrings'
  properties: {
    MlxContainer: {
      value: sqlConnectionStringSecret.properties.secretUriWithVersion
      type: 'Custom'
    }
    CacheConnectionString: {
      value: redisConnectionStringSecret.properties.secretUriWithVersion
      type: 'Custom'
    }
  }
}

resource accessConfigs 'Microsoft.Web/sites/config@2022-09-01' = {
  name: 'web'
  parent: appServiceProd
  properties: {
    ipSecurityRestrictions: [
      {
        ipAddress: 'AzureFrontDoor.Backend'
        action: 'Allow'
        tag: 'ServiceTag'
        priority: 100
        name: 'Access From Front Door'
        description: 'Rule for access From Front Door'
      }
      {
        ipAddress: 'Any'
        action: 'Deny'
        priority: 2147483647
        name: 'Deny all'
        description: 'Deny all access'
      }
    ]
    ipSecurityRestrictionsDefaultAction: 'Deny'
    scmIpSecurityRestrictions: [
      {
          ipAddress: 'Any'
          action: 'Allow'
          priority: 2147483647
          name: 'Allow all'
          description: 'Allow all access'
      }
    ]
    scmIpSecurityRestrictionsDefaultAction: 'Allow'
    scmIpSecurityRestrictionsUseMain: false
  }
}
