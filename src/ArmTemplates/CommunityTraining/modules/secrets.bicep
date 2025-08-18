param keyVaultName string
param redisCacheName string
param sqlServerName string
param sqlDbName string
param storageAccountName string
param maxPoolSize int

@secure()
param sqlDatabasePassword string

param sqlAdministratorLogin string

@allowed([
  'AzureADB2C'
  'AzureAD'
  'ExternalID'
])
param identityType string

@secure()
param clientSecret string

resource keyVault 'Microsoft.KeyVault/vaults@2023-02-01' existing = {
  name: keyVaultName
}

resource azRedisCache 'Microsoft.Cache/redis@2023-04-01' existing = {
  name: redisCacheName
}

resource sqlServer 'Microsoft.Sql/servers@2021-11-01' existing = {
  name: sqlServerName
}

resource storageAccount 'Microsoft.Storage/storageAccounts@2022-09-01' existing = {
  name: storageAccountName
}

resource storageConnectionString 'Microsoft.KeyVault/vaults/secrets@2023-02-01' = {
  parent: keyVault
  name: 'MlxStorage'
  properties: {
    value: 'DefaultEndpointsProtocol=https;AccountName=${storageAccountName};AccountKey=${storageAccount.listKeys().keys[0].value};EndpointSuffix=core.windows.net'
  }
}

resource redisConnectionString 'Microsoft.KeyVault/vaults/secrets@2023-02-01' = {
  parent: keyVault
  name: 'CacheConnectionString'
  properties: {
    value: '${redisCacheName}.redis.cache.windows.net,abortConnect=false,ssl=true,password=${azRedisCache.listKeys().primaryKey}'
  }
}

resource sqlDbAdministratorLogin 'Microsoft.KeyVault/vaults/secrets@2023-02-01' = {
  parent: keyVault
  name: 'sqlAdministratorLogin'
  properties: {
    value: sqlAdministratorLogin
  }
}

resource sqlDbAdministratorPassword 'Microsoft.KeyVault/vaults/secrets@2023-02-01' = {
  parent: keyVault
  name: 'sqlAdministratorLoginPassword'
  properties: {
    value: sqlDatabasePassword
  }
}

var sqlDbConnectionString = 'metadata=res://*/Mlx.csdl|res://*/Mlx.ssdl|res://*/Mlx.msl;provider=System.Data.SqlClient;provider connection string=\'Data Source=tcp:${sqlServer.properties.fullyQualifiedDomainName},1433;Initial Catalog=${sqlDbName};Persist Security Info=False;User Id=MLXSQLService@${sqlServerName};Password=${sqlDatabasePassword};MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;App=EntityFramework;Max Pool Size=${maxPoolSize}\''
resource sqlConnectionStringSecret 'Microsoft.KeyVault/vaults/secrets@2023-02-01' = {
  parent: keyVault
  name: 'MlxContainer'
  properties: {
    value: sqlDbConnectionString
  }
}

resource azureAD 'Microsoft.KeyVault/vaults/secrets@2023-02-01' = if(identityType == 'AzureAD') {
  parent: keyVault
  name: 'AzureADExternalAuthClientSecret'
  properties: {
    value: clientSecret
  }
}

resource azureADB2C 'Microsoft.KeyVault/vaults/secrets@2023-02-01' = if(identityType == 'AzureADB2C' || identityType == 'ExternalID') {
  parent: keyVault
  name: 'AzureADB2CExternalAuthClientSecret'
  properties: {
    value: clientSecret
  }
}

output clientSecretUri string = identityType == 'AzureAD' ? azureAD!.properties.secretUriWithVersion : azureADB2C!.properties.secretUriWithVersion
output storageConnectionStringSecretUri string = storageConnectionString.properties.secretUriWithVersion
output sqlConnectionStringSecretUri string = sqlConnectionStringSecret.properties.secretUriWithVersion
output cacheConnectionStringSecretUri string = redisConnectionString.properties.secretUriWithVersion
