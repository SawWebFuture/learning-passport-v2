param location string = resourceGroup().location
param networkSecurityPerimeterName string 
param nspProfileName string

@secure()
param dacpacUrl string

@secure()
param sqlPackageUrl string

@secure()
param functionAppPackageUrl string

@secure()
param zipDeployPackageUrl string

@secure()
param encoderJobPackageUrl string

@secure()
param ffmpegBinaryUrl string

param imageName string
param imageTag string

// user supplied params
param trainingPortalName string
param portalAdminEmailAddress string
param teamsEnabled bool = false

@allowed([
  'AzureADB2C'
  'AzureAD'
])
param identityType string
param tenantId string
param domainName string
param clientId string
param authenticationPolicy string = ''

@secure()
param clientSecret string

@allowed([
  'S4'
  'S9'
  'P2'
  'P11'
])
param sqlDatabaseSku string

@allowed([
  'P1v3'
  'P2v3'
])
param appServicePlanSku string

param guid string = newGuid()

// AzSql specific variables
var maxDbSizeInBytes = 107374182400
var maxPoolSize = sqlDatabaseSku == 'S4' ? 500 : 3000

module resourceNames 'variables.bicep' = {
  name: 'AzVariables'
  params: {
    portalName: toLower(trainingPortalName)
  }
}

var fileShareName = 'ffmpeg-fileshare'

var sqlDatabasePassword = 'P@5s!${uniqueString(resourceGroup().id, resourceNames.outputs.appServiceName, guid)}'
var sqlAdministratorLogin = 'admin${uniqueString(resourceGroup().id, resourceNames.outputs.appServiceName)}'

module containerRegistry 'modules/acr.bicep' = {
  name: 'AzContainerRegistry'
  params: {
    acrName: resourceNames.outputs.acrName
  }
}

module userAssignedIdentity 'modules/deploymentscriptsidentity.bicep' = {
  name: 'AzUserAssignedIdentity'
  params: {
    location: location
    userAssignedIdentityName: resourceNames.outputs.userAssignedIdentityName
    acrName: containerRegistry.outputs.containerRegistryName
  }
}

module serviceBus 'modules/serviceBus.bicep' = {
  name: 'AzServiceBus'
  params: {
    serviceBusName: resourceNames.outputs.serviceBusNamespace
    queueName: resourceNames.outputs.serviceBusEncodingQueueName
  }
}

module vnet 'modules/vnet.bicep' = {
  name: 'AzVnet'
  params: {
    location: location
    virtualNetworkName: resourceNames.outputs.vnetName
    networkSecurityGroupName: resourceNames.outputs.networkSecurityGroupName
  }
}

module privateDnsZones 'modules/privatednszones.bicep' = {
  name: 'AzPrivateDNSZones'
  params: {
    vnetId: vnet.outputs.vnetProperties.virtualNetworkId
  }
}

module logAnalytics 'modules/loganalytics.bicep' = {
  name: 'AzLogAnalytics'
  params: {
    location: location
    logAnalyticsWorkspaceName: resourceNames.outputs.workspaceName
  }
}

module insights 'modules/insights.bicep' = {
  name: 'AzAppInsights'
  params: {
    location: location
    insightsName: resourceNames.outputs.appInsightsName
    workspaceResourceId: logAnalytics.outputs.id
  }
}

module storage 'modules/storage.bicep' = {
  name: 'AzStorageAccount'
  params: {
    location: location
    storageAccountType: resourceNames.outputs.storageAccountSkuValue
    storageAccountName: resourceNames.outputs.storageAccountName
    fileShareName: fileShareName
  }
}

module encoderimagebuildscript 'modules/encoderimagebuildscript.bicep' = {
  name: 'AzEncoderJobImageBuildScript'
  params: {
    acrName: containerRegistry.outputs.containerRegistryName
    binaryUrl: ffmpegBinaryUrl
    deploymentScriptIdentityName: userAssignedIdentity.outputs.identityName
    encoderJobPackageUrl: encoderJobPackageUrl
    imageName: imageName
    imageTag: imageTag
    storageAccountName: storage.outputs.storageAccountProperties.name
    subnetId: vnet.outputs.vnetProperties.containerInstanceSubnetId
  }
}

module containerAppsEnvironment 'modules/containerAppsEnvironment.bicep' = {
  name: 'AzContainerAppsEnvironment'
  params: {
    containerAppEnvName: resourceNames.outputs.containerAppEnvName
    logAnalyticsWorkspaceName: logAnalytics.outputs.workspaceName
    storageAccountName: storage.outputs.storageAccountProperties.name
    fileShareName: storage.outputs.storageAccountProperties.fileShareName
    subnetId: vnet.outputs.vnetProperties.containerAppEnvSubnetId
  }
}

module frontDoorProfile './modules/frontdoorprofile.bicep' = {
  name: 'AzFrontDoorProfile'
  params: {
    frontdoorProfileName: resourceNames.outputs.frontdoorProfileName
  }
}

module sql 'modules/sql.bicep' = {
  name: 'AzSQL'
  params: {
    location: location
    azSqlServerDbName: resourceNames.outputs.sqlDbName
    azSqlServerDbSku: sqlDatabaseSku
    azSqlServerName: resourceNames.outputs.sqlServerName
    maxDbSizeInBytes: maxDbSizeInBytes
    appServiceSubnetId: vnet.outputs.vnetProperties.appServiceSubnetId
    containerInstanceSubnetId: vnet.outputs.vnetProperties.containerInstanceSubnetId
    containerAppEnvSubnetId: vnet.outputs.vnetProperties.containerAppEnvSubnetId
    sqlAdministratorLogin: sqlAdministratorLogin
    sqlAdministratorLoginPassword: sqlDatabasePassword
    umiDisplayName: userAssignedIdentity.outputs.identityName
    umiObjectId: userAssignedIdentity.outputs.identityObjectId
    umiTenantId: userAssignedIdentity.outputs.identityTenantId
    logAnalyticsWorkspaceId: logAnalytics.outputs.id
  }
}

module containerAppJob 'modules/containerAppJob.bicep' = {
  name: 'AzContainerAppJob'
  params: {
    jobName: resourceNames.outputs.containerAppJobName
    containerAppsEnvironmentName: containerAppsEnvironment.outputs.containerAppEnvironmentName
    containerAppsEnvironmentStorageName: containerAppsEnvironment.outputs.containerAppEnvironmentStorage
    fileShareName: storage.outputs.storageAccountProperties.fileShareName
    appInsightsName: insights.outputs.insightsName
    acrName: containerRegistry.outputs.containerRegistryName
    containerImageName: imageName
    containerImageTag: imageTag
    serviceBusNamespace: serviceBus.outputs.namespace
    serviceBusQueueName: resourceNames.outputs.serviceBusEncodingQueueName
    userAssignedIdentityId: userAssignedIdentity.outputs.identityResourceId
    userAssignedIdentityClientId: userAssignedIdentity.outputs.identityClientId
    storageConnectionStringSecretUri : keyVaultSecrets.outputs.storageConnectionStringSecretUri
    sqlConnectionStringSecretUri : keyVaultSecrets.outputs.sqlConnectionStringSecretUri
    cacheConnectionStringSecretUri : keyVaultSecrets.outputs.cacheConnectionStringSecretUri
  }
  dependsOn: [
    encoderimagebuildscript
  ]
}

module redis 'modules/redis.bicep' = {
  name: 'AzRedis'
  params: {
    location: location
    redisCacheName: resourceNames.outputs.redisCacheName
    redisCacheSubnetId: vnet.outputs.vnetProperties.defaultSubnetId
    redisPrivateDnsZoneId: privateDnsZones.outputs.privateDnsZoneIds.redis
  }
}

module hostingPlan 'modules/hostingplan.bicep' = {
  name: 'AzAppServicePlan'
  params: {
    location: location
    appServicePlanName: resourceNames.outputs.appServicePlanName
    appServicePlanSku: appServicePlanSku
  }
}

module taskFunctionApp 'modules/function.bicep' = {
  name: 'AzDotnetFunctionApp'
  params: {
    location: location
    appServicePlanId: hostingPlan.outputs.appServicePlanId
    taskFunctionAppName: resourceNames.outputs.taskFunctionAppName
    appServiceSubnetId: vnet.outputs.vnetProperties.appServiceSubnetId
  }
}

module hosting 'modules/hosting.bicep' = {
  name: 'AzAppService'
  params: {
    location: location
    appServiceName: resourceNames.outputs.appServiceName
    appServicePlanId: hostingPlan.outputs.appServicePlanId
    appServiceSubnetId: vnet.outputs.vnetProperties.appServiceSubnetId
  }
}

module zipdeploy 'modules/zipdeploy.bicep' = {
  name: 'AzZipDeploy'
  params: {
    siteName: hosting.outputs.appServiceName
    stagingSlotDeployment: false
    packageUrl: zipDeployPackageUrl
  }
}

module frontDoorOriginGroups 'modules/frontdoororigingroup.bicep' = {
  name: 'AzFrontDoorOriginGroups'
  params: {
    appServiceDomainName: hosting.outputs.appServiceSites[0].domainName
    frontdoorProfileName: frontDoorProfile.outputs.fdProfileName
    storageAccountName: storage.outputs.storageAccountProperties.name
  }
}

module frontDoorEndpoint 'modules/frontdoorendpoint.bicep' = {
  name: 'AzFrontDoorEndpoint'
  params: {
    frontdoorEndpointName: toLower(trainingPortalName)
    frontdoorProfileName: frontDoorProfile.outputs.fdProfileName
    webappOriginGroupResourceId: frontDoorOriginGroups.outputs.webappOriginGroupResourceId
    storageOriginGroupResourceId: frontDoorOriginGroups.outputs.storageOriginGroupResourceId
  }
}

module keyVault 'modules/keyvault.bicep' = {
  name: 'AzKeyVault'
  params: {
    location: location
    appServiceObjectId: hosting.outputs.appServiceSites[0].principalId
    appServiceStagingSlotObjectId: hosting.outputs.appServiceSites[1].principalId
    appServiceStagingSlotTenantId: hosting.outputs.appServiceSites[1].tenantId
    appServiceTenantId: hosting.outputs.appServiceSites[0].tenantId
    keyVaultName: resourceNames.outputs.keyVaultName
    taskFunctionAppObjectId: taskFunctionApp.outputs.taskFunctionAppProperties.principalId
    taskFunctionAppTenantId: taskFunctionApp.outputs.taskFunctionAppProperties.tenantId
    appServiceSubnetId: vnet.outputs.vnetProperties.appServiceSubnetId
    containerInstanceSubnetId: vnet.outputs.vnetProperties.containerInstanceSubnetId
    containerAppEnvSubnetId: vnet.outputs.vnetProperties.containerAppEnvSubnetId
    umiTenantId: userAssignedIdentity.outputs.identityTenantId
    umiObjectId: userAssignedIdentity.outputs.identityObjectId
  }
}

module keyVaultSecrets 'modules/secrets.bicep' = {
  name: 'AzKeyVaultSecrets'
  params: {
    identityType: identityType
    clientSecret: clientSecret
    keyVaultName: resourceNames.outputs.keyVaultName
    redisCacheName: resourceNames.outputs.redisCacheName
    sqlServerName: resourceNames.outputs.sqlServerName
    sqlDbName: resourceNames.outputs.sqlDbName
    sqlDatabasePassword: sqlDatabasePassword
    storageAccountName: storage.outputs.storageAccountProperties.name
    sqlAdministratorLogin: sqlAdministratorLogin
    maxPoolSize: maxPoolSize
  }
  dependsOn: [
    keyVault
    redis
    sql
  ]
}

module appSettings 'modules/appsettings.bicep' = {
  name: 'AzAppSettings'
  params: {
    appServiceName: resourceNames.outputs.appServiceName
    teamsEnabled: teamsEnabled
    keyVaultName: resourceNames.outputs.keyVaultName
    storageAccountName: storage.outputs.storageAccountProperties.name
    dotnetFunctionAppName: taskFunctionApp.outputs.taskFunctionAppProperties.name
    identityType: identityType
    appInsightsConnectionString: insights.outputs.connectionString
    frontDoorEndpointHostName: frontDoorEndpoint.outputs.frontDoorEndpointHostName
    identityConfiguration: {
      tenantId: tenantId
      domainName: domainName
      clientId: clientId
      b2cAuthenticationPolicy: authenticationPolicy
    }
    serviceBusNameSpaceName: serviceBus.outputs.namespace
  }
  dependsOn: [
    keyVaultSecrets
  ]
}

module rbac 'modules/rbac.bicep' = {
  name: 'AzRBAC'
  params: {
    appServicePrincipalId: hosting.outputs.appServiceSites[0].principalId
    appServiceStagingPrincipalId: hosting.outputs.appServiceSites[1].principalId
    taskFunctionAppPrincipalId: taskFunctionApp.outputs.taskFunctionAppProperties.principalId
  }
  dependsOn: [
    storage
  ]
}

module publishSqlScript 'modules/publishsqlscript.bicep' = {
  name: 'AzPublishSqlScript'
  params: {
    location: location
    dacpacUrl: dacpacUrl
    deploymentScriptIdentityName: userAssignedIdentity.outputs.identityName
    portalAdminEmailAddress: portalAdminEmailAddress
    sqlDatabaseName: resourceNames.outputs.sqlDbName
    sqlPackageUrl: sqlPackageUrl
    sqlServerName: resourceNames.outputs.sqlServerName
    storageAccountName: storage.outputs.storageAccountProperties.name
    subnetId: vnet.outputs.vnetProperties.containerInstanceSubnetId
    sqlAdministratorLogin: sqlAdministratorLogin
    sqlDatabasePassword: sqlDatabasePassword
  }
  dependsOn: [
    hosting
    taskFunctionApp
    sql
  ]
}

// has dependency on app services, key vault, appsettings and front door explicitly
// the script that is run updates app service access rules and updates
// front door to associate the rules engine to the default routing rules
// all other dependencies are implicit
module postDeploymentScript 'modules/postdeploymentscript.bicep' = {
  name: 'AzPostDeploymentScript'
  params: {
    location: location
    deploymentScriptIdentityName: userAssignedIdentity.outputs.identityName
    storageAccountName: storage.outputs.storageAccountProperties.name
    subnetId: vnet.outputs.vnetProperties.containerInstanceSubnetId
    trainingPortalName: trainingPortalName
    functionAppName: taskFunctionApp.outputs.taskFunctionAppProperties.name
    functionAppPackageUrl: functionAppPackageUrl
  }
  dependsOn: [
    keyVault
    hosting
    appSettings
    publishSqlScript
  ]
}

module networkPerimeterModule 'modules/networksecurityperimeter.bicep' = {
  name: 'networkPerimeterModule'
  params: {
    location: location
    networkSecurityPerimeterName : networkSecurityPerimeterName
    profileName : nspProfileName
    }
    dependsOn: [
      keyVault
      storage
      sql
    ]
}

module nspKeyVaultAssociation 'modules/nspAssociation.bicep' = {
  name: 'nspAssociation-keyvault'
  params: {
    networkSecurityPerimeterName: networkSecurityPerimeterName
    location: location
    profileName: nspProfileName
    passResourceId:keyVault.outputs.keyVaultId
    resourceAssociationName: 'keyvault-association'
  }
  dependsOn: [
    networkPerimeterModule
  ]
}

module nspSqlAssociation 'modules/nspAssociation.bicep' = {
  name: 'nspAssociation-sql'
  params: {
    location: location
    networkSecurityPerimeterName: networkSecurityPerimeterName
    profileName: nspProfileName
    passResourceId: sql.outputs.sqlServerId
    resourceAssociationName: 'sql-association'
  }
  dependsOn: [
    networkPerimeterModule
  ]
}

module nspStorageAssociation 'modules/nspAssociation.bicep' = {
  name: 'nspAssociation-storage'
  params: {
    networkSecurityPerimeterName: networkSecurityPerimeterName
    location: location
    profileName: nspProfileName
    passResourceId: storage.outputs.storageAccountProperties.id
    resourceAssociationName: 'storage-association'
  }
  dependsOn: [
    networkPerimeterModule
  ]
}

// [WARNING]: do not change without changes in control plane service
output instanceUrl string = frontDoorEndpoint.outputs.frontDoorEndpointHostName
output userAssignedIdentityName string = userAssignedIdentity.outputs.identityName
